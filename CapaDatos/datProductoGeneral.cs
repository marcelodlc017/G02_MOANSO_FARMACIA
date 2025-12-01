using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class datProductoGeneral
    {
        private static readonly datProductoGeneral _instancia = new datProductoGeneral();
        public static datProductoGeneral Instancia => _instancia;

        public List<entProductoGeneral> Listar()
        {
            List<entProductoGeneral> lista = new List<entProductoGeneral>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_ListarProductoGeneral", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new entProductoGeneral
                    {
                        IdProductoGeneral = Convert.ToInt32(dr["idProductoGeneral"]),
                        IdProducto = Convert.ToInt32(dr["idProducto"]),
                        NombreProducto = dr["NombreProducto"].ToString(),
                        IdProveedor = Convert.ToInt32(dr["idProveedor"]),
                        Proveedor = dr["Proveedor"].ToString(),
                        PrecioUnitario = Convert.ToDecimal(dr["precioUnitario"]),
                        Stock = Convert.ToInt32(dr["stock"]),
                        Tipo = dr["tipo"].ToString(),
                        Categoria = dr["categoria"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        FechaRegistro = dr["fechaRegistro"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(dr["fechaRegistro"]),
                        Estado = Convert.ToBoolean(dr["estado"])
                    });
                }
            }
            return lista;
        }

        public bool Registrar(entProductoGeneral pg)
        {
            try
            {
                using (SqlConnection cn = Conexion.Instancia.Conectar())
                {
                    SqlCommand cmd = new SqlCommand("sp_RegistrarProductoGeneral", cn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@idProveedor", pg.IdProveedor);
                    cmd.Parameters.AddWithValue("@nombre", pg.NombreProducto);
                    cmd.Parameters.AddWithValue("@precioUnitario", pg.PrecioUnitario);
                    cmd.Parameters.AddWithValue("@stock", pg.Stock);
                    cmd.Parameters.AddWithValue("@tipo", string.IsNullOrEmpty(pg.Tipo) ? "ProductoGeneral" : pg.Tipo);
                    cmd.Parameters.AddWithValue("@categoria", pg.Categoria ?? "");
                    cmd.Parameters.AddWithValue("@descripcion", pg.Descripcion ?? "");

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al registrar ProductoGeneral: " + ex.Message);
            }
        }

        public bool Editar(entProductoGeneral pg)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_EditarProductoGeneral", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@idProductoGeneral", pg.IdProductoGeneral);
                cmd.Parameters.AddWithValue("@nombre", pg.NombreProducto);
                cmd.Parameters.AddWithValue("@precioUnitario", pg.PrecioUnitario);
                cmd.Parameters.AddWithValue("@stock", pg.Stock);
                cmd.Parameters.AddWithValue("@categoria", pg.Categoria ?? "");
                cmd.Parameters.AddWithValue("@descripcion", pg.Descripcion ?? "");

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public bool Eliminar(int idProductoGeneral)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarProductoGeneral", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idProductoGeneral", idProductoGeneral);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
