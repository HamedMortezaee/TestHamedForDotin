# ADR-004 — Processing — پردازش غیرهمزمان

**Status:** Accepted (exercise) — تصمیم پیشنهادی در طراحی فرضی، نه تصمیم اعتبارسنجی‌شده در Production.

[فهرست تصمیمات](README.md) · [مستند اصلی](../README.md#7-adr)

## ۱. Context — زمینه و مسئله

تبدیل ویدئو به چند کیفیت ممکن است طولانی و پرهزینه باشد. نگه داشتن درخواست HTTP تا پایان FFmpeg باعث Timeout و مصرف منابع می‌شود. قطع Worker یا دریافت چندباره پیام نیز نباید موجب گم شدن Job یا انتشار نتیجه نامعتبر شود.

## ۲. Decision Drivers — عوامل تصمیم‌گیری

Responsiveness، Durability، Robustness، Scalability و Idempotency.

## ۳. Considered Alternatives — تحلیل گزینه‌ها

| گزینه | مزایا | معایب و محدودیت‌ها |
|---|---|---|
| Synchronous HTTP | مسیر اجرا و نتیجه ساده | Timeout و وابستگی مستقیم کاربر به عملیات سنگین |
| In-process Background Task | شروع سریع و زیرساخت کم | در صورت توقف Process، Job بدون ثبت پایدار ممکن است از دست برود |
| Durable Broker + Worker | جداسازی بار و امکان بازیابی | نیاز به Broker، مدیریت وضعیت و پردازش تکراری |

## ۴. Decision — تصمیم نهایی

ثبت وضعیت و Outbox در Video Service، انتشار UploadCompleted در Kafka، و پردازش توسط Worker مستقل با FFmpeg و Job Database؛ بازگشت 202 پس از پذیرش پایدار.

## ۵. Decision Rationale — دلیل انتخاب و رد گزینه‌ها

کاربر لازم نیست تا پایان تبدیل منتظر درخواست باز بماند. Worker با Queue Lag و عمر Job مقیاس می‌گیرد. Kafka با نیاز بازپخش و مصرف چندگانه رویداد سازگار است؛ برای صف ساده‌تر RabbitMQ یا صف مدیریت‌شده نیز قابل بررسی است.

## ۶. Consequences — پیامدهای تصمیم

### Positive Consequences

پاسخ سریع API، بازیابی Job، جداسازی CPU/GPU و امکان افزودن کیفیت جدید.

### Negative Consequences & Trade-offs

تأخیر بین پذیرش و انتشار، نیاز به نمایش وضعیت، هزینه ذخیره Job و مدیریت پیام‌های تکراری.

## ۷. Risks & Mitigation — ریسک و راهکار کاهش آن

| ریسک | راهکار پیشنهادی |
|---|---|
| Worker متوقف شود | Lease قابل تمدید و fencing token؛ نتیجه فقط از مالک معتبر Job پذیرفته شود |
| فایل مخرب یا خراب | Validation و اجرای ایزوله FFmpeg با محدودیت منابع؛ عدم Retry خطای دائمی |
| تراکم صف | Backpressure، محدودیت Upload، Autoscaling و Alert عمر Job |

## ۸. Validation Strategy — اعتبارسنجی

معیارهای زیر اهداف پیشنهادی‌اند؛ تست اجرایی انجام نشده است.

| سناریوی تست | معیار پذیرش |
|---|---|
| Crash | Job پس از انقضای Lease بازیابی شود و تنها نتیجه معتبر اعمال شود |
| Duplicate | دو پیام یکسان اثر تجاری دوم ایجاد نکنند |
| Permanent failure | فایل خراب بدون Crash و بدون Retry بی‌پایان به Failed منتقل شود |

## ۹. Related C4 Views & ADRs — ارتباط با معماری

- [04-TranscodingWorker-Component](../diagrams/04-TranscodingWorker-Component.svg)
- [08-Upload-Dynamic](../diagrams/08-Upload-Dynamic.svg)
- [10-ProcessingFailure](../diagrams/10-ProcessingFailure.svg)

- [ADR-002 — Media Storage — ذخیره‌سازی فایل](ADR-002-Media-Storage.md)
- [ADR-005 — Streaming — HLS و Adaptive Bitrate](ADR-005-Streaming.md)
- [ADR-008 — Reliability — Outbox و Idempotency](ADR-008-Reliability.md)
- [ADR-009 — Availability — دسترس‌پذیری و بازیابی بحران](ADR-009-Availability.md)
- [ADR-012 — Observability — مشاهده‌پذیری](ADR-012-Observability.md)
- [ADR-014 — Upload — بارگذاری مستقیم و قابل ادامه](ADR-014-Upload.md)

## ۱۰. Review Triggers — شرایط بازنگری تصمیم

اگر نیاز بازپخش رویداد وجود نداشته باشد یا هزینه Kafka نامتناسب شود، Broker ساده‌تر مقایسه گردد.

## ۱۱. Exam Writing — نمونه جمله‌سازی در آزمون

> چون زمان پردازش قابل پیش‌بینی نیست، پذیرش درخواست را از تکمیل عملیات جدا می‌کنیم؛ در نتیجه پاسخ سریع‌تر می‌شود اما مدیریت وضعیت و بازیابی Job ضروری خواهد بود.

**نمونه بیان شفاهی دلیل تصمیم:** کاربر لازم نیست تا پایان تبدیل منتظر درخواست باز بماند. Worker با Queue Lag و عمر Job مقیاس می‌گیرد. Kafka با نیاز بازپخش و مصرف چندگانه رویداد سازگار است؛ برای صف ساده‌تر RabbitMQ یا صف مدیریت‌شده نیز قابل بررسی است.

**نمونه بیان هزینه پذیرفته‌شده:** تأخیر بین پذیرش و انتشار، نیاز به نمایش وضعیت، هزینه ذخیره Job و مدیریت پیام‌های تکراری.

**نمونه دفاع از تصمیم با تست:** درستی تصمیم را با سناریوی «Crash» بررسی می‌کنیم؛ معیار پذیرش این است که Job پس از انقضای Lease بازیابی شود و تنها نتیجه معتبر اعمال شود.
