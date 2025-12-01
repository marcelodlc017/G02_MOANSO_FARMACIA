using System;
using System.Collections.Generic;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logCliente
    {
        private static readonly logCliente _instancia = new logCliente();
        public static logCliente Instancia => _instancia;

        public List<entCliente> Listar()
        {
            return datCliente.Instancia.Listar();
        }

        public bool Registrar(entCliente cli)
        {
            return datCliente.Instancia.Registrar(cli);
        }

        public bool Editar(entCliente cli)
        {
            return datCliente.Instancia.Editar(cli);
        }

        public bool Eliminar(int idCliente)
        {
            return datCliente.Instancia.Eliminar(idCliente);
        }
    }
}
