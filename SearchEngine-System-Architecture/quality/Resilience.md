# Resilience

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
