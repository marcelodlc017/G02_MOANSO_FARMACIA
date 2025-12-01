using System;

namespace CapaEntidad
{
    public class entProductoGeneral
    {
        public int IdProductoGeneral { get; set; }
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public int IdProveedor { get; set; }
        public string Proveedor { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int Stock { get; set; }
        public string Tipo { get; set; }
        public string Categoria { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Estado { get; set; }
    }
}
