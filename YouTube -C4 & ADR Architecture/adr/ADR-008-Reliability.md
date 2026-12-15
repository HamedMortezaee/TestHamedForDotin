# ADR-008 — Reliability — Outbox و Idempotency

**Status:** Accepted (exercise) — تصمیم پیشنهادی در طراحی فرضی، نه تصمیم اعتبارسنجی‌شده در Production.

[فهرست تصمیمات](README.md) · [مستند اصلی](../README.md#7-adr)

## ۱. Context — زمینه و مسئله

اگر Video در Database منتشر شود ولی ارسال Kafka شکست بخورد، Search از تغییر مطلع نمی‌شود. اگر Publisher پس از ارسال و قبل از ثبت موفقیت متوقف شود، رویداد دوباره ارسال خواهد شد. بنابراین هم گم شدن رویداد و هم تکرار آن باید پوشش داده شود.

## ۲. Decision Drivers — عوامل تصمیم‌گیری

Atomicity محلی، Durability، Eventual Consistency، Idempotency و Recovery.

## ۳. Considered Alternatives — تحلیل گزینه‌ها

| گزینه | مزایا | معایب و محدودیت‌ها |
|---|---|---|
| Save then Publish | پیاده‌سازی ساده | شکاف خرابی بین دو عملیات مستقل |
| Distributed Transaction | هدف هماهنگی قوی | پشتیبانی محدود بین SQL و Broker و هزینه هماهنگی |
| Transactional Outbox + Inbox | اتمی بودن تغییر داده و ثبت رویداد در SQL | تأخیر انتشار و نیاز به پاک‌سازی و Deduplication |

## ۴. Decision — تصمیم نهایی

تغییر Aggregate و Outbox در یک تراکنش SQL؛ Publisher پس از Commit ارسال کند؛ Consumer شناسه پیام و اثر تجاری را در تراکنش محلی ثبت کند و سپس Ack بدهد.

## ۵. Decision Rationale — دلیل انتخاب و رد گزینه‌ها

این راهکار شکاف Dual Write را با ثبت پایدار قصد انتشار رفع می‌کند، نه با تضمین Exactly Once در کل سیستم. پیام می‌تواند تکراری یا خارج از ترتیب باشد؛ EventId و AggregateVersion برای تشخیص تکرار و وضعیت قدیمی استفاده می‌شوند.

## ۶. Consequences — پیامدهای تصمیم

### Positive Consequences

عدم وابستگی Commit تجاری به دسترسی لحظه‌ای Kafka و امکان بازیابی انتشار و پردازش.

### Negative Consequences & Trade-offs

تأخیر همگرایی، رشد جدول Outbox/Inbox و پیچیدگی هماهنگی اثرات بیرون از Database.

## ۷. Risks & Mitigation — ریسک و راهکار کاهش آن

| ریسک | راهکار پیشنهادی |
|---|---|
| پیام تکراری | Unique constraint روی EventId و ثبت اتمیک اثر و Inbox |
| پیام قدیمی | Version check؛ برای رویداد Delta شکاف نسخه با بازخوانی مرجع یا بازپخش رفع شود |
| اثر خارجی تکراری | Idempotency key در مقصد یا Reconciliation؛ Inbox به تنهایی کافی نیست |
| رشد Outbox | Alert عمر پیام، Retention و Backpressure |

## ۸. Validation Strategy — اعتبارسنجی

معیارهای زیر اهداف پیشنهادی‌اند؛ تست اجرایی انجام نشده است.

| سناریوی تست | معیار پذیرش |
|---|---|
| Crash after commit | رویداد پس از بازگشت Broker منتشر شود |
| Crash after publish | ارسال مجدد تنها یک اثر تجاری معتبر ایجاد کند |
| Out-of-order | رویداد قدیمی وضعیت جدید یا Deleted را بازنگرداند |

## ۹. Related C4 Views & ADRs — ارتباط با معماری

- [06-VideoService-Code](../diagrams/06-VideoService-Code.svg)
- [10-ProcessingFailure](../diagrams/10-ProcessingFailure.svg)

- [ADR-004 — Processing — پردازش غیرهمزمان](ADR-004-Processing.md)
- [ADR-006 — Data Ownership — مالکیت مستقل داده](ADR-006-Data-Ownership.md)
- [ADR-009 — Availability — دسترس‌پذیری و بازیابی بحران](ADR-009-Availability.md)
- [ADR-011 — Search — موتور جست‌وجو](ADR-011-Search.md)
- [ADR-012 — Observability — مشاهده‌پذیری](ADR-012-Observability.md)

## ۱۰. Review Triggers — شرایط بازنگری تصمیم

اگر عملیات واقعاً نیازمند سازگاری فوری چند دامنه است، مرز Aggregate و سرویس دوباره بررسی شود.

## ۱۱. Exam Writing — نمونه جمله‌سازی در آزمون

> به جای ادعای تراکنش سراسری، تغییر داده و ثبت رویداد را در یک تراکنش محلی انجام می‌دهیم و تکرار احتمالی پیام را در مصرف‌کننده کنترل می‌کنیم.

**نمونه بیان شفاهی دلیل تصمیم:** این راهکار شکاف Dual Write را با ثبت پایدار قصد انتشار رفع می‌کند، نه با تضمین Exactly Once در کل سیستم. پیام می‌تواند تکراری یا خارج از ترتیب باشد؛ EventId و AggregateVersion برای تشخیص تکرار و وضعیت قدیمی استفاده می‌شوند.

**نمونه بیان هزینه پذیرفته‌شده:** تأخیر همگرایی، رشد جدول Outbox/Inbox و پیچیدگی هماهنگی اثرات بیرون از Database.

**نمونه دفاع از تصمیم با تست:** درستی تصمیم را با سناریوی «Crash after commit» بررسی می‌کنیم؛ معیار پذیرش این است که رویداد پس از بازگشت Broker منتشر شود.
