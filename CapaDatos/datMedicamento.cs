using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class datMedicamento
    {
        private static readonly datMedicamento _instancia = new datMedicamento();
        public static datMedicamento Instancia => _instancia;

        public List<entMedicamento> Listar()
        {
            List<entMedicamento> lista = new List<entMedicamento>();

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_ListarMedicamento", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new entMedicamento
                    {
                        IdMedicamento = Convert.ToInt32(dr["idMedicamento"]),
                        IdProducto = Convert.ToInt32(dr["idProducto"]),
                        ProductoNombre = dr["ProductoNombre"].ToString(),
                        IdProveedor = Convert.ToInt32(dr["idProveedor"]),
                        Proveedor = dr["Proveedor"].ToString(),
                        PrecioUnitario = Convert.ToDecimal(dr["precioUnitario"]),
                        Stock = Convert.ToInt32(dr["stock"]),
                        RequiereReceta = Convert.ToBoolean(dr["requiereReceta"]),
                        Composicion = dr["composicion"].ToString(),
                        Presentacion = dr["presentacion"].ToString(),
                        Lote = dr["lote"].ToString(),
                        FechaVencimiento = dr["fechaVencimiento"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["fechaVencimiento"]),
                        FechaRegistro = dr["fechaRegistro"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(dr["fechaRegistro"]),
                        Estado = Convert.ToBoolean(dr["estado"]),
                        Tipo = "Medicamento"
                    });
                }
            }

            return lista;
        }
        public bool Registrar(entMedicamento med)
        {
            try
            {
                using (SqlConnection cn = Conexion.Instancia.Conectar())
                {
                    SqlCommand cmd = new SqlCommand("sp_RegistrarMedicamento", cn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@idProveedor", med.IdProveedor);
                    cmd.Parameters.AddWithValue("@nombre", med.ProductoNombre);
                    cmd.Parameters.AddWithValue("@precioUnitario", med.PrecioUnitario);
                    cmd.Parameters.AddWithValue("@stock", med.Stock);
                    cmd.Parameters.AddWithValue("@requiereReceta", med.RequiereReceta);
                    cmd.Parameters.AddWithValue("@composicion", med.Composicion ?? "");
                    cmd.Parameters.AddWithValue("@fechaVencimiento", (object)med.FechaVencimiento ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@lote", med.Lote ?? "");
                    cmd.Parameters.AddWithValue("@presentacion", med.Presentacion ?? "");

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
        public bool Editar(entMedicamento med)
        {
            try
            {
                using (SqlConnection cn = Conexion.Instancia.Conectar())
                {
                    SqlCommand cmd = new SqlCommand("sp_EditarMedicamento", cn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@idMedicamento", med.IdMedicamento);
                    cmd.Parameters.AddWithValue("@idProveedor", med.IdProveedor);
                    cmd.Parameters.AddWithValue("@nombre", med.ProductoNombre);
                    cmd.Parameters.AddWithValue("@precioUnitario", med.PrecioUnitario);
                    cmd.Parameters.AddWithValue("@stock", med.Stock);
                    cmd.Parameters.AddWithValue("@requiereReceta", med.RequiereReceta);
                    cmd.Parameters.AddWithValue("@composicion", med.Composicion ?? "");
                    cmd.Parameters.AddWithValue("@fechaVencimiento", (object)med.FechaVencimiento ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@lote", med.Lote ?? "");
                    cmd.Parameters.AddWithValue("@presentacion", med.Presentacion ?? "");

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
        public bool Eliminar(int id)
        {
            try
            {
                using (SqlConnection cn = Conexion.Instancia.Conectar())
                {
                    SqlCommand cmd = new SqlCommand("sp_EliminarMedicamento", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idMedicamento", id);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
