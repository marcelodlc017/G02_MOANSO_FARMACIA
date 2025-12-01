using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entPedido
    {
        public int IdPedido { get; set; }
        public DateTime Fecha { get; set; }
        public int IdProveedor { get; set; }
        public string Estado { get; set; }

        public List<entDetallePedido> Detalles { get; set; } = new List<entDetallePedido>();
    }
}
