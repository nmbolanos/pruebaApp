using pruebaApp.Data;
using pruebaApp.Models;

namespace pruebaApp.Views
{
    public partial class PedidosPage : ContentPage
    {
        private readonly DatabaseService _databaseService;
        private List<Pedido> _todosLosPedidos = new();

        public PedidosPage(DatabaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await CargarPedidosAsync();
        }

        /// <summary>
        /// Carga los pedidos desde SQLite y aplica el filtro de búsqueda actual.
        /// </summary>
        private async Task CargarPedidosAsync()
        {
            _todosLosPedidos = await _databaseService.GetPedidosAsync();
            AplicarFiltro(BuscadorBar.Text);
        }

        private void AplicarFiltro(string? texto)
        {
            IEnumerable<Pedido> filtrados = _todosLosPedidos;

            if (!string.IsNullOrWhiteSpace(texto))
            {
                string criterio = texto.Trim();
                filtrados = _todosLosPedidos.Where(p =>
                    p.Cliente.Contains(criterio, StringComparison.OrdinalIgnoreCase) ||
                    p.IdPedido.ToString().Contains(criterio, StringComparison.OrdinalIgnoreCase));
            }

            var lista = filtrados.ToList();
            PedidosCollectionView.ItemsSource = lista;

            int totalRegistros = _todosLosPedidos.Count;
            ResumenLabel.Text = totalRegistros == 1
                ? "1 pedido registrado"
                : $"{totalRegistros} pedidos registrados";
        }

        private void OnBuscadorTextChanged(object? sender, TextChangedEventArgs e)
        {
            AplicarFiltro(e.NewTextValue);
        }

        private async void OnNuevoPedidoClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(PedidoFormPage));
        }

        private async void OnVerDetalleTapped(object? sender, TappedEventArgs e)
        {
            if (e.Parameter is Pedido pedido)
            {
                await IrADetalleAsync(pedido.IdPedido);
            }
        }

        private async void OnVerDetalleClicked(object? sender, EventArgs e)
        {
            if (sender is Button { CommandParameter: Pedido pedido })
            {
                await IrADetalleAsync(pedido.IdPedido);
            }
        }

        private static async Task IrADetalleAsync(int idPedido)
        {
            await Shell.Current.GoToAsync($"{nameof(PedidoDetallePage)}?idPedido={idPedido}");
        }

        private async void OnEditarClicked(object? sender, EventArgs e)
        {
            if (sender is Button { CommandParameter: Pedido pedido })
            {
                await Shell.Current.GoToAsync($"{nameof(PedidoFormPage)}?idPedido={pedido.IdPedido}");
            }
        }

        private async void OnEliminarClicked(object? sender, EventArgs e)
        {
            if (sender is not Button { CommandParameter: Pedido pedido })
                return;

            bool confirmar = await DisplayAlertAsync(
                "Eliminar pedido",
                $"¿Deseas eliminar el pedido #{pedido.IdPedido} de {pedido.Cliente}?",
                "Eliminar",
                "Cancelar");

            if (!confirmar)
                return;

            await _databaseService.DeletePedidoAsync(pedido.IdPedido);
            await CargarPedidosAsync();
        }
    }
}
