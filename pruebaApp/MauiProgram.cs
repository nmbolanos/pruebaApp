using Microsoft.Extensions.Logging;
using pruebaApp.Data;
using pruebaApp.Views;

namespace pruebaApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Servicio de base de datos SQLite y vistas registradas por inyección de dependencias
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddTransient<PedidosPage>();
            builder.Services.AddTransient<PedidoFormPage>();
            builder.Services.AddTransient<PedidoDetallePage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
