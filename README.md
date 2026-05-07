# TesteTecnico

Este repositório contém as respostas do desafio técnico organizado por pastas (`Questao1` a `Questao6`).

## Questões

### Questao1
Identificar se uma string é palíndromo, sem usar métodos prontos como `Reverse`.

### Questao2
Gerar os X primeiros elementos da sequência de Fibonacci (ex.: X=5 → `0, 1, 1, 2, 3`).

### Questao3
Normalizar um texto “gritado” removendo repetições de `!` e `?` (ex.: `O que???!!!!!` → `O que?!`).

### Questao4
Diferenças e exemplos práticos entre:
- `View`
- `Table-valued Function`
- `Stored Procedure`
- `Trigger`

Resposta em `Questao4/Resposta.txt`.

### Questao5
Procedure `sp_FinalizarOrcamento` seguindo as regras de validação e atualização do orçamento.

Resposta em `Questao5/Procedure-sp_FinalizarOrcamento.sql`.

### Questao6
API .NET para cadastro de orçamento com validações e cálculo do total.

Endpoint: `POST /api/orcamentos`

Exemplo de payload:
```json
{
  "clienteId": 10,
  "veiculoId": 25,
  "itens": [
    { "descricao": "Troca de óleo", "quantidade": 1, "valorUnitario": 120.00 },
    { "descricao": "Filtro de óleo", "quantidade": 1, "valorUnitario": 45.00 }
  ]
}
```

## Como executar

- Projetos `Questao1` a `Questao3`: console apps.
- `Questao6`: API ASP.NET Core. Execute o projeto e envie o `POST` conforme exemplo.

### Swagger (Questao6)

- Execute o projeto `Questao6`.
- Acesse `https://localhost:{porta}/swagger` para a UI do Swagger.
