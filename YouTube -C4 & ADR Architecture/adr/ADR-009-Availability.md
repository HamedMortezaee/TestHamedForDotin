# ADR-009 — Availability — دسترس‌پذیری و بازیابی بحران

**Status:** Accepted (exercise) — تصمیم پیشنهادی در طراحی فرضی، نه تصمیم اعتبارسنجی‌شده در Production.

[فهرست تصمیمات](README.md) · [مستند اصلی](../README.md#7-adr)

## ۱. Context — زمینه و مسئله

هدف فرضی موفقیت 99.95 درصد نشست‌های واجد شرایط پخش در ماه است. خرابی Instance، Zone یا Region نباید بدون برنامه بازیابی باقی بماند. Replication جایگزین Backup نیست و قابلیت دسترسی بالای API به تنهایی موفقیت پخش را تضمین نمی‌کند.

## ۲. Decision Drivers — عوامل تصمیم‌گیری

Availability، Recoverability، هزینه، RPO/RTO و Fault Isolation.

## ۳. Considered Alternatives — تحلیل گزینه‌ها

| گزینه | مزایا | معایب و محدودیت‌ها |
|---|---|---|
| Single AZ | هزینه و پیچیدگی کم | خرابی Zone ممکن است کل سامانه را مختل کند |
| Multi-AZ + Standby DR | تحمل خرابی Zone و مسیر بازیابی Region | هزینه Replication و زمان Failover غیرصفر |
| Multi-Region Active-Active | ظرفیت منطقه‌ای و Failover بالقوه سریع‌تر | پیچیدگی حل تعارض داده و هزینه بیشتر |

## ۴. Decision — تصمیم نهایی

استقرار چند Zone با Replica، Load Balancer، پایگاه داده HA و Broker دارای Quorum مناسب؛ Region ثانویه آماده بازیابی با Backup و Replication.

## ۵. Decision Rationale — دلیل انتخاب و رد گزینه‌ها

Multi-AZ با هدف اصلی پخش و هزینه فرضی تناسب دارد. Active-Active برای همه سرویس‌ها بدون نیاز تجاری روشن هزینه اضافی دارد. Quorum زیرساخت باید با تعداد Zone و مدل خرابی سازگار باشد؛ دو Replica به تنهایی کافی نیستند.

## ۶. Consequences — پیامدهای تصمیم

### Positive Consequences

تحمل خرابی Instance و Zone در صورت پیکربندی صحیح و بازیابی برنامه‌ریزی‌شده Region.

### Negative Consequences & Trade-offs

هزینه ظرفیت اضافه، تأخیر Replication، ریسک Split Brain و نیاز به تمرین Failover.

## ۷. Risks & Mitigation — ریسک و راهکار کاهش آن

| ریسک | راهکار پیشنهادی |
|---|---|
| خرابی Zone | توزیع Replica و Quorum مستقل از Zone خراب؛ آزمون قطع Zone |
| فساد یا حذف داده | Backup مستقل، Point-in-time recovery و Restore Test |
| Failover Region | جلوگیری از دو Writer فعال، تغییر مسیر کنترل‌شده و تطبیق Metadata/Media |

## ۸. Validation Strategy — اعتبارسنجی

معیارهای زیر اهداف پیشنهادی‌اند؛ تست اجرایی انجام نشده است.

| سناریوی تست | معیار پذیرش |
|---|---|
| SLO | 99.95% نشست‌های واجد شرایط در ماه موفق باشند |
| DR Metadata | RPO حداکثر ۵ دقیقه و RTO حداکثر ۳۰ دقیقه |
| DR Media | RPO حداکثر ۱۵ دقیقه و RTO حداکثر ۶۰ دقیقه |

## ۹. Related C4 Views & ADRs — ارتباط با معماری

- [11-Deployment](../diagrams/11-Deployment.svg)

- [ADR-001 — Architecture Style — انتخاب سبک معماری](ADR-001-Architecture-Style.md)
- [ADR-002 — Media Storage — ذخیره‌سازی فایل](ADR-002-Media-Storage.md)
- [ADR-003 — Delivery — توزیع ویدئو با CDN](ADR-003-Delivery.md)
- [ADR-008 — Reliability — Outbox و Idempotency](ADR-008-Reliability.md)
- [ADR-012 — Observability — مشاهده‌پذیری](ADR-012-Observability.md)
- [ADR-015 — Portability — بسته‌بندی و استقرار](ADR-015-Portability.md)

## ۱۰. Review Triggers — شرایط بازنگری تصمیم

در صورت الزام RTO نزدیک صفر یا افزایش نیاز جغرافیایی، Active-Active مجدداً ارزیابی شود.

## ۱۱. Exam Writing — نمونه جمله‌سازی در آزمون

> برای تحمل خرابی Zone از Multi-AZ استفاده می‌کنیم، اما چون بازیابی Region نیز اهمیت دارد، Backup و Standby DR را با معیارهای RPO و RTO تعریف می‌کنیم.

**نمونه بیان شفاهی دلیل تصمیم:** Multi-AZ با هدف اصلی پخش و هزینه فرضی تناسب دارد. Active-Active برای همه سرویس‌ها بدون نیاز تجاری روشن هزینه اضافی دارد. Quorum زیرساخت باید با تعداد Zone و مدل خرابی سازگار باشد؛ دو Replica به تنهایی کافی نیستند.

**نمونه بیان هزینه پذیرفته‌شده:** هزینه ظرفیت اضافه، تأخیر Replication، ریسک Split Brain و نیاز به تمرین Failover.

**نمونه دفاع از تصمیم با تست:** درستی تصمیم را با سناریوی «SLO» بررسی می‌کنیم؛ معیار پذیرش این است که 99.95% نشست‌های واجد شرایط در ماه موفق باشند.
