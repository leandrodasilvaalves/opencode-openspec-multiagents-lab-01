# Tasks

> Re-derivado do `design.md` aprovado. **Artefato em portugues; identificadores em ingles.** Sem testes unitários nesta etapa. Build `dotnet build --no-restore`. **Regra de Ouro.**

## 1. Fundacao dos ValueObjects

- [ ] 1.1 Implementar `Sku` (trim, nao-vazio); verificar com `dotnet build --no-restore`
- [ ] 1.2 Implementar `NomeDoProduto` (trim, nao-vazio); verificar com `dotnet build --no-restore`

## 2. Agregado Product

- [ ] 2.1 Implementar `Product : Entity` com `Create`, `Register` (obrigatorios + validation) e evento `ProductRegistered`; verificar com `dotnet build --no-restore`
- [ ] 2.2 Implementar `Apply` do evento `ProductRegistered` para reidratar estado; verificar com `dotnet build --no-restore`

## 3. Verificacao

- [ ] 3.1 Compilar a solucao com `dotnet build --no-restore` e confirmar build sem erros

## Workflow follow-up

- Implementacao com `@ca-architect` + `/opsx-apply`.