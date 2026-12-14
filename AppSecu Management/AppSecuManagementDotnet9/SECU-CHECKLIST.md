# Security Management — تجربیات و چک‌لیست آزمون عملی

> ASP.NET Core / C# / .NET 9 — پروژه `SecurityManagementDotnet9`
>
> هدف: تحلیل، اصلاح و تست یک API ناامن در مدت ۳۰ دقیقه؛ نه طراحی کامل یک سامانه Production.

## ۱. محدوده تمرین

پروژه یک Minimal API با `UserService` از نوع Singleton و ذخیره‌سازی In-Memory است. سه محور اصلی تمرین عبارت‌اند از Authentication، Authorization و Privacy. مدیریت خطا و اعتبارسنجی نیز برای تکمیل راهکار ضروری‌اند. Lockout، Thread Safety و Rate Limiting قابلیت‌های تکمیلی این تمرین هستند.

| Endpoint | مجوز | خروجی موفق |
| --- | --- | --- |
| `POST /auth/login` | Anonymous | `200` + JWT |
| `GET /users` | Admin | `200` + UserListDto collection |
| `GET /users/{id}` | Admin یا مالک اطلاعات با نقش مجاز | `200` + UserDto |
| `DELETE /users/{id}` | Admin | `204` |

## ۲. الگوی ذهنی تحلیل مسئله

| سؤال | مفهوم |
| --- | --- |
| درخواست‌کننده چه کسی است؟ | Authentication |
| آیا اجازه اجرای عملیات را دارد؟ | Role-Based Authorization |
| آیا به این منبع مشخص دسترسی دارد؟ | Resource-Based Authorization |
| چه اطلاعاتی باید منتشر شوند؟ | Privacy / Data Minimization |
| در صورت ورودی نامعتبر یا خطا چه اتفاقی می‌افتد؟ | Validation / Robustness |
| اگر چند درخواست همزمان اجرا شوند چه می‌شود؟ | Concurrency |
| چگونه صحت راهکار را اثبات کنم؟ | Testing |

ابتدا نیازمندی را مشخص کن، سپس محل نقص را پیدا کن، ساده‌ترین راهکار صحیح را انتخاب کن، پیاده‌سازی کن و با تست مثبت و منفی نتیجه را بررسی کن.

## ۳. تجربیات و اشتباهات اصلاح‌شده

| نقص اولیه | راهکار انتخاب‌شده | درس آموخته‌شده |
| --- | --- | --- |
| ذخیره رمز به‌صورت Plain Text | `IPasswordHasher<User>` | رمز را Hash کن، نه Encrypt؛ از الگوریتم اختصاصی استفاده نکن. |
| مقایسه دستی Hash | `VerifyHashedPassword` | اعتبارسنجی را به کتابخانه معتبر بسپار. |
| عدم صدور توکن مناسب | JWT با Claims و انقضا | نتیجه Login نباید مدل User باشد. |
| غیرفعال بودن Issuer و Audience Validation | `TokenValidationParameters` | وجود Claim به معنی اعتبارسنجی آن نیست. |
| کنترل مالکیت براساس شرط نقش User | `IsAdmin \|\| IsOwner` | ابتدا شرایط مجاز بودن را تعریف کن؛ سپس سایر موارد را رد کن. |
| پاسخ 401 به کاربر احرازشده فاقد مجوز | `Results.Forbid()` | نبود هویت معتبر با نبود مجوز متفاوت است. |
| بازگرداندن مدل داخلی و فیلدهای حساس | DTO مستقل برای فهرست و جزئیات | DTO باید Allowlist اطلاعات موردنیاز باشد. |
| پیام متفاوت برای حساب قفل‌شده | پاسخ عمومی یکسان 401 | متن خطا نباید وجود یا وضعیت حساب را افشا کند. |
| نبود مدیریت سراسری خطا | ProblemDetails و Exception Handler | جزئیات داخلی برای Log، پیام کنترل‌شده برای Client. |
| قفل دائمی پس از سه تلاش | `LockoutEnd` و زمان UTC | شرایط پایان محدودیت نیز بخشی از طراحی است. |
| دسترسی همزمان به List و وضعیت حساب | `lock` مشترک | عملیات وابسته را در Critical Section واحد محافظت کن. |
| Deferred Execution | `ToList()` داخل Lock | Snapshot و Thread Safety دو مسئولیت مستقل‌اند. |
| نبود محدودسازی درخواست Login | Fixed Window براساس IP | Lockout حساب به‌تنهایی مصرف منابع را کنترل نمی‌کند. |

