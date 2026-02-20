namespace TesteDotNetArtium;

public class ItemPedido
{
    public string Descricao { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }

    // Quantidade × PrecoUnitario
    public decimal Subtotal => Quantidade * PrecoUnitario;
}
