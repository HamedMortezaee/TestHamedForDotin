# ADR-015 — Portability — قابلیت انتقال

**Status:** Accepted (proposed design; not production-validated)

## ۱. Context — زمینه و مسئله

تغییر محیط استقرار نباید الزاماً باعث بازنویسی منطق Search و Worker شود. با این حال هر ارائه‌دهنده زیرساخت تفاوت‌های عملیاتی دارد.

**Architecture Drivers:** NFR-09؛ [نیازمندی‌ها](../requirements/NonFunctionalRequirements.md).

## ۲. Alternatives — گزینه‌های قابل بررسی

| گزینه | مزیت | محدودیت |
|---|---|---|
| Proprietary managed services | عملیات کمتر | وابستگی به API و محیط |
| Self-hosted only | کنترل بیشتر | هزینه عملیات |
| Containers + standard interfaces | انتقال‌پذیری بهتر | نیاز به تست سازگاری |

## ۳. Decision & Rationale — تصمیم و استدلال

استقرار Container با پیکربندی بیرونی و قراردادهای HTTP/OIDC، Kafka و S3-compatible انتخاب می‌شود؛ وابستگی به Redis و OpenSearch پشت Adapter قرار می‌گیرد.

## ۴. Consequences — پیامدهای تصمیم

**Positive:** امکان انتقال برنامه‌ها و تست در محیط جایگزین با تغییر کمتر در منطق دامنه.

**Negative / Trade-off:** سازگاری اسمی پروتکل تضمین رفتار یکسان نیست؛ انتقال داده و عملیات هزینه دارد.

## ۵. Mitigation — کنترل ریسک

Contract Test، Infrastructure as Code، مستندسازی وابستگی و Backup/Restore؛ پرهیز از انتزاع غیرضروری.

## ۶. Validation — اثبات تصمیم

استقرار نمونه در محیط دوم و اجرای Smoke Test، Contract Test و بازیابی داده را بررسی می‌کنیم.

## ۷. Reconsideration — شرایط بازنگری

اگر سرویس اختصاصی مزیت مهم و قابل اندازه‌گیری ایجاد کند، Lock-in و هزینه خروج در ADR جدید بررسی می‌شود.

## ۸. نمونه جمله‌سازی در آزمون

**بیان مسئله:** «تغییر محیط استقرار نباید الزاماً باعث بازنویسی منطق Search و Worker شود. با این حال هر ارائه‌دهنده زیرساخت تفاوت‌های عملیاتی دارد.»

**بیان تصمیم و دلیل:** «استقرار Container با پیکربندی بیرونی و قراردادهای HTTP/OIDC، Kafka و S3-compatible انتخاب می‌شود؛ وابستگی به Redis و OpenSearch پشت Adapter قرار می‌گیرد.»

**دفاع از Trade-off:** «در ازای مزایای این تصمیم (امکان انتقال برنامه‌ها و تست در محیط جایگزین با تغییر کمتر در منطق دامنه.) محدودیت‌های زیر را می‌پذیریم: سازگاری اسمی پروتکل تضمین رفتار یکسان نیست؛ انتقال داده و عملیات هزینه دارد. برای کنترل آن، Contract Test، Infrastructure as Code، مستندسازی وابستگی و Backup/Restore؛ پرهیز از انتزاع غیرضروری.»

**معیار دفاع از تصمیم:** «استقرار نمونه در محیط دوم و اجرای Smoke Test، Contract Test و بازیابی داده را بررسی می‌کنیم.»

## منابع داخلی

- [Architecture Overview](../architecture/ArchitectureOverview.md)
- [Test Strategy](../testing/TestStrategy.md)
- [Risk Analysis](../risks/RiskAnalysis.md)
