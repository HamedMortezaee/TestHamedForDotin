# تجربیات تمرین مدیریت همزمانی در ASP.NET Core و C#

> پروژه: `ConcurrentInventoryDotnet9` | فناوری: .NET 9 Minimal API | زمان هدف آزمون: ۳۰ دقیقه

این سند جمع‌بندی تجربیات تمرین و چک‌لیست قابل استفاده در مسائل مشابه است. هدف، تبدیل تحلیل فنی به پیاده‌سازی ساده، صحیح و قابل تست است؛ نه افزودن معماری غیرضروری.

## ۱. صورت مسئله و قوانین تغییرناپذیر (Invariants)

سرویس مدیریت موجودی و سفارش با ذخیره‌سازی In-Memory باید در برابر درخواست‌های همزمان ایمن باشد.

- [ ] موجودی هیچ محصولی منفی نشود.
- [ ] ثبت سفارش و کاهش موجودی با هم انجام شوند یا هیچ‌کدام انجام نشوند.
- [ ] سفارش نامعتبر یا بیش از موجودی پذیرفته نشود.
- [ ] خواننده وضعیت میانی عملیات ثبت سفارش را مشاهده نکند.
- [ ] مصرف‌کننده نتواند وضعیت داخلی سرویس را مستقیماً تغییر دهد.
- [ ] نتیجه عملیات و علت شکست برای مصرف‌کننده مشخص باشد.

در این تمرین، بدون ورود یا خروج مستقل کالا، برای هر محصول باید رابطه زیر برقرار باشد:

```text
InitialStock = CurrentStock + Sum(SuccessfulOrderQuantities)
```

## ۲. مسیر حل مسئله در آزمون

| زمان | مرحله | خروجی |
|---|---|---|
| دقیقه ۰–۳ | Problem Understanding | استخراج الزامات و قوانین سیستم |
| دقیقه ۳–۷ | Problem & Solution Analysis | تشخیص مشکلات و انتخاب راهکار |
| دقیقه ۷–۲۲ | Implementation | اصلاح کد بر اساس اولویت |
| دقیقه ۲۲–۲۸ | Testing & Verification | اجرای تست‌های اصلی |
| دقیقه ۲۸–۳۰ | Final Review | Build و تطبیق الزامات با کد |

### الگوی ذهنی پیاده‌سازی

```mermaid
flowchart TD
    A[Validate Input] --> B[Acquire Synchronization]
    B --> C[Validate Shared State]
    C --> D[Prepare Result]
    D --> E[Commit Changes]
    E --> F[Release in finally]
    F --> G[Return Result]
    G --> H[Verify with Tests]
```

در مسیرهای شکست نیز پس از دریافت موفق مجوز، آزادسازی در `finally` ضروری است. این الگو متناسب با ماهیت مسئله استفاده می‌شود و الزام همگانی به Semaphore نیست.

## ۳. چک‌لیست تحلیل اولیه (Problem Analysis)

- [ ] وضعیت مشترک (Shared State) و Lifetime سرویس را شناسایی کرده‌ام.
- [ ] تمام مسیرهای خواندن و نوشتن داده مشترک را پیدا کرده‌ام.
- [ ] عملیات Check-Then-Act و Read-Modify-Write را شناسایی کرده‌ام.
- [ ] محدوده Critical Section را مشخص کرده‌ام.
- [ ] عملیات وابسته‌ای را که باید Atomic باشند مشخص کرده‌ام.
- [ ] نقاط احتمالی شکست و وضعیت سیستم پس از شکست را بررسی کرده‌ام.
- [ ] خروج Referenceهای Mutable از سرویس را بررسی کرده‌ام.
- [ ] ورودی نامعتبر، خطاهای تجاری و Exceptionهای غیرمنتظره را تفکیک کرده‌ام.
- [ ] برای هر الزام، یک تغییر مشخص در کد و یک روش اعتبارسنجی تعیین کرده‌ام.

## ۴. Thread Safety و Synchronization

