namespace TesteDotNetArtium;

public class Pedido
{
    public long Id { get; set; }
    public string Cliente { get; set; } = string.Empty;
    private readonly List<ItemPedido> _itens = [];
    public IReadOnlyList<ItemPedido> Itens => _itens;

    // AdicionarItem(item) - adiciona um item ao pedido após validações
    public bool AdicionarItem(ItemPedido item)
    {
        // item nulo
        if (item is null)
        {
            Console.WriteLine("VALIDACAO NOK >>> Item não adicionado: item nulo.");
            return false;
        }

        // descrição vazia ou nula
        if (string.IsNullOrWhiteSpace(item.Descricao))
        {
            Console.WriteLine("VALIDACAO NOK >>> Item não adicionado: descrição inválida.");
            return false;
        }

        // quantidade deve ser positiva
        if (item.Quantidade <= 0)
        {
            Console.WriteLine($"VALIDACAO NOK >>> Item '{item.Descricao}' não adicionado: quantidade deve ser > 0.");
            return false;
        }

        // preço unitário deve ser positivo
        if (item.PrecoUnitario <= 0)
        {
            Console.WriteLine($"VALIDACAO NOK >>> Item '{item.Descricao}' não adicionado: preço unitário deve ser > 0.");
            return false;
        }

        // OK, adiciona na lista interna
        _itens.Add(item);
        Console.WriteLine($"VALIDACAO OK >>> Item adicionado: {item.Descricao} (Qtd: {item.Quantidade}, Preço: {item.PrecoUnitario:C})");
        return true;
    }

    // CalcularTotal() - soma dos subtotais de todos os itens usando lambda e LINQ
    public decimal CalcularTotal()
    {
        return _itens.Sum(item => item.Subtotal);
    }

    // QuantidadeTotalUnidades() - soma das quantidades de todos os itens usando lambda e LINQ
    public int QuantidadeTotalUnidades()
    {
        return _itens.Sum(item => item.Quantidade);
    }
}
