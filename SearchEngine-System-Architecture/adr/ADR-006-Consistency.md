# ADR-006 — Consistency

Status: Accepted (proposed design)

## Context and alternatives
چند مخزن؛ Distributed Transaction، Sync

## Decision and rationale
Eventual + Local ACID؛ Coupling کمتر

## Consequences and mitigation
تأخیر و تکرار؛ Idempotency، Outbox، Versioning

## Validation
See [Test Strategy](../testing/TestStrategy.md).
