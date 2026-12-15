# Search Engine — System Architecture (C4 & ADR)

مستند پیشنهادی آزمون طراحی موتور جست‌وجوی عمومی وب؛ فرضیات ظرفیت و اهداف کیفی نیازمند اعتبارسنجی هستند.

Service-Based + Event-Driven + Pipes and Filters؛ جداسازی Read Path و Write Path (رویکرد CQRS در سطح معماری).

- **Read:** User → UI → Gateway → Search API → Redis / OpenSearch.
- **Write:** Scheduler → Kafka → Crawler → Kafka → Processor → Kafka → Indexer → OpenSearch.
- PostgreSQL مرجع سیاست‌ها، URL Frontier و نسخه سند؛ Object Storage مرجع محتوای خام و پردازش‌شده؛ Index و Cache مشتق‌شده و قابل بازسازی.
- ASP.NET Core / C# برای API و Worker، React برای UI، YARP برای Gateway، Kafka برای رویداد، OpenSearch برای Full-text Search، Redis برای Cache، PostgreSQL برای Metadata، S3-compatible برای فایل‌ها.

## Document map

### requirements
- [CapacityEstimation](requirements/CapacityEstimation.md)
- [FunctionalRequirements](requirements/FunctionalRequirements.md)
- [NonFunctionalRequirements](requirements/NonFunctionalRequirements.md)
- [Scope](requirements/Scope.md)

### architecture
- [ArchitectureOverview](architecture/ArchitectureOverview.md)

### adr
- [راهنمای جمله‌سازی و نگارش ADR در آزمون](adr/README.md)
- [ADR-001-ArchitectureStyle](adr/ADR-001-ArchitectureStyle.md)
- [ADR-002-SearchStorage](adr/ADR-002-SearchStorage.md)
- [ADR-003-AsyncProcessing](adr/ADR-003-AsyncProcessing.md)
- [ADR-004-DataStorage](adr/ADR-004-DataStorage.md)
- [ADR-005-Caching](adr/ADR-005-Caching.md)
- [ADR-006-Consistency](adr/ADR-006-Consistency.md)
- [ADR-007-Deduplication](adr/ADR-007-Deduplication.md)
- [ADR-008-Security](adr/ADR-008-Security.md)
- [ADR-009-Ranking](adr/ADR-009-Ranking.md)
- [ADR-010-HighAvailability](adr/ADR-010-HighAvailability.md)
- [ADR-011-IndexLifecycle](adr/ADR-011-IndexLifecycle.md)
- [ADR-012-Localization](adr/ADR-012-Localization.md)
- [ADR-013-Observability](adr/ADR-013-Observability.md)
- [ADR-014-Privacy](adr/ADR-014-Privacy.md)
- [ADR-015-Portability](adr/ADR-015-Portability.md)

### design
- [ApiContracts](design/ApiContracts.md)
- [DataOwnership](design/DataOwnership.md)
- [EventContracts](design/EventContracts.md)

### quality
- [DisasterRecovery](quality/DisasterRecovery.md)
- [Observability](quality/Observability.md)
- [Privacy](quality/Privacy.md)
- [QualityAttributeScenarios](quality/QualityAttributeScenarios.md)
- [Resilience](quality/Resilience.md)
- [Security](quality/Security.md)

### risks
- [RiskAnalysis](risks/RiskAnalysis.md)

### testing
- [ExamChecklist](testing/ExamChecklist.md)
- [TestStrategy](testing/TestStrategy.md)

[C4 sources and image gallery](architecture/c4/README.md)

![C1](architecture/c4/images/01-C1-Context.png)

## Validation status
تصاویر هشت دیاگرام C4 از Graphviz هستند؛ منابع PlantUML اجرا نشده‌اند. طراحی و اهداف کارایی، امنیت و بازیابی در محیط واقعی آزموده نشده‌اند. ADRهای ۱۳ تا ۱۵ برای تفکیک بهتر موضوعات اضافه شده‌اند.

## منابع مرجع

- [C4 Model](https://c4model.com/)
- [C4-PlantUML](https://github.com/plantuml-stdlib/C4-PlantUML)
- [Robots Exclusion Protocol (RFC 9309)](https://www.rfc-editor.org/rfc/rfc9309)
- [OpenSearch documentation](https://docs.opensearch.org/)
