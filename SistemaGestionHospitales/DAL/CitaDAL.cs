using EDL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class CitaDAL
    {

        public void InsertarCita(ECita nuevaCita)
        {
            using (SqlConnection cnx = new SqlConnection(ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                cnx.Open();

                const string sqlQuery = "sp_RegistrarCita";

                using (SqlCommand cmd = new SqlCommand(sqlQuery, cnx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Fecha", nuevaCita.FechaCita);
                    cmd.Parameters.AddWithValue("@Hora", nuevaCita.HoraCita);
                    cmd.Parameters.AddWithValue("@IdPaciente", nuevaCita.IdPaciente);
                    cmd.Parameters.AddWithValue("@IdMedico", nuevaCita.IdMedico);
                    cmd.Parameters.AddWithValue("@IdHospital", nuevaCita.IdHospital);
                    cmd.Parameters.AddWithValue("@Diagnostico", nuevaCita.Diagnostico);

                    cmd.ExecuteNonQuery();
                }
            }
        }

    }
}
