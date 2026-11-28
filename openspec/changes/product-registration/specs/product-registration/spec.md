# Spec Delta

## Purpose

Define o cadastro de produtos no domínio, com validação de SKU, nome, quantidade em estoque e preços (regras de não-negatividade e consistência entre custo e venda).

## ADDED Requirements

### Requirement: Todos os campos são obrigatórios
O sistema DEVE (MUST) recusar o cadastro de um produto quando algum campo obrigatório (SKU, nome, quantidade, preço de custo, preço de venda) não for informado.

#### Campo SKU informado e aceito
- **GIVEN** que o SKU informado está preenchido
- **WHEN** o produto é cadastrado
- **THEN** o cadastro é aceito

#### Campo SKU ausente é recusado
- **GIVEN** que o SKU não foi informado
- **WHEN** o produto é cadastrado
- **THEN** o cadastro é recusado e uma mensagem indica que o SKU é obrigatório

#### Nome do produto informado e aceito
- **GIVEN** que o nome do produto informado está preenchido
- **WHEN** o produto é cadastrado
- **THEN** o cadastro é aceito

#### Nome do produto ausente é recusado
- **GIVEN** que o nome do produto não foi informado
- **WHEN** o produto é cadastrado
- **THEN** o cadastro é recusado e uma mensagem indica que o nome do produto é obrigatório

### Requirement: Preço de custo deve ser maior ou igual a zero
O sistema DEVE (MUST) aceitar somente preços de custo maiores ou iguais a zero.

#### Preço de custo válido (zero) é aceito
- **GIVEN** que o preço de custo informado é zero
- **WHEN** o produto é cadastrado
- **THEN** o cadastro é aceito

#### Preço de custo negativo é recusado
- **GIVEN** que o preço de custo informado é negativo
- **WHEN** o produto é cadastrado
- **THEN** o cadastro é recusado e uma mensagem indica que o preço de custo deve ser maior ou igual a zero

### Requirement: Preço de venda deve ser maior ou igual a zero
O sistema DEVE (MUST) aceitar somente preços de venda maiores ou iguais a zero.

#### Preço de venda válido (zero) é aceito
- **GIVEN** que o preço de venda informado é zero
- **WHEN** o produto é cadastrado
- **THEN** o cadastro é aceito

#### Preço de venda negativo é recusado
- **GIVEN** que o preço de venda informado é negativo
- **WHEN** o produto é cadastrado
- **THEN** o cadastro é recusado e uma mensagem indica que o preço de venda deve ser maior ou igual a zero

### Requirement: Preço de venda não pode ser menor que o preço de custo
O sistema DEVE (MUST) aceitar somente preços de venda maiores ou iguais ao preço de custo.

#### Preço de venda igual ao preço de custo é aceito
- **GIVEN** que o preço de venda informado é igual ao preço de custo
- **WHEN** o produto é cadastrado
- **THEN** o cadastro é aceito

#### Preço de venda menor que o preço de custo é recusado
- **GIVEN** que o preço de venda informado é menor que o preço de custo
- **WHEN** o produto é cadastrado
- **THEN** o cadastro é recusado e uma mensagem indica que o preço de venda deve ser maior ou igual ao preço de custo

### Requirement: Quantidade em estoque não pode ser negativa
O sistema DEVE (MUST) recusar o cadastro de um produto cuja quantidade em estoque for negativa.

#### Quantidade em estoque válida (zero) é aceita
- **GIVEN** que a quantidade em estoque informada é zero
- **WHEN** o produto é cadastrado
- **THEN** o cadastro é aceito

#### Quantidade em estoque negativa é recusada
- **GIVEN** que a quantidade em estoque informada é negativa
- **WHEN** o produto é cadastrado
- **THEN** o cadastro é recusado e uma mensagem indica que a quantidade em estoque não pode ser negativa