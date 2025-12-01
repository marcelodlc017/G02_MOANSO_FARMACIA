using System.Collections.Generic;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logDetallePedido
    {
        private static readonly logDetallePedido _instancia = new logDetallePedido();
        public static logDetallePedido Instancia => _instancia;

        public List<entDetallePedido> Listar(int idPedido)
        {
            return datDetallePedido.Instancia.Listar(idPedido);
        }

        public bool Registrar(entDetallePedido d)
        {
            return datDetallePedido.Instancia.Registrar(d);
        }
    }
}
