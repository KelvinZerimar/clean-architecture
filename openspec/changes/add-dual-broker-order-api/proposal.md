# Proposal

## Why

The orders API currently provides only cancellation through a direct endpoint and has no durable order creation, retrieval, or broker integration. This change adds an observable order lifecycle and a dual-broker event flow so that created orders can be consumed from both RabbitMQ and Azure Service Bus.

## What Changes

- Add `POST /api/orders` to validate and create an order, persist it, publish the resulting order-created event to RabbitMQ and Azure Service Bus, and return `201 Created`.
- Add `GET /api/orders/{id}` to return the stored order or `404 Not Found`.
- Add a consumer for each broker that processes the same order-created event contract.
- On successful processing, acknowledge the broker message; on processing failure, discard the message without requeueing.
- Ensure both consumers stop gracefully during application shutdown.
- Preserve the repository's current .NET 10 target and custom CQRS abstractions. The requested .NET 8 and MediatR direction is intentionally not adopted because it conflicts with the existing project conventions; this proposal records that deviation.
- Add focused automated coverage for endpoint behavior, dual publication, consumer acknowledgement/discard semantics, and graceful shutdown.

## Capabilities

### New Capabilities

- `order-management`: Create and retrieve orders through REST endpoints with validation and persistence.
- `dual-broker-order-publishing`: Publish one order-created event concurrently to RabbitMQ and Azure Service Bus.
- `order-event-consumption`: Consume order-created events from both brokers with success acknowledgement, failure discard, and graceful shutdown.

### Modified Capabilities

- None.

## Impact

- **Affected layers:** Domain, Application, Infrastructure, and Web.Api. The Domain owns order behavior and event data; Application owns commands, queries, validators, and broker abstractions; Infrastructure owns EF Core persistence plus RabbitMQ and Azure Service Bus adapters; Web.Api owns HTTP endpoints and hosted consumer wiring.
- **Affected APIs:** `POST /api/orders`, `GET /api/orders/{id}`.
- **Affected dependencies:** RabbitMQ client and Azure Service Bus SDK packages, plus configuration and hosted-service infrastructure. Existing EF Core and current project references remain in place.
- **Out of scope:** Migrating the solution to .NET 8, adopting MediatR, replacing the custom CQRS abstractions, broker topology provisioning, distributed transactions or exactly-once delivery, retries or dead-letter queue routing, authentication/authorization, and production deployment automation.
