using CapaDatos;
using System.Data;

namespace CapaLogica
{
    public class logVenta
    {
        private static readonly logVenta _instancia = new logVenta();
        public static logVenta Instancia => _instancia;

        public int RegistrarVenta(int idCliente, decimal total, string metodoPago)
            => datVenta.Instancia.RegistrarVenta(idCliente, total, metodoPago);

        public bool RegistrarDetalle(int idVenta, int idProducto, int cantidad,
                                     decimal precio, decimal subtotal)
            => datVenta.Instancia.RegistrarDetalle(idVenta, idProducto, cantidad, precio, subtotal);
        public DataTable ListarVentas()
        {
            return datVenta.Instancia.ListarVentas();
        }

    }
}
