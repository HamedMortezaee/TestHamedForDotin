# Quality Attribute Scenarios

| Challenge | Architectural Response |
|---|---|
| Performance | Inverted Index، Cache-aside، Query limits، Cursor، Top-K |
| Scalability | Stateless API، Shards/Replicas، Consumer Groups، Bulk Indexing |
| Concurrency | Atomic Claim، Lease/Fencing، Distributed Domain Limit، Version Check |
| Atomicity | Metadata + Outbox در یک تراکنش محلی؛ Reconciliation بین مخازن |
| Consistency | Eventual consistency در Search؛ ACID در Metadata؛ Versioned writes |
| Robustness | ورودی محدود، Timeout، محدودیت اندازه HTML و حجم بازشده |
| Resilience | Circuit Breaker، Bulkhead، Backpressure، Retry محدود، DLQ |
| Security | SSRF Guard، Egress control، OIDC/RBAC/MFA، TLS، Least Privilege |
| Privacy | حذف Query خام از Log، TTL/Retention، کنترل Cache و حذف محتوا |
| Maintainability | مرز مسئولیت، Interface، قرارداد نسخه‌دار |
| Localization | Unicode، ی/ي و ک/ك، نیم‌فاصله، Analyzer فارسی/انگلیسی |
| Usability | RTL/LTR، Responsive UI، Keyboard، Screen Reader |
| Portability | Containers و پروتکل استاندارد؛ وابستگی زیرساخت مستند شود |
| Observability | TraceId، EventId، Latency، Error Rate، Lag و Freshness |

**Security detail:** مقصد URL و IP حل‌شده و همه Redirectها اعتبارسنجی شوند؛ Egress شبکه داخلی، loopback و metadata endpoint را مسدود کند. robots.txt مجوز دسترسی نیست. HTML خروجی Encode/Sanitize شود؛ Query DSL از ورودی کنترل‌نشده تولید نشود. نقش‌های مدیر، اپراتور، ناظر و Auditor مجزا باشند. حذف ضروری سند نباید به TTL عادی Cache وابسته باشد؛ suppression/invalidations و fail-closed برای نتایج مشکوک طراحی شود.

**Ranking:** BM25 برای retrieval، سپس reranking محدود با relevance، quality، freshness، authority و language match. وزن‌ها آزمایشی‌اند؛ NDCG@10، MRR و Recall@K برای ارزیابی. Cursor باید ترتیب پایدار و tie-breaker داشته باشد؛ PIT/search_after برای صفحات متوالی و محدودیت مدت PIT.

**Localization:** Analyzer جست‌وجو و شاخص‌گذاری سازگار باشند؛ تشخیص زبان و fallback برای متن ترکیبی.

| Requirement | Solution / ADR | Verification |
|---|---|---|
| FR-01, NFR-01/02 | OpenSearch + Cache (002/005) | 5000 QPS، P95، Cache Down Load Test |
| FR-02/03, NFR-04/07 | Kafka + Outbox (003/006) | Crash/Replay، Freshness، Duplicate Event |
| FR-04/07 | Dedup + Versioning (006/007/011) | Concurrent Claim، Late Event، Delete Replay |
| FR-05/06 | BM25 + Rerank (009) | NDCG، MRR، Recall، Suggestion Test |
| FR-08, NFR-06 | OIDC/RBAC و Egress (008) | SSRF، XSS، Forbidden، Log Audit |
| FR-09, NFR-10 | Analyzer و UI (012) | فارسی، RTL، Keyboard، Screen Reader |
| NFR-03/05/08 | Replicas و Recovery (001/010) | Node/AZ Failover، Chaos، Backup Restore |
| NFR-09/11 | مرز سرویس، قرارداد و Telemetry (001/004) | Deployment Test، Change Scenario، Alert Test |

هشدارها: P95 بالای 300ms، SLO burn rate، Kafka lag نسبت به بودجه Freshness، DLQ جدید، Outbox Age، Disk Usage، Index Failure. آستانه‌ها با Baseline عملیاتی تنظیم شوند. معیار کیفیت Ranking و حذف ضروری هنوز نیازمند هدف تجاری دقیق هستند.