Thread Safety یعنی صحت رفتار در دسترسی همزمان. Race Condition زمانی رخ می‌دهد که صحت نتیجه به ترتیب اجرای عملیات همزمان وابسته باشد. Atomicity یعنی عملیات مرکب به‌صورت همه یا هیچ انجام شود. Mutual Exclusion ابزار جلوگیری از ورود همزمان به ناحیه بحرانی است؛ به‌تنهایی Atomicity در برابر شکست را تضمین نمی‌کند.

| وضعیت | انتخاب اولیه |
|---|---|
| Critical Section همگام | `lock` |
| Critical Section دارای `await` یا نیازمند انتظار Async | `SemaphoreSlim(1, 1)` |
| عملیات اتمیک ساده روی یک متغیر | `Interlocked` |
| عملیات مستقل روی Collection همزمان | Concurrent Collections |
| هماهنگی بین Processها | بررسی Mutex یا مکانیزم مناسب بین‌پردازشی |

- `Monitor` و `lock` برای نگهداری قفل در طول `await` مناسب نیستند.
- `Mutex` انتظار Async بومی ندارد و برای این تمرین انتخاب مناسبی نیست.
- Concurrent Collections عملیات مرکب بین چند Collection یا شیء Mutable را خودکار Atomic نمی‌کنند.
- `async/await` به‌تنهایی Thread Safety ایجاد نمی‌کند.

### الگوی SemaphoreSlim

```csharp
private readonly SemaphoreSlim _semaphore = new(1, 1);

await _semaphore.WaitAsync(cancellationToken);
try
{
    // Protected operations
}
finally
{
    _semaphore.Release();
}
```

- [ ] Semaphore میان تمام عملیات مرتبط مشترک است.
- [ ] ظرفیت برای Mutual Exclusion برابر یک است.
- [ ] `WaitAsync` قبل از `try` قرار دارد تا در صورت شکست انتظار، Release اشتباه انجام نشود.
- [ ] `Release` در `finally` قرار دارد؛ حتی در مسیر return یا Exception.
- [ ] خواندن و نوشتن وضعیت مشترک با همان مکانیزم محافظت می‌شوند.
- [ ] از `.Result` و `.Wait()` روی Task در مسیر Async اجتناب شده است.
- [ ] Critical Section تا حد امکان کوچک و به اندازه لازم بزرگ است.
- [ ] Dispose فقط پس از پایان استفاده از سرویس انجام می‌شود.

نکته: `SemaphoreSlim` درون یک Process عمل می‌کند و ترتیب FIFO را تضمین نمی‌کند. Singleton در این تمرین به دلیل اشتراک وضعیت In-Memory مناسب است؛ برای چند نمونه برنامه، راهکار دیگری لازم است.

## ۵. Critical Section و Atomicity

محدوده منطقی ثبت سفارش: یافتن محصول در صورت نیاز به حفاظت، کنترل موجودی، آماده‌سازی سفارش و نتیجه، ثبت سفارش و اعمال موجودی جدید.

اشتباه اولیه: کاهش موجودی قبل از ثبت سفارش؛ اگر ثبت شکست بخورد، موجودی بدون سفارش کاهش می‌یابد.

راهکار تمرین: Prepare Then Commit؛ عملیات مستعد شکست قبل از تغییر وضعیت انجام شوند و پس از درج موفق، انتساب ساده موجودی انجام شود.

```csharp
// Inside the shared critical section, after validation
var newStock = product.Stock - request.Quantity;
var order = new Order
{
    Id = Guid.NewGuid(),
    ProductId = request.ProductId,
    Quantity = request.Quantity,
    CreatedAt = DateTime.UtcNow
};
var dto = new OrderDto(order.Id, order.ProductId,
    order.Quantity, order.CreatedAt);
var result = new CreateOrderResult(CreateOrderStatus.Success, dto);

cancellationToken.ThrowIfCancellationRequested();

// Commit
_orders.Add(order);
product.Stock = newStock;
return result;
```

