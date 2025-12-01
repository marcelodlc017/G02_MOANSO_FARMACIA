using CapaDatos;
using CapaEntidad;
using System.Collections.Generic;

namespace CapaLogica
{
    public class logProductoGeneral
    {
        private static readonly logProductoGeneral _instancia = new logProductoGeneral();
        public static logProductoGeneral Instancia => _instancia;

        public List<entProductoGeneral> Listar()
        {
            return datProductoGeneral.Instancia.Listar();
        }

        public bool Registrar(entProductoGeneral pg)
        {
            return datProductoGeneral.Instancia.Registrar(pg);
        }

        public bool Editar(entProductoGeneral pg)
        {
            return datProductoGeneral.Instancia.Editar(pg);
        }

        public bool Eliminar(int idProductoGeneral)
        {
            return datProductoGeneral.Instancia.Eliminar(idProductoGeneral);
        }
    }
}
