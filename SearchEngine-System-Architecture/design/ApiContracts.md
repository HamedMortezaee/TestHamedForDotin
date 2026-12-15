# API Contracts

| API | Purpose |
|---|---|
| GET /api/search?q=...&lang=fa&pageSize=20 | جست‌وجو |
| GET /api/suggestions | پیشنهاد عبارت |
| POST /api/admin/crawl/seeds | ثبت Seed |
| POST /api/admin/crawl/pause | توقف خزیدن |
| POST /api/admin/crawl/resume | ادامه خزیدن |
| PUT /api/admin/domains/{id}/policy | تغییر سیاست |
| POST /api/admin/index/rebuild | بازسازی شاخص (202 + Job ID) |
| DELETE /api/admin/documents/{id} | حذف سند |
| GET /api/admin/jobs/{id} | وضعیت Job |
| GET /health/live و /health/ready | سلامت |

Search returns items, nextCursor, isPartial, isStale. Invalid input: 400; unauthorized: 401/403; rate limit: 429; unavailable: 503. Admin jobs return 202 + jobId.
