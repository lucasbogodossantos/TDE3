using SQLApp_TDE.Model;
using SQLApp_TDE.ModelView;
using System.Collections.ObjectModel;

namespace SQLApp_TDE.View;

public partial class CompraPage : ContentPage
{
    private readonly CCompraService _compraService = new();
    private readonly CItemCompraService _itemService = new();
    private readonly CClienteService _clienteService = new();
    private readonly CProdutoService _produtoService = new();

    private readonly ObservableCollection<CCompra> _compras = new();
    private readonly ObservableCollection<CItemCompra> _itens = new();

    private List<CCliente> _clientes = new();
    private List<CProduto> _produtos = new();

    public CompraPage()
    {
        InitializeComponent();
        lvCompras.ItemsSource = _compras;
        lvItens.ItemsSource = _itens;
        dpData.Date = DateTime.Today;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await Executar(async () =>
        {
            _clientes = await _clienteService.Listar();
            pkCliente.ItemsSource = _clientes;
            await CarregarProdutos();
            await CarregarCompras();
        });
    }

    private async Task CarregarProdutos()
    {
        _produtos = await _produtoService.Listar();
        pkProduto.ItemsSource = _produtos;
    }

    private async Task CarregarCompras()
    {
        var compras = await _compraService.Listar();
        _compras.Clear();
        compras.ForEach(_compras.Add);
    }

