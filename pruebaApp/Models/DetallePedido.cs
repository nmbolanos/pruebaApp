using SQLite;

namespace pruebaApp.Models
{
    /// <summary>
    /// Representa cada línea de producto de ropa perteneciente a un pedido (relación 1:N con Pedido).
    /// </summary>
    [Table("DetallePedido")]
    public class DetallePedido
    {
        [PrimaryKey, AutoIncrement]
        public int IdDetalle { get; set; }

        /// <summary>
        /// Clave foránea que referencia a Pedido.IdPedido.
        /// </summary>
        [Indexed, NotNull]
        public int IdPedido { get; set; }

        [MaxLength(150), NotNull]
        public string Producto { get; set; } = string.Empty;

        public int Cantidad { get; set; }

        public decimal Precio { get; set; }

        public decimal Subtotal { get; set; }
    }
}
