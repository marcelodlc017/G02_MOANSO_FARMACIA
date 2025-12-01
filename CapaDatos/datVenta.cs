using System;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class datVenta
    {
        private static readonly datVenta _instancia = new datVenta();
        public static datVenta Instancia => _instancia;

        public int RegistrarVenta(int idCliente, decimal total, string metodoPago)
        {
            SqlCommand cmd = null;
            int idGenerado = 0;

            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spRegistrarVenta", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@idCliente", idCliente);
                cmd.Parameters.AddWithValue("@total", total);
                cmd.Parameters.AddWithValue("@metodoPago", metodoPago);

                SqlParameter outputId = new SqlParameter("@idVenta", SqlDbType.Int);
                outputId.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(outputId);

                cn.Open();
                cmd.ExecuteNonQuery();
                idGenerado = Convert.ToInt32(outputId.Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return idGenerado;
        }

        public bool RegistrarDetalle(int idVenta, int idProducto, int cantidad,
                                     decimal precio, decimal subtotal)
        {
            SqlCommand cmd = null;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spRegistrarDetalleVenta", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@idProducto", idProducto);
                cmd.Parameters.AddWithValue("@cantidad", cantidad);
                cmd.Parameters.AddWithValue("@precioUnitario", precio);
                cmd.Parameters.AddWithValue("@subtotal", subtotal);
                cmd.Parameters.AddWithValue("@idVenta", idVenta);

                cn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ListarVentas()
        {
            SqlCommand cmd = null;
            DataTable dt = new DataTable();

            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spListarVentas", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dt;
        }

    }
}
