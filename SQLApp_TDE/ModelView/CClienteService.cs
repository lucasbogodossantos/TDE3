using SQLApp_TDE.Model;

namespace SQLApp_TDE.ModelView;

public class CClienteService
{
    public async Task<List<CCliente>> Listar(string? nome = null, bool crescente = true)
    {
        var db = await CBancoDados.GetConexao();
        var consulta = db.Table<CCliente>();

        if (!string.IsNullOrWhiteSpace(nome))
        {
            string filtro = nome.Trim();
            consulta = consulta.Where(c => c.Nome.Contains(filtro));
        }

        consulta = crescente
            ? consulta.OrderBy(c => c.Nome)
            : consulta.OrderByDescending(c => c.Nome);

        return await consulta.ToListAsync();
    }

    public async Task<CCliente?> ConsultarID(int codigo)
    {
        var db = await CBancoDados.GetConexao();
        return await db.FindAsync<CCliente>(codigo);
    }

    public async Task Incluir(CCliente cliente)
    {
        var db = await CBancoDados.GetConexao();
        await ValidarRGUnico(cliente.RG, 0);
        await db.InsertAsync(cliente);
    }

    public async Task Alterar(CCliente cliente)
    {
        var db = await CBancoDados.GetConexao();
        await ValidarRGUnico(cliente.RG, cliente.CodigoCliente);

        if (await db.UpdateAsync(cliente) == 0)
            throw new InvalidOperationException("Cliente não encontrado.");
    }

    public async Task Excluir(int codigo)
    {
        var db = await CBancoDados.GetConexao();

        // Integridade referencial: Compra depende de Cliente
        if (await db.Table<CCompra>().Where(c => c.CodigoCliente == codigo).CountAsync() > 0)
            throw new InvalidOperationException("Este cliente possui compras e não pode ser excluído.");

        if (await db.DeleteAsync<CCliente>(codigo) == 0)
            throw new InvalidOperationException("Cliente não encontrado.");
    }

    private static async Task ValidarRGUnico(long rg, int codigoAtual)
    {
        var db = await CBancoDados.GetConexao();
        int qtd = await db.Table<CCliente>()
            .Where(c => c.RG == rg && c.CodigoCliente != codigoAtual)
            .CountAsync();

        if (qtd > 0)
            throw new InvalidOperationException("Já existe um cliente com este RG.");
    }
}
