using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logProveedor
    {
        private static readonly logProveedor _instancia = new logProveedor();
        public static logProveedor Instancia => _instancia;

        public List<entProveedor> Listar()
        {
            return datProveedor.Instancia.Listar();
        }

        public bool Registrar(entProveedor p)
        {
            return datProveedor.Instancia.Registrar(p);
        }

        public bool Editar(entProveedor p)
        {
            return datProveedor.Instancia.Editar(p);
        }

        public bool Eliminar(int idProveedor)
        {
            return datProveedor.Instancia.Eliminar(idProveedor);
        }
    }
}
