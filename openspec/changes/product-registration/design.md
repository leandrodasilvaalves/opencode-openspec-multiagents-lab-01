# Design

## Context

A camada `Lab.Orders.Domain` já possui contratos base (`Customer` com value objects) e a skill `dotnet-domain-modeling` estabelece o padrão de `Entity<T>`, `ValueObject<T>`, `Validatable` e eventos de domínio. Esta change introduz o agregado `Product` seguindo esse padrão, com value objects `Sku` e `NomeDoProduto` e campos primitivos `StockQuantity`, `CostPrice`, `SalePrice`. Escopo **só Domain**; **sem testes unitários** nesta etapa.

Stack: **.NET 10, C# 14, Nullable habilitado**; build `dotnet build --no-restore`; **Regra de Ouro** (verificado por `@dotnet-reviewer`). Escopo **só Domain**; **sem testes unitários** nesta etapa. Código 100% em inglês; artefatos em português; **sem comentários/XML doc**.

## Goals / Non-Goals

**Goals:**
- Modelar `Product` como agregado com invariantes de SKU, nome, estoque e preços.
- Isolar regras de formato em value objects reutilizáveis (`Sku`, `NomeDoProduto`).
- Bootstrap dos contratos base da skill (já existentes no projeto, mas usados aqui para consistência).
- Emitir evento `ProductRegistered` ao registrar um novo produto.

**Non-Goals:**
- Persistência, Application, API, Infraestrutura e testes unitários.
- Documento (CPF/CNPJ) e endereço (tratados em outra change).
- Validar formato complexo de SKU (apenas não-vazio/trimming).
- Inserir lógica de negócio aplicacional (ex.: descontos, promoções).

## Decisions

### 1. ValueObjects vs campos primitivos

**Decisão:** Utilizar `ValueObject<string>` para `Sku` e `NomeDoProduto`; `decimal` puro para `StockQuantity`, `CostPrice` e `SalePrice`.

**Racional:** As regras de validação são simples (não-vazio, trim, ≥ 0). Usar VO para os campos de string traz consistência com o padrão existente (`FullName`, `Email`, `PhoneNumber` do change `cadastro-de-clientes`). Campos numéricos com regra unária (`≥ 0`) são mantidos como `decimal` para evitar camadas de abstração desnecessárias, já que o cross-constraint `SalePrice ≥ CostPrice` precisa ser validado no Entity.

**Alternativa considerada:** Usar `ValueObject<decimal>` para todos os preços e estoque. Descartada por adicionar 3 arquivos desnecessários quando a regra é unária e o constraint cruzado precisa de validação no Entity de qualquer forma.

### 2. Estrutura do Aggregate `Product`

**Decisão:** `Product : Entity<Guid>` com factory method `Create(...)` e método `Register()`.

**Racional:** Segue o padrão `Entity<T>` com ctor protegido para ORM, e comportamento mutável através de métodos públicos. O constructor `Product(...)` recebe todos os parâmetros e chama `Validate()` + `AddEvent(...)`. Isso separa a responsabilidade de "criar um produto" da responsabilidade de "registrar um evento", mantendo o `Apply` puro para reidratação.

**Alternativa considerada:** Entity com construtor público direto. Descartada porque viola a encapsulamento do pattern `Entity<T>` e dificulta a injeção de invariantes via factory.

### 3. Evento de domínio

**Decisão:** Emitir `ProductRegistered : Event<Product>` com snapshot dos campos primordiais.

**Racional:** Consistente com o evento `CustomerRegistered` do change anterior. O snapshot permite reidratação do estado sem bater no banco desnecessariamente.

**Alternativa sem evento:** Descartada porque o domínio do laboratório utiliza event sourcing leve e a ausência quebraria o pattern estabelecido.

### 4. Validação de constraint cruzado (SalePrice ≥ CostPrice)

**Decisão:** A validação `SalePrice >= CostPrice` fica exclusivamente no `ValidateRules()` do Entity `Product`, não nos ValueObjects.

**Racional:** ValueObjects são independentes e não têm conhecimento um do outro. O constraint de consistência entre dois campos diferentes pertence ao Aggregate Root. Os VOs garantem individualmente `>= 0` em seus construtores.

**Alternativa:** Adicionar o constraint em um VO Money compartilhado. Descartada porque violaria a single responsibility do VO e exigiria injeência de dependência entre VOs.

## Risks / Trade-offs

- [Sku/VOs podem aceitar strings não-alfanuméricas sem validação de formato] → Mitigar validando no ctor do VO apenas non-empty + trim; formato explícito pode ser adicionado depois se necessário.
- [Constraint SalePrice ≥ CostPrice validado apenas no Entity] → Se o Entity for bypassado (ex.: EF Core materialização direta), a invariante pode ser violada. Mitigar com validação em repository save ou trigger de banco se ficar crítico.
- [Ausência de testes unitários nesta etapa] → A change declara explicitamente "sem testes unitários nesta etapa"; risco de regressão não detectado, mas decisão deliberada do escopo.

## Migration Plan / Reversibilidade

Sem dados/código anterior. Rollback = não aplicar a change. Reversível: contratos base (`Sku`, `NomeDoProduto`, `Product`) podem ser removidos; evento `ProductRegistered` pode ser ignorado sem impacto externo imediato.

## Open Questions

Nenhum. Todas as decisões de design foram tomadas com base nos requisitos conhecidos e no pattern existente do projeto.