# ADR-006 — Consistency — مدل سازگاری و اتمی بودن

**Status:** Accepted (proposed design; not production-validated)

## ۱. Context — زمینه و مسئله

عملیات میان PostgreSQL، Kafka، Object Storage و OpenSearch در یک تراکنش محلی مشترک نیست. نسخه قدیمی ممکن است بعد از نسخه جدید برسد.

**Architecture Drivers:** NFR-04, NFR-07, NFR-08؛ [نیازمندی‌ها](../requirements/NonFunctionalRequirements.md).

## ۲. Alternatives — گزینه‌های قابل بررسی

| گزینه | مزیت | محدودیت |
|---|---|---|
| Distributed Transaction | سازگاری قوی در مشارکت‌کنندگان سازگار | عدم پشتیبانی یکسان و Coupling |
| Dual Write مستقیم | سادگی ظاهری | شکاف هنگام خرابی |
| Local ACID + Eventual | استقلال و بازیابی | تأخیر مشاهده تغییرات |

## ۳. Decision & Rationale — تصمیم و استدلال

Metadata و Outbox در یک تراکنش PostgreSQL ثبت می‌شوند؛ سایر مراحل با پردازش Idempotent و Version Check اتمیک در مقصد هماهنگ می‌شوند. حذف به صورت Tombstone نسخه‌دار نگهداری می‌شود.

## ۴. Consequences — پیامدهای تصمیم

**Positive:** جلوگیری از گم شدن رویداد ناشی از Dual Write و جلوگیری از بازنویسی نسخه جدید با قدیمی.

**Negative / Trade-off:** تأخیر شاخص و احتمال پیام تکراری؛ Outbox تضمین Exactly-once انتها به انتها نیست.

## ۵. Mitigation — کنترل ریسک

Lease و Fencing Token، شناسه پایدار سند، نسخه یکنواخت، Retry و Reconciliation؛ نگهداری Tombstone تا پایان پنجره Replay.

## ۶. Validation — اثبات تصمیم

نسخه ۱۲ را قبل از نسخه ۱۱ ارسال می‌کنیم؛ نسخه ۱۲ باید باقی بماند. Crash میان ثبت Metadata و انتشار پیام نیز شبیه‌سازی می‌شود.

## ۷. Reconsideration — شرایط بازنگری

اگر نیاز به Read-after-write فوری برای عملیات خاص باشد، مسیر اختصاصی با تضمین مناسب طراحی می‌شود.

## ۸. نمونه جمله‌سازی در آزمون

**بیان مسئله:** «عملیات میان PostgreSQL، Kafka، Object Storage و OpenSearch در یک تراکنش محلی مشترک نیست. نسخه قدیمی ممکن است بعد از نسخه جدید برسد.»

**بیان تصمیم و دلیل:** «Metadata و Outbox در یک تراکنش PostgreSQL ثبت می‌شوند؛ سایر مراحل با پردازش Idempotent و Version Check اتمیک در مقصد هماهنگ می‌شوند. حذف به صورت Tombstone نسخه‌دار نگهداری می‌شود.»

**دفاع از Trade-off:** «در ازای مزایای این تصمیم (جلوگیری از گم شدن رویداد ناشی از Dual Write و جلوگیری از بازنویسی نسخه جدید با قدیمی.) محدودیت‌های زیر را می‌پذیریم: تأخیر شاخص و احتمال پیام تکراری؛ Outbox تضمین Exactly-once انتها به انتها نیست. برای کنترل آن، Lease و Fencing Token، شناسه پایدار سند، نسخه یکنواخت، Retry و Reconciliation؛ نگهداری Tombstone تا پایان پنجره Replay.»

**معیار دفاع از تصمیم:** «نسخه ۱۲ را قبل از نسخه ۱۱ ارسال می‌کنیم؛ نسخه ۱۲ باید باقی بماند. Crash میان ثبت Metadata و انتشار پیام نیز شبیه‌سازی می‌شود.»

## منابع داخلی

- [Architecture Overview](../architecture/ArchitectureOverview.md)
- [Test Strategy](../testing/TestStrategy.md)
- [Risk Analysis](../risks/RiskAnalysis.md)
