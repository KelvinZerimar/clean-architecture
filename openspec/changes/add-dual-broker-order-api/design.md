# Design

## Context

The current solution has a direct cancellation endpoint, an `IOrderRepository` abstraction, and an EF Core `AppDbContext` using an in-memory database. It has no CQRS handlers, FluentValidation, broker SDKs, or hosted consumers. The repository conventions require .NET 10, custom `ICommand`/`IQuery` abstractions, and inward-pointing Clean Architecture dependencies.

The proposal defines the observable behavior; the delta specs define the acceptance contract.

## Goals / Non-Goals

**Goals:**

- Add create/read order use cases through custom CQRS handlers and FluentValidation.
- Publish one `OrderCreated` integration event to RabbitMQ and Azure Service Bus concurrently.
- Consume that event from both brokers with acknowledgement on success and no-requeue discard on failure.
- Keep broker SDK types outside Application and Domain.
- Make shutdown deterministic for both hosted consumers.
- Explain how concrete classes satisfy SOLID.

**Non-Goals:**

- Adopt MediatR or downgrade the solution to .NET 8.
- Add an outbox/inbox, distributed transaction, exactly-once delivery, retry policy, or dead-letter routing policy.
- Provision RabbitMQ or Azure Service Bus infrastructure.
- Add authentication, authorization, or production deployment automation.

## Decisions

### Preserve the repository's CQRS and framework conventions

The solution will remain on .NET 10 and use the repository's custom `ICommand<T>`, `ICommandHandler<TCommand,TResponse>`, `IQuery<T>`, and `IQueryHandler<TQuery,TResponse>` abstractions. `CreateOrderCommandHandler` and `GetOrderQueryHandler` will be internal sealed handlers with primary constructors and be discovered by Scrutor. FluentValidation will validate commands before handler execution.

This preserves existing architectural conventions. MediatR is not introduced because it would require a separate CQRS model and would conflict with the repository's established interfaces.

### Use Application-owned ports and Infrastructure adapters

Application will define `IOrderEventPublisher`, `IOrderEventProcessor`, and the `OrderCreatedEvent` contract. Infrastructure will implement:

- `RabbitMqOrderEventPublisher`
- `AzureServiceBusOrderEventPublisher`
- `RabbitMqOrderConsumer`
- `AzureServiceBusOrderConsumer`

The consumers will depend on `IOrderEventProcessor`, while the create handler will depend on `IOrderEventPublisher`. SDK connection objects, queues/topics, and acknowledgement APIs remain in Infrastructure.

### Fan out publications concurrently

`DualOrderEventPublisher` will compose the RabbitMQ and Azure Service Bus publisher implementations. It will start both `PublishAsync` calls and await them together. This starts both operations before either result is awaited. The create handler will complete only after both operations finish.

If either publication fails, the handler maps the failure to `Orders.PublishingFailed` and `503 Service Unavailable`. The order has already been persisted, so this design intentionally exposes the current lack of transactional outbox behavior as a known risk.

### Keep the event contract stable across brokers

`OrderCreatedEvent` will be an immutable Application contract containing the order identifier and creation timestamp. The same serialized payload will be sent to both brokers. Both consumers deserialize this contract and pass it to `IOrderEventProcessor`.

### Process, acknowledge, or discard at the broker boundary

`OrderCreatedEventProcessor` owns event-processing behavior and returns a `Result`. Broker consumers own transport acknowledgement:

- After successful processing, RabbitMQ acknowledges the delivery and Azure Service Bus completes the message.
- After processing failure, RabbitMQ rejects with requeue disabled and Azure Service Bus dead-letters the message. Both operations remove the delivery from normal requeue behavior.
- Consumer failures are logged with `Orders.EventProcessingFailed`.

### Make hosted consumers shutdown-safe

Both broker consumers will be hosted services that stop accepting deliveries on cancellation, await in-flight processing, and dispose their broker clients. The host's application stopping token will drive cancellation, and `StopAsync` will wait for the consumer's `ExecuteTask` to finish.

### SOLID rationale

- **SRP:** `CreateOrderCommandHandler` owns the create use case; `OrderCreatedEventProcessor` owns event processing; `RabbitMqOrderEventPublisher` owns RabbitMQ transport; `AzureServiceBusOrderEventPublisher` owns Azure transport.
- **OCP:** `DualOrderEventPublisher` composes `IOrderEventPublisher` implementations. A new broker can be added as another implementation without changing the create handler.
- **LSP:** RabbitMQ and Azure Service Bus implementations satisfy the same `IOrderEventPublisher.PublishAsync` contract and can be substituted independently.
- **ISP:** `IOrderEventPublisher` exposes publication only, `IOrderEventProcessor` exposes processing only, and consumer lifecycle is separated from processing.
- **DIP:** `CreateOrderCommandHandler` depends on `IApplicationDbContext` and `IOrderEventPublisher`; it never references RabbitMQ or Azure Service Bus SDK types.

## Risks / Trade-offs

- [Order persistence and broker publication are not atomic] → The initial design accepts a persisted order with a failed publication. A future outbox can close this gap without changing the endpoint contract.
- [A failed broker can delay the create response] → `Task.WhenAll` waits for both operations, so the create operation cannot return before both finish.
- [Azure Service Bus dead-lettering is not a physical delete] → It removes the message from normal delivery and preserves failure evidence; no requeue occurs.
- [Consumer processing is not retryable] → The requirement calls for discard without requeue, so transient failures are intentionally not retried.
- [No broker topology provisioning] → The deployment environment must already provide the configured queues/topics and credentials.

## Migration Plan

1. Add Application CQRS abstractions, command/query handlers, validators, and broker ports.
2. Add the order-created event contract and update persistence mapping for order creation/retrieval.
3. Add RabbitMQ and Azure Service Bus SDK adapters and configuration.
4. Register handlers, decorators, publishers, processors, and hosted consumers through existing DI conventions.
5. Add focused tests for endpoint behavior, concurrent dual publication, consumer acknowledgement/discard, and shutdown.
6. Roll back by disabling the hosted consumers and broker publisher registration, then reverting the added packages and registrations.
