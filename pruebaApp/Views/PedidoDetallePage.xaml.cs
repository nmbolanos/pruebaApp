using pruebaApp.Data;

namespace pruebaApp.Views
{
    [QueryProperty(nameof(IdPedidoParam), "idPedido")]
    public partial class PedidoDetallePage : ContentPage
    {
        private readonly DatabaseService _databaseService;
        private int _idPedidoActual;

        public string? IdPedidoParam { get; set; }

        public PedidoDetallePage(DatabaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!int.TryParse(IdPedidoParam, out int idPedido) || idPedido <= 0)
            {
                await DisplayAlertAsync("Error", "No se especificó un pedido válido.", "Aceptar");
                await Shell.Current.GoToAsync("..");
                return;
            }

            _idPedidoActual = idPedido;
            await CargarDetalleAsync(idPedido);
        }

        private async Task CargarDetalleAsync(int idPedido)
        {
            var (pedido, detalles) = await _databaseService.GetPedidoConDetallesAsync(idPedido);

            if (pedido is null)
            {
                await DisplayAlertAsync("Aviso", "El pedido ya no existe.", "Aceptar");
                await Shell.Current.GoToAsync("..");
                return;
            }

            NumeroPedidoLabel.Text = $"Pedido #{pedido.IdPedido}";
            FechaLabel.Text = pedido.Fecha.ToString("dd/MM/yyyy");
            ClienteLabel.Text = pedido.Cliente;
            TotalLabel.Text = $"${pedido.Total:N2}";
            ItemsResumenLabel.Text = detalles.Count == 1
                ? "1 producto"
                : $"{detalles.Count} productos";

            DetallesStack.BindingContext = detalles;
        }

        private async void OnEditarClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync($"{nameof(PedidoFormPage)}?idPedido={_idPedidoActual}");
        }

        private async void OnEliminarClicked(object? sender, EventArgs e)
        {
            bool confirmar = await DisplayAlertAsync(
                "Eliminar pedido",
                $"¿Deseas eliminar el pedido #{_idPedidoActual}?",
                "Eliminar",
                "Cancelar");

            if (!confirmar)
                return;

            await _databaseService.DeletePedidoAsync(_idPedidoActual);
            await Shell.Current.GoToAsync("..");
        }

        private async void OnVolverClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
