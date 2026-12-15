# ADR-015 — Portability — بسته‌بندی و استقرار

**Status:** Accepted (exercise) — تصمیم پیشنهادی در طراحی فرضی، نه تصمیم اعتبارسنجی‌شده در Production.

[فهرست تصمیمات](README.md) · [مستند اصلی](../README.md#7-adr)

## ۱. Context — زمینه و مسئله

سرویس‌ها باید قابل استقرار در محیط‌های مختلف و قابل توسعه باشند. وابستگی مستقیم کد دامنه به SDK زیرساخت تغییر Provider را دشوار می‌کند. Kubernetes نیز به تنهایی قابلیت حمل کامل ایجاد نمی‌کند.

## ۲. Decision Drivers — عوامل تصمیم‌گیری

Portability، Maintainability، استقلال محیط و هزینه عملیاتی.

## ۳. Considered Alternatives — تحلیل گزینه‌ها

| گزینه | مزایا | معایب و محدودیت‌ها |
|---|---|---|
| Direct installation | زیرساخت ساده و مناسب محیط کوچک | اختلاف محیط و مدیریت دستی وابستگی‌ها |
| OCI Containers + simple runtime | بسته‌بندی تکرارپذیر و پیچیدگی کمتر | هماهنگی Scale و HA نیازمند ابزار اضافه |
| OCI + Kubernetes | مدیریت Replica، rollout و منابع Worker | هزینه عملیاتی و نیاز به تخصص |

## ۴. Decision — تصمیم نهایی

بسته‌بندی OCI برای API و Worker، Kubernetes برای استقرار فرضی Multi-AZ، Configuration خارجی و Adapter برای Object Storage و وابستگی‌های زیرساختی؛ IaC برای محیط‌ها.

## ۵. Decision Rationale — دلیل انتخاب و رد گزینه‌ها

Container وابستگی Runtime را بسته‌بندی می‌کند و Kubernetes ابزار orchestration است. با مرزبندی Adapter و قراردادهای باز تغییر Provider آسان‌تر می‌شود، اما IAM، CDN، شبکه و رفتار Storage همچنان نیاز به تطبیق دارند.

## ۶. Consequences — پیامدهای تصمیم

### Positive Consequences

استقرار تکرارپذیر، Rollout کنترل‌شده و Scale مستقل منابع.

### Negative Consequences & Trade-offs

پیچیدگی Cluster، هزینه عملیات و تفاوت Providerها؛ امکان وابستگی به قابلیت اختصاصی.

## ۷. Risks & Mitigation — ریسک و راهکار کاهش آن

| ریسک | راهکار پیشنهادی |
|---|---|
| وابستگی Vendor | Adapter و Contract Test برای قابلیت‌های مورد استفاده |
| اختلاف محیط | Image ثابت، Configuration خارجی و IaC نسخه‌بندی‌شده |
| پیچیدگی Cluster | سرویس مدیریت‌شده یا Runtime ساده‌تر در محیط کوچک؛ Runbook عملیاتی |

## ۸. Validation Strategy — اعتبارسنجی

معیارهای زیر اهداف پیشنهادی‌اند؛ تست اجرایی انجام نشده است.

| سناریوی تست | معیار پذیرش |
|---|---|
| Portability | Storage سازگار جایگزین با تغییر Adapter/Config و عبور Contract Test |
| Deployment | همان Image در محیط آزمایشی و تولید با تنظیمات متفاوت اجرا شود |
| Rollback | نسخه ناموفق با رعایت سازگاری Schema و قرارداد به نسخه سالم بازگردد |

## ۹. Related C4 Views & ADRs — ارتباط با معماری

- [11-Deployment](../diagrams/11-Deployment.svg)
- [02-Container](../diagrams/02-Container.svg)

- [ADR-001 — Architecture Style — انتخاب سبک معماری](ADR-001-Architecture-Style.md)
- [ADR-002 — Media Storage — ذخیره‌سازی فایل](ADR-002-Media-Storage.md)
- [ADR-009 — Availability — دسترس‌پذیری و بازیابی بحران](ADR-009-Availability.md)
- [ADR-012 — Observability — مشاهده‌پذیری](ADR-012-Observability.md)

## ۱۰. Review Triggers — شرایط بازنگری تصمیم

اگر تیم یا بار عملیاتی Kubernetes را توجیه نکند، استقرار Container روی محیط ساده‌تر بررسی شود.

## ۱۱. Exam Writing — نمونه جمله‌سازی در آزمون

> برای کاهش اختلاف محیط اجرا، برنامه را به شکل OCI Container بسته‌بندی می‌کنیم و وابستگی زیرساخت را پشت قرارداد قرار می‌دهیم؛ این تصمیم قابلیت حمل نسبی ایجاد می‌کند، نه استقلال مطلق از Provider.

**نمونه بیان شفاهی دلیل تصمیم:** Container وابستگی Runtime را بسته‌بندی می‌کند و Kubernetes ابزار orchestration است. با مرزبندی Adapter و قراردادهای باز تغییر Provider آسان‌تر می‌شود، اما IAM، CDN، شبکه و رفتار Storage همچنان نیاز به تطبیق دارند.

**نمونه بیان هزینه پذیرفته‌شده:** پیچیدگی Cluster، هزینه عملیات و تفاوت Providerها؛ امکان وابستگی به قابلیت اختصاصی.

**نمونه دفاع از تصمیم با تست:** درستی تصمیم را با سناریوی «Portability» بررسی می‌کنیم؛ معیار پذیرش این است که Storage سازگار جایگزین با تغییر Adapter/Config و عبور Contract Test.
