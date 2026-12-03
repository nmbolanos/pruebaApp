using SQLite;

namespace pruebaApp.Models
{
    /// <summary>
    /// Representa la tabla maestra de pedidos de ropa en SQLite.
    /// </summary>
    [Table("Pedido")]
    public class Pedido
    {
        [PrimaryKey, AutoIncrement]
        public int IdPedido { get; set; }

        [MaxLength(150), NotNull]
        public string Cliente { get; set; } = string.Empty;

        public DateTime Fecha { get; set; } = DateTime.Today;

        public decimal Total { get; set; }
    }
}
