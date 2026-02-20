# TesteDotNetArtium

Teste tecnico em C# / .NET 8 feito como Console App.

## O que tem aqui

O projeto esta dividido em 3 partes, conforme o enunciado do teste:

### Parte 1 - Conceitos rapidos

Respostas teoricas sobre C# (class vs record, null reference, IEnumerable vs List, DI, exceptions vs validacao).
As respostas ficam no arquivo `Parte1_Conceitos_Rapidos.txt` e sao lidas e exibidas no console em tempo de execucao.

### Parte 2 - Mini controle de pedidos

Implementacao de um sistema simples de pedidos com:

- `ItemPedido.cs` - modelo do item (descricao, quantidade, preco unitario, subtotal calculado)
- `Pedido.cs` - modelo do pedido com lista encapsulada, validacoes no AdicionarItem() e calculos com LINQ
- Validacoes: descricao vazia, quantidade <= 0, preco <= 0
- Usa `decimal` para valores monetarios
- Lista privada exposta como `IReadOnlyList<T>` para proteger a integridade

### Parte 3 - Refatoracao da calculadora de desconto

- `CalculadoraDesconto.cs` contem a versao original (com os problemas) e a versao refatorada
- Problemas da original: cadeia de if/else que viola Open/Closed, strings magicas frageis
- Solucao: enum `TipoCliente` + `Dictionary<TipoCliente, decimal>` para mapear descontos

## Tecnologias

- .NET 8 / C# 12
- Console App (top-level statements)
- LINQ (Sum, Select, Where)

## Como rodar

```
dotnet run
```

O programa exibe cada parte separadamente, avancando com qualquer tecla.

## Estrutura

```
Program.cs                      -> ponto de entrada, demo das 3 partes
ItemPedido.cs                   -> modelo do item
Pedido.cs                       -> modelo do pedido + validacoes + calculos
CalculadoraDesconto.cs          -> versao original + refatorada
Parte1_Conceitos_Rapidos.txt    -> respostas teoricas da parte 1
```
