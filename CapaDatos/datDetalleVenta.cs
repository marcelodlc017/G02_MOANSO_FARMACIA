using CapaDatos;
using CapaEntidad;
using System.Data;
using System.Data.SqlClient;

public class datDetalleVenta
{
    private static readonly datDetalleVenta _instancia = new datDetalleVenta();
    public static datDetalleVenta Instancia => _instancia;

    public bool Registrar(entDetalleVenta d)
    {
        SqlCommand cmd = null;

        try
        {
            SqlConnection cn = Conexion.Instancia.Conectar();
            cmd = new SqlCommand("spRegistrarDetalleVenta", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@idVenta", d.IdVenta);
            cmd.Parameters.AddWithValue("@idProducto", d.IdProducto);
            cmd.Parameters.AddWithValue("@cantidad", d.Cantidad);
            cmd.Parameters.AddWithValue("@precioUnitario", d.PrecioUnitario);
            cmd.Parameters.AddWithValue("@subtotal", d.Subtotal);

            cn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
        finally
        {
            cmd.Connection.Close();
        }
    }
}
