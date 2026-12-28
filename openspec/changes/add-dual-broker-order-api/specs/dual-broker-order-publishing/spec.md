# Spec Delta

## Purpose

Defines how a newly created order is published to RabbitMQ and Azure Service Bus.

## ADDED Requirements

### Requirement: Publish the order-created event to both brokers

The system SHALL publish the same order-created event to RabbitMQ and Azure Service Bus for a successfully created order.

#### Scenario: Both broker publications succeed
- **WHEN** a valid order is created and both broker publication operations complete successfully
- **THEN** RabbitMQ receives the order-created event
- **AND** Azure Service Bus receives the same order-created event
- **AND** the event identifies the created order and its creation timestamp

#### Scenario: One broker publication fails
- **WHEN** a valid order is created and either broker publication operation fails
- **THEN** the system reports a publication failure
- **AND** the problem details use the `Orders.PublishingFailed` error code
- **AND** the response status is `503 Service Unavailable`

### Requirement: Publish brokers concurrently

The system SHALL start the RabbitMQ and Azure Service Bus publication operations without waiting for one broker to finish before starting the other.

#### Scenario: Broker operations overlap
- **WHEN** a valid order is created and both broker endpoints are reachable
- **THEN** both publication operations are started for the same order-created event
- **AND** the create operation completes only after both publication operations finish
