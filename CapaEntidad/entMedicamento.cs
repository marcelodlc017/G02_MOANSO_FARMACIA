using System;

namespace CapaEntidad
{
    public class entMedicamento
    {
        public int IdMedicamento { get; set; }
        public int IdProducto { get; set; }

        public int IdProveedor { get; set; }
        public string Proveedor { get; set; }

        public string ProductoNombre { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int Stock { get; set; }

        public bool RequiereReceta { get; set; }
        public string Composicion { get; set; }
        public string Presentacion { get; set; }
        public string Lote { get; set; }
        public DateTime? FechaVencimiento { get; set; }

        public DateTime FechaRegistro { get; set; }
        public bool Estado { get; set; }

        public string Tipo { get; set; }
    }
}
