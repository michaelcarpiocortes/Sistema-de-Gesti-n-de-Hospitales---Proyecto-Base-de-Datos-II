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
        public DataTable ConsultarCitasPorMedico(int idMedico)
        {
            if (idMedico <= 0)
                throw new ArgumentException("Médico no válido.");

            CitaDAL citaDAL = new CitaDAL();

            return citaDAL.ConsultarCitasPorMedico(idMedico);
        }

        public DataTable ConsultarCitasPorPaciente(int idPaciente)
        {
            if (idPaciente <= 0)
                throw new ArgumentException("Paciente no válido.");

            CitaDAL citaDAL = new CitaDAL();

            return citaDAL.ConsultarCitasPorPaciente(idPaciente);
        }
    }
}
