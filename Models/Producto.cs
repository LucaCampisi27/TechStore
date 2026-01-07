using System;

namespace TechPCStore.Models
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int StockMinimo { get; set; }
        public int IdProveedor { get; set; }
        public string NombreProveedor { get; set; }
        public string Estado { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}