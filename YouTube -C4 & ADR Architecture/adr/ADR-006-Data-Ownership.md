# ADR-006 — Data Ownership — مالکیت مستقل داده

**Status:** Accepted (exercise) — تصمیم پیشنهادی در طراحی فرضی، نه تصمیم اعتبارسنجی‌شده در Production.

[فهرست تصمیمات](README.md) · [مستند اصلی](../README.md#7-adr)

## ۱. Context — زمینه و مسئله

Video، User و Engagement چرخه تغییر و قوانین تجاری متفاوتی دارند. دسترسی مستقیم به جداول مشترک باعث می‌شود تغییر Schema یک سرویس سایر سرویس‌ها را نیز درگیر کند. با این حال عملیات بین چند سرویس دیگر یک تراکنش محلی ساده نیست.

## ۲. Decision Drivers — عوامل تصمیم‌گیری

Maintainability، استقلال انتشار، Consistency و کنترل دسترسی.

## ۳. Considered Alternatives — تحلیل گزینه‌ها

| گزینه | مزایا | معایب و محدودیت‌ها |
|---|---|---|
| Shared Database | Join و تراکنش مشترک ساده | Coupling به Schema و دسترسی گسترده |
| Database per Service | مالکیت روشن و تغییر مستقل | Query و تراکنش بین سرویس‌ها دشوارتر |
| Shared Cluster / Isolated Databases | کاهش هزینه فیزیکی با مالکیت منطقی | خرابی یا فشار Cluster می‌تواند مشترک باشد |

## ۴. Decision — تصمیم نهایی

هر سرویس مالک Database منطقی خود باشد؛ در شروع امکان استفاده از Cluster مشترک با Credential مستقل وجود دارد. ارتباط از طریق API یا Event انجام شود.

## ۵. Decision Rationale — دلیل انتخاب و رد گزینه‌ها

مالکیت منطقی مهم‌تر از تعداد سرورهای فیزیکی است. Video مرجع Visibility است و Playback برای مجوز به آن مراجعه می‌کند. Search یک مدل خواندن مشتق‌شده است، نه مرجع تغییر وضعیت.

## ۶. Consequences — پیامدهای تصمیم

### Positive Consequences

تغییر Schema مستقل، حداقل‌سازی دسترسی و مرز واضح قوانین دامنه.

### Negative Consequences & Trade-offs

Join مستقیم بین سرویس‌ها حذف می‌شود و سازگاری داده‌های مشتق‌شده ممکن است با تأخیر باشد.

## ۷. Risks & Mitigation — ریسک و راهکار کاهش آن

| ریسک | راهکار پیشنهادی |
|---|---|
| دسترسی مستقیم سرویس دیگر | Credential مستقل و ممنوعیت دسترسی بین Databaseها |
| تراکنش بین دامنه‌ها | Outbox و در صورت نیاز Saga با عملیات جبرانی |
| فشار مشترک Cluster | Quota، Connection Pool و جداسازی فیزیکی در صورت نیاز |

## ۸. Validation Strategy — اعتبارسنجی

معیارهای زیر اهداف پیشنهادی‌اند؛ تست اجرایی انجام نشده است.

| سناریوی تست | معیار پذیرش |
|---|---|
| Schema migration | تغییر Schema Video بدون تغییر Search با قرارداد ثابت |
| Access | Credential سرویس Search اجازه خواندن Video DB نداشته باشد |
| Consistency | Read Model بعد از دریافت رویداد معتبر همگرا شود |

## ۹. Related C4 Views & ADRs — ارتباط با معماری

- [02-Container](../diagrams/02-Container.svg)
- [06-VideoService-Code](../diagrams/06-VideoService-Code.svg)

- [ADR-001 — Architecture Style — انتخاب سبک معماری](ADR-001-Architecture-Style.md)
- [ADR-008 — Reliability — Outbox و Idempotency](ADR-008-Reliability.md)
- [ADR-011 — Search — موتور جست‌وجو](ADR-011-Search.md)

## ۱۰. Review Triggers — شرایط بازنگری تصمیم

با رشد بار یا الزام جداسازی خرابی، Databaseهای منطقی به Clusterهای مستقل منتقل شوند.

## ۱۱. Exam Writing — نمونه جمله‌سازی در آزمون

> برای کاهش وابستگی سرویس‌ها، مالکیت داده را مستقل می‌کنیم؛ در مقابل برای Queryهای بین دامنه‌ای از API و مدل خواندن استفاده می‌کنیم.

**نمونه بیان شفاهی دلیل تصمیم:** مالکیت منطقی مهم‌تر از تعداد سرورهای فیزیکی است. Video مرجع Visibility است و Playback برای مجوز به آن مراجعه می‌کند. Search یک مدل خواندن مشتق‌شده است، نه مرجع تغییر وضعیت.

**نمونه بیان هزینه پذیرفته‌شده:** Join مستقیم بین سرویس‌ها حذف می‌شود و سازگاری داده‌های مشتق‌شده ممکن است با تأخیر باشد.

**نمونه دفاع از تصمیم با تست:** درستی تصمیم را با سناریوی «Schema migration» بررسی می‌کنیم؛ معیار پذیرش این است که تغییر Schema Video بدون تغییر Search با قرارداد ثابت.
