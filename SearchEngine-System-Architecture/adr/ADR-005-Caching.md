# ADR-005 — Caching — راهبرد Cache

**Status:** Accepted (proposed design; not production-validated)

## ۱. Context — زمینه و مسئله

عبارت‌های پرتکرار می‌توانند بار شاخص را افزایش دهند، اما نتایج جست‌وجو ممکن است تغییر کنند یا شامل داده حساس باشند.

**Architecture Drivers:** NFR-01, NFR-02, NFR-06, NFR-07؛ [نیازمندی‌ها](../requirements/NonFunctionalRequirements.md).

## ۲. Alternatives — گزینه‌های قابل بررسی

| گزینه | مزیت | محدودیت |
|---|---|---|
| No Cache | تازگی و سادگی | بار بیشتر شاخص |
| Local Cache | دسترسی سریع | ناهماهنگی بین Instanceها |
| Redis | اشتراک Cache | وابستگی شبکه و خطر Stale Data |

## ۳. Decision & Rationale — تصمیم و استدلال

Redis با Cache-aside و TTL کوتاه برای پاسخ‌های مجاز و غیرحساس انتخاب می‌شود. کلید شامل Query نرمال‌شده، زبان، فیلتر و نسل شاخص است؛ Cache پاسخ ناقص یا خطا به‌صورت پیش‌فرض ممنوع است.

## ۴. Consequences — پیامدهای تصمیم

**Positive:** کاهش زمان پاسخ و بار OpenSearch در صورت Hit مناسب.

**Negative / Trade-off:** Staleness، Stampede و خطر افشای عبارت جست‌وجو.

## ۵. Mitigation — کنترل ریسک

TTL آزمایشی ۶۰ ثانیه با Jitter، Request Coalescing، Bypass محدود هنگام خرابی و ابطال نسل Cache برای حذف ضروری؛ داده حساس Cache نشود.

## ۶. Validation — اثبات تصمیم

با Redis خاموش و بار هدف، ظرفیت و Load Shedding را بررسی می‌کنیم؛ حذف سند و عدم بازگشت آن از Cache نیز آزموده می‌شود.

## ۷. Reconsideration — شرایط بازنگری

اگر Hit Ratio پایین یا الزامات تازگی سخت‌تر شود، Cache محدود یا حذف می‌شود.

## ۸. نمونه جمله‌سازی در آزمون

**بیان مسئله:** «عبارت‌های پرتکرار می‌توانند بار شاخص را افزایش دهند، اما نتایج جست‌وجو ممکن است تغییر کنند یا شامل داده حساس باشند.»

**بیان تصمیم و دلیل:** «Redis با Cache-aside و TTL کوتاه برای پاسخ‌های مجاز و غیرحساس انتخاب می‌شود. کلید شامل Query نرمال‌شده، زبان، فیلتر و نسل شاخص است؛ Cache پاسخ ناقص یا خطا به‌صورت پیش‌فرض ممنوع است.»

**دفاع از Trade-off:** «در ازای مزایای این تصمیم (کاهش زمان پاسخ و بار OpenSearch در صورت Hit مناسب.) محدودیت‌های زیر را می‌پذیریم: Staleness، Stampede و خطر افشای عبارت جست‌وجو. برای کنترل آن، TTL آزمایشی ۶۰ ثانیه با Jitter، Request Coalescing، Bypass محدود هنگام خرابی و ابطال نسل Cache برای حذف ضروری؛ داده حساس Cache نشود.»

**معیار دفاع از تصمیم:** «با Redis خاموش و بار هدف، ظرفیت و Load Shedding را بررسی می‌کنیم؛ حذف سند و عدم بازگشت آن از Cache نیز آزموده می‌شود.»

## منابع داخلی

- [Architecture Overview](../architecture/ArchitectureOverview.md)
- [Test Strategy](../testing/TestStrategy.md)
- [Risk Analysis](../risks/RiskAnalysis.md)
