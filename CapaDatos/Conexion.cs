using System;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class Conexion
    {
        private static readonly Conexion _instancia = new Conexion();
        public static Conexion Instancia
        {
            get { return Conexion._instancia; }
        }

        public SqlConnection Conectar()
        {
            SqlConnection cn = new SqlConnection();

            cn.ConnectionString =
                "Data Source=DESKTOP-0RA43DT; Initial Catalog=FarmaciaSANET;" + // "User ID=sa;Password=123";
                "Integrated Security=true;";

            return cn;
        }
    }
}
