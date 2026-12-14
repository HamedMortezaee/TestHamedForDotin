# آزمون عملی سوم ASP.NET Core و C# — Robustness & Resilience

> راهنمای مرور، تحلیل، پیاده‌سازی و تست در آزمون ۳۰ دقیقه‌ای

| مشخصه | مقدار |
|---|---|
| پروژه | `ResilientCustomerApiDotnet9` |
| تکنولوژی | ASP.NET Core / C# / .NET 9 |
| موضوع | پایداری، تاب‌آوری، مدیریت خطا و منابع |
| محدوده | Web API مصرف‌کننده سرویس خارجی؛ بدون C4، ADR، دیتابیس و کش |
| مبنای مستند | تمرین انجام‌شده و سورس نسخه `ResilientCustomerApiDotnet9(9).zip` |
| وضعیت | هشت مرحله اصلاح در سورس موجود است؛ Build و تست اجرایی نیازمند تأیید محلی هستند |

## فهرست مطالب

- [۱. روش حل مسئله](#analysis)
- [۲. اولویت‌بندی و مدیریت زمان](#priority)
- [۳. چک‌لیست سریع آزمون](#checklist)
- [۴. راهکارهای فنی و تجربیات](#implementation)
- [۵. تنظیمات فعلی پروژه](#configuration)
- [۶. چک‌لیست تست](#testing)
- [۷. محدودیت‌ها و بهبودهای بعدی](#limitations)
- [۸. جمع‌بندی و الگوی قابل استفاده مجدد](#summary)

<a id="analysis"></a>
## ۱. روش حل مسئله (Problem Analysis)

مسئله: API اطلاعات مشتری را از یک وابستگی HTTP دریافت می‌کند. در نسخه اولیه، کندی یا شکست وابستگی، پاسخ نامعتبر و بار همزمان می‌توانند عملکرد API را مختل کنند.

قبل از کدنویسی پنج سؤال را پاسخ بده:

1. **Problem Identification:** چه نقصی وجود دارد؟
2. **Problem Location:** نقص دقیقاً در کدام کلاس، متد یا تنظیمات است؟
3. **Impact Analysis:** در Production چه پیامدی دارد؟
4. **Risk Assessment:** اگر هزار درخواست همزمان یا قطعی وابستگی رخ دهد چه می‌شود؟
5. **Prioritization:** در زمان موجود کدام اصلاح بیشترین اثر را دارد؟

| نشانه در کد | خطر | راهکار اولیه |
|---|---|---|
| `new HttpClient()` در هر فراخوانی | مصرف منابع، Socket Exhaustion و از دست رفتن مزیت pooling | Typed Client / IHttpClientFactory |
| بررسی نکردن Status Code | پردازش پاسخ شکست به‌عنوان داده | بررسی 404 و EnsureSuccessStatusCode |
| Timeout طولانی یا نامتناسب | انباشت عملیات و کاهش ظرفیت | Attempt / Total Timeout |
| نبود Retry | شکست در اختلال موقت | Retry محدود، Backoff و Jitter |
| نبود Circuit Breaker | ارسال مداوم درخواست به وابستگی خراب | Circuit Breaker |
| نبود محدودیت همزمانی | فشار بیش از ظرفیت | Concurrency Limiter |
| تعریف Token بدون انتقال | ادامه عملیات بعد از قطع Client | Cancellation Propagation |
| `return Ok(customer)` بدون بررسی | پاسخ موفق یا نامناسب | نگاشت نتیجه به HTTP |
| ورودی یا JSON اعتبارسنجی نشده | داده نادرست، خطا یا افشای اطلاعات مشتری اشتباه | Input / Response Validation |
| نبود مدیریت متمرکز Exception | خطای کنترل‌نشده یا افشای جزئیات | IExceptionHandler / ProblemDetails |
| تنظیمات Hard-coded | نیاز به تغییر کد در محیط‌های مختلف | IConfiguration / Options Pattern |
| نبود Log مناسب | دشواری تحلیل اختلال | ILogger، TraceId، Stopwatch |

### تجربه شخصی مرحله تحلیل

در تحلیل اولیه، Status Code، Retry، Timeout، Cancellation، Circuit Breaker، Validation، Logging و Exception Handling شناسایی شدند. مواردی که نیاز به توجه بیشتری داشتند: چرخه حیات HttpClient و HttpResponseMessage، اعتبارسنجی معنایی پاسخ، Concurrency Limiting، Retry Storm و تحلیل دقیق اثر و محل نقص.

امتیاز آموزشی مرحله تحلیل: **۱۵ از ۲۰**؛ این امتیاز مربوط به تحلیل مکتوب است، نه ارزیابی نهایی یا آزمون مستقل زمان‌دار.

<a id="priority"></a>
## ۲. اولویت‌بندی و مدیریت زمان

اصل مهم: **تحلیل جامع، پیاده‌سازی حداقلی اما صحیح، تست متمرکز بر ریسک.** شناسایی تمام مشکلات الزاماً به معنی پیاده‌سازی تمام راهکارها نیست.

| اولویت | دامنه |
|---|---|
| P0 — ضروری | HttpClient، Timeout، Retry، Circuit Breaker، Cancellation، Status Code، Exception Handling، اعتبارسنجی ورودی و پاسخ |
| P1 — مهم | Configuration، Structured Logging، تکمیل تست‌های عملیاتی |
| P2 — تکمیلی | Metrics، Distributed Tracing، تست بار گسترده، Fallback پیچیده و بهینه‌سازی پیشرفته |

Concurrency Limiter اگر با Standard Resilience Handler فعال شود، با هزینه کم در همان مرحله P0 قابل پوشش است. در صورت محدودیت شدید زمان، Configuration ساده با `IConfiguration` کافی است؛ Options Pattern نسخه کامل‌تر تمرین است.

### بودجه زمانی پیشنهادی (۳۰ دقیقه)

| بازه | مدت | فعالیت |
|---|---:|---|
| ۰ تا ۴ | ۴ دقیقه | تحلیل و شناسایی نقص‌ها |
| ۴ تا ۶ | ۲ دقیقه | انتخاب راهکار و اولویت‌بندی |
| ۶ تا ۱۳ | ۷ دقیقه | HttpClient و Resilience |
| ۱۳ تا ۱۹ | ۶ دقیقه | Status Code و Exception Handling |
| ۱۹ تا ۲۳ | ۴ دقیقه | Validation و Cancellation |
| ۲۳ تا ۲۶ | ۳ دقیقه | Logging و Configuration |
| ۲۶ تا ۳۰ | ۴ دقیقه | Build و Smoke Test |

زمان‌ها پیشنهادی هستند؛ Restore پکیج، Build یا خطاهای محیط ممکن است بیشتر طول بکشند. در پایان حتماً زمانی برای اجرای پروژه حفظ کن.

<a id="checklist"></a>
## ۳. چک‌لیست سریع آزمون (قابل استفاده مجدد)

> برای هر آزمون جدید، موارد را پس از انجام و بررسی علامت بزن. این چک‌لیست عمداً خالی است.

### تحلیل

- [ ] مسیر Request تا Dependency و Response را مشخص کردم.
- [ ] حالت موفق، خطای بیزنسی، خطای فنی، Timeout، Cancellation و بار همزمان را بررسی کردم.
- [ ] محل، اثر و اولویت هر نقص را تعیین کردم.
- [ ] راهکار استاندارد و کم‌هزینه را انتخاب کردم؛ از بازنویسی غیرضروری خودداری کردم.

### پیاده‌سازی

- [ ] `HttpClient` با Factory مدیریت می‌شود؛ ثبت DI تکراری وجود ندارد.
- [ ] `HttpResponseMessage` با `using` آزاد می‌شود.
- [ ] `CancellationToken` در تمام عملیات قابل لغو منتقل می‌شود.
- [ ] Attempt Timeout و Total Timeout تعریف شده‌اند.
- [ ] Retry محدود است؛ خطای دائمی یا لغو Client باعث Retry غیرضروری نمی‌شود.
- [ ] Backoff و Jitter فعال‌اند؛ رفتار Retry با Idempotency سازگار است.
- [ ] Circuit Breaker و محدودیت همزمانی تنظیم شده‌اند.
- [ ] Status Code قبل از پردازش بدنه بررسی می‌شود.
- [ ] خطای 404 واقعی از پاسخ موفق اما نامعتبر تفکیک می‌شود.
- [ ] Exceptionها به پاسخ کنترل‌شده ProblemDetails نگاشت می‌شوند.
- [ ] ورودی نامعتبر پیش از فراخوانی وابستگی رد می‌شود.
- [ ] پاسخ خارجی از لحاظ ساختار، Null، شناسه و فیلدهای الزامی بررسی می‌شود.
- [ ] آدرس و تنظیمات عملیاتی از Configuration خوانده می‌شوند.
- [ ] تنظیمات نامعتبر در Startup شناسایی می‌شوند.
- [ ] Log ساختاریافته، مدت پاسخ، Status Code و TraceId وجود دارند.
- [ ] اطلاعات حساس و متن خام Exception در پاسخ عمومی افشا نمی‌شوند.

### تحویل

- [ ] پروژه Build و اجرا شد.
- [ ] حالت موفق و خطاهای اصلی تست شدند.
- [ ] رفتار Timeout، Retry و Circuit Breaker مشاهده شد.
- [ ] موارد انجام‌نشده و محدودیت‌ها مستند شدند.

<a id="implementation"></a>
## ۴. راهکارهای فنی و تجربیات تمرین

### ۴.۱. HttpClient Lifecycle Management

Typed Client برای `CustomerService` انتخاب شد، چون مسئول ارتباط با یک وابستگی مشخص است.

```csharp
builder.Services.AddHttpClient<CustomerService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5000");
});
```

نمونه بالا الگوی پایه است؛ نسخه نهایی پروژه آدرس را از Options دریافت می‌کند و Standard Resilience Handler دارد. ثبت مستقل `AddScoped<CustomerService>()` حذف می‌شود تا با ثبت Typed Client تداخل نکند.

```csharp
private readonly HttpClient _httpClient;

public CustomerService(HttpClient httpClient)
{
    _httpClient = httpClient;
}
```

در نسخه نهایی `ILogger<CustomerService>` نیز تزریق می‌شود. Factory چرخه حیات handlerها و connection pool را مدیریت می‌کند؛ لزوماً همان نمونه HttpClient در تمام درخواست‌ها استفاده نمی‌شود.

### ۴.۲. Cancellation Token Propagation

صرف تعریف Token کافی نیست. باید به فراخوانی‌های پایین‌دستی ارسال شود.

```csharp
// Controller
var customer = await _customerService.GetCustomerAsync(id, cancellation);

// Service
using var response = await _httpClient.GetAsync(
    $"external/customers/{id}", cancellation);
var content = await response.Content.ReadAsStringAsync(cancellation);

// Mock endpoint
await Task.Delay(TimeSpan.FromSeconds(15), cancellationToken);
```

در ASP.NET Core توکن Action به `HttpContext.RequestAborted` متصل می‌شود. در مرز HTTP شیء Token منتقل نمی‌شود؛ قطع ارتباط می‌تواند لغو درخواست را در مقصد فعال کند. لغو از نوع cooperative است و عملیات مقصد باید از آن پشتیبانی کند.

### ۴.۳. Resilience Policies

پکیج استفاده‌شده در آخرین سورس:

```xml
<PackageReference Include="Microsoft.Extensions.Http.Resilience" Version="11.1.0" />
```

این شماره نسخه صرفاً از فایل پروژه استخراج شده است؛ Restore و سازگاری عملی آن در این مستند تأیید نشده‌اند. برای محیط آزمون، نسخه Stable سازگار با SDK موجود را از قبل آماده کن.

ترتیب Standard Resilience Handler از بیرون به داخل:

```text
Concurrency Limiter
  -> Total Timeout
    -> Retry
      -> Circuit Breaker
        -> Attempt Timeout
          -> HTTP Dependency
```

| مکانیزم | مسئولیت | اشتباه رایج |
|---|---|---|
| Attempt Timeout | محدود کردن زمان یک تلاش | اشتباه گرفتن با کل عملیات |
| Total Timeout | محدود کردن اجرای Pipeline شامل Retry | تصور پوشش قطعی کل خواندن بدنه و پردازش |
| Retry | تلاش مجدد برای شکست موقت | Retry همه خطاها یا عملیات غیر idempotent |
| Backoff / Jitter | افزایش و پراکندگی فاصله تلاش‌ها | Retry همزمان هزاران درخواست |
| Circuit Breaker | محافظت در برابر وابستگی ناپایدار | تصور اینکه سرویس مقصد را تعمیر می‌کند |
| Concurrency Limiter | محدود کردن عملیات همزمان | اشتباه گرفتن با محدودیت تعداد درخواست در ثانیه |

رفتار مورد انتظار سیاست استاندارد در این تمرین: 408، 429، 5xx، HttpRequestException و TimeoutRejectedException قابلیت Retry دارند؛ 400، 401، 403، 404 و لغو Client معمولاً Retry نمی‌شوند. Invalid JSON بعد از Pipeline تشخیص داده می‌شود و در این پروژه Retry نمی‌شود. در 429، `Retry-After` و بودجه کل زمان باید لحاظ شوند.

**Retry Storm:** هزار درخواست با سه Retry اضافی، در بدترین حالت چهار هزار فراخوانی ایجاد می‌کنند. در پروژه فعلی دو Retry اضافی یعنی حداکثر سه هزار تلاش نظری، پیش از اثر محدودکننده‌ها و توقف زودهنگام.

**Circuit Breaker:**

- Closed: ارسال عادی درخواست‌ها و ثبت نتایج.
- Open: رد سریع فراخوانی بدون ارسال به مقصد.
- Half-Open: اجازه محدود برای بررسی بازیابی؛ موفقیت باعث بسته شدن و شکست باعث باز شدن مجدد مدار می‌شود.

Retry در بیرون Circuit Breaker قرار دارد؛ تلاش‌های مجدد می‌توانند در آمار مدار حساب شوند. این مدار برای Client/Pipeline مشترک است و به شناسه مشتری خاص محدود نیست.

### ۴.۴. HTTP Status Code Management

```csharp
if (response.StatusCode == HttpStatusCode.NotFound)
    return null;

response.EnsureSuccessStatusCode();
```

در Controller:

```csharp
if (customer is null)
    return NotFound();

return Ok(customer);
```

`EnsureSuccessStatusCode()` برای پاسخ خارج از 2xx، `HttpRequestException` ایجاد می‌کند؛ خودش Retry انجام نمی‌دهد. Status Code سرویس خارجی الزاماً همان Status Code API ما نیست.

### ۴.۵. Global Exception Handling

```csharp
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();
app.UseExceptionHandler();
app.MapControllers();
```

نگاشت فعلی کلاس `GlobalExceptionHandler`:

| Exception / وضعیت | خروجی |
|---|---|
| TimeoutRejectedException | 504 Gateway Timeout |
| BrokenCircuitException | 503 Service Unavailable |
| RateLimiterRejectedException | 503 Service Unavailable |
| HttpRequestException | 502 Bad Gateway |
| JsonException / InvalidExternalResponseException | 502 Bad Gateway |
| سایر Exceptionها | 500 Internal Server Error |
| RequestAborted | Handler پاسخ خطای جدید تولید نمی‌کند؛ دریافت Status Code توسط Client تضمین‌شده نیست |

نمونه پاسخ خطا (TraceId فرضی):

```json
{
  "title": "Invalid external service response",
  "status": 502,
  "instance": "/api/customers/5",
  "traceId": "example-trace-id"
}
```

Content-Type: `application/problem+json`. متن خام Exception به Client داده نمی‌شود؛ جزئیات در Log ثبت می‌شوند. `TryHandleAsync` بعد از تولید پاسخ، `true` برمی‌گرداند.

### ۴.۶. Input & Response Validation

```csharp
[HttpGet("{id}")]
public async Task<IActionResult> GetCustomer(
    [Range(1, int.MaxValue)] int id,
    CancellationToken cancellation = default)
```

`[ApiController]` خطاهای Model Validation را به 400 تبدیل می‌کند. برای پاسخ وابستگی نیز بعد از Deserialization بررسی انجام می‌شود:

```csharp
if (customer is null || customer.Id != id ||
    string.IsNullOrWhiteSpace(customer.Name) ||
    string.IsNullOrWhiteSpace(customer.Email) ||
    !new EmailAddressAttribute().IsValid(customer.Email))
{
    throw new InvalidExternalResponseException("Invalid customer response.");
}
```

نمونه بالا شکل فشرده است؛ سورس واقعی برای هر شرط پیام داخلی جداگانه دارد. اعتبار Email صرفاً بررسی اولیه فرمت است. الزامی بودن Name و Email از فرض‌های این تمرین است، نه قانون عمومی همه APIها.

**HTTP 200 + JSON معتبر ≠ داده معتبر.** هیچ‌گاه در صورت قطعی وابستگی، داده ساختگی مشتری را به‌عنوان پاسخ واقعی موفق برنگردان. Mock برای تست است؛ Fallback رفتار جایگزین قراردادی و کنترل‌شده است.

### ۴.۷. Configuration Management

در نسخه نهایی کلاس `CustomerApiOptions` در پوشه `Options` قرار دارد و با `BindConfiguration`، `ValidateDataAnnotations`، `Validate` و `ValidateOnStart` ثبت می‌شود.

قواعد مهم اعتبارسنجی:

- BaseUrl مطلق با HTTP یا HTTPS باشد.
- TotalTimeoutSeconds بزرگ‌تر از AttemptTimeoutSeconds باشد.
- SamplingDurationSeconds حداقل دو برابر AttemptTimeoutSeconds باشد.
- Retry، FailureRatio، PermitLimit و سایر مقادیر در بازه مجاز باشند.

`IOptions<CustomerApiOptions>` در ثبت Typed Client و تنظیم Resilience استفاده می‌شود. تنظیمات فعلی برای اعمال مطمئن تغییرات به Restart نیاز دارند؛ Hot Reload هدف تمرین نیست.

### ۴.۸. Structured Logging & Observability

```csharp
var stopwatch = Stopwatch.StartNew();
_logger.LogDebug("Sending request to external customer service.");

// After GetAsync
_logger.LogDebug(
    "External service responded. StatusCode: {StatusCode}, ElapsedMs: {ElapsedMs}",
    (int)response.StatusCode, stopwatch.ElapsedMilliseconds);
```

- از Message Template به جای String Interpolation برای فیلدهای ساختاریافته استفاده کن.
- مدت ثبت‌شده پس از `GetAsync` می‌تواند زمان Retryها را هم شامل شود؛ زمان موفقیت نهایی شامل پردازش داده نیز هست.
- خطا را در Global Handler همراه TraceId ثبت کن؛ در Service بدون نیاز Catch/Log/Throw تکراری اضافه نکن.
- Name، Email، Password، Token و بدنه خام پیام را بدون ضرورت ثبت نکن.
- Debug برای بررسی جزئیات، Information برای رخدادهای عادی، Warning برای وضعیت غیرعادی و Error برای شکست عملیات.

<a id="configuration"></a>
## ۵. تنظیمات واقعی نسخه نهایی تمرین

| پارامتر | مقدار |
|---|---:|
| BaseUrl | `http://localhost:5000` |
| AttemptTimeoutSeconds | 2 |
| TotalTimeoutSeconds | 10 |
| MaxRetryAttempts | 2 (حداکثر 3 تلاش) |
| RetryDelayMilliseconds | 500 |
| BackoffType / UseJitter | Exponential / true |
| FailureRatio | 0.5 |
| MinimumThroughput | 5 |
| SamplingDurationSeconds | 10 |
| BreakDurationSeconds | 15 |
| PermitLimit | 100 |
| QueueLimit | 0 |
| HttpClient.Timeout | InfiniteTimeSpan |

این مقادیر برای آموزش و مشاهده سریع رفتار انتخاب شده‌اند، نه برای Production. تنظیمات عملیاتی باید بر اساس SLA، ظرفیت، latency و قرارداد وابستگی تعیین شوند.

### نقشه فایل‌های پروژه

```text
Controllers/CustomersController.cs             # Input validation / HTTP result
Services/CustomerService.cs                    # HTTP / cancellation / response validation / logs
Exceptions/GlobalExceptionHandler.cs           # Error mapping / ProblemDetails
Exceptions/InvalidExternalResponseException.cs  # Invalid response contract
Options/CustomerApiOptions.cs                  # Strongly typed configuration
Models/Customer.cs                             # Customer model
Program.cs                                     # DI / policies / middleware / mock endpoint
appsettings.json                               # Settings / log levels
ResilientCustomerApiDotnet9.csproj              # Framework / package
```

<a id="testing"></a>
## ۶. چک‌لیست تست (Testing)

در پوشه حاوی فایل csproj اجرا کن:

```powershell
dotnet build
dotnet run --urls http://localhost:5000
```

- [ ] Restore و Build موفق است.
- [ ] Startup و Options Validation موفق است.

### Functional Testing

Base URL: `http://localhost:5000/api/customers`

| انجام شد | ID | سناریو | HTTP مورد انتظار | نتیجه واقعی / زمان |
|---|---|---|---:|---|
| [ ] | 1 | پاسخ معتبر | 200 | — |
| [ ] | 0 | ورودی صفر | 400 | — |
| [ ] | -1 | ورودی منفی | 400 | — |
| [ ] | abc | نوع داده نامعتبر | 400 | — |
| [ ] | 4 | مشتری وجود ندارد | 404 | — |
| [ ] | 5 | JSON نامعتبر | 502 | — |
| [ ] | 8 | شناسه پاسخ اشتباه | 502 | — |
| [ ] | 9 | Name خالی / Email نامعتبر | 502 | — |
| [ ] | 10 | JSON null | 502 | — |
| [ ] | 2 | تأخیر ۱۵ ثانیه | 504 | — |
| [ ] | 3 | پاسخ خارجی 503 | 502 | — |
| [ ] | 6 | پاسخ خارجی 429 | 502 | — |
| [ ] | 7 | پاسخ خارجی 500 | 502 | — |

مقادیر بالا **انتظارات تست هستند، نه نتایج واقعی ثبت‌شده**. برای تست مستقل خطاها، وضعیت Circuit Breaker را با Restart برنامه پاک کن. در صورت باز شدن مدار، درخواست‌های دیگر ممکن است 503 شوند. تست 9 به علت Name خالی زودتر متوقف می‌شود؛ برای تست مستقل Email نامعتبر یک سناریوی جداگانه با Name معتبر اضافه کن.

### Retry و Timeout

- [ ] درخواست ID=2 را ارسال و زمان را اندازه‌گیری کردم.
- [ ] تلاش‌های مجدد را در Log/Telemetry مشاهده کردم.
- [ ] پاسخ 504 و توقف در بودجه زمانی Pipeline را بررسی کردم.

با سه تلاش دوثانیه‌ای و تأخیرهای نمونه ۰٫۵ و ۱ ثانیه، زمان تقریبی بدون Jitter و سربار ۷٫۵ ثانیه است. زمان واقعی متغیر است.

### Circuit Breaker

- [ ] برنامه را Restart کردم.
- [ ] چند درخواست ID=3 را در بازه نمونه‌برداری ارسال کردم.
- [ ] پس از باز شدن مدار، ID=1 سریعاً 503 دریافت کرد.
- [ ] پس از حداقل ۱۵ ثانیه، درخواست موفق ID=1 بازیابی مدار را نشان داد.
- [ ] نبود فراخوانی واقعی مقصد در وضعیت Open را با Log بررسی کردم.

### Cancellation

```powershell
curl.exe --max-time 1 http://localhost:5000/api/customers/2
```

- [ ] پس از قطع Client، عملیات وابستگی و Retryهای بعدی متوقف شدند.
- [ ] لغو عادی به‌عنوان شکست داخلی 500 گزارش نشد.

### Configuration و ظرفیت

- [ ] با تنظیم موقت `PermitLimit: 0`، Startup ناموفق شد.
- [ ] مقدار معتبر 100 را بازگرداندم.
- [ ] در صورت وجود زمان، محدودیت عملیات همزمان و رد درخواست مازاد بدون صف را تست کردم.

### اولویت تست در چهار دقیقه پایانی

ابتدا Build/Startup، پاسخ موفق، 400، 404، پاسخ نامعتبر، Timeout و Circuit Breaker؛ سپس Cancellation و Configuration. تست بار و Integration Test خودکار خارج از Smoke Test هستند.

<a id="limitations"></a>
## ۷. محدودیت‌ها و بهبودهای بعدی

موارد زیر در سورس فعلی تکمیل نشده‌اند یا تست مستقل ندارند. برای تمرین کوتاه مستند شده‌اند؛ در Production باید متناسب با ریسک اولویت‌بندی شوند.

- [ ] **End-to-end timeout:** `HttpClient.Timeout` نامحدود است؛ Timeout در handler لزوماً buffering بدنه و Deserialization خارج از Pipeline را محدود نمی‌کند. برای بدنه کند یا بی‌پایان، deadline کلی با linked CancellationTokenSource، محدودیت حجم و تست جداگانه در نظر بگیر. این مورد در Production می‌تواند P0 باشد.
- [ ] **Error mapping:** همه HttpRequestExceptionها به 502 تبدیل می‌شوند؛ قرارداد واقعی ممکن است برای 429/503 و Retry-After نگاشت دقیق‌تری بخواهد. OperationCanceledException غیرمرتبط با RequestAborted نیز نیازمند طبقه‌بندی است.
- [ ] **Logging:** احتمال ثبت تکراری Exception توسط Middleware در .NET 9 وجود دارد؛ مدت عملیات شکست‌خورده در Log سرویس همیشه ثبت نمی‌شود. مسیر URL می‌تواند شناسه مشتری داشته باشد.
- [ ] **Response size / content type:** محدودیت اندازه بدنه و بررسی Content-Type به‌صورت صریح پیاده نشده است؛ برای پاسخ خارجی غیرقابل اعتماد مهم است.
- [ ] **Resilience observability:** Metrics، Distributed Tracing و تست خودکار رخدادهای Retry/Circuit Breaker اضافه نشده‌اند.
- [ ] **Mock isolation:** سرویس Mock داخل همان برنامه است؛ رفتار شبکه مستقل، قطعی واقعی، DNS و فشار مستقل وابستگی را کامل شبیه‌سازی نمی‌کند. در انتشار واقعی endpointهای Mock باید حذف یا محدود شوند.
- [ ] **Configuration:** Hot Reload، trailing slash برای BaseUrl دارای مسیر و بررسی همه محدودیت‌های نسخه پکیج نیازمند توجه است.
- [ ] **Framework/package:** نسخه Stable سازگار، Restore و وضعیت پشتیبانی SDK را پیش از استفاده عملیاتی بررسی کن.
- [ ] **Testing:** تست مستقل بار، بازیابی، پاسخ کند در مرحله خواندن بدنه و تست‌های Integration خودکار انجام و ثبت شوند.

<a id="summary"></a>
## ۸. جمع‌بندی و الگوی قابل استفاده مجدد

| سؤال سریع در آزمون | پاسخ اولیه |
|---|---|
| منابع HTTP چطور مدیریت شوند؟ | IHttpClientFactory / Typed Client / using response |
| وابستگی کند است؟ | Attempt + Total Timeout + deadline کل عملیات در صورت نیاز |
| خطا موقت است؟ | Retry محدود + Backoff + Jitter |
| وابستگی مداوم خراب است؟ | Circuit Breaker |
| درخواست همزمان زیاد است؟ | Concurrency Limiter |
| Client قطع شده است؟ | انتقال CancellationToken |
| پاسخ HTTP ناموفق است؟ | Status Code Handling |
| JSON یا محتوا نامعتبر است؟ | Validation + خطای کنترل‌شده |
| خطا را کجا مدیریت کنم؟ | Global Exception Handler + ProblemDetails |
| رفتار سیستم را چطور تغییر دهم؟ | Configuration / Options |
| چطور مشکل را ردیابی کنم؟ | Structured Logging + TraceId + زمان اجرا |

**قاعده نهایی:** با یک ابزار استاندارد چند نیاز را حل کن؛ برای هر نقص یک معماری جدید نساز. ابتدا مهم‌ترین مسیر را اصلاح کن، پروژه را Build کن و تست واقعی را بر تکمیل ظاهری امکانات ترجیح بده.

### ثبت نتیجه نهایی آزمون

- زمان واقعی صرف‌شده: …
- Build: …
- تعداد تست موفق / ناموفق: …
- نقص‌های باقی‌مانده: …
- امتیاز نهایی: … (هنوز تعیین نشده)
- مهم‌ترین تجربه برای آزمون بعدی: …

### معیار ارزیابی آموزشی

| معیار | امتیاز کل |
|---|---:|
| تحلیل و شناسایی نواقص | 20 |
| مدیریت خطا | 15 |
| تاب‌آوری | 20 |
| مدیریت منابع | 15 |
| Timeout و Cancellation | 10 |
| Logging و Observability | 10 |
| کیفیت کد و تست | 10 |
| مجموع | 100 |

---

این مستند یک مرور آموزشی بر تمرین انجام‌شده است. هشت اصلاح در آخرین سورس ارسالی بررسی شدند؛ SDK دات‌نت در محیط تهیه مستند موجود نبود، بنابراین Build، اجرای تست‌ها و نمره نهایی تأیید نشده‌اند. چک‌لیست‌ها برای استفاده مجدد عمداً بدون علامت هستند.
