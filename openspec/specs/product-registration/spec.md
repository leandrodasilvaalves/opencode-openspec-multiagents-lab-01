# product-registration Specification

## Purpose
Sistema precisa de dominio de cadastro de produtos com regras de validacao explicitas e testaveis. A camada `Lab.Orders.Domain` ja possui contratos base (`Customer` com VOs) mas nao possui entidades de produto. Iniciar o agregado `Product` e seus value objects evita decisoes implicitas sobre formato de SKU, nome, estoque e precos.

## Requirements

### Requirement: Product Aggregate
The system SHALL model Product as an aggregate root with SKU, name, stock quantity, cost price and sale price fields.

#### Scenario: Product creation via Create method
- **WHEN** a new Product is created via the Create factory method
- **THEN** the product is initialized with valid SKU, name, stock quantity, cost price and sale price

#### Scenario: Product registration via Register method
- **WHEN** the Register(IRegisterProduct command) method is called
- **THEN** the product state is updated and a ProductRegistered event is emitted

### Requirement: Sku Value Object
The system SHALL validate SKU as a non-empty trimmed string.

#### Scenario: SKU validation
- **WHEN** a SKU string is provided
- **THEN** the SKU is trimmed and validated as non-empty

### Requirement: ProductName Value Object
The system SHALL validate ProductName as a non-empty trimmed string.

#### Scenario: ProductName validation
- **WHEN** a ProductName string is provided
- **THEN** the name is trimmed and validated as non-empty

### Requirement: ProductRegistered Event
The system SHALL emit a ProductRegistered event when a product is registered.

#### Scenario: Event emission
- **WHEN** the Register method completes successfully
- **THEN** the ProductRegistered event is added to the product's events collection

### Requirement: Cross-constraint Validation
The system SHALL ensure SalePrice >= CostPrice.

#### Scenario: Price consistency
- **WHEN** the product's SalePrice is set
- **THEN** the SalePrice must be greater than or equal to the CostPrice
