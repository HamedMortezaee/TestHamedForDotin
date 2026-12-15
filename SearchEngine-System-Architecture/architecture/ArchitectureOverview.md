# Architecture Overview

Service-Based + Event-Driven + Pipes and Filters؛ جداسازی Read Path و Write Path (رویکرد CQRS در سطح معماری).

- **Read:** User → UI → Gateway → Search API → Redis / OpenSearch.
- **Write:** Scheduler → Kafka → Crawler → Kafka → Processor → Kafka → Indexer → OpenSearch.
- PostgreSQL مرجع سیاست‌ها، URL Frontier و نسخه سند؛ Object Storage مرجع محتوای خام و پردازش‌شده؛ Index و Cache مشتق‌شده و قابل بازسازی.
- ASP.NET Core / C# برای API و Worker، React برای UI، YARP برای Gateway، Kafka برای رویداد، OpenSearch برای Full-text Search، Redis برای Cache، PostgreSQL برای Metadata، S3-compatible برای فایل‌ها.

### C1 — System Context

![C1 System Context](c4/images/01-C1-Context.png)

مرز سیستم و ارتباط کاربران و سیستم‌های خارجی. تکنولوژی داخلی در این سطح نمایش داده نمی‌شود.

### C2 — Container

![C2 Container](c4/images/02-C2-Containers.png)

| Container | Responsibility |
|---|---|
| Search UI / Admin Portal | رابط جست‌وجو و مدیریت |
| API Gateway | Routing, Rate Limiting |
| Search API | اعتبارسنجی، بازیابی، رتبه‌بندی و پاسخ |
| Admin API | سیاست‌ها، مجوزها، حذف و عملیات Reindex |
| Crawler Scheduler | Claim اتمیک و زمان‌بندی URL |
| Crawler Worker | دریافت امن و محدود صفحات |
| Content Processor | استخراج، نرمال‌سازی، تشخیص زبان و تکرار |
| Indexing Worker | Upsert نسخه‌دار، حذف، Reindex |
| Kafka | انتقال و Replay رویداد |
| PostgreSQL | Metadata، Frontier، Outbox |
| Object Storage | محتوای خام و پردازش‌شده |
| OpenSearch | Inverted Index و Ranking اولیه |
| Redis | Cache کوتاه‌مدت |

### C3 — Component

#### Search API
![Search API](c4/images/03-C3-SearchAPI.png)

اعتبارسنجی، Query Normalization، Cache-aside، Candidate Retrieval، Top-K Reranking و DTO Mapping.

#### Crawler Worker
![Crawler](c4/images/04-C3-Crawler.png)

URL Guard، robots.txt، محدودیت دامنه، دریافت امن، ذخیره محتوا و ثبت State/Outbox.

#### Content Processor
![Processor](c4/images/05-C3-Processor.png)

Parsing، استخراج، نرمال‌سازی، تشخیص زبان، Deduplication، کشف لینک و بررسی noindex.

#### Indexing Worker
![Indexer](c4/images/06-C3-Indexer.png)

Version Guard، Document Builder، Bulk Writer، Tombstone، Lifecycle و Retry/DLQ.

### C4 — Code

![Search Orchestrator](c4/images/07-C4-SearchOrchestrator.png)

![Crawl Coordinator](c4/images/08-C4-CrawlCoordinator.png)

Dependency Inversion: منطق اصلی به Interface وابسته است، نه پیاده‌سازی Redis/OpenSearch/PostgreSQL. نمودارهای کد نمای خلاصه وابستگی کلاس‌ها و Interfaceها هستند، نه UML کامل تمام DTOها.

## Runtime

### Search

1. Gateway محدودیت درخواست را کنترل می‌کند؛ API عبارت، فیلتر و Cursor را اعتبارسنجی می‌کند.
2. Query نرمال می‌شود و Cache بررسی می‌شود؛ در Miss یا خرابی Cache، OpenSearch با Deadline فراخوانی می‌شود.
3. Top-K نتایج رتبه‌بندی و به DTO امن تبدیل می‌شوند؛ Cache با TTL کوتاه به‌روزرسانی می‌شود.
4. در خرابی Index، فقط fallback مجاز و غیرحذف‌شده با نشان stale برگردد؛ در غیر این صورت 503.

### Crawling / Indexing

1. Scheduler در تراکنش URL را Claim و Outbox را ثبت می‌کند؛ Publisher رویداد CrawlRequested را منتشر می‌کند.
2. Crawler مقصد و robots.txt را بررسی کرده، مجوز دامنه می‌گیرد و محتوای محدود را دریافت می‌کند.
3. فایل نسخه‌دار ذخیره می‌شود؛ State و Outbox در یک تراکنش ثبت می‌شوند؛ پیام پس از ثبت پایدار تأیید می‌شود.
4. Processor متن و لینک‌ها را استخراج، زبان و تکرار را بررسی و DocumentProcessed را منتشر می‌کند. در صورت noindex یا حذف، رویداد Removal منتشر می‌شود.
5. Indexer به صورت Bulk و نسخه‌دار می‌نویسد؛ نتایج تک‌تک آیتم‌ها بررسی می‌شوند؛ Offset فقط پس از موفقیت یا انتقال پایدار به Retry/DLQ ثبت می‌شود.

### Recovery

- پیام تکراری: Idempotent Consumer و شناسه ثابت سند.
- پیام قدیمی: نسخه اتمیک در خود Index؛ Tombstone نسخه‌دار مانع احیای سند حذف‌شده می‌شود.
- خرابی بعد از ذخیره فایل و قبل از Commit: پاک‌سازی فایل بدون مرجع با دوره امن.
- خرابی بین Commit و Publish: Outbox Relay دوباره تلاش می‌کند.
- خطاهای موقت: Retry محدود با Backoff/Jitter؛ خطای دائمی: DLQ و بررسی اپراتور.

## Deployment

- WAF/LB و Gateway افزونه، Search API و Workerهای متعدد در Kubernetes Multi-AZ؛ Node Pool جدا برای serving و processing.
- OpenSearch replica، Kafka replicated partitions، PostgreSQL HA، Redis HA و Object Storage افزونه؛ Backup خارج Failure Domain اصلی.
- HPA برای API بر اساس بار و Latency؛ Worker بر اساس Lag و ظرفیت مخازن.
- Rolling/Canary deployment، migration سازگار با نسخه قبل، Snapshot و PITR؛ تمرین بازیابی.

| Failure | Expected Behavior |
|---|---|
| Redis | Bypass با محدودیت بار؛ Load shedding در اشباع |
| Crawler / Processor / Indexer | Search با آخرین شاخص معتبر ادامه یابد؛ Lag مانیتور شود |
| Kafka | Outbox باقی بماند؛ پذیرش کار جدید متناسب با ظرفیت |
| PostgreSQL | توقف کنترل‌شده write path؛ Search مستقل |
| OpenSearch Node | Replica سالم؛ کنترل partial results |
| Entire Index Cluster | fallback امن یا 503؛ Failover/Restore |
| Object Storage | Retry محدود؛ پیام تا ثبت پایدار از دست نرود |
| Poison Message | DLQ، هشدار، Replay کنترل‌شده |
