using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logDetalleVenta
    {
        private static readonly logDetalleVenta _instancia = new logDetalleVenta();
        public static logDetalleVenta Instancia => _instancia;

        public bool Registrar(entDetalleVenta d)
        {
            return datDetalleVenta.Instancia.Registrar(d);
        }
    }

}
