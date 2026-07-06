namespace SistemaPedidos.Domain;

public class Pedido
{
    public int Id { get; set; }
    public string ClienteEmail { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public List<PedidoItem> Itens { get; set; } = new();

    // Regra de negócio calculada automaticamente
    public decimal ValorTotal => Itens.Sum(item => item.PrecoUnitario * item.Quantidade);
}

public class PedidoItem
{
    public int Id { get; set; }
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public int PedidoId { get; set; }
}