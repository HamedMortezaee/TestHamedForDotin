# ADR-004 — DataStorage — راهبرد ذخیره‌سازی داده

**Status:** Accepted (proposed design; not production-validated)

## ۱. Context — زمینه و مسئله

HTML خام، Metadata تراکنشی، شاخص جست‌وجو و داده موقت الگوهای دسترسی متفاوت دارند. حجم خام اولیه حدود ۱۰ TB فرض شده است.

**Architecture Drivers:** NFR-01, NFR-02, NFR-04, NFR-08؛ [نیازمندی‌ها](../requirements/NonFunctionalRequirements.md).

## ۲. Alternatives — گزینه‌های قابل بررسی

| گزینه | مزیت | محدودیت |
|---|---|---|
| Single DB | عملیات ساده | رقابت بار و هزینه ذخیره محتوای حجیم |
| Document DB | مدل منعطف سند | نیاز به راهکار مستقل برای تراکنش و جست‌وجوی هدف |
| Polyglot Persistence | تناسب مخزن با نوع داده | هماهنگی و بازیابی پیچیده |

## ۳. Decision & Rationale — تصمیم و استدلال

PostgreSQL مرجع سیاست‌ها و نسخه‌ها، Object Storage مرجع محتوای نسخه‌دار، OpenSearch شاخص مشتق‌شده و Redis Cache قابل حذف است. مالکیت نوشتن هر داده بر اساس مسئولیت Container مشخص می‌شود.

## ۴. Consequences — پیامدهای تصمیم

**Positive:** کاهش رقابت بار و امکان بازسازی Index بدون اتکا به Cache.

**Negative / Trade-off:** Backup چند مخزن و ناسازگاری موقت یا فایل بدون مرجع.

## ۵. Mitigation — کنترل ریسک

ثبت Object قبل از Metadata و Outbox، پاک‌سازی فایل بدون مرجع با مهلت امن، Reconciliation و مستندسازی مالکیت داده.

## ۶. Validation — اثبات تصمیم

Index را از نسخه‌های معتبر بازسازی کرده و عدم بازگشت سند حذف‌شده را بررسی می‌کنیم.

## ۷. Reconsideration — شرایط بازنگری

اگر هزینه چند مخزن بیشتر از منفعت آن شود، ادغام مخازن در مقیاس کوچک بررسی می‌شود.

## ۸. نمونه جمله‌سازی در آزمون

**بیان مسئله:** «HTML خام، Metadata تراکنشی، شاخص جست‌وجو و داده موقت الگوهای دسترسی متفاوت دارند. حجم خام اولیه حدود ۱۰ TB فرض شده است.»

**بیان تصمیم و دلیل:** «PostgreSQL مرجع سیاست‌ها و نسخه‌ها، Object Storage مرجع محتوای نسخه‌دار، OpenSearch شاخص مشتق‌شده و Redis Cache قابل حذف است. مالکیت نوشتن هر داده بر اساس مسئولیت Container مشخص می‌شود.»

**دفاع از Trade-off:** «در ازای مزایای این تصمیم (کاهش رقابت بار و امکان بازسازی Index بدون اتکا به Cache.) محدودیت‌های زیر را می‌پذیریم: Backup چند مخزن و ناسازگاری موقت یا فایل بدون مرجع. برای کنترل آن، ثبت Object قبل از Metadata و Outbox، پاک‌سازی فایل بدون مرجع با مهلت امن، Reconciliation و مستندسازی مالکیت داده.»

**معیار دفاع از تصمیم:** «Index را از نسخه‌های معتبر بازسازی کرده و عدم بازگشت سند حذف‌شده را بررسی می‌کنیم.»

## منابع داخلی

- [Architecture Overview](../architecture/ArchitectureOverview.md)
- [Test Strategy](../testing/TestStrategy.md)
- [Risk Analysis](../risks/RiskAnalysis.md)
