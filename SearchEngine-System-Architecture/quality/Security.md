# Security

 مقصد URL و IP حل‌شده و همه Redirectها اعتبارسنجی شوند؛ Egress شبکه داخلی، loopback و metadata endpoint را مسدود کند. robots.txt مجوز دسترسی نیست. HTML خروجی Encode/Sanitize شود؛ Query DSL از ورودی کنترل‌نشده تولید نشود. نقش‌های مدیر، اپراتور، ناظر و Auditor مجزا باشند. حذف ضروری سند نباید به TTL عادی Cache وابسته باشد؛ suppression/invalidations و fail-closed برای نتایج مشکوک طراحی شود.


TLS, MFA, RBAC, WAF, private data networks, secret rotation and audit trails.
