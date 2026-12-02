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
    public class CitaBLL

    {
         private CitaDAL citaDAL = new CitaDAL();
        public void InsertarCita(ECita nuevaCita)
        {
           citaDAL.InsertarCita(nuevaCita);
        }

        public DataTable ObtenerHorasDisponibles(
            int idMedico, DateTime fecha)
        {
            return citaDAL.ObtenerHorasDisponibles(
                idMedico, fecha);
        }
        public DataTable ConsultarCitasPorHospital(int idHospital)
        {
            if (idHospital <= 0)
            {
                throw new ArgumentException("Debe seleccionar un hospital válido.");
            }

            CitaDAL citaDAL = new CitaDAL();

            return citaDAL.ConsultarCitasPorHospital(idHospital);
        }
    }
}
