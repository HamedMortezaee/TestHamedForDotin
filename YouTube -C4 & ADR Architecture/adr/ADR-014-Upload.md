# ADR-014 — Upload — بارگذاری مستقیم و قابل ادامه

**Status:** Accepted (exercise) — تصمیم پیشنهادی در طراحی فرضی، نه تصمیم اعتبارسنجی‌شده در Production.

[فهرست تصمیمات](README.md) · [مستند اصلی](../README.md#7-adr)

## ۱. Context — زمینه و مسئله

فایل متوسط ۲۰۰ MB است و کاربران ممکن است هنگام Upload قطع اتصال داشته باشند. عبور فایل از API بار اتصال و شبکه ایجاد می‌کند؛ بارگذاری مستقیم نیز نباید مجوز نوشتن نامحدود در Storage بدهد.

## ۲. Decision Drivers — عوامل تصمیم‌گیری

Usability، Scalability، Security، Integrity و هزینه شبکه.

## ۳. Considered Alternatives — تحلیل گزینه‌ها

| گزینه | مزایا | معایب و محدودیت‌ها |
|---|---|---|
| Proxy through API | کنترل متمرکز درخواست | مصرف منابع API و دشواری Resume |
| Direct Single PUT | مسیر کوتاه و بار کمتر | قطع اتصال ممکن است ارسال کامل را دوباره ضروری کند |
| Signed Multipart Upload | Resume در سطح Part و کاهش بار API | مدیریت Session، Part و Cleanup پیچیده‌تر |

## ۴. Decision — تصمیم نهایی

Video Service یک UploadSession با مالک، Object Key و محدودیت ایجاد کند؛ Client با Signed URL محدود Partها را ارسال کند؛ تکمیل و بررسی اندازه/Checksum قبل از ثبت Uploaded و Outbox انجام شود.

## ۵. Decision Rationale — دلیل انتخاب و رد گزینه‌ها

مسیر داده از مسیر کنترل جدا می‌شود. Multipart برای فایل بزرگ امکان ادامه از Partهای موفق را فراهم می‌کند، ولی Client نباید کلید Object دلخواه یا مجوز دائمی داشته باشد. Session مرجع وضعیت و مالکیت است.

## ۶. Consequences — پیامدهای تصمیم

### Positive Consequences

کاهش ترافیک API، بهبود تجربه شبکه ناپایدار و امکان کنترل مستقل Upload.

### Negative Consequences & Trade-offs

Session ناقص، Partهای یتیم، نیاز به تمدید مجوز و کنترل Quota.

## ۷. Risks & Mitigation — ریسک و راهکار کاهش آن

| ریسک | راهکار پیشنهادی |
|---|---|
| Upload غیرمجاز | Signed URL محدود به Object/Part و زمان، کنترل مالکیت در Complete |
| حجم بیش از مجاز | Quota و محدودیت پیش از صدور Grant و بررسی نهایی اندازه؛ حذف فایل نامعتبر |
| Complete تکراری | Idempotency key و تغییر وضعیت با Version؛ یک رویداد منطقی |

## ۸. Validation Strategy — اعتبارسنجی

معیارهای زیر اهداف پیشنهادی‌اند؛ تست اجرایی انجام نشده است.

| سناریوی تست | معیار پذیرش |
|---|---|
| Resume | پس از قطع شبکه فقط Partهای ناقص دوباره ارسال شوند |
| Integrity | Checksum نامعتبر یا حجم غیرمجاز باعث عدم انتشار شود |
| Duplicate | دو درخواست Complete همزمان فقط یک تغییر وضعیت معتبر ایجاد کنند |

## ۹. Related C4 Views & ADRs — ارتباط با معماری

- [03-VideoService-Component](../diagrams/03-VideoService-Component.svg)
- [08-Upload-Dynamic](../diagrams/08-Upload-Dynamic.svg)

- [ADR-002 — Media Storage — ذخیره‌سازی فایل](ADR-002-Media-Storage.md)
- [ADR-004 — Processing — پردازش غیرهمزمان](ADR-004-Processing.md)
- [ADR-007 — Security — احراز هویت و مجوز دسترسی](ADR-007-Security.md)
- [ADR-008 — Reliability — Outbox و Idempotency](ADR-008-Reliability.md)

## ۱۰. Review Triggers — شرایط بازنگری تصمیم

برای فایل کوچک و بار کم، Direct PUT ساده‌تر ممکن است کافی باشد؛ آستانه Multipart با تست تعیین شود.

## ۱۱. Exam Writing — نمونه جمله‌سازی در آزمون

> چون بارگذاری فایل بزرگ ممکن است قطع شود، از Multipart مستقیم استفاده می‌کنیم تا ارسال مجدد کل فایل لازم نباشد؛ در مقابل Session و مجوزهای محدود را مدیریت می‌کنیم.

**نمونه بیان شفاهی دلیل تصمیم:** مسیر داده از مسیر کنترل جدا می‌شود. Multipart برای فایل بزرگ امکان ادامه از Partهای موفق را فراهم می‌کند، ولی Client نباید کلید Object دلخواه یا مجوز دائمی داشته باشد. Session مرجع وضعیت و مالکیت است.

**نمونه بیان هزینه پذیرفته‌شده:** Session ناقص، Partهای یتیم، نیاز به تمدید مجوز و کنترل Quota.

**نمونه دفاع از تصمیم با تست:** درستی تصمیم را با سناریوی «Resume» بررسی می‌کنیم؛ معیار پذیرش این است که پس از قطع شبکه فقط Partهای ناقص دوباره ارسال شوند.
