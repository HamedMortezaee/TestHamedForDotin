# ADR-003 — Delivery — توزیع ویدئو با CDN

**Status:** Accepted (exercise) — تصمیم پیشنهادی در طراحی فرضی، نه تصمیم اعتبارسنجی‌شده در Production.

[فهرست تصمیمات](README.md) · [مستند اصلی](../README.md#7-adr)

## ۱. Context — زمینه و مسئله

۱۰ هزار تماشاگر با Bitrate میانگین ۳ Mbps حدود ۳۰ Gbps پهنای باند پخش نیاز دارند. اگر API هر Segment را منتقل کند، منابع شبکه و اتصال آن اشغال می‌شود. کاربران دور از Origin نیز ممکن است تأخیر بیشتری تجربه کنند.

## ۲. Decision Drivers — عوامل تصمیم‌گیری

Performance، Scalability، Availability، Security و هزینه انتقال.

## ۳. Considered Alternatives — تحلیل گزینه‌ها

| گزینه | مزایا | معایب و محدودیت‌ها |
|---|---|---|
| Streaming via API | کنترل متمرکز و ساده مسیر درخواست | بار شبکه و اتصال زیاد روی API و هزینه Scale |
| Direct Origin | حذف بار API و پیاده‌سازی ساده‌تر | بار Origin و تأخیر جغرافیایی بیشتر |
| CDN | Cache نزدیک کاربر و کاهش درخواست Origin | هزینه، وابستگی Provider و پیچیدگی ابطال دسترسی |

## ۴. Decision — تصمیم نهایی

استفاده از CDN با Origin خصوصی و مجوز کوتاه‌عمر محدود به Media موردنظر؛ اعتبارسنجی مجوز در Edge حتی برای Cache Hit.

## ۵. Decision Rationale — دلیل انتخاب و رد گزینه‌ها

جدا کردن Control Plane از Data Plane باعث می‌شود API صرفاً مجوز پخش صادر کند و CDN داده حجیم را منتقل کند. گزینه Origin مستقیم برای بار کم معتبر است، اما با ۳۰ Gbps و هدف شروع پخش سریع، CDN مناسب‌تر است. امنیت نباید فدای Cache شود.

## ۶. Consequences — پیامدهای تصمیم

### Positive Consequences

کاهش بار Origin برای محتوای پرتکرار، کاهش تأخیر جغرافیایی و امکان افزایش ظرفیت پخش مستقل.

### Negative Consequences & Trade-offs

هزینه CDN، وابستگی عملیاتی، احتمال باقی ماندن Grant معتبر پس از تغییر Visibility؛ Cache Purge به تنهایی مجوز قبلی را باطل نمی‌کند.

## ۷. Risks & Mitigation — ریسک و راهکار کاهش آن

| ریسک | راهکار پیشنهادی |
|---|---|
| تغییر Public به Private | TTL کوتاه مجوز، سیاست Revocation در Edge و Purge؛ حد پیشنهادی لغو دسترسی ۶۰ ثانیه پس از تغییر |
| قطعی CDN | Failover کنترل‌شده در صورت وجود ظرفیت جایگزین؛ جلوگیری از هجوم به Origin |
| Cache Key نامناسب | اعتبارسنجی مجوز قبل از پاسخ Cache و جداسازی مسیرهای حساس |

## ۸. Validation Strategy — اعتبارسنجی

معیارهای زیر اهداف پیشنهادی‌اند؛ تست اجرایی انجام نشده است.

| سناریوی تست | معیار پذیرش |
|---|---|
| Load | ۱۰ هزار تماشاگر همزمان با پروفایل بار تعریف‌شده |
| Performance | P95 شروع پخش محتوای Cache‌شده در شبکه مناسب کمتر از ۲ ثانیه |
| Security | درخواست غیرمجاز حتی با Cache Hit رد شود؛ لغو دسترسی طبق هدف ۶۰ ثانیه |

## ۹. Related C4 Views & ADRs — ارتباط با معماری

- [09-Playback-Dynamic](../diagrams/09-Playback-Dynamic.svg)
- [02-Container](../diagrams/02-Container.svg)

- [ADR-002 — Media Storage — ذخیره‌سازی فایل](ADR-002-Media-Storage.md)
- [ADR-005 — Streaming — HLS و Adaptive Bitrate](ADR-005-Streaming.md)
- [ADR-007 — Security — احراز هویت و مجوز دسترسی](ADR-007-Security.md)
- [ADR-009 — Availability — دسترس‌پذیری و بازیابی بحران](ADR-009-Availability.md)
- [ADR-013 — Privacy — چرخه عمر داده](ADR-013-Privacy.md)

## ۱۰. Review Triggers — شرایط بازنگری تصمیم

در صورت افزایش هزینه Egress، افت Hit Ratio یا نیاز به لغو فوری دسترسی، سیاست Cache و Edge Authorization بازبینی شود.

## ۱۱. Exam Writing — نمونه جمله‌سازی در آزمون

> با توجه به پهنای باند تخمینی، CDN را انتخاب می‌کنیم تا مسیر پخش مستقل از API مقیاس‌پذیر شود؛ در مقابل ریسک Cache قدیمی را با کنترل مجوز در Edge مدیریت می‌کنیم.

**نمونه بیان شفاهی دلیل تصمیم:** جدا کردن Control Plane از Data Plane باعث می‌شود API صرفاً مجوز پخش صادر کند و CDN داده حجیم را منتقل کند. گزینه Origin مستقیم برای بار کم معتبر است، اما با ۳۰ Gbps و هدف شروع پخش سریع، CDN مناسب‌تر است. امنیت نباید فدای Cache شود.

**نمونه بیان هزینه پذیرفته‌شده:** هزینه CDN، وابستگی عملیاتی، احتمال باقی ماندن Grant معتبر پس از تغییر Visibility؛ Cache Purge به تنهایی مجوز قبلی را باطل نمی‌کند.

**نمونه دفاع از تصمیم با تست:** درستی تصمیم را با سناریوی «Load» بررسی می‌کنیم؛ معیار پذیرش این است که ۱۰ هزار تماشاگر همزمان با پروفایل بار تعریف‌شده.
