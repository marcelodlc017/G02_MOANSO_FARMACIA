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
    public class datCombos
    {
        private static readonly datCombos _instancia = new datCombos();
        public static datCombos Instancia => _instancia;

        public List<entCiudad> ListarCiudad()
        {
            List<entCiudad> lista = new List<entCiudad>();

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_ListarCiudad", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new entCiudad()
                    {
                        IdCiudad = Convert.ToInt32(dr["idCiudad"]),
                        Nombre = dr["nombre"].ToString()
                    });
                }
            }
            return lista;
        }

        public List<entRubro> ListarRubro()
        {
            List<entRubro> lista = new List<entRubro>();

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_ListarRubro", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new entRubro()
                    {
                        IdRubro = Convert.ToInt32(dr["idRubro"]),
                        Nombre = dr["nombre"].ToString()
                    });
                }
            }
            return lista;
        }
    }
}