    private async Task CarregarItens(int codigoCompra)
    {
        var itens = await _itemService.ListarPorCompra(codigoCompra);
        _itens.Clear();
        itens.ForEach(_itens.Add);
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

    // ---------- Validações antes de acessar o banco ----------

    private string? ValidarCompra(out CCompra compra)
    {
        compra = new CCompra();

        if (pkCliente.SelectedItem is not CCliente cliente)
            return "Selecione o cliente.";

        DateTime? data = dpData.Date;
        if (data == null)
            return "Informe a data da compra.";

        if (data.Value.Date > DateTime.Today)
            return "A data da compra não pode ser futura.";

        compra.CodigoCliente = cliente.CodigoCliente;
        compra.DataCompra = data.Value.Date;
        return null;
    }

    private string? ValidarItem(out CItemCompra item)
    {
        item = new CItemCompra();

        if (pkProduto.SelectedItem is not CProduto produto)
            return "Selecione o produto.";

        if (!int.TryParse(txQuantidade.Text, out int quantidade) || quantidade <= 0)
            return "Quantidade deve ser um número inteiro maior que zero.";

        item.CodigoProduto = produto.CodigoProduto;
        item.Quantidade = quantidade;
        return null;
    }

    private bool LerCodigoCompra(out int codigo)
    {
        return int.TryParse(txCodigoCompra.Text, out codigo) && codigo > 0;
    }

    private bool LerCodigoItem(out int codigo)
    {
        return int.TryParse(txCodigoItem.Text, out codigo) && codigo > 0;
    }

    // ---------- Formulários ----------

    private async Task MostrarCompra(CCompra compra)
    {
        txCodigoCompra.Text = compra.CodigoCompra.ToString();
        pkCliente.SelectedItem = _clientes.FirstOrDefault(c => c.CodigoCliente == compra.CodigoCliente);
        dpData.Date = compra.DataCompra;
        lbTotal.Text = $"Valor Total: {compra.ValorTotal:F2}";
        await CarregarItens(compra.CodigoCompra);
    }

    // Recarrega a tela depois de uma operação que altera total ou estoque
    private async Task AtualizarCompra(int codigoCompra)
    {
        LimparItem();
        await CarregarProdutos();
        await CarregarCompras();

        var compra = await _compraService.ConsultarID(codigoCompra);
        if (compra != null)
            await MostrarCompra(compra);
    }

    private void LimparCompra()
    {
        txCodigoCompra.Text = string.Empty;
        pkCliente.SelectedItem = null;
        dpData.Date = DateTime.Today;
        lbTotal.Text = "Valor Total: 0,00";
        lvCompras.SelectedItem = null;
        _itens.Clear();
        LimparItem();
    }

    private void LimparItem()
    {
        txCodigoItem.Text = string.Empty;
        pkProduto.SelectedItem = null;
        txQuantidade.Text = string.Empty;
        lvItens.SelectedItem = null;
    }

    private void MostrarItem(CItemCompra item)
    {
        txCodigoItem.Text = item.CodigoItem.ToString();
        pkProduto.SelectedItem = _produtos.FirstOrDefault(p => p.CodigoProduto == item.CodigoProduto);
        txQuantidade.Text = item.Quantidade.ToString();
    }

    // ---------- CRUD de Compra ----------

    private async void btConsultarCompra_Clicked(object sender, EventArgs e)
    {
        if (!LerCodigoCompra(out int codigo))
        {
            await DisplayAlertAsync("Erro", "Informe um código de compra válido.", "OK");
            return;
        }

        await Executar(async () =>
        {
            var compra = await _compraService.ConsultarID(codigo);
            if (compra == null)
            {
                await DisplayAlertAsync("Erro", "Compra não encontrada.", "OK");
                return;
            }

            LimparItem();
            await MostrarCompra(compra);
        });
    }

    private void btLimparCompra_Clicked(object sender, EventArgs e)
    {
        LimparCompra();
    }

    private async void btIncluirCompra_Clicked(object sender, EventArgs e)
    {
        string? erro = ValidarCompra(out CCompra compra) ?? ValidarItem(out _);
        if (erro != null)
        {
            await DisplayAlertAsync("Erro", erro, "OK");
            return;
        }

        ValidarItem(out CItemCompra primeiroItem);

        await Executar(async () =>
        {
            await _compraService.Incluir(compra, primeiroItem);
            await AtualizarCompra(compra.CodigoCompra);
            await DisplayAlertAsync("Sucesso", "Compra incluída com sucesso.", "OK");
        });
    }

    private async void btAlterarCompra_Clicked(object sender, EventArgs e)
    {
        if (!LerCodigoCompra(out int codigo))
        {
            await DisplayAlertAsync("Erro", "Informe o código da compra para alterar.", "OK");
            return;
        }

        string? erro = ValidarCompra(out CCompra compra);
        if (erro != null)
        {
            await DisplayAlertAsync("Erro", erro, "OK");
            return;
        }

        compra.CodigoCompra = codigo;

        await Executar(async () =>
        {
            await _compraService.Alterar(compra);
            await AtualizarCompra(codigo);
            await DisplayAlertAsync("Sucesso", "Compra alterada com sucesso.", "OK");
        });
    }

    private async void btExcluirCompra_Clicked(object sender, EventArgs e)
    {
        if (!LerCodigoCompra(out int codigo))
        {
            await DisplayAlertAsync("Erro", "Informe o código da compra para excluir.", "OK");
            return;
        }

        if (!await DisplayAlertAsync("Confirmar", "Excluir esta compra e todos os seus itens?", "Sim", "Não"))
            return;

        await Executar(async () =>
        {
            await _compraService.Excluir(codigo);
            LimparCompra();
            await CarregarProdutos();
            await CarregarCompras();
            await DisplayAlertAsync("Sucesso", "Compra excluída com sucesso.", "OK");
        });
    }

    private async void rvCompras_Refreshing(object sender, EventArgs e)
    {
        await Executar(CarregarCompras);
        rvCompras.IsRefreshing = false;
    }

    private async void lvCompras_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is CCompra compra)
        {
            LimparItem();
            await Executar(() => MostrarCompra(compra));
        }
    }

    // ---------- CRUD de ItemCompra ----------

    private async void btConsultarItem_Clicked(object sender, EventArgs e)
    {
        if (!LerCodigoItem(out int codigo))
        {
            await DisplayAlertAsync("Erro", "Informe um código de item válido.", "OK");
            return;
        }

        await Executar(async () =>
        {
            var item = await _itemService.ConsultarID(codigo);
            if (item == null)
            {
                await DisplayAlertAsync("Erro", "Item não encontrado.", "OK");
                return;
            }

            var compra = await _compraService.ConsultarID(item.CodigoCompra);
            if (compra != null)
                await MostrarCompra(compra);

            MostrarItem(item);
        });
    }

    private void btLimparItem_Clicked(object sender, EventArgs e)
    {
        LimparItem();
    }

    private async void btIncluirItem_Clicked(object sender, EventArgs e)
    {
        if (!LerCodigoCompra(out int codigoCompra))
        {
            await DisplayAlertAsync("Erro", "Consulte ou selecione uma compra para adicionar o item.", "OK");
            return;
        }

        string? erro = ValidarItem(out CItemCompra item);
        if (erro != null)
        {
            await DisplayAlertAsync("Erro", erro, "OK");
            return;
        }

        item.CodigoCompra = codigoCompra;

        await Executar(async () =>
        {
            await _itemService.Incluir(item);
            await AtualizarCompra(codigoCompra);
            await DisplayAlertAsync("Sucesso", "Item incluído com sucesso.", "OK");
        });
    }

    private async void btAlterarItem_Clicked(object sender, EventArgs e)
    {
        if (!LerCodigoItem(out int codigo))
        {
            await DisplayAlertAsync("Erro", "Informe o código do item para alterar.", "OK");
            return;
        }

        string? erro = ValidarItem(out CItemCompra item);
        if (erro != null)
        {
            await DisplayAlertAsync("Erro", erro, "OK");
            return;
        }

        item.CodigoItem = codigo;

        await Executar(async () =>
        {
            await _itemService.Alterar(item);
            var atualizado = await _itemService.ConsultarID(codigo);
            await AtualizarCompra(atualizado!.CodigoCompra);
            await DisplayAlertAsync("Sucesso", "Item alterado com sucesso.", "OK");
        });
    }

    private async void btExcluirItem_Clicked(object sender, EventArgs e)
    {
        if (!LerCodigoItem(out int codigo))
        {
            await DisplayAlertAsync("Erro", "Informe o código do item para excluir.", "OK");
            return;
        }

        if (!await DisplayAlertAsync("Confirmar", "Excluir este item?", "Sim", "Não"))
            return;

        await Executar(async () =>
        {
            var item = await _itemService.ConsultarID(codigo);
            if (item == null)
            {
                await DisplayAlertAsync("Erro", "Item não encontrado.", "OK");
                return;
            }

            await _itemService.Excluir(codigo);
            await AtualizarCompra(item.CodigoCompra);
            await DisplayAlertAsync("Sucesso", "Item excluído com sucesso.", "OK");
        });
    }

    private void lvItens_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is CItemCompra item)
            MostrarItem(item);
    }
}
