# Localization & Globalization — تجربیات و چک‌لیست آزمون عملی

> پروژه: `LocalizationManagementDotnet9` | ASP.NET Core Minimal API / .NET 9  
> آزمون چهارم | زمان هدف: ۳۰ دقیقه | بدون C4 و ADR

این سند برای مرور سریع پیش از آزمون و استفاده مجدد در پروژه‌های مشابه تهیه شده است. مبنای آن تمرین مرحله‌ای و بررسی سورس نسخه `LocalizationManagementDotnet9(20261214-215404).zip` است. نمونه خروجی‌ها مورد انتظار هستند؛ Build و تست اجرایی در محیط بررسی انجام نشده‌اند. تیک‌های چک‌لیست برای استفاده مجدد عمداً خالی هستند.

## فهرست

- [مرور سریع](#quick-review)
- [تحلیل مسئله](#analysis)
- [الگوی پیاده‌سازی](#implementation)
- [اشتباهات و تجربیات](#lessons)
- [چک‌لیست آزمون](#checklist)
- [تست و اعتبارسنجی](#testing)
- [محدودیت‌ها و آمادگی عملیاتی](#limitations)

<a id="quick-review"></a>
## ۱. مرور سریع (Quick Review)

| مفهوم | قاعده ذهنی |
|---|---|
| Globalization | آماده‌سازی نرم‌افزار برای فرهنگ‌های مختلف، بدون وابستگی منطق اصلی به فرهنگ مشخص |
| Localization | تطبیق پیام‌ها و محتوای نمایشی با زبان و فرهنگ مشخص |
| `CurrentCulture` | قالب‌بندی و تبدیل اعداد و تاریخ |
| `CurrentUICulture` | انتخاب منابع ترجمه |
| `AddLocalization` | ثبت زیرساخت ترجمه در DI |
| `RequestLocalizationOptions` | تعیین سیاست انتخاب فرهنگ |
| `UseRequestLocalization` | اعمال سیاست در HTTP Pipeline |
| `IStringLocalizer<T>` | خواندن منابع ترجمه |
| `.resx` | ذخیره کلید و مقدار ترجمه |
| Raw Data | داده اصلی، مستقل از فرهنگ |
| Formatted Data | داده نمایشی، وابسته به فرهنگ |
| Error Code | شناسه ثابت و مستقل از زبان |

**سه اصل اصلی:** فرهنگ متعلق به درخواست است؛ منطق تجاری مستقل از زبان است؛ بومی‌سازی نباید اطلاعات اصلی را تغییر دهد.

### مدیریت زمان پیشنهادی

| زمان | فعالیت |
|---|---|
| دقیقه ۰–۵ | تحلیل نیازمندی، یافتن پیام‌های ثابت و مشکلات Culture و قرارداد داده |
| دقیقه ۵–۱۰ | انتخاب Middleware، منابع، سیاست Fallback و DTO |
| دقیقه ۱۰–۲۵ | پیاده‌سازی قابلیت‌های اصلی |
| دقیقه ۲۵–۳۰ | Build و تست مسیر موفق، خطا، Fallback و داده اصلی |

در محدودیت زمانی، اول قابلیت‌های اصلی را کامل کن؛ Factory، انتقال Configuration و سایر Refactoringها در اولویت بعدی هستند. زمان‌بندی هدف است، نه تضمین.

<a id="analysis"></a>
## ۲. تحلیل مسئله (Problem Analysis)

| مشکل | محل بررسی | اثر | اولویت پیشنهادی |
|---|---|---|---|
| Missing Localization Infrastructure | Program.cs | نبود زیرساخت ترجمه | High |
| Missing Culture Detection | Pipeline | نادیده گرفتن زبان کاربر | High |
| Missing Default Culture / Fallback | Options | رفتار نامشخص | High |
| Hardcoded Messages | Endpoint / Service | پیام ثابت انگلیسی | High |
| Direct Exception Message Exposure | Endpoint | وابستگی قرارداد به متن خطا | High |
| Missing Resources | Resources | توسعه دشوار زبان‌ها | High |
| Implicit Culture Formatting | Mapping | وابستگی به فرهنگ محیط | High |
| Hardcoded Date Format | Mapping | ترتیب ثابت تاریخ | High |
| Loss of Data Type | Response | از دست رفتن نوع عدد و اطلاعات زمان | Critical |
| Duplicated Mapping | Endpoint | نگهداری دشوار | Medium |
| Inconsistent Error Contract | Endpoint | پردازش دشوار کلاینت | Medium |
| Request Culture Isolation | Pipeline / Shared State | ریسک تداخل فرهنگ هنگام اصلاح | High |

در کد اولیه `decimal`، تاریخ UTC و اعتبارسنجی نام و قیمت صحیح بودند؛ لازم نیست بخش سالم را صرفاً به دلیل تغییر زبان بازنویسی کنیم. نبود مدیریت فرهنگ در کد اولیه به معنای وجود Race Condition فرهنگی بالفعل نبود.

<a id="implementation"></a>
## ۳. الگوی پیاده‌سازی (Solution & Implementation)

### ۳.۱ زیرساخت، تنظیمات و Middleware

در `appsettings.json`:

```json
{
  "Localization": {
    "DefaultCulture": "en-US",
    "SupportedCultures": ["fa-IR", "en-US", "de-DE"]
  }
}
```

این بخش را با تنظیمات موجود ادغام کن، نه اینکه سایر تنظیمات را حذف کنی.

در `Program.cs` قبل از Build:

```csharp
using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Localization;

// بعد از ایجاد builder
builder.Services.AddLocalization(o => o.ResourcesPath = "Resources");
var section = builder.Configuration.GetSection("Localization");
var defaultCulture = section.GetValue<string>("DefaultCulture") ?? "en-US";
var names = section.GetSection("SupportedCultures").Get<string[]>() ?? ["en-US"];
var cultures = names.Select(n => new CultureInfo(n)).ToArray();

if (!cultures.Any(c => string.Equals(c.Name, defaultCulture,
    StringComparison.OrdinalIgnoreCase)))
    throw new InvalidOperationException("Default culture must be a supported culture.");

builder.Services.Configure<RequestLocalizationOptions>(o =>
{
    o.DefaultRequestCulture = new RequestCulture(defaultCulture);
    o.SupportedCultures = cultures;
    o.SupportedUICultures = cultures;
    o.FallBackToParentCultures = true;
    o.FallBackToParentUICultures = true;
    o.RequestCultureProviders.Clear();
    o.RequestCultureProviders.Add(new AcceptLanguageHeaderRequestCultureProvider());
    o.ApplyCurrentCultureToResponseHeaders = true;
});
```

پس از Build و پیش از Endpointها:

```csharp
app.UseRequestLocalization();
app.Use(async (context, next) =>
{
    context.Response.Headers.Append("Vary", "Accept-Language");
    await next(context);
});
```

Providerهای پیش‌فرض به ترتیب QueryString، Cookie و Accept-Language هستند. در این تمرین عمداً فقط Header Provider انتخاب شد. `Vary` اعلام می‌کند پاسخ به زبان درخواست وابسته است؛ خودش Cache را فعال نمی‌کند.

### ۳.۲ منابع ترجمه

```text
LocalizationManagementDotnet9/
├── SharedResource.cs
├── Resources/
│   ├── SharedResource.resx
│   ├── SharedResource.fa-IR.resx
│   └── SharedResource.de-DE.resx
├── Common/
│   ├── ErrorCodes.cs
│   ├── MessageKeys.cs
│   ├── Result.cs
│   └── ErrorResponseFactory.cs
├── Dtos/
│   ├── ProductDto.cs
│   ├── CreateProductResponse.cs
│   └── ErrorResponse.cs
├── Mappings/ProductMapper.cs
├── Models/
├── Services/ProductService.cs
├── Program.cs
└── appsettings.json
```

Marker Class در ریشه پروژه:

```csharp
namespace LocalizationManagementDotnet9;
public class SharedResource { }
```

| Key | English (Neutral) | فارسی | Deutsch |
|---|---|---|---|
| ProductNotFound | Product not found. | محصول یافت نشد. | Produkt nicht gefunden. |
| ProductCreated | Product created successfully. | محصول با موفقیت ایجاد شد. | Produkt erfolgreich erstellt. |
| ProductNameRequired | Product name is required. | نام محصول الزامی است. | Der Produktname ist erforderlich. |
| ProductPriceInvalid | Price must be greater than zero. | قیمت باید بزرگ‌تر از صفر باشد. | Der Preis muss größer als null sein. |

Build Action باید `Embedded Resource` باشد. در پروژه SDK-style فایل‌های RESX به‌صورت پیش‌فرض EmbeddedResource هستند؛ Custom Tool برای این طراحی لازم نیست. منابع خنثی انگلیسی هستند و فایل جداگانه `en-US.resx` لازم نیست.

**دو Fallback متفاوت:**

- Culture Fallback: انتخاب فرهنگ مجاز یا فرهنگ پیش‌فرض؛ `ja-JP` → `en-US`. فرهنگ والد باید در فهرست مجاز باشد؛ `de-AT` خودکار به `de-DE` تبدیل نمی‌شود.
- Resource Fallback: `fa-IR` → `fa` (در صورت وجود) → Neutral Resource. اگر هیچ منبعی کلید را نداشته باشد، Localizer معمولاً نام کلید را برمی‌گرداند. مقدار خالی با کلید ناموجود یکسان نیست.

### ۳.۳ ترجمه و مدیریت خطا

```csharp
IStringLocalizer<SharedResource> localizer
// پارامتر تزریق‌شده در Endpoint
var message = localizer[MessageKeys.ProductCreated].Value;
```

`LocalizedString.Value` فقط متن را برمی‌گرداند. `ResourceNotFound` برای عیب‌یابی مفید است اما موفقیت Fallback را از ترجمه اختصاصی فرهنگ تفکیک نمی‌کند.

جریان خطا: `ProductService → Result Failure → Error Code → Endpoint → ErrorResponseFactory → Localized Message`.

```csharp
if (request.Price <= 0)
    return Result<Product>.Failure(ErrorCodes.ProductPriceInvalid);
```

در Endpoint:

```csharp
if (!result.IsSuccess)
    return Results.BadRequest(ErrorResponseFactory.Create(result.ErrorCode!, localizer));
```

- `Result<T>` با Constructor خصوصی و Factory Methodهای Success/Failure وضعیت معتبر را حفظ می‌کند.
- `!` بررسی Null در runtime نیست؛ اتکا به قرارداد Result است.
- خطاهای قابل پیش‌بینی تجاری با Result و خطاهای غیرمنتظره با سازوکار Exception مدیریت شوند.
- ErrorResponse شامل `Code` و `Message` است. کلاینت نباید برای تشخیص خطا به متن ترجمه‌شده متکی باشد.
- Factory پاسخ خطا را می‌سازد؛ تعیین HTTP Status همچنان مسئولیت Endpoint است.

### ۳.۴ حفظ داده اصلی و Mapping

```csharp
public sealed record ProductDto(
    int Id, string Name, decimal Price, string FormattedPrice,
    DateTime CreatedAt, string FormattedCreatedAt);
```

```csharp
public static ProductDto ToDto(Product product)
{
    var culture = CultureInfo.CurrentCulture;
    return new ProductDto(
        Id: product.Id,
        Name: product.Name,
        Price: product.Price,
        FormattedPrice: product.Price.ToString("N2", culture),
        CreatedAt: product.CreatedAt,
        FormattedCreatedAt: product.CreatedAt.ToString("d", culture));
}
```

تمام Endpointها از `ProductMapper.ToDto` استفاده می‌کنند. در GET لیست، `.Select(ProductMapper.ToDto).ToList()` عملیات Mapping را پیش از سریال‌سازی اجرا می‌کند؛ این کار به‌تنهایی Thread Safety ایجاد نمی‌کند.

| Format | کاربرد |
|---|---|
| N2 | عدد با دو رقم اعشار و جداکننده گروه‌ها |
| d / D | تاریخ کوتاه / بلند وابسته به فرهنگ |
| C2 | نمایش واحد پول؛ تبدیل ارز نیست |
| O | Round-trip تاریخ و زمان |

در این پروژه واحد پول مشخص نیست؛ بنابراین N2 انتخاب شد. Culture و Time Zone متفاوت‌اند. JSON استاندارد از نقطه برای اعشار استفاده می‌کند و تاریخ استاندارد ISO 8601 به فرهنگ درخواست وابسته نیست.

نمونه پاسخ مورد انتظار برای `de-DE`:

```json
{
  "id": 1,
  "name": "Laptop",
  "price": 1250.75,
  "formattedPrice": "1.250,75",
  "createdAt": "2026-12-01T10:30:00Z",
  "formattedCreatedAt": "01.12.2026"
}
```

قالب نمایشی دقیق ممکن است با داده‌های فرهنگی سیستم‌عامل فرق کند. پاسخ POST در طراحی نهایی شامل `message` و `product` تو در تو است؛ این تغییر قرارداد در پروژه واقعی نیازمند بررسی سازگاری کلاینت است.

### ۳.۵ استقلال درخواست‌ها

`RequestLocalizationMiddleware` فرهنگ را در Context اجرای درخواست تنظیم می‌کند و فرهنگ در حالت معمول با async/await جریان دارد. Mapper استاتیک اما Stateless است و فرهنگ را در هر فراخوانی می‌خواند.

از ذخیره Culture کاربر در فیلد static، Singleton یا `DefaultThreadCurrentCulture` اجتناب کن. برای استقلال فرهنگ درخواست‌ها نیازی به lock یا SemaphoreSlim نیست؛ همزمانی داده‌های تجاری موضوع جداگانه‌ای است.

<a id="lessons"></a>
## ۴. اشتباهات واقعی تمرین و درس‌های آموخته‌شده

| اشتباه مشاهده‌شده در مراحل تمرین | اثر | اقدام اصلاحی |
|---|---|---|
| فایل RESX با TypeScriptCompile و EmbeddedResource Remove تعریف شد | منابع وارد Assembly نمی‌شوند | حذف تنظیمات اشتباه csproj و استفاده از EmbeddedResource پیش‌فرض |
| مقادیر فارسی مقابل کلید اشتباه قرار گرفتند | پیام غلط با وجود Culture صحیح | بررسی معنایی تک‌تک Key/Valueها در هر زبان |
| ProductPriceInvalid مقدار خالی داشت | احتمال پاسخ خالی بدون Fallback | تکمیل مقدار ترجمه و بررسی رشته‌های خالی |
| ProductNotFound حتی پس از چند اصلاح مقدار نام محصول را داشت | خطای معنایی باقی ماند | بررسی مجدد همه کلیدها، نه فقط وجود فایل |
| ErrorResponseFactory ایجاد شد اما استفاده نشد | Refactoring ناقص | جایگزینی ساخت مستقیم ErrorResponse در GET و POST |
| Middleware مربوط به Vary اضافه نشده بود | ریسک پاسخ زبان نادرست در HTTP Cache آینده | افزودن Vary: Accept-Language |

**ترتیب عیب‌یابی وقتی ترجمه کار نمی‌کند:** ابتدا Culture و Content-Language را چک کن؛ سپس ثبت AddLocalization، ترتیب Middleware، Marker Namespace، نام فایل و مسیر Resources، Build Action، Satellite Assembly، کلید و مقدار ترجمه و در پایان ResourceNotFound را بررسی کن.

<a id="checklist"></a>
## ۵. چک‌لیست قابل استفاده مجدد در آزمون

### تحلیل و طراحی

- [ ] تفاوت Globalization و Localization و نیاز واقعی مسئله مشخص است.
- [ ] زبان‌های مجاز، منبع تشخیص Culture و فرهنگ پیش‌فرض تعیین شده‌اند.
- [ ] پیام‌های ثابت، خطاها، اعتبارسنجی‌ها و قالب‌های تاریخ و عدد شناسایی شده‌اند.
- [ ] داده اصلی از داده نمایشی جدا شده است.
- [ ] سیاست Culture Fallback و Resource Fallback مشخص است.

### پیاده‌سازی اصلی

- [ ] AddLocalization و ResourcesPath قبل از Build ثبت شده‌اند.
- [ ] SupportedCultures و SupportedUICultures و DefaultRequestCulture تعریف شده‌اند.
- [ ] Provider مناسب انتخاب شده و Providerهای ناخواسته حذف شده‌اند.
- [ ] UseRequestLocalization قبل از کد وابسته به فرهنگ قرار دارد.
- [ ] Marker Class و Namespace با نام منابع مطابقت دارند.
- [ ] فایل‌های RESX دارای Build Action صحیح و کلیدهای یکسان و مقادیر غیرخالی هستند.
- [ ] پیام‌های موفقیت، خطا و اعتبارسنجی تجاری از Localizer خوانده می‌شوند.
- [ ] Business Logic مستقل از زبان است و Error Code ثابت باقی می‌ماند.
- [ ] قیمت decimal و تاریخ UTC حفظ شده‌اند؛ فیلدهای نمایشی جدا هستند.
- [ ] Mapping و Formatting متمرکز و بدون State مشترک هستند.

### تکمیل و بهبود

- [ ] کلیدهای پیام و خطا متمرکز هستند.
- [ ] Factory در محل مناسب واقعاً استفاده شده است.
- [ ] Configuration اعتبارسنجی می‌شود (Fail Fast).
- [ ] Content-Language و Vary در پاسخ وجود دارند.
- [ ] Endpoint تشخیصی فقط در Development فعال است.
- [ ] افزودن زبان جدید نیازمند تغییر Business Logic نیست.

<a id="testing"></a>
## ۶. تست و اعتبارسنجی (Testing & Verification)

```bash
dotnet clean
dotnet build
dotnet run --launch-profile http
```

آدرس نسخه بررسی‌شده: `http://localhost:5048`؛ Endpoint `/culture` فقط در Development فعال است.

| انجام شد | درخواست / سناریو | نتیجه مورد انتظار |
|---|---|---|
| [ ] | GET /culture با fa-IR، en-US، de-DE | Culture و UICulture مطابق درخواست |
| [ ] | GET /culture بدون Header یا ja-JP | en-US |
| [ ] | GET /culture با de-AT | en-US طبق تنظیم فعلی |
| [ ] | GET /culture با ja-JP,fa-IR;q=0.8 | fa-IR |
| [ ] | GET /culture با en-US;q=0.5,de-DE;q=0.9 | de-DE |
| [ ] | GET /products/1 در سه فرهنگ | 200؛ Raw Data ثابت و Formatted Data محلی |
| [ ] | GET /products/999 در سه فرهنگ | 404؛ ProductNotFound و پیام صحیح |
| [ ] | POST با نام خالی، فاصله یا null و قیمت معتبر | 400؛ ProductNameRequired |
| [ ] | POST با قیمت صفر یا منفی | 400؛ ProductPriceInvalid |
| [ ] | POST با قیمت 0.01 یا 150.75 و نام معتبر | 201؛ پیام محلی و Location |
| [ ] | بررسی Headers | Content-Language و Vary: Accept-Language |
| [ ] | حذف موقت یک کلید فارسی و Build مجدد | ترجمه انگلیسی Neutral؛ سپس بازیابی کلید |
| [ ] | DefaultCulture خارج از لیست مجاز | Startup Failure؛ سپس بازگرداندن تنظیم |
| [ ] | /culture در Production | 404 |
| [ ] | افزودن آزمایشی زبان جدید با منابع و Configuration | بدون تغییر Endpoint و Service |
| [ ] | درخواست‌های همزمان با سه فرهنگ | عدم تداخل پیام، Header و قالب‌بندی |

### نمونه تست همزمانی فرهنگ (Console مستقل)

پروژه Console را کنار پروژه API ایجاد کن، نه داخل مسیر سورس آن. API باید در حال اجرا باشد. این نمونه پیشنهادی اجرا نشده است.

```csharp
using System.Text.Json;
using System.Net;

using var client = new HttpClient { BaseAddress = new Uri("http://localhost:5048") };
var cultures = new[] { "fa-IR", "en-US", "de-DE" };
var messages = new[] { "محصول یافت نشد.", "Product not found.", "Produkt nicht gefunden." };
var tasks = Enumerable.Range(0, 100).Select(async i =>
{
    var index = i % cultures.Length;
    using var req = new HttpRequestMessage(HttpMethod.Get, "/products/999");
    req.Headers.AcceptLanguage.ParseAdd(cultures[index]);
    using var res = await client.SendAsync(req);
    using var json = JsonDocument.Parse(await res.Content.ReadAsStringAsync());
    return res.StatusCode == HttpStatusCode.NotFound
        && res.Content.Headers.ContentLanguage.Contains(cultures[index])
        && json.RootElement.GetProperty("code").GetString() == "ProductNotFound"
        && json.RootElement.GetProperty("message").GetString() == messages[index];
}).ToArray();
var results = await Task.WhenAll(tasks);
Console.WriteLine($"Passed: {results.Count(x => x)}/{results.Length}");
```

انتظار: 100/100. برای پوشش کامل R12 تست مشابه روی GET محصول موجود با بررسی `formattedPrice` و `formattedCreatedAt` نیز انجام شود. این تست، همزمانی عملیات نوشتن را بررسی نمی‌کند.

### پوشش نیازمندی‌ها

| ID | نیازمندی | راهکار در سورس |
|---|---|---|
| R01 | سه زبان | RESX + SupportedCultures |
| R02 | Accept-Language | Header Provider |
| R03 | فرهنگ پیش‌فرض | DefaultRequestCulture |
| R04 | فرهنگ نامعتبر | Fallback |
| R05 | پیام موفقیت | MessageKeys + Localizer |
| R06 | پیام خطا | ErrorResponseFactory |
| R07 | اعتبارسنجی | Result + ErrorCodes + Localizer |
| R08 | اعداد | N2 + CurrentCulture |
| R09 | تاریخ | d + CurrentCulture |
| R10 | نوع داده اصلی | ProductDto |
| R11 | توسعه‌پذیری | Configuration + Resources |
| R12 | استقلال فرهنگ | Middleware + Stateless Mapper |

وضعیت: راهکارهای فوق در سورس آخرین نسخه مشاهده شده‌اند؛ نتیجه اجرایی و امتیاز نهایی آزمون هنوز ثبت نشده‌اند.

<a id="limitations"></a>
## ۷. محدودیت‌ها و آمادگی عملیاتی

این تمرین تکمیل قابلیت Localization را هدف گرفته و به معنای Production Ready بودن سرویس نیست.

- [ ] Thread Safety لیست محصولات Singleton و تولید شناسه Max + 1 بررسی شود.
- [ ] Mutable Reference Exposure در Service برطرف شود.
- [ ] مدیریت متمرکز Exceptionهای غیرمنتظره و Logging تکمیل شود.
- [ ] خطاهای JSON نامعتبر و Model Binding نیز در صورت نیاز بومی‌سازی شوند.
- [ ] تست‌های خودکار Integration و کنترل کامل بودن ترجمه‌ها اضافه شوند.
- [ ] سازگاری قرارداد جدید DTO و تنظیمات Cache در محیط عملیاتی بررسی شود.

## ۸. جمع‌بندی ذهنی نهایی

```text
Analyze → Culture Policy → Middleware → Resources → Localizer
        → Error Codes / Result → DTO → Mapper → Test
```

در آزمون ابتدا نیازمندی و اثر مشکل را تشخیص بده، سپس ابزار استاندارد مناسب را انتخاب کن. به‌جای تغییر همه قسمت‌ها، اصلاحات را اولویت‌بندی کن و با تست نتیجه را اثبات کن. تفاوت میان «کد نوشته شده» و «رفتار تأیید شده» را همیشه حفظ کن.
