# Spec Delta

## Purpose

Defines reliable processing of order-created events received from RabbitMQ and Azure Service Bus.

## ADDED Requirements

### Requirement: Consume order-created events from both brokers

The system SHALL process order-created events received from RabbitMQ and Azure Service Bus through the same event contract.

#### Scenario: RabbitMQ event is processed
- **WHEN** RabbitMQ delivers a valid order-created event
- **THEN** the system processes the event
- **AND** the event identifier and payload are the same as the published event

#### Scenario: Azure Service Bus event is processed
- **WHEN** Azure Service Bus delivers a valid order-created event
- **THEN** the system processes the event
- **AND** the event identifier and payload are the same as the published event

### Requirement: Acknowledge only successful processing

The system SHALL acknowledge a broker message only when processing completes successfully.

#### Scenario: Successful processing is acknowledged
- **WHEN** a valid order-created event is processed without an error
- **THEN** the system acknowledges the RabbitMQ message or completes the Azure Service Bus message

### Requirement: Discard failed messages without requeue

The system SHALL discard a message without requeueing it when processing fails.

#### Scenario: Processing failure is discarded
- **WHEN** processing a delivered order-created event throws an error or returns a failure
- **THEN** the system rejects the RabbitMQ message with requeue disabled
- **AND** the system discards the Azure Service Bus message without requeueing it
- **AND** the failure is recorded with the `Orders.EventProcessingFailed` error code
- **AND** no HTTP status applies because this is a background consumer operation

### Requirement: Stop consumers gracefully

The system SHALL stop both consumers gracefully during application shutdown.

#### Scenario: Application shutdown begins
- **WHEN** the application receives a shutdown signal
- **THEN** the system stops accepting new broker deliveries
- **AND** the system waits for already-started processing to finish
- **AND** the system closes broker consumers and clients before shutdown completes
