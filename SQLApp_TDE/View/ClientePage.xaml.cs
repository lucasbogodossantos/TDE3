using SQLApp_TDE.Model;
using SQLApp_TDE.ModelView;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;

namespace SQLApp_TDE.View;

public partial class ClientePage : ContentPage
{
    private readonly CClienteService _service = new();
    private readonly ObservableCollection<CCliente> _lista = new();

    public ClientePage()
    {
        InitializeComponent();
        lvLista.ItemsSource = _lista;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Executar(Carregar);
    }

    private async Task Carregar()
    {
        var clientes = await _service.Listar(sbBusca.Text, pkOrdem.SelectedIndex != 1);
        _lista.Clear();
        clientes.ForEach(_lista.Add);
    }

    // Executa a operação e mostra ao usuário qualquer erro retornado pelo banco ou pelas regras
    private async Task Executar(Func<Task> operacao)
    {
        try
        {
            await operacao();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    // Validação dos campos antes de acessar o banco. Retorna a mensagem de erro ou null.
    private string? ValidarCampos(out CCliente cliente)
    {
        cliente = new CCliente();

        string nome = txNome.Text?.Trim() ?? "";
        string rg = txRG.Text?.Trim() ?? "";
        string telefone = txTelefone.Text?.Trim() ?? "";

        if (nome.Length == 0 || nome.Length > 50)
            return "Nome é obrigatório e deve ter até 50 caracteres.";

        if (!Regex.IsMatch(rg, "^[0-9]{1,10}$") || long.Parse(rg) == 0)
            return "RG é obrigatório e deve ter até 10 números.";

        int digitos = telefone.Count(char.IsAsciiDigit);
        if (!Regex.IsMatch(telefone, @"^[0-9() +\-]{1,14}$") || digitos < 10 || digitos > 11)
            return "Telefone deve ter DDD e número, com até 14 caracteres. Exemplo: (54)99999-9999.";

        cliente.Nome = nome;
        cliente.RG = long.Parse(rg);
        cliente.Telefone = telefone;
        return null;
    }

    private bool LerCodigo(out int codigo)
    {
        return int.TryParse(txCodigo.Text, out codigo) && codigo > 0;
    }

    private async void btConsultar_Clicked(object sender, EventArgs e)
    {
        if (!LerCodigo(out int codigo))
        {
            await DisplayAlertAsync("Erro", "Informe um código válido.", "OK");
            return;
        }

        await Executar(async () =>
        {
            var cliente = await _service.ConsultarID(codigo);
            if (cliente == null)
            {
                await DisplayAlertAsync("Erro", "Cliente não encontrado.", "OK");
                return;
            }

            Preencher(cliente);
        });
    }

    private void btLimpar_Clicked(object sender, EventArgs e)
    {
        Limpar();
    }

    private void Limpar()
    {
        txCodigo.Text = string.Empty;
        txNome.Text = string.Empty;
        txRG.Text = string.Empty;
        txTelefone.Text = string.Empty;
        lvLista.SelectedItem = null;
    }

    private void Preencher(CCliente cliente)
    {
        txCodigo.Text = cliente.CodigoCliente.ToString();
        txNome.Text = cliente.Nome;
        txRG.Text = cliente.RG.ToString();
        txTelefone.Text = cliente.Telefone;
    }

    private async void btIncluir_Clicked(object sender, EventArgs e)
    {
        string? erro = ValidarCampos(out CCliente cliente);
        if (erro != null)
        {
            await DisplayAlertAsync("Erro", erro, "OK");
            return;
        }

        await Executar(async () =>
        {
            await _service.Incluir(cliente);
            Limpar();
            await Carregar();
            await DisplayAlertAsync("Sucesso", "Cliente incluído com sucesso.", "OK");
        });
    }

    private async void btAlterar_Clicked(object sender, EventArgs e)
    {
        if (!LerCodigo(out int codigo))
        {
            await DisplayAlertAsync("Erro", "Informe o código do cliente para alterar.", "OK");
            return;
        }

        string? erro = ValidarCampos(out CCliente cliente);
        if (erro != null)
        {
            await DisplayAlertAsync("Erro", erro, "OK");
            return;
        }

        cliente.CodigoCliente = codigo;

        await Executar(async () =>
        {
            await _service.Alterar(cliente);
            Limpar();
            await Carregar();
            await DisplayAlertAsync("Sucesso", "Cliente alterado com sucesso.", "OK");
        });
    }

    private async void btExcluir_Clicked(object sender, EventArgs e)
    {
        if (!LerCodigo(out int codigo))
        {
            await DisplayAlertAsync("Erro", "Informe o código do cliente para excluir.", "OK");
            return;
        }

        if (!await DisplayAlertAsync("Confirmar", "Excluir este cliente?", "Sim", "Não"))
            return;

        await Executar(async () =>
        {
            await _service.Excluir(codigo);
            Limpar();
            await Carregar();
            await DisplayAlertAsync("Sucesso", "Cliente excluído com sucesso.", "OK");
        });
    }

    private async void pkOrdem_SelectedIndexChanged(object sender, EventArgs e)
    {
        await Executar(Carregar);
    }

    private async void sbBusca_TextChanged(object sender, TextChangedEventArgs e)
    {
        await Executar(Carregar);
    }

    private async void rvLista_Refreshing(object sender, EventArgs e)
    {
        await Executar(Carregar);
        rvLista.IsRefreshing = false;
    }

    private void lvLista_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is CCliente cliente)
            Preencher(cliente);
    }
}
