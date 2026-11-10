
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
    public class PacienteDAL
    {
        public void InsertarPaciente(EPaciente nuevoPaciente)
        {
            using (SqlConnection cnx = new SqlConnection(ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                cnx.Open();

                const string sqlQuery =
                    "INSERT INTO Paciente (Nombre, Apellido1, Apellido2, FechaNacimiento, Genero, Direccion, Telefono, IdHospital) " +
                    "VALUES (@Nombre, @Apellido1, @Apellido2, @FechaNacimiento, @Genero, @Direccion, @Telefono, @IdHospital)";

                using (SqlCommand cmd = new SqlCommand(sqlQuery, cnx))
                {
                    cmd.Parameters.AddWithValue("@Nombre", nuevoPaciente.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido1", nuevoPaciente.Apellido1);
                    cmd.Parameters.AddWithValue("@Apellido2", nuevoPaciente.Apellido2);
                    cmd.Parameters.AddWithValue("@FechaNacimiento", nuevoPaciente.FechaNacimiento);
                    cmd.Parameters.AddWithValue("@Genero", nuevoPaciente.Genero);
                    cmd.Parameters.AddWithValue("@Direccion", nuevoPaciente.Direccion);
                    cmd.Parameters.AddWithValue("@Telefono", nuevoPaciente.Telefono);
                    cmd.Parameters.AddWithValue("@IdHospital", nuevoPaciente.IdHospital);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public DataTable ObtenerPacientesComboPorHospital(int idHospital)// para la cita
        {
            using (SqlConnection cnx = new SqlConnection(ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                cnx.Open();

                const string sqlQuery =
                    "SELECT IdPaciente, " +
                    "CONCAT(Nombre, ' ', Apellido1, ' ', Apellido2) AS NombreCompleto " +
                    "FROM Paciente " +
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
        public DataTable ObtenerGeneros()// para combobox  genero
        {
            using (SqlConnection cnx = new SqlConnection(ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                cnx.Open();

                const string sqlQuery =
                    "SELECT 'Masculino' AS Genero " +
                    "UNION ALL " +
                    "SELECT 'Femenino' AS Genero";

                using (SqlCommand cmd = new SqlCommand(sqlQuery, cnx))
                {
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
