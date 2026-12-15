# Data Ownership

| Entity | Key / Important Fields |
|---|---|
| domains | id, host unique, robots_policy, policy_expiry, crawl_enabled |
| url_frontier | id, domain_id, url_hash unique, priority, next_crawl_at, lease_token, lease_until, version |
| documents | id, url_id unique, current_version, indexed_version, language, is_deleted |
| document_versions | document_id + version, raw_key, processed_key, content_hash |
| outbox_events | event_id, aggregate_id, event_type, payload, published_at |

- Claim با تراکنش و `FOR UPDATE SKIP LOCKED`، Lease و Fencing Token؛ تکمیل فقط با Token معتبر.
- Inverted Index: term → posting list؛ مثال security → D1,D3 و architecture → D2,D3، نتیجه AND برابر D3.
- Index document: documentId, url, title, content, language, version, qualityScore, isDeleted, fetchedAt.
- Event envelope: eventId, eventType, schemaVersion, documentId, documentVersion, correlationId, occurredAt, objectKey.
- Kafka partition key بر اساس شناسه ثابت سند/URL؛ ترتیب فقط در همان Partition تضمین می‌شود. پردازش At-least-once و Idempotent است.



PostgreSQL is authoritative for metadata and policy; object storage for versioned content. Index and cache are derived. Shared metadata schema requires explicit write ownership: Scheduler owns leases; Crawler fetch state; Processor content versions; Indexer indexed version; Admin policy.
