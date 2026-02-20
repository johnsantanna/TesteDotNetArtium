using TesteDotNetArtium;

///
/// Parte 1 - Conceitos Rapidos (Respostas no arquivo Parte1_Conceitos_Rapidos.txt)
/// 

LimparConsole();
Console.WriteLine("PARTE 1 - Conceitos Rapidos");
Console.WriteLine();

// Lendo o arquivo de texto e separando as seções (perguntas + respostas)
var caminhoTxt = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Parte1_Conceitos_Rapidos.txt");
var conteudoTxt = File.ReadAllText(caminhoTxt);
var secoes = conteudoTxt
    .Split("---------------------------------------", StringSplitOptions.RemoveEmptyEntries)
    .Select(s => s.Trim())
    .Where(s => char.IsDigit(s[0]))
    .ToList();
for (int i = 0; i < secoes.Count; i++)
{
    Console.WriteLine("---------------------------------------");
    Console.WriteLine(secoes[i]);
    Console.WriteLine("---------------------------------------");

    if (i < secoes.Count - 1)
    {
        Console.WriteLine();
        Console.Write("Pressione qualquer tecla para a proxima pergunta...");
        Console.ReadKey(true);
        Console.WriteLine();
        Console.WriteLine();
    }
}

Console.WriteLine();
Console.Write("Pressione qualquer tecla para continuar para a Parte 2...");
Console.ReadKey(true);

///
/// Parte 2 - Mini Controle de Pedidos
/// 

LimparConsole();
Console.WriteLine("PARTE 2 - Mini Controle de Pedidos");
Console.WriteLine();

// Criando um pedido para "Joao"
var pedido = new Pedido
{
    Id = 1,
    Cliente = "Joao"
};

Console.WriteLine($"Pedido #{pedido.Id} - Cliente: {pedido.Cliente}");
Console.WriteLine("---------------------------------------");
Console.WriteLine("Adicionando itens:");
Console.WriteLine();

// Adicionando 3 itens validos
pedido.AdicionarItem(new ItemPedido
{
    Descricao = "Notebook",
    Quantidade = 1,
    PrecoUnitario = 4000.00m
});

pedido.AdicionarItem(new ItemPedido
{
    Descricao = "Mouse",
    Quantidade = 2,
    PrecoUnitario = 225.00m
});

pedido.AdicionarItem(new ItemPedido
{
    Descricao = "Teclado Mecanico",
    Quantidade = 3,
    PrecoUnitario = 750.00m
});

// Tentando adicionar itens INVALIDOS (para demonstrar as validacoes)
Console.WriteLine();
Console.WriteLine("Tentando adicionar itens invalidos:");
Console.WriteLine();

pedido.AdicionarItem(new ItemPedido
{
    Descricao = "",            // descricao vazia
    Quantidade = 1,
    PrecoUnitario = 10.00m
});

pedido.AdicionarItem(new ItemPedido
{
    Descricao = "Cabo HDMI",
    Quantidade = 0,            // quantidade zero
    PrecoUnitario = 15.00m
});

pedido.AdicionarItem(new ItemPedido
{
    Descricao = "Webcam",
    Quantidade = 1,
    PrecoUnitario = -5.00m     // preco negativo
});

// Resumo do pedido
Console.WriteLine();
Console.WriteLine("---------------------------------------");
Console.WriteLine("Resumo do Pedido");
Console.WriteLine("---------------------------------------");
Console.WriteLine($"Cliente: {pedido.Cliente}");
Console.WriteLine($"Total de itens: {pedido.Itens.Count}");
Console.WriteLine($"Total de unidades: {pedido.QuantidadeTotalUnidades()}");
Console.WriteLine($"Valor total: {pedido.CalcularTotal():C}");
Console.WriteLine("---------------------------------------");

// Detalhamento dos itens
Console.WriteLine();
Console.WriteLine("Detalhamento:");
foreach (var item in pedido.Itens)
{
    Console.WriteLine($"{item.Descricao,-20} {item.Quantidade} x {item.PrecoUnitario,8:C} = {item.Subtotal,10:C}");
}

Console.WriteLine();
Console.Write("Pressione qualquer tecla para continuar para a Parte 3...");
Console.ReadKey(true);

///
/// Parte 3 - Calculadora de Desconto
/// 

LimparConsole();
Console.WriteLine("PARTE 3 - Calculadora de Desconto");
Console.WriteLine();

var calc = new CalculadoraDesconto();
var valorBase = 100.00m;

Console.WriteLine($"Valor base: {valorBase:C}");
Console.WriteLine();

foreach (var tipo in Enum.GetValues<TipoCliente>())
{
    var valorFinal = calc.AplicarDesconto(valorBase, tipo);
    var desconto = valorBase - valorFinal;
    Console.WriteLine($"{tipo,-15} {valorFinal:C} (desconto: {desconto:C})");
}

Console.WriteLine();
Console.WriteLine("---------------------------------------");
Console.WriteLine("Fim da execução!");
Console.WriteLine("---------------------------------------");

// Limpa tela + buffer de scroll (historico)
void LimparConsole()
{
    Console.Clear();
    Console.Write("\x1b[3J");
}