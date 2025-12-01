using System.Collections.Generic;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logPedido
    {
        private static readonly logPedido _instancia = new logPedido();
        public static logPedido Instancia => _instancia;

        public List<entPedido> Listar()
        {
            return datPedido.Instancia.Listar();
        }

        public int Registrar(entPedido p)
        {
            return datPedido.Instancia.Registrar(p);
        }

        public bool Deshabilitar(int idPedido)
        {
            return datPedido.Instancia.Deshabilitar(idPedido);
        }
    }
}