## ۴. چک‌لیست پیاده‌سازی (قابل استفاده مجدد)

این چک‌باکس‌ها عمداً خالی هستند تا در هر تمرین یا Code Review مجدداً استفاده شوند.

### ۴.۱ Authentication — ضروری

- [ ] رمز عبور به‌صورت Plain Text ذخیره یا Log نمی‌شود.
- [ ] `IPasswordHasher<User>` در DI ثبت و در Service تزریق شده است.
- [ ] بررسی رمز با `VerifyHashedPassword` انجام می‌شود.
- [ ] `Failed` و `SuccessRehashNeeded` به‌درستی مدیریت شده‌اند.
- [ ] JWT فقط بعد از احراز هویت موفق تولید می‌شود.
- [ ] Claims هویت و نقش از داده معتبر سمت سرور تهیه می‌شوند.
- [ ] JWT دارای Issuer، Audience، Expiration و امضا است.
- [ ] Signature، Issuer، Audience، Lifetime و الگوریتم مجاز اعتبارسنجی می‌شوند.
- [ ] توکن نامعتبر یا منقضی به پاسخ 401 منجر می‌شود.
- [ ] `UseAuthentication()` پیش از `UseAuthorization()` قرار دارد.

نمونه تنظیمات اصلی نسخه تمرین:

```csharp
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.Configure<PasswordHasherOptions>(options =>
{
    options.CompatibilityMode = PasswordHasherCompatibilityMode.IdentityV3;
    options.IterationCount = 210_000;
});
```

عدد Iteration انتخاب این تمرین است؛ برای محیط واقعی باید هزینه پردازشی و سیاست امنیتی بررسی شود. Hashهای قدیمی با فرمت اختصاصی لزوماً با PasswordHasher سازگار نیستند.

```csharp
// TokenValidationParameters — قطعه تنظیمات، نه برنامه کامل
ValidateIssuer = true,
ValidIssuer = jwtIssuer,
ValidateAudience = true,
ValidAudience = jwtAudience,
RequireSignedTokens = true,
ValidateIssuerSigningKey = true,
IssuerSigningKey = signingKey,
ValidateLifetime = true,
RequireExpirationTime = true,
ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
NameClaimType = ClaimTypes.Name,
RoleClaimType = ClaimTypes.Role,
ClockSkew = TimeSpan.Zero
```

`jwtIssuer`، `jwtAudience` و `signingKey` باید از تنظیمات معتبر تهیه شوند و با سمت تولید توکن هماهنگ باشند. در تمرین، اعتبار توکن ۶۰ دقیقه است. ClockSkew صفر انتخاب این پروژه است، نه الزام عمومی.

### ۴.۲ Authorization — ضروری

- [ ] Endpoint ورود `AllowAnonymous()` دارد.
- [ ] Endpointهای محافظت‌شده `RequireAuthorization()` دارند.
- [ ] مشاهده فهرست و حذف کاربر فقط برای Admin مجاز است.
- [ ] مشاهده جزئیات برای Admin یا مالک با نقش مجاز امکان‌پذیر است.
- [ ] شناسه مالک از Claim معتبر استخراج می‌شود، نه از ورودی قابل اعتماد فرض‌شده Client.
- [ ] کنترل مالکیت پیش از واکشی اطلاعات انجام می‌شود.
- [ ] کاربر احرازشده فاقد مجوز پاسخ 403 می‌گیرد.
- [ ] برای منبع ناموجود، پس از کنترل مجوز، پاسخ 404 داده می‌شود.

```csharp
var currentUserId = userClaims.FindFirstValue(ClaimTypes.NameIdentifier);
var isAdmin = userClaims.IsInRole("Admin");
var isOwner = int.TryParse(currentUserId, out var userId) && userId == id;

if (!isAdmin && !isOwner)
    return Results.Forbid();
```

این قطعه همراه با `.RequireAuthorization("AdminOrUser")` استفاده می‌شود. در مسائل پیچیده‌تر، `IAuthorizationService` و `AuthorizationHandler` قابل بررسی‌اند؛ برای آزمون ساده الزام ندارند.

