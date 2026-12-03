using SQLite;
using pruebaApp.Models;

namespace pruebaApp.Data
{
    /// <summary>
    /// Servicio de acceso a datos SQLite para gestionar pedidos y sus detalles mediante transacciones.
    /// </summary>
    public class DatabaseService
    {
        private const string DbFileName = "pedidos_ropa.db3";
        private SQLiteAsyncConnection? _database;
        private readonly SemaphoreSlim _initLock = new(1, 1);

        /// <summary>
        /// Inicializa la conexión SQLite en FileSystem.AppDataDirectory y crea las tablas si no existen.
        /// </summary>
        private async Task<SQLiteAsyncConnection> GetConnectionAsync()
        {
            if (_database is not null)
                return _database;

            await _initLock.WaitAsync();
            try
            {
                if (_database is null)
                {
                    string dbPath = Path.Combine(FileSystem.AppDataDirectory, DbFileName);
                    var flags = SQLiteOpenFlags.ReadWrite
                              | SQLiteOpenFlags.Create
                              | SQLiteOpenFlags.SharedCache;

                    _database = new SQLiteAsyncConnection(dbPath, flags);
                    await _database.CreateTableAsync<Pedido>();
                    await _database.CreateTableAsync<DetallePedido>();
                }
            }
            finally
            {
                _initLock.Release();
            }

            return _database;
        }

        /// <summary>
        /// Obtiene todos los pedidos ordenados del más reciente al más antiguo.
        /// </summary>
        public async Task<List<Pedido>> GetPedidosAsync()
        {
            var db = await GetConnectionAsync();
            return await db.Table<Pedido>()
                           .OrderByDescending(p => p.Fecha)
                           .ThenByDescending(p => p.IdPedido)
                           .ToListAsync();
        }

        /// <summary>
        /// Obtiene un pedido por su identificador junto con la lista de sus detalles.
        /// </summary>
        public async Task<(Pedido? Pedido, List<DetallePedido> Detalles)> GetPedidoConDetallesAsync(int idPedido)
        {
            var db = await GetConnectionAsync();
            var pedido = await db.Table<Pedido>()
                                 .FirstOrDefaultAsync(p => p.IdPedido == idPedido);

            if (pedido is null)
                return (null, new List<DetallePedido>());

            var detalles = await db.Table<DetallePedido>()
                                   .Where(d => d.IdPedido == idPedido)
                                   .OrderBy(d => d.IdDetalle)
                                   .ToListAsync();

            return (pedido, detalles);
        }

        /// <summary>
        /// Guarda (inserta o actualiza) un pedido y todos sus detalles dentro de una única transacción SQLite.
        /// Recalcula automáticamente los subtotales y el total general.
        /// </summary>
        public async Task<int> SavePedidoConDetallesAsync(Pedido pedido, IEnumerable<DetallePedido> detalles)
        {
            var db = await GetConnectionAsync();
            var listaDetalles = detalles.ToList();

            // Recalcular subtotales y total para garantizar consistencia antes de persistir
            foreach (var item in listaDetalles)
            {
                item.Subtotal = item.Cantidad * item.Precio;
            }
            pedido.Total = listaDetalles.Sum(d => d.Subtotal);

            await db.RunInTransactionAsync(conn =>
            {
                if (pedido.IdPedido == 0)
                {
                    conn.Insert(pedido);
                }
                else
                {
                    conn.Update(pedido);
                    // Reemplazar los detalles anteriores del pedido en edición
                    conn.Execute("DELETE FROM DetallePedido WHERE IdPedido = ?", pedido.IdPedido);
                }

                foreach (var detalle in listaDetalles)
                {
                    detalle.IdDetalle = 0;
                    detalle.IdPedido = pedido.IdPedido;
                    conn.Insert(detalle);
                }
            });

            return pedido.IdPedido;
        }

        /// <summary>
        /// Elimina un pedido y todos sus detalles asociados dentro de una transacción SQLite.
        /// </summary>
        public async Task DeletePedidoAsync(int idPedido)
        {
            var db = await GetConnectionAsync();

            await db.RunInTransactionAsync(conn =>
            {
                conn.Execute("DELETE FROM DetallePedido WHERE IdPedido = ?", idPedido);
                conn.Delete<Pedido>(idPedido);
            });
        }
    }
}
