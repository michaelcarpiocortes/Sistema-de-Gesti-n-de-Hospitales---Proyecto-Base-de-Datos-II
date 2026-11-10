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
    public class MedicoBLL
    {
        private MedicoDAL medicoDAL = new MedicoDAL();
        public void InsertarMedico(EMedico nuevoMedico)
        {
            if (nuevoMedico == null)
                throw new Exception("El medico no puede ser nulo.");

            if (string.IsNullOrWhiteSpace(nuevoMedico.Nombre))
                throw new Exception("El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(nuevoMedico.Apellido1))
                throw new Exception("El primer apellido es obligatorio.");

            if (string.IsNullOrWhiteSpace(nuevoMedico.Apellido2))
                throw new Exception("El segundo apellido es obligatorio.");

            if (string.IsNullOrWhiteSpace(nuevoMedico.Especialidad))
                throw new Exception("La especialidad es obligatorio.");


            if (string.IsNullOrWhiteSpace(nuevoMedico.Telefono))
                throw new Exception("El teléfono es obligatorio.");

            if (string.IsNullOrWhiteSpace(nuevoMedico.CorreoElectronico))
                throw new Exception("El correo electronico es obligatorio.");

            if (!ValidarTelefonoCR(nuevoMedico.Telefono))
                throw new Exception("El teléfono debe tener 8 dígitos. Ejemplo: 8888-8888.");



            medicoDAL.InsertarMedico(nuevoMedico);
        }
        public DataTable ObtenerMedicoComboPorHospital(int idHospital)
        {
            return medicoDAL.ObtenerMedicoComboPorHospital(idHospital);
        }
        private bool ValidarTelefonoCR(string telefono)
        {
            return Regex.IsMatch(telefono.Trim(), @"^\d{4}-?\d{4}$");
        }
    }
}
