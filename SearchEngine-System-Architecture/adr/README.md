# راهنمای جمله‌سازی ADR برای آزمون

ADR باید یک تصمیم مشخص را در بستر نیازمندی واقعی توضیح دهد؛ نه تعریف یک ابزار. وضعیت Accepted در این پروژه صرفاً پذیرش در طرح تمرینی است.

| بخش | الگوی جمله |
|---|---|
| Context | با توجه به ...، سیستم با چالش ... مواجه است. |
| Drivers | این تصمیم باید نیازمندی ... را با معیار ... پوشش دهد. |
| Alternatives | گزینه A مزیت ... دارد، اما در این مقیاس محدودیت ... ایجاد می‌کند. |
| Decision | برای پاسخ به ...، گزینه ... را انتخاب می‌کنیم زیرا ... . |
| Trade-off | در مقابل بهبود ...، هزینه یا محدودیت ... را می‌پذیریم. |
| Mitigation | برای کاهش ریسک ...، از ... استفاده می‌کنیم. |
| Validation | صحت تصمیم با سناریوی ... و اندازه‌گیری ... ارزیابی می‌شود. |
| Reconsideration | اگر فرض ... تغییر کند، گزینه ... را دوباره بررسی می‌کنیم. |

## نمونه پاسخ فشرده

با توجه به تفاوت بار مسیر خواندن و پردازش صفحات، معماری Service-Based همراه EDA را انتخاب می‌کنیم تا هر مسیر مستقل مقیاس‌پذیر باشد. Modular Monolith ساده‌تر است، اما جداسازی عملیاتی کمتری دارد. در مقابل استقلال سرویس‌ها، پیچیدگی شبکه و سازگاری داده را می‌پذیریم و با Outbox، Idempotency و Observability آن را کنترل می‌کنیم. با توقف Crawler و آزمون بار Search، استقلال دو مسیر را ارزیابی می‌کنیم.

## نکته آزمون

از عبارت «این ابزار بهترین است» یا «امنیت و سرعت را تضمین می‌کند» بدون شواهد استفاده نکنید. معیار قابل اندازه‌گیری، دلیل رد گزینه رقیب، هزینه تصمیم و روش آزمون را بیان کنید. اگر زمان کم است، یک پاراگراف شامل Context، Decision، Rationale، Trade-off و Validation کافی‌تر از فهرست طولانی ابزارهاست.

## تصمیمات پروژه

- [ADR-001-ArchitectureStyle](ADR-001-ArchitectureStyle.md)
- [ADR-002-SearchStorage](ADR-002-SearchStorage.md)
- [ADR-003-AsyncProcessing](ADR-003-AsyncProcessing.md)
- [ADR-004-DataStorage](ADR-004-DataStorage.md)
- [ADR-005-Caching](ADR-005-Caching.md)
- [ADR-006-Consistency](ADR-006-Consistency.md)
- [ADR-007-Deduplication](ADR-007-Deduplication.md)
- [ADR-008-Security](ADR-008-Security.md)
- [ADR-009-Ranking](ADR-009-Ranking.md)
- [ADR-010-HighAvailability](ADR-010-HighAvailability.md)
- [ADR-011-IndexLifecycle](ADR-011-IndexLifecycle.md)
- [ADR-012-Localization](ADR-012-Localization.md)
- [ADR-013-Observability](ADR-013-Observability.md)
- [ADR-014-Privacy](ADR-014-Privacy.md)
- [ADR-015-Portability](ADR-015-Portability.md)
