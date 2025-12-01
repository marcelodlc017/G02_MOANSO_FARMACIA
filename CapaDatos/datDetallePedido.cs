using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaDatos
{
    public class datDetallePedido
    {
        private static readonly datDetallePedido _instancia = new datDetallePedido();
        public static datDetallePedido Instancia => _instancia;

        private datDetallePedido() { }

        // 📌 Listar detalles por pedido
        public List<entDetallePedido> Listar(int idPedido)
        {
            List<entDetallePedido> lista = new List<entDetallePedido>();

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_ListarDetallePedido", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@idPedido", idPedido);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new entDetallePedido()
                    {
                        IdDetallePedido = Convert.ToInt32(dr["idDetallePedido"]),
                        IdProducto = Convert.ToInt32(dr["idProducto"]),
                        Cantidad = dr["cantidad"].ToString(),
                        IdPedido = idPedido
                    });
                }
            }
            return lista;
        }

        // 📌 Registrar detalle
        public bool Registrar(entDetallePedido d)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarDetallePedido", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@idPedido", d.IdPedido);
                cmd.Parameters.AddWithValue("@idProducto", d.IdProducto);
                cmd.Parameters.AddWithValue("@cantidad", d.Cantidad);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
