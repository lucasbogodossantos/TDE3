using SQLApp_TDE.Model;

namespace SQLApp_TDE.ModelView;

public class CProdutoService
{
    public async Task<List<CProduto>> Listar(string? nome = null, bool crescente = true)
    {
        var db = await CBancoDados.GetConexao();
        var consulta = db.Table<CProduto>();

        if (!string.IsNullOrWhiteSpace(nome))
        {
            string filtro = nome.Trim();
            consulta = consulta.Where(p => p.NomeProduto.Contains(filtro));
        }

        consulta = crescente
            ? consulta.OrderBy(p => p.NomeProduto)
            : consulta.OrderByDescending(p => p.NomeProduto);

        return await consulta.ToListAsync();
    }

    public async Task<CProduto?> ConsultarID(int codigo)
    {
        var db = await CBancoDados.GetConexao();
        return await db.FindAsync<CProduto>(codigo);
    }

    public async Task Incluir(CProduto produto)
    {
        var db = await CBancoDados.GetConexao();
        await db.InsertAsync(produto);
    }

    public async Task Alterar(CProduto produto)
    {
        var db = await CBancoDados.GetConexao();

        if (await db.UpdateAsync(produto) == 0)
            throw new InvalidOperationException("Produto não encontrado.");
    }

    public async Task Excluir(int codigo)
    {
        var db = await CBancoDados.GetConexao();

        // Integridade referencial: ItemCompra depende de Produto
        if (await db.Table<CItemCompra>().Where(i => i.CodigoProduto == codigo).CountAsync() > 0)
            throw new InvalidOperationException("Este produto já foi comprado e não pode ser excluído.");

        if (await db.DeleteAsync<CProduto>(codigo) == 0)
            throw new InvalidOperationException("Produto não encontrado.");
    }
}
