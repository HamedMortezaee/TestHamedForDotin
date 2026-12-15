# Disaster Recovery

RTO=15min / RPO=5min اهداف فرضی بحران منطقه‌ای هستند؛ با SLO ماهانه 99.99% در صورت احتساب همان بحران ناسازگارند. PostgreSQL PITR/WAL، Object Storage replication، OpenSearch snapshots و replay رویدادها. بازیابی باید با نسخه‌های معتبر و tombstoneها انجام شود؛ تست restore و اندازه‌گیری RTO/RPO ضروری است.
