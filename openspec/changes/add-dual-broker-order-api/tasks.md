# Tasks

## 1. Establish CQRS and persistence foundations

- [ ] 1.1 Add the custom `ICommand`, `IQuery`, handler, and decorator abstractions required by the repository conventions, then verify the solution builds.
- [ ] 1.2 Add `IApplicationDbContext` and migrate order persistence away from `IOrderRepository`, then verify the existing cancellation behavior still passes.
- [ ] 1.3 Extend the `Order` aggregate and EF Core mapping to support creation and retrieval, and verify focused persistence tests cover valid and missing orders.
- [ ] 1.4 Add FluentValidation and the `CreateOrderCommandValidator`, then verify invalid create requests return `Orders.ValidationFailed` with `400 Bad Request`.

## 2. Implement order create/read use cases and endpoints

- [ ] 2.1 Implement `CreateOrderCommandHandler` and `GetOrderQueryHandler` as internal sealed primary-constructor handlers, then verify their focused tests pass.
- [ ] 2.2 Add `POST /api/orders` and `GET /api/orders/{id}` minimal API endpoints, then verify `201 Created`, `200 OK`, and `404 Not Found` behavior.
- [ ] 2.3 Register handlers and decorators through Scrutor assembly scanning, then verify no handler is registered manually and the API starts successfully.

## 3. Implement concurrent dual-broker publication

- [ ] 3.1 Add RabbitMQ and Azure Service Bus packages, broker configuration options, and the `OrderCreatedEvent` contract, then verify dependency restore and build succeed.
- [ ] 3.2 Implement `RabbitMqOrderEventPublisher` and `AzureServiceBusOrderEventPublisher`, then verify each adapter serializes and publishes the same event contract.
- [ ] 3.3 Implement `DualOrderEventPublisher` with concurrent broker calls, then verify both calls start and completion waits for both.
- [ ] 3.4 Connect create handling to `IOrderEventPublisher`, then verify successful create returns `201` only after both publishers complete and publication failure maps to `Orders.PublishingFailed`/`503`.

## 4. Implement broker consumers and processing semantics

- [ ] 4.1 Implement `OrderCreatedEventProcessor` and its `IOrderEventProcessor` application port, then verify valid events process successfully and failures return a failure result.
- [ ] 4.2 Implement RabbitMQ consumption with acknowledgement after success and reject-with-requeue-disabled after failure, then verify both branches with focused tests.
- [ ] 4.3 Implement Azure Service Bus consumption with complete-after-success and dead-letter-after-failure, then verify both branches with focused tests.
- [ ] 4.4 Host both consumers with cancellation-aware startup/shutdown, then verify shutdown stops new deliveries, waits for in-flight work, and disposes broker clients.

## 5. Integration verification and documentation

- [ ] 5.1 Add HTTP and broker-adapter test doubles for end-to-end create/publish behavior, then verify the API publishes the same event to both broker abstractions.
- [ ] 5.2 Add consumer integration tests for RabbitMQ and Azure Service Bus acknowledgement, discard, and graceful shutdown semantics, then verify all scenarios pass.
- [ ] 5.3 Run the full solution build and test suite, then verify there are no warnings or failed tests.
- [ ] 5.4 Review the design's SOLID table against the delivered classes and update the design if any concrete class or responsibility changed.
