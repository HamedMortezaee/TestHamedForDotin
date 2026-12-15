# ADR-010 — HighAvailability — دسترس‌پذیری بالا

**Status:** Accepted (proposed design; not production-validated)

## ۱. Context — زمینه و مسئله

خرابی یک Instance یا AZ نباید کل Search را متوقف کند. هدف فرضی Availability برابر ۹۹٫۹۹٪ است؛ وابستگی‌های مسیر پاسخ نیز باید تحمل خرابی داشته باشند.

**Architecture Drivers:** NFR-03, NFR-05, NFR-08؛ [نیازمندی‌ها](../requirements/NonFunctionalRequirements.md).

## ۲. Alternatives — گزینه‌های قابل بررسی

| گزینه | مزیت | محدودیت |
|---|---|---|
| Single node | ارزان | نقطه شکست واحد |
| Active-Passive | Failover ساده‌تر | زمان انتقال و ظرفیت بلااستفاده |
| Multi-AZ active API | استفاده از ظرفیت فعال و تحمل خرابی | هزینه و پیچیدگی |

## ۳. Decision & Rationale — تصمیم و استدلال

APIها چند Replica فعال در AZهای مختلف دارند؛ OpenSearch Replica و quorum مناسب، PostgreSQL failover و Redis HA استفاده می‌شوند. مسیر Crawling از Search جدا می‌ماند.

## ۴. Consequences — پیامدهای تصمیم

**Positive:** تحمل خرابی معمول Node و استقرار با توقف کمتر.

**Negative / Trade-off:** هزینه ظرفیت رزرو و احتمال خرابی مشترک منطقه‌ای؛ Replica جای Backup نیست.

## ۵. Mitigation — کنترل ریسک

Health Check، توزیع Replica بین AZها، ظرفیت N-1 و آزمون Failover؛ DR منطقه‌ای مستقل طراحی می‌شود. RTO پانزده دقیقه با بودجه ماهانه ۴٫۳۲ دقیقه در همان SLO سازگار نیست و نیاز به تصمیم مالک محصول دارد.

## ۶. Validation — اثبات تصمیم

خرابی Pod، Node و AZ را شبیه‌سازی و نرخ موفقیت انتها به انتها و زمان بازیابی را ثبت می‌کنیم.

## ۷. Reconsideration — شرایط بازنگری

اگر SLO منطقه‌ای الزام قطعی باشد، Multi-region failover سریع‌تر یا بازتعریف هدف لازم است.

## ۸. نمونه جمله‌سازی در آزمون

**بیان مسئله:** «خرابی یک Instance یا AZ نباید کل Search را متوقف کند. هدف فرضی Availability برابر ۹۹٫۹۹٪ است؛ وابستگی‌های مسیر پاسخ نیز باید تحمل خرابی داشته باشند.»

**بیان تصمیم و دلیل:** «APIها چند Replica فعال در AZهای مختلف دارند؛ OpenSearch Replica و quorum مناسب، PostgreSQL failover و Redis HA استفاده می‌شوند. مسیر Crawling از Search جدا می‌ماند.»

**دفاع از Trade-off:** «در ازای مزایای این تصمیم (تحمل خرابی معمول Node و استقرار با توقف کمتر.) محدودیت‌های زیر را می‌پذیریم: هزینه ظرفیت رزرو و احتمال خرابی مشترک منطقه‌ای؛ Replica جای Backup نیست. برای کنترل آن، Health Check، توزیع Replica بین AZها، ظرفیت N-1 و آزمون Failover؛ DR منطقه‌ای مستقل طراحی می‌شود. RTO پانزده دقیقه با بودجه ماهانه ۴٫۳۲ دقیقه در همان SLO سازگار نیست و نیاز به تصمیم مالک محصول دارد.»

**معیار دفاع از تصمیم:** «خرابی Pod، Node و AZ را شبیه‌سازی و نرخ موفقیت انتها به انتها و زمان بازیابی را ثبت می‌کنیم.»

## منابع داخلی

- [Architecture Overview](../architecture/ArchitectureOverview.md)
- [Test Strategy](../testing/TestStrategy.md)
- [Risk Analysis](../risks/RiskAnalysis.md)
