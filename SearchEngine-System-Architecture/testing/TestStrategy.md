# Test Strategy & Traceability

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
