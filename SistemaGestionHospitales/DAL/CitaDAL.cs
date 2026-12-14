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

        public DataTable ObtenerHorasDisponibles(int idMedico, DateTime fecha)
        {
            using (SqlConnection cnx = new SqlConnection(
                ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                cnx.Open();

                const string sqlQuery = @"
            DECLARE @DiaSemana TINYINT =
                ((DATEDIFF(DAY, '19000101', @Fecha) % 7) + 1);

            WITH Horas AS
            (
                SELECT CAST('08:00' AS TIME) AS Hora

                UNION ALL

                SELECT DATEADD(HOUR, 1, Hora)
                FROM Horas
                WHERE Hora < '16:00'
            )
            SELECT H.Hora
            FROM Horas H
            WHERE EXISTS
            (
                SELECT 1
                FROM HorarioMedico HM
                WHERE HM.IdMedico = @IdMedico
                  AND HM.DiaSemana = @DiaSemana
                  AND H.Hora >= HM.HoraInicio
                  AND H.Hora < HM.HoraFin
            )
            AND NOT EXISTS
            (
                SELECT 1
                FROM Cita C
                WHERE C.IdMedico = @IdMedico
                  AND C.Fecha = @Fecha
                  AND C.Hora = H.Hora
            )
            ORDER BY H.Hora
            OPTION (MAXRECURSION 24);";

                using (SqlCommand cmd = new SqlCommand(sqlQuery, cnx))
                {
                    cmd.Parameters.AddWithValue("@IdMedico", idMedico);
                    cmd.Parameters.AddWithValue("@Fecha", fecha.Date);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        return dt;
                    }
                }
            }
        }
        public DataTable ConsultarCitasPorHospital(int idHospital)
        {
            using (SqlConnection cnx = new SqlConnection(ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                const string sqlQuery = @"
            SELECT
                c.IdCita,
                c.Fecha,
                c.Hora,
                CONCAT(p.Nombre, ' ', p.Apellido1, ' ', ISNULL(p.Apellido2, '')) AS Paciente,
                CONCAT(m.Nombre, ' ', m.Apellido1, ' ', m.Apellido2) AS Medico,
                m.Especialidad,
                c.Diagnostico
            FROM Cita c
            INNER JOIN Paciente p
                ON c.IdPaciente = p.IdPaciente
            INNER JOIN Medico m
                ON c.IdMedico = m.IdMedico
            WHERE c.IdHospital = @IdHospital
            ORDER BY c.Fecha, c.Hora;";

                using (SqlCommand cmd = new SqlCommand(sqlQuery, cnx))
                {
                    cmd.Parameters.AddWithValue("@IdHospital", idHospital);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        return dt;
                    }
                }
            }
        }
        public DataTable ConsultarCitasPorMedico(int idMedico)
        {
            using (SqlConnection cnx = new SqlConnection(
                ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                const string sqlQuery = @"
            SELECT
                c.Fecha,
                c.Hora,
                  CONCAT(p.Nombre, ' ', p.Apellido1, ' ', p.Apellido2) AS Paciente,
                m.Especialidad,
                c.Diagnostico
            FROM Cita c
            INNER JOIN Paciente p ON c.IdPaciente = p.IdPaciente
            INNER JOIN Medico m ON c.IdMedico = m.IdMedico
            WHERE c.IdMedico = @IdMedico
            ORDER BY c.Fecha, c.Hora;";

                using (SqlCommand cmd = new SqlCommand(sqlQuery, cnx))
                {
                    cmd.Parameters.AddWithValue("@IdMedico", idMedico);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }
        public DataTable ConsultarCitasPorPaciente(int idPaciente)
        {
            using (SqlConnection cnx = new SqlConnection(
                ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                const string sqlQuery = @"
            SELECT
                c.Fecha,
                c.Hora,
                CONCAT(m.Nombre, ' ', m.Apellido1, ' ', m.Apellido2) AS Medico,
                m.Especialidad,
                c.Diagnostico
            FROM Cita c
            INNER JOIN Medico m ON c.IdMedico = m.IdMedico
            WHERE c.IdPaciente = @IdPaciente
            ORDER BY c.Fecha, c.Hora;";

                using (SqlCommand cmd = new SqlCommand(sqlQuery, cnx))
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
