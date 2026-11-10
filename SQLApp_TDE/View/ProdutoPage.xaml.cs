using SQLApp_TDE.Model;
using SQLApp_TDE.ModelView;
using System.Collections.ObjectModel;
using System.Globalization;

namespace SQLApp_TDE.View;

public partial class ProdutoPage : ContentPage
{
    private readonly CProdutoService _service = new();
    private readonly ObservableCollection<CProduto> _lista = new();

    public ProdutoPage()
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
        var produtos = await _service.Listar(sbBusca.Text, pkOrdem.SelectedIndex != 1);
        _lista.Clear();
        produtos.ForEach(_lista.Add);
    }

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
    private string? ValidarCampos(out CProduto produto)
    {
        produto = new CProduto();

        string nome = txNome.Text?.Trim() ?? "";
        string tipo = txTipo.Text?.Trim() ?? "";

        if (nome.Length == 0 || nome.Length > 50)
            return "Nome é obrigatório e deve ter até 50 caracteres.";

        if (tipo.Length == 0 || tipo.Length > 50)
            return "Tipo é obrigatório e deve ter até 50 caracteres.";

        // Aceita vírgula ou ponto como separador decimal, independente do idioma do aparelho
        string precoTexto = (txPreco.Text ?? "").Trim().Replace(',', '.');
        if (!decimal.TryParse(precoTexto, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal preco)
            || preco <= 0 || preco != Math.Round(preco, 2))
            return "Preço deve ser maior que zero e ter até 2 casas decimais.";

        if (!int.TryParse(txEstoque.Text, out int estoque) || estoque < 0)
            return "Quantidade em estoque deve ser um número inteiro maior ou igual a zero.";

        produto.NomeProduto = nome;
        produto.Tipo = tipo;
        produto.Preco = preco;
        produto.QtdEstoque = estoque;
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
            var produto = await _service.ConsultarID(codigo);
            if (produto == null)
            {
                await DisplayAlertAsync("Erro", "Produto não encontrado.", "OK");
                return;
            }

            Preencher(produto);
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
        txTipo.Text = string.Empty;
        txPreco.Text = string.Empty;
        txEstoque.Text = string.Empty;
        lvLista.SelectedItem = null;
    }

    private void Preencher(CProduto produto)
    {
        txCodigo.Text = produto.CodigoProduto.ToString();
        txNome.Text = produto.NomeProduto;
        txTipo.Text = produto.Tipo;
        txPreco.Text = produto.Preco.ToString("F2");
        txEstoque.Text = produto.QtdEstoque.ToString();
    }

    private async void btIncluir_Clicked(object sender, EventArgs e)
    {
        string? erro = ValidarCampos(out CProduto produto);
        if (erro != null)
        {
            await DisplayAlertAsync("Erro", erro, "OK");
            return;
        }

        await Executar(async () =>
        {
            await _service.Incluir(produto);
            Limpar();
            await Carregar();
            await DisplayAlertAsync("Sucesso", "Produto incluído com sucesso.", "OK");
        });
    }

    private async void btAlterar_Clicked(object sender, EventArgs e)
    {
        if (!LerCodigo(out int codigo))
        {
            await DisplayAlertAsync("Erro", "Informe o código do produto para alterar.", "OK");
            return;
        }

        string? erro = ValidarCampos(out CProduto produto);
        if (erro != null)
        {
            await DisplayAlertAsync("Erro", erro, "OK");
            return;
        }

        produto.CodigoProduto = codigo;

        await Executar(async () =>
        {
            await _service.Alterar(produto);
            Limpar();
            await Carregar();
            await DisplayAlertAsync("Sucesso", "Produto alterado com sucesso.", "OK");
        });
    }

    private async void btExcluir_Clicked(object sender, EventArgs e)
    {
        if (!LerCodigo(out int codigo))
        {
            await DisplayAlertAsync("Erro", "Informe o código do produto para excluir.", "OK");
            return;
        }

        if (!await DisplayAlertAsync("Confirmar", "Excluir este produto?", "Sim", "Não"))
            return;

        await Executar(async () =>
        {
            await _service.Excluir(codigo);
            Limpar();
            await Carregar();
            await DisplayAlertAsync("Sucesso", "Produto excluído com sucesso.", "OK");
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
        if (e.CurrentSelection.FirstOrDefault() is CProduto produto)
            Preencher(produto);
    }
}
