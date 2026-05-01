# MobilityTicketing Review Codebase

This repository is the foundation for a mobility and ticketing platform. It combines a customer-facing API, an operator portal API surface, relational persistence, document read models, a key-value availability store, and asynchronous projection workers.

The system is a early-stage codebase rather than a production system. You should review both the design brief and the implementation from a data-centric perspective.

## System scope

The platform supports:

- Journey search across bus, tram, and train lines.
- Real-time-ish availability lookup.
- Digital ticket purchase and validation.
- Operator timetable maintenance.
- Usage and revenue reporting.

## Repository map

```text
src/
  MobilityTicketing.Api/             HTTP API foundation
  MobilityTicketing.Application/     use cases, commands, read/write abstractions
  MobilityTicketing.Domain/          domain entities and event contracts
  MobilityTicketing.Infrastructure/  PostgreSQL, MongoDB, Redis, event publishing
  MobilityTicketing.Worker/          projection/background worker foundation

database/
  postgres/                          SQL schema and reporting objects
  mongo/                             example read-model documents
  redis/                             keyspace conventions

design/
  SystemDesignBrief.md               data-centric design brief
  diagrams/                          Mermaid diagrams

assignment/
  StudentReviewAssignment.md          suggested student task text
```

## Review focus

When reviewing, focus on data access patterns, schema design, constraints, indexes, transactions, consistency boundaries, CQRS/read-model management, NoSQL document shape, key-value modelling, distributed data management, and operational scaling.

This foundation is not expected to run without additional work. The value is in reviewing the architecture, implementation decisions, and migration/design artifacts.
