# Spec Delta

## Purpose

Defines the observable REST behavior for creating and retrieving orders.

## ADDED Requirements

### Requirement: Create an order

The system SHALL validate an order creation request, persist a valid order, and return `201 Created`.

#### Scenario: Valid order is created
- **WHEN** a client submits a valid order creation request
- **THEN** the system persists the order
- **AND** the response status is `201 Created`
- **AND** the response identifies the created order

#### Scenario: Invalid order is rejected
- **WHEN** a client submits an order creation request with invalid required fields or no order lines
- **THEN** the system returns `400 Bad Request`
- **AND** the problem details use the `Orders.ValidationFailed` error code

### Requirement: Retrieve an order

The system SHALL return an existing order by identifier or report that it does not exist.

#### Scenario: Existing order is returned
- **WHEN** a client requests the identifier of an existing order
- **THEN** the response status is `200 OK`
- **AND** the response contains the order and its lines

#### Scenario: Missing order is reported
- **WHEN** a client requests an identifier that has no stored order
- **THEN** the response status is `404 Not Found`
- **AND** the problem details use the `Orders.NotFound` error code
