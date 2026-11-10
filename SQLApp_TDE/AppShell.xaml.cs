using SQLApp_TDE.View;

namespace SQLApp_TDE
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Rotas das páginas abertas a partir do menu principal
            Routing.RegisterRoute(nameof(ClientePage), typeof(ClientePage));
            Routing.RegisterRoute(nameof(ProdutoPage), typeof(ProdutoPage));
            Routing.RegisterRoute(nameof(CompraPage), typeof(CompraPage));
        }
    }
}
