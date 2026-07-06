using Mediator;
using SistemaPedidos.Data;
using SistemaPedidos.Domain;

namespace SistemaPedidos.Features;

// 1. O Contrato de Entrada (Command)
public record CriarPedidoCommand(string ClienteEmail, List<InputItem> Itens) : ICommand<Pedido>;
public record InputItem(int ProdutoId, int Quantidade, decimal PrecoUnitario);

// 2. O Executor da Regra de Negócio (Handler)
public class CriarPedidoHandler : ICommandHandler<CriarPedidoCommand, Pedido>
{
    private readonly AppDbContext _context;

    public CriarPedidoHandler(AppDbContext context)
    {
        _context = context;
    }

    // Como corrigido: o método do Mediator (do Martin Uhl) chama-se Handle, e retorna ValueTask!
    public async ValueTask<Pedido> Handle(CriarPedidoCommand command, CancellationToken cancellationToken)
    {
        var novoPedido = new Pedido
        {
            ClienteEmail = command.ClienteEmail,
            Itens = command.Itens.Select(item => new PedidoItem
            {
                ProdutoId = item.ProdutoId,
                Quantidade = item.Quantidade,
                PrecoUnitario = item.PrecoUnitario
            }).ToList()
        };

        _context.Pedidos.Add(novoPedido);
        await _context.SaveChangesAsync(cancellationToken);

        return novoPedido;
    }
}