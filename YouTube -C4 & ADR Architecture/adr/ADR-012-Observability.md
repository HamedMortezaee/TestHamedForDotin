# ADR-012 — Observability — مشاهده‌پذیری

**Status:** Accepted (exercise) — تصمیم پیشنهادی در طراحی فرضی، نه تصمیم اعتبارسنجی‌شده در Production.

[فهرست تصمیمات](README.md) · [مستند اصلی](../README.md#7-adr)

## ۱. Context — زمینه و مسئله

در معماری توزیع‌شده، یک درخواست Upload از API، Database، Broker و Worker عبور می‌کند. Log محلی هر سرویس به تنهایی دلیل کندی یا گم شدن Job را نشان نمی‌دهد.

## ۲. Decision Drivers — عوامل تصمیم‌گیری

Diagnosability، زمان کشف خرابی، هزینه Telemetry و Privacy.

## ۳. Considered Alternatives — تحلیل گزینه‌ها

| گزینه | مزایا | معایب و محدودیت‌ها |
|---|---|---|
| Local Logs | راه‌اندازی ساده | همبستگی بین سرویس‌ها دشوار |
| Centralized Logs Only | جست‌وجوی متمرکز رخدادها | دید ناکافی نسبت به نرخ خطا و مسیر Latency |
| OpenTelemetry + Backend | Metrics، Logs و Traces با قرارداد مشترک | هزینه ذخیره، Cardinality و ابزار عملیاتی |

## ۴. Decision — تصمیم نهایی

Instrument کردن API و Worker با OpenTelemetry، انتقال Context همبستگی در HTTP و Event و ارسال داده به Backend متمرکز؛ داشبورد SLO و Alert تعریف شود.

## ۵. Decision Rationale — دلیل انتخاب و رد گزینه‌ها

Metrics نشان می‌دهد چه مشکلی رخ داده، Trace مسیر کند یا شکست‌خورده را مشخص می‌کند و Log ساختاریافته جزئیات را توضیح می‌دهد. OpenTelemetry ابزار جمع‌آوری و استاندارد تبادل است و به Backend ذخیره و تحلیل نیاز دارد.

## ۶. Consequences — پیامدهای تصمیم

### Positive Consequences

تشخیص سریع‌تر گلوگاه، ردیابی Job و ارزیابی واقعی SLO.

### Negative Consequences & Trade-offs

هزینه Telemetry، سربار، احتمال افشای اطلاعات و Cardinality بالا.

## ۷. Risks & Mitigation — ریسک و راهکار کاهش آن

| ریسک | راهکار پیشنهادی |
|---|---|
| داده حساس | Redaction قبل از Export؛ عدم ثبت Token، Signed URL و داده خصوصی |
| حجم زیاد | Sampling کنترل‌شده، Retention و محدودیت Labelهای پرتنوع |
| Backend down | صف محدود و عدم مسدود کردن مسیر اصلی به دلیل Telemetry |

## ۸. Validation Strategy — اعتبارسنجی

معیارهای زیر اهداف پیشنهادی‌اند؛ تست اجرایی انجام نشده است.

| سناریوی تست | معیار پذیرش |
|---|---|
| Alert | افزایش خطا در شرایط تعریف‌شده حداکثر ۵ دقیقه Alert ایجاد کند |
| Trace | یک Upload تا پردازش با Correlation ID ردیابی شود |
| Privacy | نمونه Log/Trace فاقد Token و Signed URL کامل باشد |

## ۹. Related C4 Views & ADRs — ارتباط با معماری

- [02-Container](../diagrams/02-Container.svg)
- [11-Deployment](../diagrams/11-Deployment.svg)

- [ADR-001 — Architecture Style — انتخاب سبک معماری](ADR-001-Architecture-Style.md)
- [ADR-004 — Processing — پردازش غیرهمزمان](ADR-004-Processing.md)
- [ADR-008 — Reliability — Outbox و Idempotency](ADR-008-Reliability.md)
- [ADR-009 — Availability — دسترس‌پذیری و بازیابی بحران](ADR-009-Availability.md)
- [ADR-013 — Privacy — چرخه عمر داده](ADR-013-Privacy.md)

## ۱۰. Review Triggers — شرایط بازنگری تصمیم

در صورت هزینه بالا، Sampling و Retention بر اساس ارزش عملیاتی تنظیم شود، نه حذف کورکورانه داده‌های تشخیصی.

## ۱۱. Exam Writing — نمونه جمله‌سازی در آزمون

> چون خرابی ممکن است در چند سرویس گسترش یابد، مشاهده‌پذیری متمرکز را انتخاب می‌کنیم تا مسیر درخواست و علت خطا قابل ردیابی باشد.

**نمونه بیان شفاهی دلیل تصمیم:** Metrics نشان می‌دهد چه مشکلی رخ داده، Trace مسیر کند یا شکست‌خورده را مشخص می‌کند و Log ساختاریافته جزئیات را توضیح می‌دهد. OpenTelemetry ابزار جمع‌آوری و استاندارد تبادل است و به Backend ذخیره و تحلیل نیاز دارد.

**نمونه بیان هزینه پذیرفته‌شده:** هزینه Telemetry، سربار، احتمال افشای اطلاعات و Cardinality بالا.

**نمونه دفاع از تصمیم با تست:** درستی تصمیم را با سناریوی «Alert» بررسی می‌کنیم؛ معیار پذیرش این است که افزایش خطا در شرایط تعریف‌شده حداکثر ۵ دقیقه Alert ایجاد کند.
