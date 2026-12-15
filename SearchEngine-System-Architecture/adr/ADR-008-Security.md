# ADR-008 — Security — معماری امنیت

**Status:** Accepted (proposed design; not production-validated)

## ۱. Context — زمینه و مسئله

Crawler محتوای غیرقابل اعتماد دریافت می‌کند و Admin API عملیات حساس دارد. خطر SSRF، XSS، تزریق و دسترسی غیرمجاز وجود دارد.

**Architecture Drivers:** NFR-06؛ [نیازمندی‌ها](../requirements/NonFunctionalRequirements.md).

## ۲. Alternatives — گزینه‌های قابل بررسی

| گزینه | مزیت | محدودیت |
|---|---|---|
| Perimeter-only | کنترل ورودی مرکزی | ناتوانی در مقابله با حرکت داخلی |
| App-only | کنترل نزدیک منطق | نبود دفاع شبکه |
| Defense in Depth | چند لایه مستقل | پیچیدگی سیاست |

## ۳. Decision & Rationale — تصمیم و استدلال

Defense in Depth با WAF، جداسازی شبکه، Egress کنترل‌شده، اعتبارسنجی مقصد و Redirect، OIDC/RBAC برای مدیران و دسترسی حداقلی سرویس‌ها انتخاب می‌شود. Search عمومی بدون Login است.

## ۴. Consequences — پیامدهای تصمیم

**Positive:** کاهش سطح حمله و محدود کردن اثر نفوذ یک جزء.

**Negative / Trade-off:** هزینه مدیریت Policy، کلید و گواهی؛ احتمال مسدود شدن مقصد مجاز.

## ۵. Mitigation — کنترل ریسک

TLS، Secret Store، کنترل IP پس از DNS و در زمان اتصال، محدودیت حجم دانلود و Encoding خروجی؛ ثبت Audit بدون محتوای حساس. robots.txt جایگزین مجوز دسترسی نیست.

## ۶. Validation — اثبات تصمیم

SSRF به مقصد داخلی و Redirect غیرمجاز، XSS، Token نامعتبر و دسترسی نقش غیرمجاز باید رد شوند.

## ۷. Reconsideration — شرایط بازنگری

با افزودن منابع خصوصی یا شخصی‌سازی، مدل تهدید و Authorization مجدداً طراحی می‌شود.

## ۸. نمونه جمله‌سازی در آزمون

**بیان مسئله:** «Crawler محتوای غیرقابل اعتماد دریافت می‌کند و Admin API عملیات حساس دارد. خطر SSRF، XSS، تزریق و دسترسی غیرمجاز وجود دارد.»

**بیان تصمیم و دلیل:** «Defense in Depth با WAF، جداسازی شبکه، Egress کنترل‌شده، اعتبارسنجی مقصد و Redirect، OIDC/RBAC برای مدیران و دسترسی حداقلی سرویس‌ها انتخاب می‌شود. Search عمومی بدون Login است.»

**دفاع از Trade-off:** «در ازای مزایای این تصمیم (کاهش سطح حمله و محدود کردن اثر نفوذ یک جزء.) محدودیت‌های زیر را می‌پذیریم: هزینه مدیریت Policy، کلید و گواهی؛ احتمال مسدود شدن مقصد مجاز. برای کنترل آن، TLS، Secret Store، کنترل IP پس از DNS و در زمان اتصال، محدودیت حجم دانلود و Encoding خروجی؛ ثبت Audit بدون محتوای حساس. robots.txt جایگزین مجوز دسترسی نیست.»

**معیار دفاع از تصمیم:** «SSRF به مقصد داخلی و Redirect غیرمجاز، XSS، Token نامعتبر و دسترسی نقش غیرمجاز باید رد شوند.»

## منابع داخلی

- [Architecture Overview](../architecture/ArchitectureOverview.md)
- [Test Strategy](../testing/TestStrategy.md)
- [Risk Analysis](../risks/RiskAnalysis.md)
