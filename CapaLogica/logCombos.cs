using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logCombos
    {
        private static readonly logCombos _instancia = new logCombos();
        public static logCombos Instancia => _instancia;

        public List<entCiudad> ListarCiudad()
        {
            return datCombos.Instancia.ListarCiudad();
        }

        public List<entRubro> ListarRubro()
        {
            return datCombos.Instancia.ListarRubro();
        }
    }
}