- [ ] کنترل موجودی و تغییر آن از یکدیگر جدا نشده‌اند.
- [ ] ساخت Entity، DTO و Result قبل از Commit انجام می‌شود.
- [ ] بین تغییرات Commit، await، Logging یا بررسی Cancellation غیرضروری وجود ندارد.
- [ ] شکست قبل از درج موفق سفارش، موجودی را تغییر نمی‌دهد.
- [ ] در صورت شکست‌پذیر بودن عملیات بعد از اولین تغییر، Transaction یا Rollback مناسب طراحی شده است.

**حدود تضمین:** این ترتیب برای مدل ساده فعلی معتبر است، با فرض اینکه درج ناموفق لیست را تغییر ندهد و انتساب Stock شکست‌پذیر نباشد. جایگزین Transaction دیتابیس، Durability یا راهکار سیستم توزیع‌شده نیست. `Task.Delay(20)` صرفاً برای آشکارسازی Race Condition بود؛ در نسخه عملی غیرضروری است.

## ۶. Encapsulation و Read Consistency

اشتباه‌های تجربه‌شده: بازگرداندن لیست داخلی، استفاده از DTO بدون Synchronization و بازگرداندن Entity سفارش از متد ثبت.

```csharp
public readonly record struct ProductDto(int Id, string Name, int Stock);
public readonly record struct OrderDto(Guid Id, int ProductId,
    int Quantity, DateTime CreatedAt);

public async Task<IEnumerable<ProductDto>> GetProductsAsync(
    CancellationToken cancellationToken = default)
{
    await _semaphore.WaitAsync(cancellationToken);
    try
    {
        return _products.Select(x =>
            new ProductDto(x.Id, x.Name, x.Stock)).ToList();
    }
    finally
    {
        _semaphore.Release();
    }
}
```

- [ ] هیچ Entity یا Collection داخلی Mutable به فراخواننده برگردانده نمی‌شود.
- [ ] DTO مستقل برای خروجی خواندن و ثبت سفارش استفاده می‌شود.
- [ ] Snapshot داخل Critical Section ساخته و Materialize می‌شود.
- [ ] Deferred Execution باعث خواندن پس از Release نمی‌شود.
- [ ] در صورت نیاز به Snapshot مشترک محصولات و سفارش‌ها، هر دو در یک ناحیه حفاظت‌شده خوانده می‌شوند.

`readonly List<T>` مانع تغییر محتوای لیست نیست. `IEnumerable<T>` یا `IReadOnlyList<T>` تضمین Immutability نمی‌دهد. `ToList()` روی Entityهای Reference Type فقط Shallow Copy است. DTO فعلی حتی پیش از readonly شدن نیز به دلیل استقلال مقادیر از Entity، Reference Leakage را رفع می‌کرد.

## ۷. Exception Safety و مدیریت خطا

| مفهوم | مسئولیت |
|---|---|
| Basic Guarantee | وضعیت معتبر و عدم نشت منابع هنگام شکست |
| Strong Guarantee | در صورت شکست عملیات، وضعیت قابل مشاهده بدون تغییر باقی بماند |
| No-Throw Guarantee | عدم انتشار Exception تحت قرارداد مشخص |
| Exception Handling | مدیریت خطای رخ‌داده |
| Logging | ثبت اطلاعات تشخیصی |

- [ ] برای هر دستور شکست‌پذیر، اثر Exception روی Invariantها بررسی شده است.
- [ ] ابتدا امکان تغییر ترتیب عملیات برای حذف Rollback غیرضروری بررسی شده است.
- [ ] منابع با `finally`، `using` یا `await using` آزاد می‌شوند.
- [ ] Exception غیرمنتظره به null یا خطای تجاری تبدیل نمی‌شود.
- [ ] Catch فقط با هدف مشخص مانند Recovery، Rollback یا تبدیل خطای شناخته‌شده استفاده می‌شود.
- [ ] Logging موجب شکست ظاهری عملیات Commit‌شده نمی‌شود.

## ۸. Result Pattern و HTTP Error Handling

```csharp
public enum CreateOrderStatus
{
    Unknown, Success, InvalidProductId, InvalidQuantity,
    ProductNotFound, InsufficientStock
}

public sealed record CreateOrderResult(
    CreateOrderStatus Status, OrderDto? Order = null);
```

