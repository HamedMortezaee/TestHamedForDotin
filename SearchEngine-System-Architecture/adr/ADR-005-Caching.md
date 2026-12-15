# ADR-005 — Caching

Status: Accepted (proposed design)

## Context and alternatives
جست‌وجوی تکراری؛ No Cache، Local Cache

## Decision and rationale
Redis Cache-aside؛ کاهش بار

## Consequences and mitigation
Stale/Stampede؛ TTL/Jitter، Coalescing، Bypass

## Validation
See [Test Strategy](../testing/TestStrategy.md).
