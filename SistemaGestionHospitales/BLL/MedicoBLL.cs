using DAL;
using EDL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class MedicoBLL
    {
        private MedicoDAL medicoDAL = new MedicoDAL();
        public void InsertarPaciente(EMedico nuevoMedico)
        {
            if (nuevoMedico == null)
                throw new Exception("El medico no puede ser nulo.");

            if (string.IsNullOrWhiteSpace(nuevoMedico.Nombre))
                throw new Exception("El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(nuevoMedico.Apellido1))
                throw new Exception("El primer apellido es obligatorio.");

            if (string.IsNullOrWhiteSpace(nuevoMedico.Apellido2))
                throw new Exception("El segundo apellido es obligatorio.");

            if (string.IsNullOrWhiteSpace(nuevoMedico.Telefono))
                throw new Exception("El teléfono es obligatorio.");

            if (string.IsNullOrWhiteSpace(nuevoMedico.CorreoElectronico))
                throw new Exception("El correo electronico es obligatorio.");


            medicoDAL.InsertarMedico(nuevoMedico);
        }
        public DataTable ObtenerMedicoCombo()
        {
            return medicoDAL.ObtenerMedicoCombo();
        }
    }
}
