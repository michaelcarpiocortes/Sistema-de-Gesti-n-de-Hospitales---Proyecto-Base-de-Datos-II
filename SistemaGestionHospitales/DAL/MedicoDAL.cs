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
    public class MedicoDAL
    {
        public void InsertarMedico(EMedico nuevoMedico)
        {
            using (SqlConnection cnx = new SqlConnection(
                ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                cnx.Open();

                using (SqlTransaction transaccion = cnx.BeginTransaction())
                {
                    try
                    {
                        const string sqlQuery = @"
                    INSERT INTO Medico
                    (Nombre, Apellido1, Apellido2, Especialidad,
                     Telefono, CorreoElectronico, IdHospital)
                    VALUES
                    (@Nombre, @Apellido1, @Apellido2, @Especialidad,
                     @Telefono, @CorreoElectronico, @IdHospital);

                    DECLARE @IdMedico INT = SCOPE_IDENTITY();

                    INSERT INTO HorarioMedico
                    (IdMedico, DiaSemana, HoraInicio, HoraFin)
                    VALUES
                    (@IdMedico, 1, '08:00', '17:00'),
                    (@IdMedico, 2, '08:00', '17:00'),
                    (@IdMedico, 3, '08:00', '17:00'),
                    (@IdMedico, 4, '08:00', '17:00'),
                    (@IdMedico, 5, '08:00', '17:00');";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlQuery, cnx, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@Nombre", nuevoMedico.Nombre);
                            cmd.Parameters.AddWithValue("@Apellido1", nuevoMedico.Apellido1);
                            cmd.Parameters.AddWithValue("@Apellido2", nuevoMedico.Apellido2);
                            cmd.Parameters.AddWithValue("@Especialidad", nuevoMedico.Especialidad);
                            cmd.Parameters.AddWithValue("@Telefono", nuevoMedico.Telefono);
                            cmd.Parameters.AddWithValue("@CorreoElectronico", nuevoMedico.CorreoElectronico);
                            cmd.Parameters.AddWithValue("@IdHospital", nuevoMedico.IdHospital);

                            cmd.ExecuteNonQuery();
                        }

                        transaccion.Commit();
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }

        public DataTable ObtenerMedicoComboPorHospital(int idHospital)// combobox para ver el nombre apellidos y especialidad 
        {
            using (SqlConnection cnx = new SqlConnection(ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                cnx.Open();

                const string sqlQuery =
               "SELECT IdMedico, " +
               "CONCAT(Nombre, ' ', Apellido1, ' - ', Especialidad) AS NombreCompleto, " +
               "CONCAT(Nombre, ' ', Apellido1, ' ' ,Apellido2) AS NombreUsuario " +
               "FROM Medico " +
                "WHERE IdHospital = @IdHospital " +
               "ORDER BY Nombre, Apellido1, Apellido2";

                using (SqlCommand cmd = new SqlCommand(sqlQuery, cnx))
                {
                    cmd.Parameters.AddWithValue("@IdHospital", idHospital);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        return dt;
                    }
                }
            }
        }
    }
}
