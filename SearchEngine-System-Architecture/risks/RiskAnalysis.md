# Risks

- هزینه عملیاتی چند مخزن و Kafka؛ برای مقیاس کمتر Modular Monolith + Queue ساده ارزیابی شود.
- PostgreSQL Frontier ممکن است گلوگاه شود؛ Partitioning، Benchmark و در صورت نیاز Sharding.
- کیفیت Ranking و Near-duplicate نیازمند داده برچسب‌خورده؛ Link Authority در این طرح الگوریتم مستقل ندارد.
- Retention، زمان حذف فوری، حقوق محتوا و الزامات قانونی نیازمند تعیین سیاست سازمانی است.
- تعداد Node/Shard و اهداف RTO/RPO/SLO اثبات نشده‌اند؛ Load Test و Failover ضروری است.
- تصاویر C4 با Graphviz از ساختار طراحی تولید شده‌اند، نه Render مستقیم PlantUML؛ منابع DOT و PlantUML همراه بسته هستند. تصاویر سطح 4 خلاصه وابستگی‌ها هستند. پیاده‌سازی، تست بار و اعتبارسنجی عملی زیرساخت انجام نشده است.
