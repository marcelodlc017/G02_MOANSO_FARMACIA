using System.Data;
using CapaDatos;

namespace CapaLogica
{
    public class logProducto
    {
        private static readonly logProducto _instancia = new logProducto();
        public static logProducto Instancia
        {
            get { return _instancia; }
        }

        public DataTable Listar(string buscar)
        {
            return datProducto.Instancia.Listar(buscar);
        }
    }
}