### ۴.۳ Privacy — ضروری

- [ ] مدل Domain مستقیماً Serialize نمی‌شود.
- [ ] فیلدهای خروجی هر Endpoint براساس نیاز آن تعیین شده‌اند.
- [ ] PasswordHash، وضعیت Lockout و داده‌های داخلی در خروجی نیستند.
- [ ] NationalCode طبق سیاست این تمرین منتشر نمی‌شود.
- [ ] Email و PhoneNumber فقط در خروجی جزئیات مجاز هستند.
- [ ] Reference قابل تغییر مدل داخلی به بیرون منتقل نمی‌شود.
- [ ] ورودی نیز DTO مستقل دارد؛ Client نمی‌تواند Role را در Login تعیین کند.

```csharp
public readonly record struct UserListDto(int Id, string Username);
public readonly record struct UserDto(int Id, string Username,
    string Email, string PhoneNumber);
```

### ۴.۴ Validation & Secure Error Handling — ضروری

- [ ] Username خالی یا فقط شامل فضای سفید رد می‌شود.
- [ ] Password خالی رد می‌شود؛ Password بدون دلیل Trim نمی‌شود.
- [ ] طول ورودی محدود است (در تمرین Username: 100 و Password: 1024).
- [ ] ورود ناموفق برای کاربر ناموجود، رمز اشتباه و حساب قفل‌شده پاسخ عمومی یکسان دارد.
- [ ] `AddProblemDetails()` و `UseExceptionHandler()` تنظیم شده‌اند.
- [ ] `UseStatusCodePages()` برای پاسخ خطاهای فاقد Body در صورت نیاز فعال است.
- [ ] جزئیات JWT validation و Stack Trace به Client عملیاتی افشا نمی‌شوند.
- [ ] رویدادهای عادی شکست Login با Warning و خطاهای غیرمنتظره با Error ثبت می‌شوند.
- [ ] رمز، Hash، توکن کامل و Signing Key در Log ثبت نمی‌شوند.

```csharp
LoginStatus.NotFoundUser or LoginStatus.InvalidPassword or LoginStatus.AccountLock
    => Results.Problem(statusCode: 401, title: "Invalid username or password.")
```

پاسخ یکسان فقط کانال افشای متن پاسخ را کاهش می‌دهد؛ تفاوت زمان پردازش همچنان ممکن است وجود داشته باشد.

### ۴.۵ Account Lockout — تکمیلی

- [ ] آستانه و مدت قفل مشخص هستند (در تمرین ۳ تلاش / ۱۵ دقیقه).
- [ ] زمان با `DateTimeOffset.UtcNow` مدیریت می‌شود.
- [ ] پیش از بررسی رمز، قفل فعال بررسی می‌شود.
- [ ] تلاش در زمان قفل، مدت قفل را تمدید نمی‌کند.
- [ ] در اولین Login پس از پایان قفل، شمارنده و LockoutEnd بازنشانی می‌شوند.
- [ ] ورود موفق شمارنده را Reset می‌کند.
- [ ] تغییر وضعیت حساب در برابر درخواست‌های همزمان محافظت شده است.

### ۴.۶ Thread Safety & Snapshot — تکمیلی

- [ ] طول عمر Singleton و منابع Shared State شناسایی شده‌اند.
- [ ] یک قفل `private readonly` مشترک برای همه عملیات مرتبط استفاده شده است.
- [ ] کل زنجیره بررسی قفل حساب، بررسی رمز و تغییر وضعیت هماهنگ است.
- [ ] خواندن و حذف از List با همان قفل انجام می‌شوند.
- [ ] Mapping و `ToList()` قبل از خروج از Lock اجرا می‌شوند.
- [ ] هیچ `await` داخل `lock` وجود ندارد.
- [ ] محدودیت قفل سراسری و اثر آن بر Throughput مشخص است.

```csharp
private readonly object _syncLock = new();

public IEnumerable<UserListDto> GetUsers()
{
    lock (_syncLock)
    {
        return _users.Select(u => new UserListDto(u.Id, u.Username)).ToList();
    }
}
```

| نوع عملیات | انتخاب اولیه |
| --- | --- |
| Synchronous Critical Section | `lock` |
| Asynchronous Critical Section | `SemaphoreSlim` |
| Simple Atomic Operation | `Interlocked` |
| Concurrent Collection Operations | Concurrent Collections |

