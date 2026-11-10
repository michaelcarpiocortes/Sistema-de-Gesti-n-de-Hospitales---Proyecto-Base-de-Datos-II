using DAL;
using EDL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace BLL
{
    public class PacienteBLL
    {
        private PacienteDAL pacienteDAL = new PacienteDAL();
        public void InsertarPaciente(EPaciente nuevoPaciente)
        {
            if (nuevoPaciente == null)
                throw new Exception("El paciente no puede ser nulo.");

            if (string.IsNullOrWhiteSpace(nuevoPaciente.Nombre))
                throw new Exception("El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(nuevoPaciente.Apellido1))
                throw new Exception("El primer apellido es obligatorio.");

            if (string.IsNullOrWhiteSpace(nuevoPaciente.Apellido2))
                throw new Exception("El segundo apellido es obligatorio.");

            if (string.IsNullOrWhiteSpace(nuevoPaciente.Direccion))
                throw new Exception("La dirección es obligatoria.");

            if (string.IsNullOrWhiteSpace(nuevoPaciente.Telefono))
                throw new Exception("El teléfono es obligatorio.");

            if (string.IsNullOrWhiteSpace(nuevoPaciente.Genero))
                throw new Exception("El género es obligatorio.");

            if (!ValidarTelefonoCR(nuevoPaciente.Telefono))
                throw new Exception("El teléfono debe tener 8 dígitos. Ejemplo: 8888-8888.");

            pacienteDAL.InsertarPaciente(nuevoPaciente);
        }

        public DataTable ObtenerGeneros()
        {
            return pacienteDAL.ObtenerGeneros();
        }

        public DataTable ObtenerPacientesComboPorHospital(int idHospital)
        {
            return pacienteDAL.ObtenerPacientesComboPorHospital(idHospital);
        }
        private bool ValidarTelefonoCR(string telefono)
        {
            return Regex.IsMatch(telefono.Trim(), @"^\d{4}-?\d{4}$");
        }
    }
}
