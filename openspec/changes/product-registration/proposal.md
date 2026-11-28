# Proposal

## Why

Sistema precisa de domínio de cadastro de produtos com regras de validação explícitas e testáveis. A camada `Lab.Orders.Domain` já possui contratos base (`Customer` com VOs) mas não possui entidades de produto. Iniciar o agregado `Product` e seus value objects evita decisões implícitas sobre formato de SKU, nome, estoque e preços.

## What Changes

- Novo agregado de domínio `Product` com os dados: SKU, nome, quantidade em estoque, preço de custo e preço de venda.
- Value objects de domínio para `Sku`, `NomeDoProduto` (obrigatórios e trim), e regra de negócio para `QuantidadeEmEstoque` (≥ 0), `PrecoCusto` (≥ 0) e `PrecoVenda` (≥ 0 e ≥ Custo).
- Evento de domínio `ProductRegistered` ao registrar um novo produto.
- **Fora de escopo:** persistência, Application, API, Infraestrutura e testes unitários.

## Capabilities

### New Capabilities

- `product-registration`: cadastro de produto no domínio, com validação de SKU, nome, estoque e preços (regras de maioridade e consistência de valores).

### Modified Capabilities

Nenhuma. Esta change não altera requirements de specs existentes.

## Impact

- **Domain**: novo agregado `Product` e value objects (`Sku`, `NomeDoProduto`), com invariantes e exceções de domínio. Código em inglês; sem testes unitários nesta etapa.
- **Application/Infrastructure/Api**: não afetadas nesta change.
- Convenções: artefato em português; código em inglês; sem comentários; ver `AGENTS.md`.