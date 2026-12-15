# ADR-003 — AsyncProcessing — پردازش غیرهمزمان

**Status:** Accepted (proposed design; not production-validated)

## ۱. Context — زمینه و مسئله

دریافت و پردازش صفحات زمان متغیر دارد. اتصال مستقیم مراحل باعث می‌شود کندی یک مرحله به مراحل دیگر سرایت کند و بازیابی داده دشوار شود.

**Architecture Drivers:** NFR-04, NFR-05, NFR-07؛ [نیازمندی‌ها](../requirements/NonFunctionalRequirements.md).

## ۲. Alternatives — گزینه‌های قابل بررسی

| گزینه | مزیت | محدودیت |
|---|---|---|
| HTTP synchronous | قرارداد ساده | وابستگی زمانی و زنجیره خطا |
| DB Queue | استفاده از زیرساخت موجود | رقابت با Metadata |
| RabbitMQ | مناسب صف کار | Replay تاریخی نیازمند طراحی تکمیلی |
| Kafka | نگهداری رویداد و Replay | پیچیدگی Partition و عملیات |

## ۳. Decision & Rationale — تصمیم و استدلال

Kafka برای انتقال رویدادهای CrawlRequested، PageFetched و DocumentProcessed انتخاب می‌شود. کلید Partition شناسه ثابت سند یا URL است. تحویل At-least-once پذیرفته می‌شود و مصرف‌کننده باید تکرار را مدیریت کند.

## ۴. Consequences — پیامدهای تصمیم

**Positive:** جداسازی زمانی، کنترل Backpressure، مقیاس‌دهی Worker و بازپردازش.

**Negative / Trade-off:** تأخیر، تکرار پیام، ترتیب محدود به Partition و هزینه نگهداری Broker.

## ۵. Mitigation — کنترل ریسک

Outbox تراکنشی، Acknowledgment پس از ثبت پایدار نتیجه، Retry محدود، DLQ و کنترل نسخه. مدت Retention متناسب با پنجره بازیابی تعیین می‌شود.

## ۶. Validation — اثبات تصمیم

Worker را پس از ثبت نتیجه و قبل از Commit Offset متوقف می‌کنیم؛ Replay نباید نتیجه تکراری یا قدیمی ایجاد کند.

## ۷. Reconsideration — شرایط بازنگری

اگر Replay لازم نباشد و بار کم باشد، صف ساده‌تر می‌تواند مناسب‌تر باشد.

## ۸. نمونه جمله‌سازی در آزمون

**بیان مسئله:** «دریافت و پردازش صفحات زمان متغیر دارد. اتصال مستقیم مراحل باعث می‌شود کندی یک مرحله به مراحل دیگر سرایت کند و بازیابی داده دشوار شود.»

**بیان تصمیم و دلیل:** «Kafka برای انتقال رویدادهای CrawlRequested، PageFetched و DocumentProcessed انتخاب می‌شود. کلید Partition شناسه ثابت سند یا URL است. تحویل At-least-once پذیرفته می‌شود و مصرف‌کننده باید تکرار را مدیریت کند.»

**دفاع از Trade-off:** «در ازای مزایای این تصمیم (جداسازی زمانی، کنترل Backpressure، مقیاس‌دهی Worker و بازپردازش.) محدودیت‌های زیر را می‌پذیریم: تأخیر، تکرار پیام، ترتیب محدود به Partition و هزینه نگهداری Broker. برای کنترل آن، Outbox تراکنشی، Acknowledgment پس از ثبت پایدار نتیجه، Retry محدود، DLQ و کنترل نسخه. مدت Retention متناسب با پنجره بازیابی تعیین می‌شود.»

**معیار دفاع از تصمیم:** «Worker را پس از ثبت نتیجه و قبل از Commit Offset متوقف می‌کنیم؛ Replay نباید نتیجه تکراری یا قدیمی ایجاد کند.»

## منابع داخلی

- [Architecture Overview](../architecture/ArchitectureOverview.md)
- [Test Strategy](../testing/TestStrategy.md)
- [Risk Analysis](../risks/RiskAnalysis.md)
