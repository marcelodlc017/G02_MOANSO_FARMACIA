using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class datProveedor
    {
        private static readonly datProveedor _instancia = new datProveedor();
        public static datProveedor Instancia => _instancia;

        public List<entProveedor> Listar()
        {
            List<entProveedor> lista = new List<entProveedor>();

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_ListarProveedor", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new entProveedor()
                    {
                        IdProveedor = Convert.ToInt32(dr["IdProveedor"]),
                        RazonSocial = dr["RazonSocial"].ToString(),
                        RUC = dr["RUC"].ToString(),
                        Direccion = dr["Direccion"].ToString(),
                        Telefono = dr["Telefono"].ToString(),
                        Correo = dr["Correo"].ToString(),
                        FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                        Estado = Convert.ToBoolean(dr["Estado"]),

                        CiudadNombre = dr["Ciudad"].ToString(),
                        RubroNombre = dr["Rubro"].ToString()
                    });
                }
            }
            return lista;
        }

        public bool Registrar(entProveedor p)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_RegistrarProveedor", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@idCiudad", p.IdCiudad);
                cmd.Parameters.AddWithValue("@idRubro", p.IdRubro);
                cmd.Parameters.AddWithValue("@razonSocial", p.RazonSocial);
                cmd.Parameters.AddWithValue("@ruc", p.RUC);
                cmd.Parameters.AddWithValue("@direccion", p.Direccion ?? "");
                cmd.Parameters.AddWithValue("@telefono", p.Telefono ?? "");
                cmd.Parameters.AddWithValue("@correo", p.Correo ?? "");

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Editar(entProveedor p)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_EditarProveedor", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@idProveedor", p.IdProveedor);
                cmd.Parameters.AddWithValue("@idCiudad", p.IdCiudad);
                cmd.Parameters.AddWithValue("@idRubro", p.IdRubro);
                cmd.Parameters.AddWithValue("@razonSocial", p.RazonSocial);
                cmd.Parameters.AddWithValue("@ruc", p.RUC);
                cmd.Parameters.AddWithValue("@direccion", p.Direccion ?? "");
                cmd.Parameters.AddWithValue("@telefono", p.Telefono ?? "");
                cmd.Parameters.AddWithValue("@correo", p.Correo ?? "");

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Eliminar(int id)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarProveedor", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@idProveedor", id);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
