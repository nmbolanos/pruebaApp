using pruebaApp.Views;

namespace pruebaApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(PedidoFormPage), typeof(PedidoFormPage));
            Routing.RegisterRoute(nameof(PedidoDetallePage), typeof(PedidoDetallePage));
        }
    }
}
