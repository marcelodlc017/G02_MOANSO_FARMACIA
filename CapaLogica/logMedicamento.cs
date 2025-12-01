using CapaEntidad;
using CapaDatos;
using System;
using System.Collections.Generic;

namespace CapaLogica
{
    public class logMedicamento
    {
        private static readonly logMedicamento _instancia = new logMedicamento();
        public static logMedicamento Instancia => _instancia;

        public List<entMedicamento> Listar()
        {
            return datMedicamento.Instancia.Listar();
        }
        public bool Registrar(entMedicamento med)
        {
            return datMedicamento.Instancia.Registrar(med);
        }
        public bool Editar(entMedicamento med)
        {
            return datMedicamento.Instancia.Editar(med);
        }
        public bool Eliminar(int id)
        {
            return datMedicamento.Instancia.Eliminar(id);
        }
    }
}
