# ADR-010 — Caching — کش توزیع‌شده

**Status:** Accepted (exercise) — تصمیم پیشنهادی در طراحی فرضی، نه تصمیم اعتبارسنجی‌شده در Production.

[فهرست تصمیمات](README.md) · [مستند اصلی](../README.md#7-adr)

## ۱. Context — زمینه و مسئله

اطلاعات عمومی ویدئوهای محبوب بار خواندن زیادی ایجاد می‌کند. در مقابل، Visibility یا وضعیت Blocked می‌تواند تغییر کند؛ استفاده از Cache قدیمی برای صدور مجوز ممکن است محتوای خصوصی را افشا کند.

## ۲. Decision Drivers — عوامل تصمیم‌گیری

Performance، کاهش بار Database، Consistency و Security.

## ۳. Considered Alternatives — تحلیل گزینه‌ها

| گزینه | مزایا | معایب و محدودیت‌ها |
|---|---|---|
| No Cache | سادگی و داده مرجع تازه | بار خواندن بالا در ترافیک پرتکرار |
| Local Cache | Lat­ency کم و بدون شبکه | ناسازگاری بین Replicaها و مصرف حافظه جداگانه |
| Redis Cache-Aside | اشتراک Cache بین Replicaها | وابستگی شبکه و خطر Cache Stampede |

## ۴. Decision — تصمیم نهایی

Redis Cache-Aside برای Metadata عمومی غیرحساس؛ TTL محدود و Invalidation پس از تغییر؛ تصمیم مجوز و Visibility از منبع معتبر گرفته شود.

## ۵. Decision Rationale — دلیل انتخاب و رد گزینه‌ها

Cache برای بهبود سرعت است نه مرجع حقیقت. در Cache Miss داده از Database مالک خوانده می‌شود؛ در خرابی Redis مراجعه محدود به Database انجام می‌شود تا بار ناگهانی موجب خرابی زنجیره‌ای نشود.

## ۶. Consequences — پیامدهای تصمیم

### Positive Consequences

کاهش Queryهای تکراری و امکان Scale مستقل Cache.

### Negative Consequences & Trade-offs

احتمال داده قدیمی، هزینه شبکه، پیچیدگی Invalidation و افزایش بار پس از تخلیه Cache.

## ۷. Risks & Mitigation — ریسک و راهکار کاهش آن

| ریسک | راهکار پیشنهادی |
|---|---|
| Stampede | TTL jitter، درخواست تجمیعی و محدودیت همزمانی |
| Metadata خصوصی‌شده | حذف Cache و بررسی Visibility معتبر پیش از ارائه داده حساس |
| Redis outage | Timeout کوتاه، Circuit Breaker و Backpressure روی Database |

## ۸. Validation Strategy — اعتبارسنجی

معیارهای زیر اهداف پیشنهادی‌اند؛ تست اجرایی انجام نشده است.

| سناریوی تست | معیار پذیرش |
|---|---|
| Performance | در بار خواندن پرتکرار کاهش Query و P95 نسبت به baseline اندازه‌گیری شود |
| Security | پس از خصوصی شدن، Cache قدیمی مجوز پخش یا افشای Metadata ایجاد نکند |
| Failure | قطع Redis به اشباع کنترل‌نشده Database منجر نشود |

## ۹. Related C4 Views & ADRs — ارتباط با معماری

- [02-Container](../diagrams/02-Container.svg)
- [03-VideoService-Component](../diagrams/03-VideoService-Component.svg)

- [ADR-003 — Delivery — توزیع ویدئو با CDN](ADR-003-Delivery.md)
- [ADR-006 — Data Ownership — مالکیت مستقل داده](ADR-006-Data-Ownership.md)
- [ADR-007 — Security — احراز هویت و مجوز دسترسی](ADR-007-Security.md)
- [ADR-011 — Search — موتور جست‌وجو](ADR-011-Search.md)

## ۱۰. Review Triggers — شرایط بازنگری تصمیم

در صورت Hit Ratio پایین یا هزینه بالاتر از سود، Cache حذف یا محدوده آن محدود شود.

## ۱۱. Exam Writing — نمونه جمله‌سازی در آزمون

> برای داده‌های عمومی پرتکرار، سرعت را با Cache افزایش می‌دهیم؛ اما برای تصمیم امنیتی تازگی و صحت داده را بر سرعت ترجیح می‌دهیم.

**نمونه بیان شفاهی دلیل تصمیم:** Cache برای بهبود سرعت است نه مرجع حقیقت. در Cache Miss داده از Database مالک خوانده می‌شود؛ در خرابی Redis مراجعه محدود به Database انجام می‌شود تا بار ناگهانی موجب خرابی زنجیره‌ای نشود.

**نمونه بیان هزینه پذیرفته‌شده:** احتمال داده قدیمی، هزینه شبکه، پیچیدگی Invalidation و افزایش بار پس از تخلیه Cache.

**نمونه دفاع از تصمیم با تست:** درستی تصمیم را با سناریوی «Performance» بررسی می‌کنیم؛ معیار پذیرش این است که در بار خواندن پرتکرار کاهش Query و P95 نسبت به baseline اندازه‌گیری شود.
