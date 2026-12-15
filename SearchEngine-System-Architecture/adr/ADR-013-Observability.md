# ADR-013 — Observability — مشاهده‌پذیری

**Status:** Accepted (proposed design; not production-validated)

## ۱. Context — زمینه و مسئله

در سیستم توزیع‌شده خطای یک درخواست ممکن است در Gateway، Search API، Broker یا مخزن داده رخ دهد. لاگ محلی برای تشخیص علت و اندازه‌گیری SLO کافی نیست.

**Architecture Drivers:** NFR-11, NFR-01, NFR-07؛ [نیازمندی‌ها](../requirements/NonFunctionalRequirements.md).

## ۲. Alternatives — گزینه‌های قابل بررسی

| گزینه | مزیت | محدودیت |
|---|---|---|
| Local logs | پیاده‌سازی ساده | همبستگی دشوار |
| Central logs | جست‌وجوی خطا | عدم دید کافی از مسیر درخواست |
| Metrics + Logs + Traces | دید چندبعدی | هزینه Telemetry |

## ۳. Decision & Rationale — تصمیم و استدلال

OpenTelemetry برای Trace و Metric و همبستگی Log با TraceId و CorrelationId انتخاب می‌شود؛ Prometheus/Grafana برای پایش و هشدار SLO استفاده می‌شوند.

## ۴. Consequences — پیامدهای تصمیم

**Positive:** تشخیص Bottleneck، Consumer Lag و خطای زنجیره‌ای و اندازه‌گیری تازگی شاخص.

**Negative / Trade-off:** هزینه ذخیره و پردازش Telemetry و خطر داده حساس یا Cardinality زیاد.

## ۵. Mitigation — کنترل ریسک

Sampling کنترل‌شده، Redaction، محدودیت Labelها و هشدار نرخ مصرف Error Budget؛ خرابی Collector نباید مسیر Search را مسدود کند.

## ۶. Validation — اثبات تصمیم

Timeout شاخص و Lag مصنوعی ایجاد می‌کنیم؛ هشدار و Trace باید علت و مرحله خطا را قابل شناسایی کنند.

## ۷. Reconsideration — شرایط بازنگری

اگر هزینه Telemetry بالا رود، Sampling و Retention اصلاح می‌شوند بدون حذف شاخص‌های ضروری SLO.

## ۸. نمونه جمله‌سازی در آزمون

**بیان مسئله:** «در سیستم توزیع‌شده خطای یک درخواست ممکن است در Gateway، Search API، Broker یا مخزن داده رخ دهد. لاگ محلی برای تشخیص علت و اندازه‌گیری SLO کافی نیست.»

**بیان تصمیم و دلیل:** «OpenTelemetry برای Trace و Metric و همبستگی Log با TraceId و CorrelationId انتخاب می‌شود؛ Prometheus/Grafana برای پایش و هشدار SLO استفاده می‌شوند.»

**دفاع از Trade-off:** «در ازای مزایای این تصمیم (تشخیص Bottleneck، Consumer Lag و خطای زنجیره‌ای و اندازه‌گیری تازگی شاخص.) محدودیت‌های زیر را می‌پذیریم: هزینه ذخیره و پردازش Telemetry و خطر داده حساس یا Cardinality زیاد. برای کنترل آن، Sampling کنترل‌شده، Redaction، محدودیت Labelها و هشدار نرخ مصرف Error Budget؛ خرابی Collector نباید مسیر Search را مسدود کند.»

**معیار دفاع از تصمیم:** «Timeout شاخص و Lag مصنوعی ایجاد می‌کنیم؛ هشدار و Trace باید علت و مرحله خطا را قابل شناسایی کنند.»

## منابع داخلی

- [Architecture Overview](../architecture/ArchitectureOverview.md)
- [Test Strategy](../testing/TestStrategy.md)
- [Risk Analysis](../risks/RiskAnalysis.md)