| نتیجه | HTTP Status |
|---|---|
| Success | 201 Created |
| InvalidProductId / InvalidQuantity | 400 Bad Request |
| ProductNotFound | 404 Not Found |
| InsufficientStock | 409 Conflict |
| Unexpected Exception / Unknown | 500 Internal Server Error |

انتخاب 409 برای موجودی ناکافی به دلیل تعارض درخواست معتبر با وضعیت فعلی سیستم است. Result Pattern ساده برای آزمون کافی است؛ Factory Method برای جلوگیری از Result ناسازگار، بهبود اختیاری است.

```csharp
builder.Services.AddSingleton<InventoryService>();
builder.Services.AddProblemDetails();
var app = builder.Build();
app.UseExceptionHandler();
```

- [ ] سرویس علت شکست را مشخص می‌کند و API آن را به HTTP تبدیل می‌کند.
- [ ] تمامی شکست‌ها به `null` یا 400 تبدیل نشده‌اند.
- [ ] `AddProblemDetails` قبل از Build و `UseExceptionHandler` در Pipeline تنظیم شده‌اند.
- [ ] برای خطاهای قابل پیش‌بینی از Result و برای Exception غیرمنتظره از مدیریت متمرکز استفاده می‌شود.
- [ ] جزئیات حساس Exception در پاسخ عمومی افشا نمی‌شوند.
- [ ] Logging ساختاریافته و متناسب با اهمیت رویداد است.

## ۹. Cancellation و چرخه عمر منابع

```csharp
app.MapPost("/orders", async (CreateOrderRequest request,
    InventoryService service, CancellationToken cancellationToken) =>
{
    var result = await service.CreateOrderAsync(request, cancellationToken);
    // Map result.Status to HTTP response
    return Results.Json(result);
});
```

این قطعه فقط انتقال Token را نشان می‌دهد؛ در کد نهایی باید Mapping واقعی Status انجام شود.

- [ ] Token دریافت‌شده در Endpoint به Service و WaitAsync منتقل می‌شود.
- [ ] قبل از Commit لغو بررسی می‌شود.
- [ ] بعد از شروع Commit، بررسی لغو بین تغییرات وابسته قرار ندارد.
- [ ] لغو قبل از دریافت Semaphore باعث Release اشتباه نمی‌شود.
- [ ] لغو HTTP پس از Commit به معنی Rollback سفارش نیست؛ در کاربرد واقعی Idempotency در صورت نیاز بررسی شود.
- [ ] سرویس IDisposable در زمان مناسب Semaphore را Dispose می‌کند.

## ۱۰. Testing & Verification

چک‌لیست زیر برای اجرای مجدد تمرین است؛ علامت‌ها عمداً خالی هستند. نوشتن تست با اجرای موفق آن متفاوت است.

| سناریو | نتیجه مورد انتظار |
|---|---|
| خرید ۱۰ عدد از موجودی ۱۰۰ | موجودی ۹۰، یک سفارش |
| Quantity صفر یا منفی | 400، بدون تغییر وضعیت |
| ProductId صفر یا منفی | 400، بدون تغییر وضعیت |
| محصول ناموجود | 404، بدون تغییر وضعیت |
| خرید بیش از موجودی | 409، بدون تغییر وضعیت |
| ۲۰۰ خرید همزمان یک‌عددی از موجودی ۱۰۰ | ۱۰۰ موفق، ۱۰۰ رد، موجودی صفر، مجموع Quantity برابر ۱۰۰ |
| خواندن و نوشتن همزمان | بدون خطای Collection، Snapshot معتبر |
| شکست کنترل‌شده ثبت سفارش | موجودی و سفارش‌ها بدون تغییر، امکان اجرای درخواست بعدی |
| لغو قبل از دریافت Semaphore | بدون تغییر وضعیت و Release اضافی |
| لغو پس از دریافت و قبل از Commit | بدون تغییر وضعیت، آزادسازی Semaphore |
| Encapsulation | عدم تغییر وضعیت داخلی از طریق خروجی |
| Exception غیرمنتظره API | پاسخ مناسب 500 در صورت امکان تولید پاسخ |

