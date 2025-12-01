using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaDatos
{
    public class datPedido
    {
        private static readonly datPedido _instancia = new datPedido();
        public static datPedido Instancia => _instancia;

        private datPedido() { }

        // 📌 Listar pedidos
        public List<entPedido> Listar()
        {
            List<entPedido> lista = new List<entPedido>();

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_ListarPedidos", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new entPedido()
                    {
                        IdPedido = Convert.ToInt32(dr["idPedido"]),
                        Fecha = Convert.ToDateTime(dr["fecha"]),
                        IdProveedor = Convert.ToInt32(dr["idProveedor"]),
                        Estado = dr["estado"].ToString()
                    });
                }
            }
            return lista;
        }

        // 📌 Registrar Pedido y devolver ID generado
        public int Registrar(entPedido p)
        {
            int idGenerado = 0;

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarPedido", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@idProveedor", p.IdProveedor);
                cmd.Parameters.AddWithValue("@estado", p.Estado);

                SqlParameter output = new SqlParameter("@idNuevoPedido", SqlDbType.Int)
                { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(output);

                cn.Open();
                cmd.ExecuteNonQuery();
                idGenerado = Convert.ToInt32(output.Value);
            }

            return idGenerado;
        }

        // 📌 Cambiar estado (deshabilitar)
        public bool Deshabilitar(int idPedido)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_DeshabilitarPedido", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@idPedido", idPedido);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
