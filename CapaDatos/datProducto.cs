using System;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class datProducto
    {
        private static readonly datProducto _instancia = new datProducto();
        public static datProducto Instancia
        {
            get { return _instancia; }
        }
        public DataTable Listar(string buscar)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = null;

            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                string query = @"
                    SELECT idProducto, nombre, precioUnitario, stock, tipo
                    FROM Producto
                    WHERE estado = 1
                    AND (nombre LIKE '%' + @buscar + '%'
                      OR tipo LIKE '%' + @buscar + '%')";

                cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@buscar", buscar);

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