- [ ] تست‌ها با Arrange / Act / Assert نوشته شده‌اند.
- [ ] برای ورودی‌های مختلف از Theory / InlineData استفاده شده است.
- [ ] تست همزمانی با شروع هماهنگ Taskها و بررسی Invariant انجام شده است.
- [ ] تست‌ها فقط موفقیت HTTP یا تعداد سفارش را بررسی نمی‌کنند؛ وضعیت نهایی را نیز بررسی می‌کنند.
- [ ] برای Failure Atomicity از Fault Injection کنترل‌شده استفاده شده است.
- [ ] تست لغو و Exception، امکان استفاده مجدد از سرویس را بررسی می‌کند.
- [ ] برای تست‌های همزمانی Timeout مناسب در نظر گرفته شده است.
- [ ] Build، اجرای API و اجرای تست‌ها تأیید شده‌اند.

```bash
dotnet restore
dotnet build
dotnet test --verbosity normal
```

یک Stress Test موفق، اثبات نبود تمام Race Conditionها نیست. دو فراخوانی مستقل GET نیز الزاماً نمایانگر یک لحظه مشترک نیستند.

## ۱۱. اشتباهات کلیدی تجربه‌شده و درس آموخته‌شده

| اشتباه | درس |
|---|---|
| تحلیل درست ولی اجرای ناقص | هر تصمیم تحلیلی را به تغییر کد و تست مرتبط کنید. |
| حفاظت فقط از ثبت سفارش | از Shared State محافظت کنید، نه صرفاً نوشتن. |
| اضافه کردن async بدون await | Async با Synchronization متفاوت است. |
| استفاده از Task.Result | Async All The Way را رعایت کنید. |
| کاهش موجودی قبل از درج | Prepare First, Commit Last. |
| بازگرداندن Order داخلی | Never Expose Mutable Internal State. |
| ساخت خروجی پس از Commit | آماده‌سازی نتیجه قبل از تغییر وضعیت. |
| return null برای همه شکست‌ها | علت شکست را در قرارداد سرویس حفظ کنید. |
| UseExceptionHandler بدون پیکربندی لازم | Build کافی نیست؛ Startup را نیز بررسی کنید. |
| دریافت Token بدون انتقال آن | Cancellation باید در زنجیره فراخوانی منتقل شود. |

## ۱۲. جمع‌بندی تمرین و چک‌لیست تحویل سریع

- [ ] تمام الزامات اصلی به تغییرات واقعی کد تبدیل شده‌اند.
- [ ] Thread Safety، Atomicity و Encapsulation همزمان بررسی شده‌اند.
- [ ] ورودی‌های نامعتبر و وضعیت‌های شکست پوشش داده شده‌اند.
- [ ] منابع آزاد می‌شوند و خطاها به‌درستی گزارش می‌شوند.
- [ ] تست اصلی مسئله و Build انجام شده‌اند.
- [ ] از معماری و قابلیت‌های خارج از محدوده اجتناب شده است.

### سابقه آموزشی

در ارزیابی‌های آموزشی گفتگو، تحلیل مسئله و راهکار هر کدام ۹۵/۱۰۰ و پیاده‌سازی اولیه ۵۶/۱۰۰ ثبت شد. پس از چند مرحله اصلاح، امتیاز بازبینی ایستای پیاده‌سازی به ۱۰۰/۱۰۰ بر اساس معیارهای محدود همان تمرین رسید. این امتیاز رسمی آزمون یا تأیید اجرایی نیست.

تمرین از نظر آموزشی خاتمه یافت؛ پوشش کامل تست‌ها، اجرای موفق Build و Test و حل مستقل در ۳۰ دقیقه تأیید نشده‌اند. تست‌های Concurrency و Cancellation پیش از دریافت Semaphore در مراحل تمرین مطرح و گزارش شدند؛ موفقیت اجرای آن‌ها تأیید نشده است.

**اصل نهایی:** Requirement → Solution → Implementation → Verification. هدف، ساده‌ترین راهکار صحیح و قابل تست در زمان موجود است.
