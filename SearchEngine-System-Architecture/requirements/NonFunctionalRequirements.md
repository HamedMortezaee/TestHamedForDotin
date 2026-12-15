# Non-Functional Requirements

| ID | Quality Attribute | هدف پیشنهادی |
|---|---|---|
| NFR-01 | Performance | P95 < 300ms در مسیر جست‌وجو |
| NFR-02 | Scalability | 5000 QPS در پیک |
| NFR-03 | Availability | 99.99% برای Search API؛ با تعریف SLI انتها به انتها |
| NFR-04 | Reliability | وظایف پذیرفته‌شده در خرابی‌های معمول از دست نروند |
| NFR-05 | Resilience | خرابی Crawling مانع Search نشود |
| NFR-06 | Security / Privacy | کنترل SSRF، XSS، تزریق، دسترسی و حداقل‌سازی داده |
| NFR-07 | Freshness | 95% صفحات اولویت‌دار واجد شرایط تا 15 دقیقه پس از کشف قابل جست‌وجو باشند |
| NFR-08 | Recovery | RTO=15min و RPO=5min برای داده حیاتی در سناریوی DR |
| NFR-09 | Maintainability / Portability | تغییر مستقل Ranking و استقرار کانتینری |
| NFR-10 | Localization / Usability | فارسی، انگلیسی، RTL، دسترسی با صفحه‌کلید |
| NFR-11 | Observability | Logs, Metrics, Traces و هشدار SLO |

**فرضیات:** اعداد فوق قراردادی و نیازمند تأیید هستند. هدف RTO بحران منطقه‌ای با بودجه توقف ماهانه 99.99% (4.32 دقیقه) سازگار نیست اگر بحران در همان SLO محاسبه شود؛ برای پوشش آن باید Failover سریع‌تر یا SLO واقع‌بینانه‌تر تعیین شود.
