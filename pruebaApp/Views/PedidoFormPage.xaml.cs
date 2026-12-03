using System.Collections.ObjectModel;
using System.Globalization;
using pruebaApp.Data;
using pruebaApp.Models;

namespace pruebaApp.Views
{
    [QueryProperty(nameof(IdPedidoParam), "idPedido")]
    public partial class PedidoFormPage : ContentPage
    {
        private readonly DatabaseService _databaseService;
        private readonly ObservableCollection<DetallePedido> _detalles = new();
        private int _idPedidoActual;
        private bool _datosCargados;

        public string? IdPedidoParam { get; set; }

        public PedidoFormPage(DatabaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;
            DetallesStack.BindingContext = _detalles;
            FechaPicker.Date = DateTime.Today;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (_datosCargados)
                return;

            _datosCargados = true;

            if (int.TryParse(IdPedidoParam, out int idPedido) && idPedido > 0)
            {
                _idPedidoActual = idPedido;
                Title = $"Editar Pedido #{idPedido}";
                CabeceraFormLabel.Text = $"Editar Pedido #{idPedido}";
                await CargarPedidoParaEdicionAsync(idPedido);
            }
            else
            {
                _idPedidoActual = 0;
                Title = "Nuevo Pedido";
                CabeceraFormLabel.Text = "Nuevo Pedido";
                ActualizarTotalesUI();
            }
        }

        private async Task CargarPedidoParaEdicionAsync(int idPedido)
        {
            var (pedido, detalles) = await _databaseService.GetPedidoConDetallesAsync(idPedido);
            if (pedido is null)
            {
                await DisplayAlertAsync("Aviso", "No se encontró el pedido seleccionado.", "Aceptar");
                await Shell.Current.GoToAsync("..");
                return;
            }

            ClienteEntry.Text = pedido.Cliente;
            FechaPicker.Date = pedido.Fecha;

            _detalles.Clear();
            foreach (var item in detalles)
            {
                _detalles.Add(item);
            }

            ActualizarTotalesUI();
        }

        private void OnProductoCalculoTextChanged(object? sender, TextChangedEventArgs e)
        {
            if (TryParsePositiveInt(CantidadEntry.Text, out int cantidad) &&
                TryParsePositiveDecimal(PrecioEntry.Text, out decimal precio))
            {
                decimal subtotal = cantidad * precio;
                SubtotalPreviewLabel.Text = $"Subtotal: ${subtotal:N2}";
            }
            else
            {
                SubtotalPreviewLabel.Text = "Subtotal: $0.00";
            }
        }

        private async void OnAgregarProductoClicked(object? sender, EventArgs e)
        {
            string producto = ProductoEntry.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(producto))
            {
                await DisplayAlertAsync("Validación", "Ingresa el nombre del producto de ropa.", "Aceptar");
                ProductoEntry.Focus();
                return;
            }

            if (!TryParsePositiveInt(CantidadEntry.Text, out int cantidad))
            {
                await DisplayAlertAsync("Validación", "Ingresa una cantidad entera mayor a 0.", "Aceptar");
                CantidadEntry.Focus();
                return;
            }

            if (!TryParsePositiveDecimal(PrecioEntry.Text, out decimal precio))
            {
                await DisplayAlertAsync("Validación", "Ingresa un precio unitario mayor a 0.", "Aceptar");
                PrecioEntry.Focus();
                return;
            }

            var nuevoDetalle = new DetallePedido
            {
                Producto = producto,
                Cantidad = cantidad,
                Precio = precio,
                Subtotal = cantidad * precio
            };

            _detalles.Add(nuevoDetalle);

            // Limpiar campos del producto para agregar otro rápidamente
            ProductoEntry.Text = string.Empty;
            CantidadEntry.Text = string.Empty;
            PrecioEntry.Text = string.Empty;
            SubtotalPreviewLabel.Text = "Subtotal: $0.00";
            ProductoEntry.Focus();

            ActualizarTotalesUI();
        }

        private void OnQuitarProductoClicked(object? sender, EventArgs e)
        {
            if (sender is Button { CommandParameter: DetallePedido detalle })
            {
                _detalles.Remove(detalle);
                ActualizarTotalesUI();
            }
        }

        private void ActualizarTotalesUI()
        {
            decimal total = _detalles.Sum(d => d.Subtotal);
            TotalPedidoLabel.Text = $"${total:N2}";

            int count = _detalles.Count;
            CantidadItemsLabel.Text = count == 1 ? "1 ítem" : $"{count} ítems";
            SinProductosLabel.IsVisible = count == 0;
        }

        private async void OnGuardarPedidoClicked(object? sender, EventArgs e)
        {
            string cliente = ClienteEntry.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(cliente))
            {
                await DisplayAlertAsync("Validación", "El nombre del cliente es obligatorio.", "Aceptar");
                ClienteEntry.Focus();
                return;
            }

            if (_detalles.Count == 0)
            {
                await DisplayAlertAsync("Validación", "Debes agregar al menos un producto de ropa al pedido.", "Aceptar");
                ProductoEntry.Focus();
                return;
            }

            if (_detalles.Any(d => string.IsNullOrWhiteSpace(d.Producto) || d.Cantidad <= 0 || d.Precio <= 0))
            {
                await DisplayAlertAsync("Validación", "Todos los productos deben tener nombre, cantidad y precio positivos.", "Aceptar");
                return;
            }

            var pedido = new Pedido
            {
                IdPedido = _idPedidoActual,
                Cliente = cliente,
                Fecha = FechaPicker.Date ?? DateTime.Today,
                Total = _detalles.Sum(d => d.Subtotal)
            };

            await _databaseService.SavePedidoConDetallesAsync(pedido, _detalles);

            await DisplayAlertAsync(
                "Éxito",
                _idPedidoActual == 0 ? "Pedido registrado correctamente." : "Pedido actualizado correctamente.",
                "Aceptar");

            await Shell.Current.GoToAsync("..");
        }

        private async void OnCancelarClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }

        private static bool TryParsePositiveInt(string? input, out int value)
        {
            return int.TryParse(input?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value) && value > 0;
        }

        private static bool TryParsePositiveDecimal(string? input, out decimal value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(input))
                return false;

            string normalizado = input.Trim().Replace(',', '.');
            return decimal.TryParse(normalizado, NumberStyles.Number, CultureInfo.InvariantCulture, out value) && value > 0;
        }
    }
}
