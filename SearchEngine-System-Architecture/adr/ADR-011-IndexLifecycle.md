# ADR-011 — IndexLifecycle — چرخه عمر شاخص

**Status:** Accepted (proposed design; not production-validated)

## ۱. Context — زمینه و مسئله

تغییر Analyzer یا Mapping ممکن است Reindex کامل بخواهد. توقف سرویس برای بازسازی ۱۰۰ میلیون سند با هدف دسترس‌پذیری ناسازگار است.

**Architecture Drivers:** NFR-03, NFR-07, NFR-09؛ [نیازمندی‌ها](../requirements/NonFunctionalRequirements.md).

## ۲. Alternatives — گزینه‌های قابل بررسی

| گزینه | مزیت | محدودیت |
|---|---|---|
| In-place | فضای کمتر | همه تغییرات ممکن نیست |
| Offline rebuild | ساده‌تر | توقف جست‌وجو |
| Versioned index + Alias | تعویض اتمیک مسیر خواندن | فضای اضافی و هماهنگی تغییرات |

## ۳. Decision & Rationale — تصمیم و استدلال

Index نسخه جدید ساخته می‌شود، از داده مرجع بازسازی و با Replay یا Dual-write کنترل‌شده به‌روز می‌شود؛ بعد از بررسی نسخه‌ها و کیفیت، Alias جابه‌جا می‌شود.

## ۴. Consequences — پیامدهای تصمیم

**Positive:** تغییر Mapping بدون توقف برنامه‌ریزی‌شده و امکان بازگشت کنترل‌شده.

**Negative / Trade-off:** فضای موقت زیاد و خطر از دست رفتن تغییرات همزمان؛ Alias به تنهایی Rollback داده را تضمین نمی‌کند.

## ۵. Mitigation — کنترل ریسک

Watermark، Catch-up و کنترل Tombstone؛ شاخص قدیمی تا پایان پنجره Rollback همگام نگه داشته شود یا پیش از بازگشت همگام‌سازی گردد.

## ۶. Validation — اثبات تصمیم

حین Reindex سند جدید و حذف‌شده ایجاد می‌کنیم؛ بعد از Cutover و Rollback هیچ تغییر معتبر نباید گم شود.

## ۷. Reconsideration — شرایط بازنگری

اگر فضای همزمان دو شاخص موجود نباشد، بازسازی مرحله‌ای یا پنجره نگهداری بررسی می‌شود.

## ۸. نمونه جمله‌سازی در آزمون

**بیان مسئله:** «تغییر Analyzer یا Mapping ممکن است Reindex کامل بخواهد. توقف سرویس برای بازسازی ۱۰۰ میلیون سند با هدف دسترس‌پذیری ناسازگار است.»

**بیان تصمیم و دلیل:** «Index نسخه جدید ساخته می‌شود، از داده مرجع بازسازی و با Replay یا Dual-write کنترل‌شده به‌روز می‌شود؛ بعد از بررسی نسخه‌ها و کیفیت، Alias جابه‌جا می‌شود.»

**دفاع از Trade-off:** «در ازای مزایای این تصمیم (تغییر Mapping بدون توقف برنامه‌ریزی‌شده و امکان بازگشت کنترل‌شده.) محدودیت‌های زیر را می‌پذیریم: فضای موقت زیاد و خطر از دست رفتن تغییرات همزمان؛ Alias به تنهایی Rollback داده را تضمین نمی‌کند. برای کنترل آن، Watermark، Catch-up و کنترل Tombstone؛ شاخص قدیمی تا پایان پنجره Rollback همگام نگه داشته شود یا پیش از بازگشت همگام‌سازی گردد.»

**معیار دفاع از تصمیم:** «حین Reindex سند جدید و حذف‌شده ایجاد می‌کنیم؛ بعد از Cutover و Rollback هیچ تغییر معتبر نباید گم شود.»

## منابع داخلی

- [Architecture Overview](../architecture/ArchitectureOverview.md)
- [Test Strategy](../testing/TestStrategy.md)
- [Risk Analysis](../risks/RiskAnalysis.md)