ConcurrentDictionary یا Interlocked به‌تنهایی یک فرآیند چندمرحله‌ای را Atomic نمی‌کنند. `ToList()` نیز به‌تنهایی Thread Safety ایجاد نمی‌کند.

### ۴.۷ Rate Limiting — تکمیلی

- [ ] Policy در DI ثبت شده و Middleware فعال است.
- [ ] Policy روی Endpoint ورود اعمال می‌شود.
- [ ] Partition Key متناسب با هویت قابل اعتماد انتخاب شده است.
- [ ] درخواست اضافه با 429 رد می‌شود.
- [ ] محدودیت قبل از عملیات پرهزینه بررسی رمز اعمال می‌شود.

سیاست تمرین: `LoginPolicy`، Fixed Window، پنج درخواست در دقیقه برای هر IP، بدون صف، AutoReplenishment فعال.

ترتیب Pipeline در نسخه نهایی:

```csharp
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
```

### ۴.۸ Signing Key Management — خارج از ارزیابی تمرین، ضروری برای انتشار امن

- [ ] Secret واقعی در سورس، appsettings قابل انتشار، Git یا Log وجود ندارد.
- [ ] کلید تصادفی با قدرت مناسب الگوریتم تولید شده است (برای HS256 حداقل ۲۵۶ بیت).
- [ ] Development از User Secrets و محیط عملیاتی از منبع امن تنظیمات استفاده می‌کند.
- [ ] کلید افشاشده تعویض شده است؛ حذف از آخرین Commit به‌تنهایی کافی نیست.

این مرحله با تصمیم صاحب تمرین انجام‌شده فرض شد و مستقلاً تأیید نشده است. پیش از Public کردن مخزن باید واقعاً بررسی شود.

## ۵. چک‌لیست تست نهایی

تمام نتایج زیر **انتظاری** هستند؛ اجرای Build و تست HTTP در بازبینی نهایی تأیید نشده است.

| انجام شد | سناریو | انتظار |
| --- | --- | --- |
| ☐ | `dotnet build` | موفق |
| ☐ | Login صحیح Admin و User | 200 + JWT |
| ☐ | رمز اشتباه / کاربر ناموجود | 401 با پیام یکسان |
| ☐ | ورودی خالی یا بیش از حد طولانی | 400 |
| ☐ | درخواست محافظت‌شده بدون توکن | 401 |
| ☐ | توکن دست‌کاری‌شده یا منقضی | 401 |
| ☐ | Issuer نامعتبر با امضای معتبر آزمایشی | 401 |
| ☐ | Audience نامعتبر با امضای معتبر آزمایشی | 401 |
| ☐ | الگوریتم نامجاز | 401 |
| ☐ | GET /users با Admin | 200 |
| ☐ | GET /users با User | 403 |
| ☐ | GET /users/2 با User شماره ۲ | 200 |
| ☐ | GET /users/1 با User شماره ۲ | 403 |
| ☐ | GET /users/2 با Admin | 200 |
| ☐ | GET /users/99 با Admin | 404 |
| ☐ | DELETE /users/2 با User | 403 |
| ☐ | DELETE /users/99 با Admin | 404 |
| ☐ | بررسی JSON فهرست و جزئیات | فقط فیلدهای DTO مجاز |
| ☐ | خطای غیرمنتظره کنترل‌شده در محیط Production-like | 500 بدون جزئیات حساس |
| ☐ | سه ورود ناموفق و سپس رمز صحیح در زمان قفل | 401 |
| ☐ | ورود صحیح پس از پایان قفل | 200 |
| ☐ | ورود موفق پس از دو شکست | Reset شمارنده |
| ☐ | درخواست ششم Login از یک IP در همان Window | 429 |
| ☐ | بازه بعدی Rate Limiter | بازیابی ظرفیت |
| ☐ | ورود ناموفق همزمان | بدون Lost Update |
| ☐ | خواندن و حذف همزمان | بدون Collection Exception |
| ☐ | DELETE /users/2 با Admin (در پایان) | 204 |

برای اجرا:

```bash
dotnet build
dotnet run
```

