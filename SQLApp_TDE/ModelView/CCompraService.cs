using SQLApp_TDE.Model;

namespace SQLApp_TDE.ModelView;

public class CCompraService
{
    public async Task<List<CCompra>> Listar()
    {
        var db = await CBancoDados.GetConexao();
        var compras = await db.Table<CCompra>().OrderByDescending(c => c.CodigoCompra).ToListAsync();
        var clientes = await db.Table<CCliente>().ToListAsync();

        foreach (var compra in compras)
            compra.NomeCliente = clientes.FirstOrDefault(c => c.CodigoCliente == compra.CodigoCliente)?.Nome ?? "";

        return compras;
    }

    public async Task<CCompra?> ConsultarID(int codigo)
    {
        var db = await CBancoDados.GetConexao();
        return await db.FindAsync<CCompra>(codigo);
    }

    // A compra é gravada junto com o primeiro item: no modelo, Compra possui (1,n) itens
    public async Task Incluir(CCompra compra, CItemCompra primeiroItem)
    {
        var db = await CBancoDados.GetConexao();

        await db.RunInTransactionAsync(conexao =>
        {
            if (conexao.Find<CCliente>(compra.CodigoCliente) == null)
                throw new InvalidOperationException("Cliente não encontrado.");

            compra.ValorTotal = 0;
            conexao.Insert(compra);

            primeiroItem.CodigoCompra = compra.CodigoCompra;
            CItemCompraService.InserirItem(conexao, primeiroItem);
            CItemCompraService.RecalcularTotal(conexao, compra.CodigoCompra);
        });
    }

    // Altera cliente e data; o valor total é sempre calculado a partir dos itens
    public async Task Alterar(CCompra compra)
    {
        var db = await CBancoDados.GetConexao();

        await db.RunInTransactionAsync(conexao =>
        {
            var atual = conexao.Find<CCompra>(compra.CodigoCompra)
                ?? throw new InvalidOperationException("Compra não encontrada.");

            if (conexao.Find<CCliente>(compra.CodigoCliente) == null)
                throw new InvalidOperationException("Cliente não encontrado.");

            atual.CodigoCliente = compra.CodigoCliente;
            atual.DataCompra = compra.DataCompra;
            conexao.Update(atual);
        });
    }

    // Exclui a compra e seus itens, devolvendo as quantidades ao estoque
    public async Task Excluir(int codigo)
    {
        var db = await CBancoDados.GetConexao();

        await db.RunInTransactionAsync(conexao =>
        {
            if (conexao.Find<CCompra>(codigo) == null)
                throw new InvalidOperationException("Compra não encontrada.");

            var itens = conexao.Table<CItemCompra>().Where(i => i.CodigoCompra == codigo).ToList();

            foreach (var item in itens)
            {
                var produto = conexao.Find<CProduto>(item.CodigoProduto);
                if (produto != null)
                {
                    produto.QtdEstoque += item.Quantidade;
                    conexao.Update(produto);
                }

                conexao.Delete(item);
            }

            conexao.Delete<CCompra>(codigo);
        });
    }
}
