using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaDatos
{
    public class datCliente
    {
        private static readonly datCliente _instancia = new datCliente();
        public static datCliente Instancia => _instancia;
        private datCliente() { }

        public List<entCliente> Listar()
        {
            List<entCliente> lista = new List<entCliente>();

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_ListarClientes", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new entCliente()
                    {
                        IdCliente = Convert.ToInt32(dr["idCliente"]),
                        Nombre = dr["nombre"].ToString(),
                        DNI = dr["dni"].ToString(),
                        Direccion = dr["direccion"].ToString(),
                        Telefono = dr["telefono"].ToString(),
                        FechaRegistro = Convert.ToDateTime(dr["fechaRegistro"]),
                        Estado = Convert.ToBoolean(dr["estado"])
                    });
                }
            }

            return lista;
        }

        public bool Registrar(entCliente c)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_RegistrarCliente", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@nombre", c.Nombre);
                cmd.Parameters.AddWithValue("@dni", c.DNI);
                cmd.Parameters.AddWithValue("@direccion", c.Direccion ?? "");
                cmd.Parameters.AddWithValue("@telefono", c.Telefono ?? "");

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Editar(entCliente c)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_EditarCliente", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@idCliente", c.IdCliente);
                cmd.Parameters.AddWithValue("@nombre", c.Nombre);
                cmd.Parameters.AddWithValue("@dni", c.DNI);
                cmd.Parameters.AddWithValue("@direccion", c.Direccion ?? "");
                cmd.Parameters.AddWithValue("@telefono", c.Telefono ?? "");

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Eliminar(int idCliente)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarCliente", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@idCliente", idCliente);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
