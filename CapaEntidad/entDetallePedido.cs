using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entDetallePedido
    {
        public int IdDetallePedido { get; set; }
        public int IdProducto { get; set; }
        public string Cantidad { get; set; }
        public int IdPedido { get; set; }
    }
}
