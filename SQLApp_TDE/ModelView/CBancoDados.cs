using Microsoft.Maui.Storage;
using SQLApp_TDE.Model;
using SQLite;

namespace SQLApp_TDE.ModelView;

// Mantém uma única conexão com o banco e cria as 4 tabelas na primeira utilização
public static class CBancoDados
{
    private static SQLiteAsyncConnection? _conexao;
    private static readonly SemaphoreSlim _trava = new(1, 1);

    public static async Task<SQLiteAsyncConnection> GetConexao()
    {
        await _trava.WaitAsync();
        try
        {
            if (_conexao == null)
            {
                string caminho = System.IO.Path.Combine(FileSystem.AppDataDirectory, "tde_loja.db3");
                var conexao = new SQLiteAsyncConnection(caminho);

                await conexao.CreateTableAsync<CCliente>();
                await conexao.CreateTableAsync<CProduto>();
                await conexao.CreateTableAsync<CCompra>();
                await conexao.CreateTableAsync<CItemCompra>();

                _conexao = conexao;
            }

            return _conexao;
        }
        finally
        {
            _trava.Release();
        }
    }
}
