# Exam Checklist

- [ ] Problem / Scope / Actors / External Systems
- [ ] Assumptions / FR / NFR با معیار قابل اندازه‌گیری
- [ ] Capacity: QPS, Data Volume, Growth
- [ ] Architecture Drivers و انتخاب سبک معماری
- [ ] C1: System Boundary و روابط خارجی
- [ ] C2: Container Responsibilities، Data Ownership و Protocols
- [ ] C3: Componentهای بحرانی
- [ ] C4: کلاس‌ها و Interfaceهای منتخب
- [ ] Runtime: Happy Path، Failure، Recovery
- [ ] Security / Privacy / Concurrency / Atomicity
- [ ] Performance / Scalability / Availability / Resilience
- [ ] Localization / Usability / Portability / Maintainability
- [ ] ADR: Context، Alternatives، Decision، Consequences، Mitigation
- [ ] Test Strategy و Traceability: Requirement → Design → ADR → Test
- [ ] Risks، Trade-offs، محدودیت‌ها و فرضیات حل‌نشده

### مدیریت زمان نمونه (60 دقیقه، فرضی)

| بخش | دقیقه |
|---|---:|
| تحلیل، FR/NFR و ظرفیت | 9 |
| Architecture + C1 | 6 |
| C2 | 12 |
| C3 | 9 |
| C4 | 6 |
| سناریوهای Runtime و Failure | 6 |
| ADR | 9 |
| بازبینی | 3 |

**قاعده طلایی:** برای هر انتخاب، What / Why / Alternatives / Trade-offs / Failure / Validation را پاسخ بده. تکنولوژی به خودی خود راهکار معماری نیست.
