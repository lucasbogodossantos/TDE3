namespace SQLApp_TDE.View;

public partial class MenuPage : ContentPage
{
    public MenuPage()
    {
        InitializeComponent();
    }

    private async void btClientes_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ClientePage));
    }

    private async void btProdutos_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ProdutoPage));
    }

    private async void btCompra_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CompraPage));
    }
}
