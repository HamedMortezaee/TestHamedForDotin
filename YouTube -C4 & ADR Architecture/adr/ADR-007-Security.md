# ADR-007 — Security — احراز هویت و مجوز دسترسی

**Status:** Accepted (exercise) — تصمیم پیشنهادی در طراحی فرضی، نه تصمیم اعتبارسنجی‌شده در Production.

[فهرست تصمیمات](README.md) · [مستند اصلی](../README.md#7-adr)

## ۱. Context — زمینه و مسئله

کاربر ناشناس می‌تواند محتوای عمومی را مشاهده کند؛ مالک ویدئو مجاز به مدیریت آن است و Moderator اختیار محدود بررسی محتوا دارد. داشتن Token معتبر به معنای مجوز دسترسی به هر VideoId نیست. مسیر CDN نیز باید از Origin خصوصی محافظت کند.

## ۲. Decision Drivers — عوامل تصمیم‌گیری

Authentication، Resource Authorization، Least Privilege، Privacy و Auditability.

## ۳. Considered Alternatives — تحلیل گزینه‌ها

| گزینه | مزایا | معایب و محدودیت‌ها |
|---|---|---|
| Custom Authentication | کنترل کامل رفتار | ریسک پیاده‌سازی و نگهداری پروتکل و کلید |
| Gateway-only Authorization | کنترل متمرکز و ساده | اطلاعات مالکیت منبع در Gateway کافی نیست و مسیر داخلی ممکن است دور زده شود |
| Central IdP + Service Policies | هویت متمرکز و کنترل دقیق منابع | نیاز به مدیریت قرارداد Token، کلید و هویت سرویس |

## ۴. Decision — تصمیم نهایی

OIDC برای ورود، OAuth 2.0 برای دسترسی تفویض‌شده و JWT Access Token برای API؛ بررسی issuer، audience، signature و expiry و اعمال مجوز مالکیت در سرویس مالک؛ MFA مدیران و Workload Identity.

## ۵. Decision Rationale — دلیل انتخاب و رد گزینه‌ها

IdP مسئول هویت است، ولی Video Service قوانین مالکیت و Visibility را می‌داند. Gateway کنترل اولیه انجام می‌دهد و سرویس مقصد مجوز منبع را مستقل بررسی می‌کند. مجوز CDN باید محدود به ویدئو و زمان باشد؛ Token عمومی API جایگزین مجوز Media نیست.

## ۶. Consequences — پیامدهای تصمیم

### Positive Consequences

کاهش ریسک BOLA، جداسازی مسئولیت هویت و مجوز، امکان ممیزی عملیات حساس.

### Negative Consequences & Trade-offs

وابستگی به IdP، پیچیدگی چرخش کلید، انقضای Token و کنترل لغو مجوزهای قبلی.

## ۷. Risks & Mitigation — ریسک و راهکار کاهش آن

| ریسک | راهکار پیشنهادی |
|---|---|
| سرقت Token | TLS، عمر محدود، عدم ثبت Token در Log و Rotation |
| دسترسی افقی | کنترل مالکیت هر درخواست؛ پیش‌فرض رد دسترسی نامشخص |
| ورود مدیر غیرمجاز | MFA و Role محدود، Audit Log |
| فایل مخرب | Worker ایزوله، اعتبارسنجی فایل و محدودیت منابع |

## ۸. Validation Strategy — اعتبارسنجی

معیارهای زیر اهداف پیشنهادی‌اند؛ تست اجرایی انجام نشده است.

| سناریوی تست | معیار پذیرش |
|---|---|
| BOLA | کاربر A نتواند ویدئوی خصوصی B را پخش یا حذف کند |
| Token | Token منقضی یا دارای audience نامعتبر رد شود |
| CDN | درخواست Segment بدون مجوز حتی روی Cache Hit رد شود |
| IdP outage | ورود جدید ممکن است مختل شود؛ Token معتبر فقط با کلید معتبر و تا انقضا پذیرفته شود |

## ۹. Related C4 Views & ADRs — ارتباط با معماری

- [03-VideoService-Component](../diagrams/03-VideoService-Component.svg)
- [05-PlaybackService-Component](../diagrams/05-PlaybackService-Component.svg)
- [09-Playback-Dynamic](../diagrams/09-Playback-Dynamic.svg)

- [ADR-003 — Delivery — توزیع ویدئو با CDN](ADR-003-Delivery.md)
- [ADR-006 — Data Ownership — مالکیت مستقل داده](ADR-006-Data-Ownership.md)
- [ADR-013 — Privacy — چرخه عمر داده](ADR-013-Privacy.md)
- [ADR-014 — Upload — بارگذاری مستقیم و قابل ادامه](ADR-014-Upload.md)

## ۱۰. Review Triggers — شرایط بازنگری تصمیم

با تغییر مدل تهدید، نیاز لغو فوری یا تغییر IdP، سیاست Token و کنترل دسترسی بازبینی شود.

## ۱۱. Exam Writing — نمونه جمله‌سازی در آزمون

> احراز هویت صرفاً هویت درخواست‌کننده را مشخص می‌کند؛ برای حفاظت از منابع خصوصی، مجوز مالکیت را در سرویس مالک و در مسیر تحویل Media اعمال می‌کنیم.

**نمونه بیان شفاهی دلیل تصمیم:** IdP مسئول هویت است، ولی Video Service قوانین مالکیت و Visibility را می‌داند. Gateway کنترل اولیه انجام می‌دهد و سرویس مقصد مجوز منبع را مستقل بررسی می‌کند. مجوز CDN باید محدود به ویدئو و زمان باشد؛ Token عمومی API جایگزین مجوز Media نیست.

**نمونه بیان هزینه پذیرفته‌شده:** وابستگی به IdP، پیچیدگی چرخش کلید، انقضای Token و کنترل لغو مجوزهای قبلی.

**نمونه دفاع از تصمیم با تست:** درستی تصمیم را با سناریوی «BOLA» بررسی می‌کنیم؛ معیار پذیرش این است که کاربر A نتواند ویدئوی خصوصی B را پخش یا حذف کند.
