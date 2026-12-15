# ADR-001 — ArchitectureStyle — سبک معماری

**Status:** Accepted (proposed design; not production-validated)

## ۱. Context — زمینه و مسئله

مسیر Search باید در زمان کوتاه پاسخ دهد، اما Crawling و Indexing کارهای طولانی و وابسته به وب خارجی هستند. با ۵۰۰۰ QPS و ۱۰ میلیون پردازش روزانه، افزایش بار یکی نباید منابع دیگری را اشغال کند.

**Architecture Drivers:** NFR-01, NFR-02, NFR-05, NFR-09؛ [نیازمندی‌ها](../requirements/NonFunctionalRequirements.md).

## ۲. Alternatives — گزینه‌های قابل بررسی

| گزینه | مزیت | محدودیت |
|---|---|---|
| Monolith | استقرار و تراکنش ساده | مقیاس‌دهی همه اجزا با هم |
| Modular Monolith | مرزبندی کد با عملیات ساده | جداسازی خرابی و ظرفیت محدودتر |
| Service-Based + EDA | استقلال مسیرها و پردازش غیرهمزمان | هزینه شبکه و عملیات توزیع‌شده |

## ۳. Decision & Rationale — تصمیم و استدلال

Service-Based Architecture همراه Event-Driven Architecture انتخاب می‌شود. Search API مستقل از Scheduler و Workerها اجرا می‌شود و مراحل تولید شاخص با Kafka ارتباط دارند. تفکیک به دلیل تفاوت بار و نیاز به جداسازی خرابی است، نه صرفاً محبوبیت Microservices.

## ۴. Consequences — پیامدهای تصمیم

**Positive:** افزایش مستقل ظرفیت Search و Workerها؛ امکان تغییر Ranking بدون توقف Crawling.

**Negative / Trade-off:** مدیریت قراردادها، شبکه و استقرار دشوارتر می‌شود. شکست جزئی ممکن است رخ دهد.

## ۵. Mitigation — کنترل ریسک

مرز سرویس‌ها را بر اساس مسئولیت نگه می‌داریم؛ Timeout، Outbox، Telemetry و نسخه‌بندی قراردادها اعمال می‌شوند.

## ۶. Validation — اثبات تصمیم

Crawler را متوقف کرده و تحت بار هدف، پاسخ Search را اندازه می‌گیریم؛ تغییر مستقل Ranking را نیز آزمایش می‌کنیم.

## ۷. Reconsideration — شرایط بازنگری

اگر حجم داده و بار به‌طور چشمگیر کمتر شود یا تیم توان عملیات توزیع‌شده نداشته باشد، Modular Monolith دوباره ارزیابی می‌شود.

## ۸. نمونه جمله‌سازی در آزمون

**بیان مسئله:** «مسیر Search باید در زمان کوتاه پاسخ دهد، اما Crawling و Indexing کارهای طولانی و وابسته به وب خارجی هستند. با ۵۰۰۰ QPS و ۱۰ میلیون پردازش روزانه، افزایش بار یکی نباید منابع دیگری را اشغال کند.»

**بیان تصمیم و دلیل:** «Service-Based Architecture همراه Event-Driven Architecture انتخاب می‌شود. Search API مستقل از Scheduler و Workerها اجرا می‌شود و مراحل تولید شاخص با Kafka ارتباط دارند. تفکیک به دلیل تفاوت بار و نیاز به جداسازی خرابی است، نه صرفاً محبوبیت Microservices.»

**دفاع از Trade-off:** «در ازای مزایای این تصمیم (افزایش مستقل ظرفیت Search و Workerها؛ امکان تغییر Ranking بدون توقف Crawling.) محدودیت‌های زیر را می‌پذیریم: مدیریت قراردادها، شبکه و استقرار دشوارتر می‌شود. شکست جزئی ممکن است رخ دهد. برای کنترل آن، مرز سرویس‌ها را بر اساس مسئولیت نگه می‌داریم؛ Timeout، Outbox، Telemetry و نسخه‌بندی قراردادها اعمال می‌شوند.»

**معیار دفاع از تصمیم:** «Crawler را متوقف کرده و تحت بار هدف، پاسخ Search را اندازه می‌گیریم؛ تغییر مستقل Ranking را نیز آزمایش می‌کنیم.»

## منابع داخلی

- [Architecture Overview](../architecture/ArchitectureOverview.md)
- [Test Strategy](../testing/TestStrategy.md)
- [Risk Analysis](../risks/RiskAnalysis.md)
