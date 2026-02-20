namespace TesteDotNetArtium;

// VERSÃO ORIGINAL
public class CalculadoraDescontoOriginal
{
    // Problemas:
    //   1. "if/else if" cresce a cada novo tipo de cliente.
    //   2. Strings ("VIP", "NOVO", "FUNCIONARIO") são mais frágeis.
    public decimal AplicarDesconto(decimal valor, string tipoCliente)
    {
        if (tipoCliente == "VIP")
            return valor * 0.80m;
        else if (tipoCliente == "NOVO")
            return valor * 0.90m;
        else if (tipoCliente == "FUNCIONARIO")
            return valor * 0.70m;
        else
            return valor;
    }
}

// VERSÃO REFATORADA

// Enum para substituir strings
public enum TipoCliente
{
    Regular,
    Novo,
    Vip,
    Funcionario
}

// Usando Dictionary para mapear tipo de cliente e fator de desconto
public class CalculadoraDesconto
{
    private static readonly Dictionary<TipoCliente, decimal> _fatores = new()
    {
        { TipoCliente.Novo, 0.90m },            // 10% de desconto
        { TipoCliente.Vip, 0.80m },             // 20% de desconto
        { TipoCliente.Funcionario, 0.70m },     // 30% de desconto
    };

    public decimal AplicarDesconto(decimal valor, TipoCliente tipo)
    {
        // true se a chave existir no dicionário, se não existir retorna 1.0m
        var fator = _fatores.TryGetValue(tipo, out var f) ? f : 1.0m;
        return valor * fator;
    }
}
