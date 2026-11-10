using SQLApp_TDE.Model;
using SQLite;

namespace SQLApp_TDE.ModelView;

public class CItemCompraService
{
    public async Task<List<CItemCompra>> ListarPorCompra(int codigoCompra)
    {
        var db = await CBancoDados.GetConexao();
        var itens = await db.Table<CItemCompra>().Where(i => i.CodigoCompra == codigoCompra).ToListAsync();
        var produtos = await db.Table<CProduto>().ToListAsync();

        foreach (var item in itens)
            item.NomeProduto = produtos.FirstOrDefault(p => p.CodigoProduto == item.CodigoProduto)?.NomeProduto ?? "";

        return itens;
    }

    public async Task<CItemCompra?> ConsultarID(int codigo)
    {
        var db = await CBancoDados.GetConexao();
        return await db.FindAsync<CItemCompra>(codigo);
    }

    public async Task Incluir(CItemCompra item)
    {
        var db = await CBancoDados.GetConexao();

        await db.RunInTransactionAsync(conexao =>
        {
            if (conexao.Find<CCompra>(item.CodigoCompra) == null)
                throw new InvalidOperationException("Compra não encontrada.");

            InserirItem(conexao, item);
            RecalcularTotal(conexao, item.CodigoCompra);
        });
    }

    public async Task Alterar(CItemCompra item)
    {
        var db = await CBancoDados.GetConexao();

        await db.RunInTransactionAsync(conexao =>
        {
            var atual = conexao.Find<CItemCompra>(item.CodigoItem)
                ?? throw new InvalidOperationException("Item não encontrado.");

            var produtoAnterior = conexao.Find<CProduto>(atual.CodigoProduto)
                ?? throw new InvalidOperationException("Produto do item não encontrado.");

            // Devolve ao estoque a quantidade registrada antes da alteração
            produtoAnterior.QtdEstoque += atual.Quantidade;
            conexao.Update(produtoAnterior);

            // Mesmo produto: mantém o preço praticado na compra original
            decimal precoUnitario;
            if (item.CodigoProduto == atual.CodigoProduto)
                precoUnitario = atual.ValorParcial / atual.Quantidade;
            else
                precoUnitario = (conexao.Find<CProduto>(item.CodigoProduto)
                    ?? throw new InvalidOperationException("Produto não encontrado.")).Preco;

            var produto = conexao.Find<CProduto>(item.CodigoProduto)!;
            BaixarEstoque(conexao, produto, item.Quantidade);

            atual.CodigoProduto = item.CodigoProduto;
            atual.Quantidade = item.Quantidade;
            atual.ValorParcial = Math.Round(precoUnitario * item.Quantidade, 2);
            conexao.Update(atual);

            RecalcularTotal(conexao, atual.CodigoCompra);
        });
    }

    public async Task Excluir(int codigo)
    {
        var db = await CBancoDados.GetConexao();

        await db.RunInTransactionAsync(conexao =>
        {
            var item = conexao.Find<CItemCompra>(codigo)
                ?? throw new InvalidOperationException("Item não encontrado.");

            int codigoCompra = item.CodigoCompra;

            if (conexao.Table<CItemCompra>().Where(i => i.CodigoCompra == codigoCompra).Count() == 1)
                throw new InvalidOperationException("A compra precisa ter ao menos um item. Para removê-lo, exclua a compra.");

            var produto = conexao.Find<CProduto>(item.CodigoProduto);
            if (produto != null)
            {
                produto.QtdEstoque += item.Quantidade;
                conexao.Update(produto);
            }

            conexao.Delete(item);
            RecalcularTotal(conexao, codigoCompra);
        });
    }

    internal static void InserirItem(SQLiteConnection conexao, CItemCompra item)
    {
        var produto = conexao.Find<CProduto>(item.CodigoProduto)
            ?? throw new InvalidOperationException("Produto não encontrado.");

        BaixarEstoque(conexao, produto, item.Quantidade);
        item.ValorParcial = Math.Round(produto.Preco * item.Quantidade, 2);
        conexao.Insert(item);
    }

    internal static void RecalcularTotal(SQLiteConnection conexao, int codigoCompra)
    {
        var compra = conexao.Find<CCompra>(codigoCompra)
            ?? throw new InvalidOperationException("Compra não encontrada.");

        compra.ValorTotal = conexao.Table<CItemCompra>()
            .Where(i => i.CodigoCompra == codigoCompra)
            .ToList()
            .Sum(i => i.ValorParcial);

        conexao.Update(compra);
    }

    private static void BaixarEstoque(SQLiteConnection conexao, CProduto produto, int quantidade)
    {
        if (quantidade > produto.QtdEstoque)
            throw new InvalidOperationException(
                $"Estoque insuficiente para {produto.NomeProduto}. Disponível: {produto.QtdEstoque}.");

        produto.QtdEstoque -= quantidade;
        conexao.Update(produto);
    }
}
