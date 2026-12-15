# YouTube — C4 & ADR Architecture Exam Guide

> راهنمای حل مسئله و مرور آزمون عملی معماری نرم‌افزار

این سند یک طراحی پیشنهادی برای سامانه مشابه YouTube است، نه توصیف معماری داخلی واقعی آن. ظرفیت‌ها، اهداف کیفی و انتخاب فناوری‌ها فرضیات تمرین هستند.

> تصاویر SVG از روی سورس‌های PlantUML با Graphviz (و برای نمودار Sequence با SVG اختصاصی) تولید شده‌اند. موتور PlantUML در محیط موجود نبود؛ بنابراین تصاویر، بازنمایی مدل هستند و خروجی مستقیم یا تست‌شده PlantUML نیستند. فایل‌های `.puml` برای رندر مستقل همراه بسته هستند.

## فهرست مطالب

1. [تحلیل مسئله](#1-problem)
2. [ظرفیت و ویژگی‌های کیفی](#2-drivers)
3. [معماری منتخب](#3-architecture)
4. [نمودارهای C4 و PlantUML](#4-c4)
5. [سناریوهای اجرایی](#5-dynamic)
6. [استقرار](#6-deployment)
7. [تصمیمات ADR](#7-adr)
8. [تحلیل امنیت، پایداری و داده](#8-quality)
9. [قراردادها، ریسک‌ها و تست](#9-validation)
10. [الگوی عمومی آزمون و چک‌لیست](#10-exam)

<a id="1-problem"></a>
## ۱. تحلیل مسئله (Problem & Requirements)

سامانه باید امکان بارگذاری، پردازش، انتشار، جست‌وجو، مشاهده و مدیریت آرشیو ویدئو را فراهم کند. پخش با کیفیت متناسب با شبکه، امنیت داده‌ها، مقیاس‌پذیری و توسعه‌پذیری از اهداف اصلی هستند.

### نیازمندی‌های عملکردی

| ID | Requirement |
|---|---|
| FR-01 | ثبت‌نام، ورود و مدیریت پروفایل |
| FR-02 | بارگذاری قابل ادامه و مدیریت ویدئو |
| FR-03 | اعتبارسنجی، تبدیل کیفیت و تولید Thumbnail |
| FR-04 | انتشار و پخش تطبیقی ویدئو |
| FR-05 | جست‌وجو و مشاهده آرشیو |
| FR-06 | تاریخچه تماشا و پیشنهاد اولیه |
| FR-07 | نظر، پسندیدن و دنبال کردن کانال |
| FR-08 | اعلان، گزارش تخلف و نظارت محتوا |
| FR-09 | مدیریت سطح دسترسی و حذف ویدئو |

**In Scope:** Video on Demand، مدیریت کاربران و محتوا، جست‌وجو، تعامل و پیشنهاد اولیه.

**Out of Scope:** پخش زنده، تبلیغات، پرداخت، درآمدزایی، تشخیص پیشرفته حق نشر و پیشنهاد مبتنی بر AI پیشرفته.

**Actors:** Guest، Registered User، Content Creator، Moderator، Administrator.

**External Systems:** Identity Provider، CDN، Notification Provider.

> نکته آزمون: ابتدا مرز سیستم و مسئولیت‌ها را تعیین کن؛ سپس تکنولوژی انتخاب کن.

<a id="2-drivers"></a>
## ۲. ظرفیت و محرک‌های معماری (Architecture Drivers)

### Capacity Estimation

| پارامتر | فرض تمرین |
|---|---:|
| کاربران ثبت‌شده | 1,000,000 |
| کاربران فعال روزانه | 100,000 |
| تماشاگر همزمان در اوج | 10,000 |
| بارگذاری روزانه | 5,000 |
| متوسط حجم فایل اصلی | 200 MB |
| متوسط Bitrate پخش | 3 Mbps |
| فضای خام روزانه | 1 TB |
| فضای خام سالانه | 365 TB |
| پهنای باند پخش در اوج | 30 Gbps |

فرمول‌ها (واحدهای ده‌دهی):

```text
Daily Storage = Daily Uploads × Average File Size
Peak Bandwidth = Concurrent Viewers × Average Bitrate
Annual Storage = Daily Storage × 365
```

حجم نسخه‌های تبدیل‌شده، سربار شبکه، Replication و Backup در این محاسبات لحاظ نشده است.

### Quality Attribute Scenarios

| ویژگی | سناریو و معیار پذیرش پیشنهادی | پاسخ معماری |
|---|---|---|
| Performance | شروع پخش P95 کمتر از ۲ ثانیه برای محتوای Cache‌شده و شبکه مناسب | CDN + ABR |
| Scalability | دو برابر شدن بار با حفظ SLO پس از افزایش ظرفیت | Horizontal Scaling |
| Availability | 99.95% نشست‌های پخش واجد شرایط موفق در ماه | Multi-AZ، Failover |
| Security | درخواست ویدئوی خصوصی توسط فرد غیرمجاز رد شود | Resource Authorization |
| Privacy | حذف داده فعال حساب طی ۲۴ ساعت طبق سیاست فرضی | Retention، حذف هماهنگ |
| Robustness | فایل خراب بدون Crash شدن Worker رد شود | Validation، Isolation |
| Resilience | قطعی Recommendation مانع پخش نشود | Graceful Degradation |
| Reliability | دریافت پیام تکراری تنها یک اثر تجاری ایجاد کند | Idempotency |
| Maintainability | تغییر Search بدون استقرار مجدد Video در صورت ثبات قرارداد | Service Boundaries |
| Usability | کاهش سرعت شبکه موجب انتخاب کیفیت مناسب‌تر شود | ABR، Resumable Upload |
| Portability | تغییر Object Storage سازگار با اصلاح Adapter و تنظیمات | Abstraction، OCI |
| Observability | افزایش نرخ خطا حداکثر طی ۵ دقیقه Alert ایجاد کند | Metrics، Logs، Traces |
| Recoverability | بازیابی طبق RPO و RTO تعریف‌شده | Backup، DR Drill |

ساختار کامل سناریوی کیفی: **Source → Stimulus → Artifact → Environment → Response → Response Measure**.

<a id="3-architecture"></a>
## ۳. معماری منتخب

| گزینه | مزیت | محدودیت |
|---|---|---|
| Monolith | توسعه و استقرار ساده | Scaling مستقل محدود |
| Modular Monolith | مرزبندی مناسب با هزینه عملیاتی کمتر | استقلال استقرار محدود |
| Microservices | Scaling و استقرار مستقل | پیچیدگی توزیع‌شده، هزینه عملیاتی |

**تصمیم:** Microservices + Event-Driven Architecture برای بار فرضی و با فرض توان عملیاتی تیم. برای MVP یا تیم کوچک، Modular Monolith همراه Worker مستقل نیز گزینه معتبر است.

| Container | Responsibility | Technology |
|---|---|---|
| Web / Mobile / Admin Portal | رابط کاربری | React / Flutter |
| API Gateway | Routing، Rate Limiting | ASP.NET Core / YARP |
| User Service | پروفایل و Privacy | ASP.NET Core |
| Video Service | Metadata، Upload، Lifecycle | ASP.NET Core |
| Playback Service | مجوز و نشست پخش | ASP.NET Core |
| Transcoding Worker | اعتبارسنجی و تبدیل ویدئو | .NET Worker / FFmpeg |
| Search Service | جست‌وجو و Index | ASP.NET Core / OpenSearch |
| Engagement Service | Like، Comment، Subscription | ASP.NET Core |
| Moderation Service | بررسی و گزارش محتوا | ASP.NET Core |
| Recommendation Service | تاریخچه و پیشنهاد | .NET API / Worker |
| Notification Worker | اعلان | .NET Worker |
| Event Broker | رویدادهای پایدار | Kafka |
| Service Databases | داده تراکنشی تحت مالکیت سرویس | PostgreSQL |
| Object Storage | فایل اصلی، Manifest، Segment | S3-Compatible |
| Distributed Cache | Metadata عمومی غیرمرجع | Redis |
| Observability | Telemetry | OpenTelemetry Stack |

**Control Plane:** Client → Gateway → Playback → Video Service → Access Grant.

**Data Plane:** Client → CDN → Private Object Storage؛ فایل ویدئو از API عبور نمی‌کند.

**Data Ownership:** هر سرویس فقط داده تحت مالکیت خود را تغییر می‌دهد. Databaseهای منطقی می‌توانند روی یک Cluster مشترک با مجوزهای مستقل مستقر شوند.

<a id="4-c4"></a>
## ۴. نمودارهای C4 — PlantUML

| سطح | سؤال |
|---|---|
| L1 Context | چه افراد و سیستم‌هایی با سامانه ارتباط دارند؟ |
| L2 Container | چه برنامه‌ها و مخازن داده‌ای وجود دارند؟ |
| L3 Component | مسئولیت‌های داخلی Container چیست؟ |
| L4 Code | کلاس‌ها و قراردادهای Component مهم چیست؟ |
| Dynamic | سناریو چگونه اجرا می‌شود؟ |
| Deployment | نرم‌افزار کجا و چگونه اجرا می‌شود؟ |

### L1 — System Context

![System Context](diagrams/01-SystemContext.svg)

[PlantUML source](plantuml/01-SystemContext.puml)

```plantuml
@startuml
!include <C4/C4_Context>
Person(guest, "Guest")
Person(user, "Registered User")
Person(creator, "Content Creator")
Person(mod, "Moderator")
Person(admin, "Administrator")
System(platform, "Video Platform", "Upload, discover and watch videos")
System_Ext(idp, "Identity Provider")
System_Ext(cdn, "CDN")
System_Ext(notify, "Notification Provider")
Rel(guest, platform, "Searches and watches", "HTTPS")
Rel(user, platform, "Watches and interacts", "HTTPS")
Rel(creator, platform, "Uploads and manages", "HTTPS")
Rel(mod, platform, "Reviews content", "HTTPS")
Rel(admin, platform, "Manages platform", "HTTPS")
Rel(platform, idp, "Uses identity services", "OIDC")
Rel(platform, cdn, "Provides media origin and access policy")
Rel(guest, cdn, "Streams public media", "HTTPS")
Rel(user, cdn, "Streams authorized media", "HTTPS")
Rel(platform, notify, "Sends notifications", "HTTPS")
SHOW_LEGEND()
@enduml
```

> در Context نباید Controller، Kafka یا Database داخلی نمایش داده شود.

### L2 — Container

![Container Diagram](diagrams/02-Container.svg)

[PlantUML source](plantuml/02-Container.puml)

```plantuml
@startuml
!include <C4/C4_Container>
Person(viewer, "Viewer")
Person(creator, "Content Creator")
Person(admin, "Moderator / Administrator")
System_Ext(idp, "Identity Provider")
System_Ext(cdn, "CDN")
System_Ext(provider, "Notification Provider")
System_Boundary(platform, "Video Platform") {
  Container(web, "Web Application", "React", "Viewer and creator UI")
  Container(mobile, "Mobile Application", "Flutter", "Viewer and creator UI")
  Container(portal, "Admin Portal", "React", "Moderation and operations")
  Container(gw, "API Gateway", "YARP", "Routing and rate limiting")
  Container(users, "User Service", "ASP.NET Core", "Profiles and privacy")
  Container(video, "Video Service", "ASP.NET Core", "Video lifecycle")
  Container(play, "Playback Service", "ASP.NET Core", "Playback authorization")
  Container(worker, "Transcoding Worker", ".NET / FFmpeg", "Media processing")
  Container(search, "Search Service", "ASP.NET Core", "Search and indexing")
  Container(social, "Engagement Service", "ASP.NET Core", "Likes and comments")
  Container(mod, "Moderation Service", "ASP.NET Core", "Reports and review")
  Container(rec, "Recommendation Service", ".NET", "History and recommendations")
  Container(notify, "Notification Worker", ".NET", "Notification delivery")
  ContainerQueue(bus, "Event Broker", "Kafka")
  ContainerDb(udb, "User Database", "PostgreSQL")
  ContainerDb(vdb, "Video Database", "PostgreSQL")
  ContainerDb(jdb, "Processing Job Database", "PostgreSQL")
  ContainerDb(sdb, "Engagement Database", "PostgreSQL")
  ContainerDb(mdb, "Moderation Database", "PostgreSQL")
  ContainerDb(hdb, "Watch History Database", "PostgreSQL")
  ContainerDb(storage, "Object Storage", "S3-Compatible", "Private media objects")
  ContainerDb(cache, "Distributed Cache", "Redis")
  ContainerDb(index, "Search Index", "OpenSearch")
  Container(obs, "Observability Platform", "OpenTelemetry Stack")
}
Rel(viewer, web, "Uses", "HTTPS")
Rel(viewer, mobile, "Uses", "HTTPS")
Rel(creator, web, "Manages videos", "HTTPS")
Rel(creator, mobile, "Manages videos", "HTTPS")
Rel(admin, portal, "Manages platform", "HTTPS")
Rel(web, idp, "Signs in", "OIDC")
Rel(mobile, idp, "Signs in", "OIDC/PKCE")
Rel(portal, idp, "Signs in with MFA", "OIDC")
Rel(web, gw, "Calls APIs", "HTTPS")
Rel(mobile, gw, "Calls APIs", "HTTPS")
Rel(portal, gw, "Calls APIs", "HTTPS")
Rel(gw, idp, "Retrieves signing keys", "JWKS")
Rel(gw, users, "Profiles", "HTTPS")
Rel(gw, video, "Video commands", "HTTPS")
Rel(gw, play, "Playback", "HTTPS")
Rel(gw, search, "Search", "HTTPS")
Rel(gw, social, "Interactions", "HTTPS")
Rel(gw, mod, "Moderation", "HTTPS")
Rel(gw, rec, "History and feed", "HTTPS")
Rel(users, udb, "Reads/writes", "SQL")
Rel(video, vdb, "Reads/writes", "SQL")
Rel(worker, jdb, "Tracks jobs", "SQL")
Rel(social, sdb, "Reads/writes", "SQL")
Rel(mod, mdb, "Reads/writes", "SQL")
Rel(rec, hdb, "Reads/writes", "SQL")
Rel(video, storage, "Creates upload grants and verifies objects", "S3")
Rel(web, storage, "Direct signed upload", "HTTPS")
Rel(mobile, storage, "Direct signed upload", "HTTPS")
Rel(video, bus, "Publishes lifecycle events", "Kafka")
Rel(bus, worker, "Delivers jobs", "Kafka")
Rel(worker, storage, "Reads source and writes renditions", "S3")
Rel(worker, bus, "Publishes processing results", "Kafka")
Rel(bus, video, "Delivers processing results", "Kafka")
Rel(bus, mod, "Delivers review requests", "Kafka")
Rel(mod, storage, "Reads restricted review media", "S3")
Rel(mod, video, "Submits review decisions", "HTTPS")
Rel(play, video, "Checks authoritative access state", "HTTPS")
Rel(video, cache, "Caches public metadata", "RESP")
Rel(web, cdn, "Streams media", "HTTPS/HLS")
Rel(mobile, cdn, "Streams media", "HTTPS/HLS")
Rel(cdn, storage, "Fetches private origin", "HTTPS")
Rel(bus, search, "Delivers lifecycle events", "Kafka")
Rel(search, index, "Indexes and searches", "HTTPS")
Rel(play, bus, "Publishes watch events", "Kafka")
Rel(social, bus, "Publishes interaction events", "Kafka")
Rel(bus, rec, "Delivers watch and interaction events", "Kafka")
Rel(bus, notify, "Delivers notification events", "Kafka")
Rel(notify, provider, "Sends notifications", "HTTPS")
Rel(gw, obs, "Exports telemetry", "OTLP")
Rel(video, obs, "Exports telemetry", "OTLP")
Rel(worker, obs, "Exports telemetry", "OTLP")
SHOW_LEGEND()
@enduml
```

> Container در C4 الزاماً Docker Container نیست. مسئولیت، فناوری، جهت ارتباط و پروتکل را مشخص کن.

### L3 — Video Service

![Video Service Components](diagrams/03-VideoService-Component.svg)

[PlantUML source](plantuml/03-VideoService-Component.puml)

```plantuml
@startuml
!include <C4/C4_Component>
Container(gw, "API Gateway", "YARP")
Container(play, "Playback Service", "ASP.NET Core")
Container(mod, "Moderation Service", "ASP.NET Core")
ContainerQueue(bus, "Event Broker", "Kafka")
ContainerDb(db, "Video Database", "PostgreSQL")
ContainerDb(storage, "Object Storage", "S3-Compatible")
ContainerDb(cache, "Distributed Cache", "Redis")
Container_Boundary(video, "Video Service") {
  Component(uc, "Upload Controller", "ASP.NET Core")
  Component(vc, "Video Controller", "ASP.NET Core")
  Component(auth, "Authorization Policy", "C#")
  Component(us, "Upload Application Service", "C#")
  Component(vs, "Video Application Service", "C#")
  Component(domain, "Video Domain", "C#")
  Component(repo, "Video Repository", "EF Core")
  Component(uow, "Unit of Work", "EF Core")
  Component(adapter, "Storage Adapter", "S3 SDK")
  Component(consumer, "Processing Result Consumer", "Kafka Client")
  Component(outbox, "Outbox Publisher", ".NET BackgroundService")
  Component(ca, "Metadata Cache Adapter", "Redis Client")
}
Rel(gw, uc, "Upload requests")
Rel(gw, vc, "Video requests")
Rel(play, vc, "Access policy queries")
Rel(mod, vc, "Review decisions")
Rel(uc, us, "Executes commands")
Rel(vc, vs, "Executes commands and queries")
Rel(us, auth, "Checks ownership")
Rel(vs, auth, "Checks resource permissions")
Rel(us, domain, "Creates upload state")
Rel(vs, domain, "Enforces lifecycle rules")
Rel(us, adapter, "Creates and verifies upload")
Rel(adapter, storage, "Accesses objects")
Rel(us, repo, "Stores sessions")
Rel(vs, repo, "Loads and stores videos")
Rel(us, uow, "Commits")
Rel(vs, uow, "Commits state and outbox")
Rel(repo, db, "Reads/writes")
Rel(uow, db, "Commits local transaction")
Rel(bus, consumer, "Delivers results")
Rel(consumer, vs, "Applies results idempotently")
Rel(outbox, db, "Reads pending events")
Rel(outbox, bus, "Publishes events")
Rel(vs, ca, "Caches public metadata")
Rel(ca, cache, "Reads/invalidates")
SHOW_LEGEND()
@enduml
```

### L3 — Transcoding Worker

![Transcoding Worker Components](diagrams/04-TranscodingWorker-Component.svg)

[PlantUML source](plantuml/04-TranscodingWorker-Component.puml)

```plantuml
@startuml
!include <C4/C4_Component>
ContainerQueue(bus, "Event Broker", "Kafka")
ContainerDb(db, "Processing Job Database", "PostgreSQL")
ContainerDb(storage, "Object Storage", "S3-Compatible")
Container_Boundary(worker, "Transcoding Worker") {
  Component(consumer, "Job Consumer", "Kafka Client")
  Component(orchestrator, "Processing Orchestrator", "C#")
  Component(validator, "Media Validator", "FFprobe / Scanner")
  Component(transcoder, "Video Transcoder", "FFmpeg")
  Component(packager, "HLS Packager", "FFmpeg")
  Component(thumbnail, "Thumbnail Generator", "FFmpeg")
  Component(repo, "Job Repository", "EF Core")
  Component(adapter, "Storage Adapter", "S3 SDK")
  Component(outbox, "Result Outbox Publisher", ".NET")
}
Rel(bus, consumer, "Delivers jobs")
Rel(consumer, orchestrator, "Starts or resumes job")
Rel(orchestrator, repo, "Claims lease and commits result")
Rel(repo, db, "Reads/writes job and outbox")
Rel(orchestrator, validator, "Validates media")
Rel(orchestrator, transcoder, "Converts media")
Rel(orchestrator, packager, "Packages HLS")
Rel(orchestrator, thumbnail, "Generates preview")
Rel(orchestrator, adapter, "Reads source and writes artifacts")
Rel(adapter, storage, "Reads/writes objects")
Rel(outbox, db, "Reads pending events")
Rel(outbox, bus, "Publishes results")
SHOW_LEGEND()
@enduml
```

### L3 — Playback Service

![Playback Service Components](diagrams/05-PlaybackService-Component.svg)

[PlantUML source](plantuml/05-PlaybackService-Component.puml)

```plantuml
@startuml
!include <C4/C4_Component>
Container(gw, "API Gateway", "YARP")
Container(video, "Video Service", "ASP.NET Core")
ContainerQueue(bus, "Event Broker", "Kafka")
Container_Boundary(play, "Playback Service") {
  Component(controller, "Playback Controller", "ASP.NET Core")
  Component(session, "Playback Application Service", "C#")
  Component(policy, "Playback Access Policy", "C#")
  Component(client, "Video Service Client", "HttpClient")
  Component(signer, "CDN Token Generator", "C#")
  Component(watch, "Watch Event Handler", "C#")
  Component(publisher, "Watch Event Publisher", "Kafka Client")
}
Rel(gw, controller, "Requests playback and progress")
Rel(controller, session, "Creates session")
Rel(session, policy, "Checks access")
Rel(policy, client, "Loads current policy")
Rel(client, video, "Queries authoritative access", "HTTPS")
Rel(session, signer, "Creates short-lived scoped grant")
Rel(controller, watch, "Submits progress")
Rel(watch, policy, "Validates access")
Rel(watch, publisher, "Publishes accepted event")
Rel(publisher, bus, "Writes event", "Kafka")
SHOW_LEGEND()
@enduml
```

### L4 — Video Application Service (Code)

![Video Application Service — Code](diagrams/06-VideoService-Code.svg)

[PlantUML source](plantuml/06-VideoService-Code.puml)

```plantuml
@startuml
skinparam classAttributeIconSize 0
package Application {
 class VideoApplicationService {
   +PublishAsync(videoId, actorId)
   +ApplyProcessingResultAsync(result)
   +DeleteAsync(videoId, actorId)
 }
 interface IVideoRepository
 interface IUnitOfWork
 interface IOutboxWriter
 interface IProcessedMessageStore
 interface IVideoAuthorizationPolicy
}
package Domain {
 class Video {
   -Id : Guid
   -OwnerId : Guid
   -Version : long
   -Status : VideoStatus
   -Visibility : VideoVisibility
   +Publish()
   +CompleteProcessing()
   +Delete()
 }
 class VideoRendition
 enum VideoStatus {
   Uploading
   Uploaded
   Processing
   PendingReview
   Ready
   Published
   Failed
   Blocked
   Deleted
 }
 enum VideoVisibility {
   Public
   Private
   Unlisted
 }
}
package Infrastructure {
 class EfVideoRepository
 class EfUnitOfWork
 class EfOutboxWriter
 class EfProcessedMessageStore
 class VideoAuthorizationPolicy
 class VideoDbContext
}
VideoApplicationService --> Video
VideoApplicationService --> IVideoRepository
VideoApplicationService --> IUnitOfWork
VideoApplicationService --> IOutboxWriter
VideoApplicationService --> IProcessedMessageStore
VideoApplicationService --> IVideoAuthorizationPolicy
Video *-- VideoRendition
Video --> VideoStatus
Video --> VideoVisibility
EfVideoRepository ..|> IVideoRepository
EfUnitOfWork ..|> IUnitOfWork
EfOutboxWriter ..|> IOutboxWriter
EfProcessedMessageStore ..|> IProcessedMessageStore
VideoAuthorizationPolicy ..|> IVideoAuthorizationPolicy
EfVideoRepository --> VideoDbContext
EfUnitOfWork --> VideoDbContext
EfOutboxWriter --> VideoDbContext
EfProcessedMessageStore --> VideoDbContext
@enduml
```

> L3 و L4 را برای اجزای بحرانی انتخاب کن؛ نیازی به ترسیم تمام کلاس‌ها نیست مگر در صورت الزام آزمون.

<a id="5-dynamic"></a>
## ۵. سناریوهای اجرایی (Dynamic Diagrams)

### Upload, Processing & Publication

![Upload, Processing and Publication](diagrams/08-Upload-Dynamic.svg)

[PlantUML source](plantuml/08-Upload-Dynamic.puml)

```plantuml
@startuml
!include <C4/C4_Dynamic>
Person(creator, "Content Creator")
Container(web, "Web Application", "React")
Container(gw, "API Gateway", "YARP")
Container(video, "Video Service", "ASP.NET Core")
ContainerDb(db, "Video Database", "PostgreSQL")
ContainerDb(storage, "Object Storage", "S3")
ContainerQueue(bus, "Event Broker", "Kafka")
Container(worker, "Transcoding Worker", ".NET / FFmpeg")
Container(mod, "Moderation Service", "ASP.NET Core")
RelIndex(1, creator, web, "Selects video")
RelIndex(2, web, gw, "Creates upload session")
RelIndex(3, gw, video, "Forwards request")
RelIndex(4, video, db, "Stores upload session")
RelIndex(5, video, storage, "Prepares signed upload grant")
RelIndex(6, video, gw, "Returns upload grant")
RelIndex(7, gw, web, "Returns upload grant")
RelIndex(8, web, storage, "Uploads directly")
RelIndex(9, web, gw, "Completes upload")
RelIndex(10, gw, video, "Forwards completion")
RelIndex(11, video, storage, "Verifies object and checksum")
RelIndex(12, video, db, "Commits state and outbox")
RelIndex(13, video, bus, "Publishes UploadCompleted")
RelIndex(14, bus, worker, "Delivers job")
RelIndex(15, worker, storage, "Reads source and writes renditions")
RelIndex(16, worker, bus, "Publishes processing result")
RelIndex(17, bus, video, "Delivers result")
RelIndex(18, video, db, "Commits PendingReview and outbox")
RelIndex(19, video, bus, "Publishes VideoReviewRequested")
RelIndex(20, bus, mod, "Delivers review request")
RelIndex(21, mod, video, "Approves reviewed media")
RelIndex(22, video, db, "Commits Ready state")
RelIndex(23, web, gw, "Requests publication")
RelIndex(24, gw, video, "Forwards publish command")
RelIndex(25, video, db, "Commits Published and outbox")
RelIndex(26, video, bus, "Publishes VideoPublished")
@enduml
```

### Playback

![Playback](diagrams/09-Playback-Dynamic.svg)

[PlantUML source](plantuml/09-Playback-Dynamic.puml)

```plantuml
@startuml
!include <C4/C4_Dynamic>
Person(viewer, "Viewer")
Container(web, "Web Application", "React")
Container(gw, "API Gateway", "YARP")
Container(play, "Playback Service", "ASP.NET Core")
Container(video, "Video Service", "ASP.NET Core")
ContainerDb(db, "Video Database", "PostgreSQL")
System_Ext(cdn, "CDN")
ContainerDb(storage, "Object Storage", "S3")
RelIndex(1, viewer, web, "Selects video")
RelIndex(2, web, gw, "Requests playback session")
RelIndex(3, gw, play, "Forwards request")
RelIndex(4, play, video, "Checks current access policy")
RelIndex(5, video, db, "Reads authoritative state")
RelIndex(6, video, play, "Returns access decision")
RelIndex(7, play, gw, "Returns scoped short-lived grant")
RelIndex(8, gw, web, "Returns manifest and grant")
RelIndex(9, web, cdn, "Requests manifest and segments")
RelIndex(10, cdn, storage, "Fetches on cache miss")
RelIndex(11, cdn, web, "Returns authorized media")
@enduml
```

### Video Lifecycle — State Machine

![Video Lifecycle](diagrams/07-VideoLifecycle.svg)

[PlantUML source](plantuml/07-VideoLifecycle.puml)

```plantuml
@startuml
[*] --> Uploading
Uploading --> Uploaded : Verified
Uploading --> Failed : Invalid or expired
Uploaded --> Processing : Job started
Processing --> PendingReview : Converted
Processing --> Failed : Permanent failure
PendingReview --> Ready : Approved
PendingReview --> Blocked : Rejected
Ready --> Published : Publish
Published --> Blocked : Moderation
Failed --> Uploading : Restart upload
Failed --> Processing : Retry valid job
Blocked --> PendingReview : Appeal accepted
Uploading --> Deleted
Uploaded --> Deleted
Processing --> Deleted
PendingReview --> Deleted
Ready --> Deleted
Published --> Deleted
Blocked --> Deleted
Failed --> Deleted
Deleted --> [*]
@enduml
```

**Business Invariants:** تنها Ready منتشر می‌شود؛ Blocked و Deleted قابل پخش نیستند؛ مالکیت باید کنترل شود؛ نتیجه دیرهنگام Worker نباید ویدئوی حذف‌شده را احیا کند؛ تغییر وضعیت با Optimistic Concurrency و Version محافظت شود.

### Failure & Recovery — Sequence Diagram

![Processing Failure and Recovery](diagrams/10-ProcessingFailure.svg)

[PlantUML source](plantuml/10-ProcessingFailure.puml)

```plantuml
@startuml
participant Consumer
participant Worker
 database "Job Database" as DB
participant FFmpeg
participant "Outbox Publisher" as Outbox
queue "Event Broker" as Bus
Consumer -> Worker : Deliver job
Worker -> DB : Claim job with lease and fencing token
alt Already completed
  Worker --> Consumer : Acknowledge duplicate
else Claim successful
  Worker -> FFmpeg : Process media
  alt Success
    Worker -> DB : Commit result + outbox if lease valid
    Worker --> Consumer : Acknowledge after commit
  else Transient failure
    Worker -> DB : Commit retry state + outbox
    Worker --> Consumer : Acknowledge after commit
  else Permanent failure or retries exhausted
    Worker -> DB : Commit failure + outbox
    Worker --> Consumer : Acknowledge after commit
  end
else Another worker owns job
  Worker --> Consumer : Defer according to retry policy
end
Outbox -> DB : Read committed events
Outbox -> Bus : Publish result or retry / DLQ event
@enduml
```

Retry فقط برای خطاهای موقت؛ حداکثر سه تلاش مجدد با Backoff و Jitter به‌عنوان سیاست فرضی. Jobهای طولانی نیازمند تمدید Lease، بازیابی Jobهای رهاشده و جلوگیری از Commit توسط Worker قدیمی هستند. خروجی پردازش در مسیر نسخه‌دار نوشته شود و فقط نتیجه معتبر به‌عنوان خروجی نهایی ثبت شود.

<a id="6-deployment"></a>
## ۶. Deployment & Scaling

![Production Deployment](diagrams/11-Deployment.svg)

[PlantUML source](plantuml/11-Deployment.puml)

```plantuml
@startuml
!include <C4/C4_Deployment>
Deployment_Node(device, "Client Device", "Browser / Mobile") {
 Container(client, "Web / Mobile Application", "React / Flutter")
}
Deployment_Node(edge, "Edge Infrastructure", "Global Network") {
 Container_Ext(cdn, "CDN", "Edge Cache")
 Container(waf, "WAF / Load Balancer", "HTTPS")
}
Deployment_Node(region, "Primary Region", "Cloud") {
 Deployment_Node(cluster, "Kubernetes Cluster", "Multi-AZ") {
  Deployment_Node(a, "Availability Zone A", "Node Pool") {
   Container(gwa, "API Gateway", "YARP")
   Container(apia, "Business API Replicas", ".NET")
   Container(wa, "Transcoding Workers", ".NET / FFmpeg")
  }
  Deployment_Node(b, "Availability Zone B", "Node Pool") {
   Container(gwb, "API Gateway", "YARP")
   Container(apib, "Business API Replicas", ".NET")
   Container(wb, "Transcoding Workers", ".NET / FFmpeg")
  }
 }
 Deployment_Node(data, "Data Infrastructure", "Multi-AZ / quorum across failure domains") {
  ContainerDb(db, "Service Databases", "PostgreSQL HA")
  ContainerQueue(bus, "Event Broker", "Kafka")
  ContainerDb(storage, "Object Storage", "S3")
  ContainerDb(cache, "Distributed Cache", "Redis")
  ContainerDb(index, "Search Index", "OpenSearch")
  Container(obs, "Observability Platform", "OpenTelemetry Stack")
 }
}
Deployment_Node(dr, "Secondary Region", "Disaster Recovery") {
 ContainerDb(drdb, "Database Replicas / Backups", "PostgreSQL")
 ContainerDb(drstorage, "Replicated Media", "S3")
 ContainerQueue(drbus, "Event Recovery Infrastructure", "Kafka")
 Container(standby, "Standby Applications", ".NET")
}
Rel(client, waf, "API calls", "HTTPS")
Rel(client, cdn, "Streams", "HTTPS")
Rel(client, storage, "Direct signed uploads", "HTTPS")
Rel(waf, gwa, "Routes")
Rel(waf, gwb, "Routes")
Rel(gwa, apia, "Routes")
Rel(gwb, apib, "Routes")
Rel(apia, db, "Accesses owned databases")
Rel(apib, db, "Accesses owned databases")
Rel(apia, bus, "Produces/consumes")
Rel(apib, bus, "Produces/consumes")
Rel(apia, cache, "Caches public metadata")
Rel(apib, cache, "Caches public metadata")
Rel(apia, index, "Searches")
Rel(apib, index, "Searches")
Rel(apia, storage, "Manages uploads")
Rel(apib, storage, "Manages uploads")
Rel(wa, bus, "Processes jobs")
Rel(wb, bus, "Processes jobs")
Rel(wa, db, "Tracks jobs")
Rel(wb, db, "Tracks jobs")
Rel(wa, storage, "Processes media")
Rel(wb, storage, "Processes media")
Rel(cdn, storage, "Fetches protected origin")
Rel(apia, obs, "Exports telemetry")
Rel(apib, obs, "Exports telemetry")
Rel(wa, obs, "Exports telemetry")
Rel(wb, obs, "Exports telemetry")
Rel(db, drdb, "Replicates")
Rel(storage, drstorage, "Replicates")
Rel(bus, drbus, "Replicates selected events")
Rel(standby, drdb, "Uses after failover")
Rel(standby, drstorage, "Uses after failover")
Rel(standby, drbus, "Uses after failover")
@enduml
```

نمای استقرار گروهی است؛ در طراحی دقیق باید Instance هر Container، Workerهای رویدادی، وابستگی‌های خارجی و توپولوژی quorum جداگانه مشخص شوند. برای Kafka و دیگر اجزای quorum-based از دامنه‌های خرابی کافی استفاده شود؛ دو AZ به‌تنهایی تضمین تحمل خرابی هر AZ نیست.

| جزء | معیار Scaling |
|---|---|
| Gateway / APIs | RPS، Latency، CPU |
| Playback | RPS ایجاد نشست، Latency |
| Transcoding | Queue Lag، Job Age، CPU/GPU |
| Kafka | Throughput، Partition Lag |
| DB | IOPS، Connection Pool، Query Latency |
| CDN | Bandwidth، Cache Hit Ratio |

<a id="7-adr"></a>
## ۷. Architecture Decision Records (ADR)

**Status:** Accepted in exercise (تصمیم فرضی تمرین). هر ADR باید مسئله، گزینه‌ها، تصمیم، پیامد مثبت و منفی و راه کاهش ریسک را مشخص کند.

| ADR | Context / Alternatives | Decision | Consequences / Mitigation |
|---|---|---|---|
| [001 — Architecture Style](adr/ADR-001-Architecture-Style.md) | بار متفاوت اجزا؛ Monolith / Modular Monolith / Microservices | Microservices + Event-Driven | Scaling مستقل؛ پیچیدگی عملیاتی؛ قرارداد، Telemetry و Isolation |
| [002 — Media Storage](adr/ADR-002-Media-Storage.md) | حجم زیاد؛ BLOB / Local Disk / Object Storage | Private Object Storage + PostgreSQL Metadata | ظرفیت بالا؛ عدم تراکنش مشترک؛ Checksum و Reconciliation |
| [003 — Delivery](adr/ADR-003-Delivery.md) | 30 Gbps؛ API / Origin / CDN | CDN با Edge Authorization | Latency کمتر؛ هزینه و ابطال دسترسی؛ Grant کوتاه‌عمر و Purge |
| [004 — Processing](adr/ADR-004-Processing.md) | عملیات طولانی؛ Sync / In-process / Durable Worker | Kafka + Independent Worker | پاسخ سریع؛ Eventual Consistency؛ Retry، Lease، DLQ |
| [005 — Streaming](adr/ADR-005-Streaming.md) | شبکه متغیر؛ MP4 / DASH / HLS | HLS + ABR | تجربه بهتر؛ Storage و CPU بیشتر؛ Bitrate Ladder مناسب |
| [006 — Data Ownership](adr/ADR-006-Data-Ownership.md) | استقلال سرویس؛ Shared DB / DB per Service | Database per Service | Coupling کمتر؛ Query توزیع‌شده؛ API و Read Model |
| [007 — Security](adr/ADR-007-Security.md) | هویت و مالکیت؛ Custom Auth / Gateway-only / IdP + Policies | OIDC، OAuth2، JWT و Resource Authorization | امنیت بهتر؛ وابستگی IdP؛ MFA، Rotation، Workload Identity |
| [008 — Reliability](adr/ADR-008-Reliability.md) | شکست بین DB و Broker؛ Dual Write / Distributed Tx / Outbox | Transactional Outbox + Idempotent Consumer | تحمل تکرار؛ تأخیر و هزینه ذخیره؛ Inbox و Monitoring |
| [009 — Availability](adr/ADR-009-Availability.md) | Single AZ / Multi-AZ / Active-Active | Multi-AZ + Standby DR | تحمل خرابی؛ هزینه و Failover؛ Drill و RTO/RPO |
| [010 — Caching](adr/ADR-010-Caching.md) | بار خواندن؛ No Cache / Local / Redis | Redis Cache-Aside برای Metadata عمومی | کاهش بار؛ داده قدیمی؛ TTL، Invalidation، عدم اعتماد برای مجوز |
| [011 — Search](adr/ADR-011-Search.md) | SQL Search / Search Engine | OpenSearch | جست‌وجوی بهتر؛ Index Lag؛ Reconciliation و کنترل Visibility |
| [012 — Observability](adr/ADR-012-Observability.md) | Log ساده / Telemetry متمرکز | OpenTelemetry | تشخیص بهتر؛ هزینه؛ Sampling و Redaction |
| [013 — Privacy](adr/ADR-013-Privacy.md) | نگهداری دائمی / Retention | Data Minimization + Deletion Workflow | Privacy بهتر؛ حذف توزیع‌شده؛ ثبت وضعیت و سیاست Backup |
| [014 — Upload](adr/ADR-014-Upload.md) | API Upload / Direct Upload | Signed Multipart Upload | کاهش بار API؛ Sessionهای ناقص؛ Expiry و Cleanup |
| [015 — Portability](adr/ADR-015-Portability.md) | Direct Install / OCI Containers | OCI + Kubernetes | حمل‌پذیری نسبی؛ پیچیدگی؛ IaC و Adapter |

**نسخه تشریحی ADR:** [فهرست ۱۵ تصمیم](adr/README.md) | [قالب کامل ADR](adr/ADR-TEMPLATE.md) | [راهنمای جمله‌سازی آزمون](adr/ADR-WRITING-GUIDE.md). جدول بالا خلاصه است؛ برای تحلیل گزینه‌ها، Trade-off، ریسک و تست به فایل مستقل هر تصمیم مراجعه کنید.

### قالب قابل استفاده مجدد ADR

```markdown
# ADR-NNN — Decision Title
Status: Proposed / Accepted / Superseded
## Context
مسئله، محدودیت‌ها و Architecture Drivers
## Alternatives
گزینه‌ها و مزایا / معایب هر گزینه
## Decision
انتخاب نهایی و دلیل انتخاب
## Consequences
Positive / Negative / Trade-offs
## Mitigation
کنترل ریسک و محدودیت‌ها
## Validation
معیار پذیرش و تست تصمیم
```

<a id="8-quality"></a>
## ۸. تحلیل ویژگی‌های کیفی و مسائل بحرانی

### Security & Privacy

| تهدید / مسئله | کنترل |
|---|---|
| BOLA / IDOR | بررسی مالکیت و مجوز منبع در سرویس مالک |
| Token Theft | TLS، اعتبارسنجی issuer/audience/signature/expiry، عمر کوتاه |
| Privilege Escalation | Least Privilege، MFA مدیران، Audit |
| Malicious Upload | محدودیت حجم، بررسی محتوا، Scanner و Worker ایزوله |
| XSS / SQL Injection | Output Encoding، Sanitization، Parameterized Queries |
| DDoS / Abuse | CDN، WAF، Rate Limiting، Quota |
| Storage Exposure | Private Origin، Signed Grant، دسترسی محدود |
| Secret Exposure | Secret Manager، Rotation، عدم ثبت Token یا Signed URL |
| Data Leakage | DTO، Data Minimization، رمزنگاری در انتقال و ذخیره |
| Account Deletion | حذف هماهنگ DB، Index، Object Storage، Cache و داده مشتق‌شده |

ویدئوی Public منتشرشده برای همه قابل پخش است؛ Private فقط برای مالک یا افراد مجاز؛ Unlisted برای دارنده لینک معتبر طبق سیاست سیستم. Processing، Blocked و Deleted نباید مجوز جدید دریافت کنند. Edge باید مجوز را حتی در Cache Hit کنترل کند. تغییر Visibility یا Block نیازمند ابطال دسترسی در زمان تعریف‌شده است؛ Purge به‌تنهایی ابطال Token نیست. Search و Recommendation نباید Metadata خصوصی را افشا کنند؛ نتایج قدیمی باید با کنترل دسترسی معتبر پالایش شوند. تاریخچه تماشا خصوصی است و Retention مشخص دارد.

### Atomicity, Concurrency & Consistency

| عملیات | مدل |
|---|---|
| تغییر وضعیت و مالکیت ویدئو | تراکنش ACID محلی + Optimistic Concurrency |
| ثبت Video و Outbox | یک تراکنش مشترک DB |
| ثبت Like یکتا | Unique Constraint روی UserId و VideoId |
| پردازش Event | EventId یکتا + Inbox در تراکنش تغییر داده |
| بررسی دسترسی خصوصی | Authoritative Read، Fail Closed |
| شمارش بازدید، Search، Recommendation | Eventual Consistency |

Outbox تضمین Exactly Once سراسری نیست. Publisher ممکن است پیام تکراری بفرستد؛ Consumer باید اثر تجاری را Idempotent کند. از AggregateVersion برای رد پیام‌های قدیمی و از VideoId به‌عنوان Partition Key برای ترتیب در یک Topic استفاده شود.

### Robustness & Resilience

| Failure | Expected Behavior |
|---|---|
| Recommendation Down | نمایش محتوای محبوب عمومی |
| Search Down | آرشیو یا دسته‌بندی محدود |
| Notification Down | Retry بدون توقف انتشار |
| Transcoding Down | Job پایدار باقی بماند؛ Backpressure |
| Redis Down | مراجعه کنترل‌شده به DB |
| Kafka Down | Outbox و محدودیت پذیرش در صورت افزایش Backlog |
| Identity Provider Down | نشست معتبر تا انقضا، با امکان اختلال ورود جدید |
| Video DB Down | Failover؛ عدم صدور Grant هنگام نامشخص بودن مجوز |
| Object Storage Down | پخش Cache‌شده مجاز تا حد امکان |
| CDN Down | CDN جایگزین در صورت وجود؛ عدم هجوم نامحدود به Origin |

الگوها: Timeout، Retry محدود، Circuit Breaker، Bulkhead، Graceful Degradation، Health Checks، Graceful Shutdown.

### Availability & Disaster Recovery

هدف 99.95% در ماه معادل زمانی تقریبی 21.6 دقیقه عدم دسترسی در ماه ۳۰ روزه است؛ SLO واقعی بر اساس نشست‌های موفق اندازه‌گیری می‌شود.

| Data | RPO هدف | RTO هدف |
|---|---|---|
| Video Metadata / Profile | 5 min | 30 min |
| Media Objects / Watch History | 15 min | 60 min |
| Search Index | قابل بازسازی | 120 min |
| Cache | داده مرجع نیست | 10 min |

RPO میزان قابل تحمل از دست رفتن داده و RTO زمان هدف بازیابی است. اهداف باید با Restore Test و DR Drill اعتبارسنجی شوند.

### Usability, Portability & Observability

- Usability: ABR، Resume Upload، Processing Status، پیام خطای قابل فهم، Caption، Accessibility و Localization.
- Portability: OCI، .NET، PostgreSQL، S3-compatible Adapter، OpenTelemetry و IaC؛ وابستگی Cloud کاملاً حذف نمی‌شود.
- Observability: Structured Logs، Correlation ID، Distributed Traces، نرخ خطا، P95 Latency، Queue Lag، Playback Startup Time و Cache Hit Ratio؛ داده حساس از Telemetry حذف شود.

<a id="9-validation"></a>
## ۹. قراردادها، ریسک‌ها و اعتبارسنجی

### API Contracts — نمونه‌های اصلی

| Method | Endpoint | Owner |
|---|---|---|
| POST | `/api/uploads` | Video |
| POST | `/api/uploads/{id}/complete` | Video |
| GET | `/api/uploads/{id}/status` | Video |
| GET / PUT / DELETE | `/api/videos/{id}` | Video |
| POST | `/api/videos/{id}/publish` | Video |
| POST | `/api/videos/{id}/playback` | Playback |
| POST | `/api/videos/{id}/watch-events` | Playback |
| GET | `/api/search?q=keyword` | Search |
| GET / POST | `/api/videos/{id}/comments` | Engagement |
| PUT / DELETE | `/api/videos/{id}/likes/me` | Engagement |
| PUT | `/api/channels/{id}/subscriptions/me` | Engagement |
| GET | `/api/users/me/history` | Recommendation |
| GET | `/api/users/me/recommendations` | Recommendation |
| POST | `/api/videos/{id}/reports` | Moderation |
| POST | `/api/moderation/videos/{id}/approve` | Moderation |
| POST | `/api/moderation/videos/{id}/block` | Moderation |

HTTP: 200 موفق، 201 ایجاد، 202 پذیرش پردازش غیرهمزمان، 204 بدون بدنه، 400 ورودی نامعتبر، 401 عدم احراز هویت، 403 عدم مجوز، 404 یافت نشد، 409 تعارض، 413 حجم غیرمجاز، 415 فرمت نامعتبر، 429 محدودیت نرخ، 503 عدم دسترسی موقت.

### Event Contracts

| Event | Producer | Consumer |
|---|---|---|
| UploadCompleted | Video | Transcoding |
| ProcessingStarted / VideoTranscoded / VideoProcessingFailed | Transcoding | Video |
| VideoReviewRequested | Video | Moderation |
| VideoPublished | Video | Search، Notification، Recommendation |
| VideoUpdated / VideoVisibilityChanged / VideoBlocked | Video | Search، Recommendation |
| VideoDeleted | Video | Search، Recommendation، Engagement |
| VideoWatched | Playback | Recommendation |
| VideoLiked | Engagement | Recommendation |
| ChannelSubscribed | Engagement | Notification |

```json
{
  "eventId": "8c15d2a7-34aa-4ba9-94ea-701006a1e57b",
  "eventType": "VideoPublished",
  "schemaVersion": 1,
  "aggregateId": "video-10001",
  "aggregateVersion": 5,
  "occurredAt": "2026-12-15T10:00:00Z",
  "correlationId": "request-10001",
  "data": { "videoId": "video-10001", "visibility": "Public" }
}
```

### Risk Analysis

امتیاز = Probability × Impact (مقیاس فرضی ۱ تا ۵).

| Risk | P | I | Score | Mitigation |
|---|---:|---:|---:|---|
| افشای ویدئوی خصوصی | 4 | 5 | 20 | Edge Authorization |
| افزایش صف پردازش | 4 | 4 | 16 | Scaling، Backpressure |
| از دست رفتن Metadata | 3 | 5 | 15 | Backup، Replication |
| پردازش ناسازگار | 3 | 4 | 12 | Idempotency، Version |
| افزایش هزینه Storage | 4 | 3 | 12 | Lifecycle Policy |
| خرابی Region | 2 | 5 | 10 | DR |
| ناسازگاری Search | 3 | 3 | 9 | Reconciliation |
| قطعی Kafka | 2 | 4 | 8 | Outbox، Replication |
| تأخیر اعلان | 4 | 2 | 8 | Retry |
| قطعی Recommendation | 3 | 2 | 6 | Degradation |

### Test Strategy

| Test | Acceptance Scenario |
|---|---|
| Unit | جلوگیری از انتشار ویدئوی Processing |
| Integration | ثبت Video + Outbox یا Rollback هر دو |
| Contract | سازگاری API و Event Schema |
| End-to-End | Upload تا Review، Publish و Playback |
| Load / Stress / Soak | 10,000 تماشاگر همزمان و بررسی SLO |
| Security | عدم پخش خصوصی بدون Grant معتبر حتی در Cache Hit |
| Concurrency | دو Like همزمان، فقط یک رکورد معتبر |
| Idempotency | پیام تکراری، فقط یک اثر تجاری |
| Recovery | توقف Worker و بازیابی Job پس از Lease |
| Race Condition | حذف حین Transcoding، عدم احیای ویدئو |
| Resilience / Chaos | قطعی Redis، Kafka، Search یا Zone |
| Privacy | تغییر Public به Private و حذف حساب |
| DR | Restore واقعی مطابق RPO/RTO |
| Usability / Portability | شبکه ضعیف و استقرار محیط جایگزین |

<a id="10-exam"></a>
## ۱۰. الگوی عمومی حل مسئله در آزمون

**زنجیره طلایی:** Requirement → Architecture Driver → Alternatives → Decision → C4 → ADR → Risk → Test

### راهنمای تشخیص مسئله

| عبارت در صورت مسئله | موضوع قابل بررسی |
|---|---|
| کاربران زیاد / افزایش بار | Scalability، Capacity |
| سریع / کم‌تأخیر | Performance |
| همیشه در دسترس | Availability، Failover |
| اطلاعات حساس | Security، Privacy |
| توسعه و تغییر آینده | Maintainability، Extensibility |
| عملیات طولانی | Async Processing |
| عملیات همزمان | Concurrency |
| عملیات مالی / چند مرحله وابسته | Atomicity، Consistency |
| فایل حجیم | Object Storage |
| داده پرتکرار | Cache |
| جست‌وجوی پیشرفته | Search Engine |
| وابستگی خارجی | Timeout، Retry، Circuit Breaker |
| خرابی بخشی از سیستم | Resilience، Isolation |
| محیط‌های مختلف | Portability |
| چند زبان / کاربری آسان | Localization، Usability |
| تشخیص خطا | Observability |

این جدول پیشنهاد بررسی است، نه الزام استفاده از تکنولوژی خاص.

### مدیریت زمان پیشنهادی

| فعالیت | سهم | 30 min | 60 min | 90 min |
|---|---:|---:|---:|---:|
| Requirements & Scope | 15% | 4.5 | 9 | 13.5 |
| Architecture Alternatives | 10% | 3 | 6 | 9 |
| Context | 10% | 3 | 6 | 9 |
| Container | 20% | 6 | 12 | 18 |
| Component & Code | 15% | 4.5 | 9 | 13.5 |
| Dynamic & Deployment | 10% | 3 | 6 | 9 |
| ADR | 15% | 4.5 | 9 | 13.5 |
| Risk & Review | 5% | 1.5 | 3 | 4.5 |

اگر تمام سطوح الزامی نیستند، Context، Container، ADRهای اصلی و سناریوی بحرانی را در اولویت قرار بده. مدت واقعی آزمون مشخص نشده و این تقسیم زمان پیشنهادی است.

### چک‌لیست نهایی (GitHub Markdown)

#### Requirements
- [ ] هدف و مرز سیستم مشخص است.
- [ ] FR و NFR تفکیک شده‌اند.
- [ ] Actors و External Systems مشخص هستند.
- [ ] In Scope / Out of Scope مشخص هستند.
- [ ] فرضیات، محدودیت‌ها و ظرفیت تخمین زده شده‌اند.
- [ ] ویژگی‌های کیفی دارای سناریو و معیار پذیرش هستند.

#### Architecture & C4
- [ ] گزینه‌های معماری و Trade-off مقایسه شده‌اند.
- [ ] Context فاقد جزئیات داخلی غیرضروری است.
- [ ] Containerها مسئولیت و فناوری دارند.
- [ ] روابط، جهت و پروتکل مشخص دارند.
- [ ] مالکیت داده‌ها و مرز تراکنش مشخص است.
- [ ] ارتباط Sync / Async تعیین شده است.
- [ ] Component و Code برای بخش بحرانی طراحی شده‌اند.
- [ ] Dynamic برای Happy Path و Failure Path وجود دارد.
- [ ] Deployment و نقاط شکست بررسی شده‌اند.
- [ ] نام و مسئولیت اجزا در تمام نماها سازگار است.

#### ADR
- [ ] Context و Architecture Driver مشخص است.
- [ ] Alternatives و دلیل رد آن‌ها مشخص است.
- [ ] Decision واضح و قابل دفاع است.
- [ ] Consequences مثبت و منفی بیان شده‌اند.
- [ ] Mitigation و روش اعتبارسنجی مشخص است.

#### Quality Attributes
- [ ] Authentication و Resource Authorization بررسی شده‌اند.
- [ ] Privacy، Retention و حذف داده بررسی شده‌اند.
- [ ] Performance و Scaling تحلیل شده‌اند.
- [ ] Concurrency، Atomicity و Consistency بررسی شده‌اند.
- [ ] Timeout، Retry و Idempotency تعیین شده‌اند.
- [ ] Robustness و Graceful Degradation بررسی شده‌اند.
- [ ] Usability، Accessibility و Localization بررسی شده‌اند.
- [ ] Portability و Maintainability بررسی شده‌اند.
- [ ] Logging، Metrics و Tracing تعیین شده‌اند.
- [ ] Backup، Failover و RPO/RTO تعریف شده‌اند.

#### Validation
- [ ] ریسک‌ها اولویت‌بندی شده‌اند.
- [ ] تست عملکردی و کیفی تعریف شده است.
- [ ] سناریوهای امنیت، همزمانی و شکست پوشش داده شده‌اند.
- [ ] تصمیمات ADR با نمودارها سازگار هستند.
- [ ] فرضیات و محدودیت‌های طراحی در تحویل نهایی ذکر شده‌اند.

### پنج سؤال طلایی آزمون

1. **What?** چه چیزی باید طراحی شود؟
2. **Why?** چرا این گزینه انتخاب شده است و جایگزین چیست؟
3. **How?** اجزا چگونه همکاری می‌کنند؟
4. **What if?** در شرایط شکست چه اتفاقی می‌افتد؟
5. **How to Verify?** چگونه تحقق نیازمندی را اثبات می‌کنیم؟

## منابع و محدودیت‌ها

- [C4 Model](https://c4model.com/)
- [PlantUML](https://plantuml.com/)
- [C4-PlantUML](https://github.com/plantuml-stdlib/C4-PlantUML)
- [ADR](https://adr.github.io/)
- [Draw.io](https://app.diagrams.net/)

این سند جمع‌بندی مستقل و فشرده پاسخ قبلی است. کدهای PlantUML به‌صورت متنی ارائه شده‌اند و Render یا Import آن‌ها در Draw.io در این محیط آزمایش نشده است. ظرفیت، انتخاب تکنولوژی، SLA/SLO، زمان آزمون و سیاست‌های Retention فرضی هستند. طراحی فیزیکی کامل، هزینه‌سنجی و تست اجرایی خارج از محدوده این سند است.

**اصل نهایی:** تعداد سرویس‌ها یا Patternها معیار موفقیت نیست؛ ارتباط قابل دفاع بین نیازمندی، تصمیم معماری، پیامد، ریسک و تست اهمیت دارد.
