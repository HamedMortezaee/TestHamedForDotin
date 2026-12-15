# ADR-002 — SearchStorage

Status: Accepted (proposed design)

## Context and alternatives
Full-text در 100M سند؛ PostgreSQL FTS، Elasticsearch، Custom

## Decision and rationale
OpenSearch؛ Inverted Index و Sharding

## Consequences and mitigation
هزینه Cluster؛ Benchmark و Snapshot

## Validation
See [Test Strategy](../testing/TestStrategy.md).
