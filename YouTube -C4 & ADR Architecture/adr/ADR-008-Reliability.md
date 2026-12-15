# ADR-008 — Reliability

**Status:** Accepted (exercise)

## Context & Alternatives

شکست بین DB و Broker؛ Dual Write / Distributed Tx / Outbox

## Decision

Transactional Outbox + Idempotent Consumer

## Consequences & Mitigation

تحمل تکرار؛ تأخیر و هزینه ذخیره؛ Inbox و Monitoring

[Back to guide](../README.md#7-adr)
