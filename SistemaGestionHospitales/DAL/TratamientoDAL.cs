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
    public class TratamientoDAL
    {
        public DataTable ConsultarTratamientosPaciente(int idPaciente)
        {
            using (SqlConnection cnx = new SqlConnection(
                ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                string query = @"
            SELECT
                C.IdCita,
                C.Fecha,
                C.Hora,
                C.Diagnostico,
                T.IdTratamiento,
                T.Descripcion,
                T.Costo
            FROM Cita C
            INNER JOIN Tratamiento T
                ON C.IdCita = T.IdCita
            WHERE C.IdPaciente = @IdPaciente
            ORDER BY C.Fecha DESC, C.Hora DESC;";

                using (SqlCommand cmd = new SqlCommand(query, cnx))
                {
                    cmd.Parameters.AddWithValue("@IdPaciente", idPaciente);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }
    }
}