از URL اعلام‌شده توسط برنامه و Header `Authorization: Bearer <JWT_TOKEN>` در Postman استفاده کن. تست‌های Lockout و Rate Limiting را با وضعیت اولیه مستقل اجرا کن. در پروژه In-Memory، Restart وضعیت کاربران، قفل‌ها و محدودیت‌ها را بازنشانی می‌کند. تست حذف موفق را در پایان انجام بده. برای تست Issuer/Audience، توکن آزمایشی باید امضای معتبر داشته باشد تا شکست تست واقعاً به کنترل موردنظر مربوط باشد.

## ۶. تقسیم زمان آزمون ۳۰ دقیقه‌ای

| مرحله | زمان (دقیقه) | خروجی |
| --- | ---: | --- |
| Problem Analysis | ۴ | تشخیص نقص و محل آن |
| Solution Selection | ۳ | انتخاب ساده‌ترین راهکار معتبر |
| Authentication | ۷ | Hash و JWT |
| Authorization | ۵ | Role و Ownership |
| Privacy | ۴ | DTO و حداقل انتشار |
| Error Handling | ۳ | Validation و پاسخ خطا |
| Testing | ۴ | Build و تست‌های اصلی |
| **مجموع** | **۳۰** | |

اول الزامات صریح صورت مسئله را تکمیل کن. قابلیت تکمیلی نباید زمان Build و تست را حذف کند. C4 و ADR در این آزمون عملی لازم نیستند.

## ۷. چک‌لیست قبل از انتشار در GitHub

- [ ] کد کامنت‌شده تولید Hash آزمایشی و رمزهای نمونه غیرضروری حذف شده است.
- [ ] حساب‌های نمونه صرفاً آموزشی هستند و در Production استفاده نمی‌شوند.
- [ ] Secretها و داده‌های واقعی کاربران از فایل‌ها و تاریخچه Git بررسی شده‌اند.
- [ ] `.gitignore` شامل `bin/`، `obj/`، `.vs/` و فایل‌های محرمانه محلی است.
- [ ] Namespaceهای بلااستفاده حذف شده‌اند.
- [ ] README شامل روش اجرا، پیش‌نیازها و محدودیت‌های پروژه است.
- [ ] وضعیت تست‌ها براساس اجرای واقعی ثبت شده است.

## ۸. وضعیت نسخه نهایی و محدودیت‌ها

بازبینی فایل `SecurityManagementDotnet9(8).zip` نشان می‌دهد Hashing، JWT Validation، Role/Ownership، DTOها، مدیریت خطا، Lockout، قفل مشترک و Rate Limiting در کد پیاده‌سازی شده‌اند. این نتیجه Static Code Review است، نه تأیید اجرایی یا گواه امنیت Production.

- داده‌ها، Lockout و Rate Limiting در حافظه یک Process هستند و با Restart از دست می‌روند.
- Global Lock در زمان Password Verification همه کاربران را سری می‌کند؛ برای Production باید ظرفیت و مدل همزمانی بازبینی شود.
- IP مشترک یا Reverse Proxy ممکن است رفتار Rate Limiting را تغییر دهد؛ تنظیم Trusted Proxy و محدودیت توزیع‌شده در تمرین انجام نشده است.
- حذف کاربر یا تغییر نقش، JWT قبلاً صادرشده را خودکار باطل نمی‌کند؛ Token Revocation در این تمرین پیاده‌سازی نشده است.
- مدیریت کلید خارج از ارزیابی تمرین بوده و پیش از انتشار باید بررسی شود.
- HTTPS، مدیریت کلید عملیاتی، تست امنیتی و پایداری داده برای Production نیازمند بررسی جداگانه هستند.

## ۹. منابع تکمیلی

- [ASP.NET Core authentication](https://learn.microsoft.com/aspnet/core/security/authentication/)
- [JWT Bearer authentication](https://learn.microsoft.com/aspnet/core/security/authentication/configure-jwt-bearer-authentication)
- [Resource-based authorization](https://learn.microsoft.com/aspnet/core/security/authorization/resourcebased)
- [Rate limiting middleware](https://learn.microsoft.com/aspnet/core/performance/rate-limit)
- [Safe storage of app secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets)

---

**قاعده نهایی:** هویت را احراز کن، مجوز عملیات و منبع را بررسی کن، حداقل اطلاعات را منتشر کن، خطا را امن مدیریت کن و نتیجه را با تست اثبات کن.
