using EDL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public  class UsuarioDAL
    {
        public EUsuario ConsultarUsuario(string correoElectronico)
        {
            using (SqlConnection cnx = new SqlConnection(
                ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                string query = @"
            SELECT
                U.IdUsuario,
                U.NombreUsuario,
                U.CorreoElectronico,
                U.ContrasenaHash,
                U.IdRol,
                R.NombreRol,
                U.IdPaciente,
                U.IdMedico
            FROM Usuario U
            INNER JOIN Rol R ON U.IdRol = R.IdRol
            WHERE U.CorreoElectronico = @CorreoElectronico;";

                using (SqlCommand cmd = new SqlCommand(query, cnx))
                {
                    cmd.Parameters.AddWithValue("@CorreoElectronico", correoElectronico);

                    cnx.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            EUsuario usuario = new EUsuario();

                            usuario.IdUsuario = Convert.ToInt32(dr["IdUsuario"]);
                            usuario.NombreUsuario = dr["NombreUsuario"].ToString();
                            usuario.CorreoElectronico = dr["CorreoElectronico"].ToString();
                            usuario.ContrasenaHash = dr["ContrasenaHash"].ToString();
                            usuario.IdRol = Convert.ToInt32(dr["IdRol"]);
                            usuario.NombreRol = dr["NombreRol"].ToString();

                            usuario.IdPaciente = dr["IdPaciente"] == DBNull.Value
                                ? (int?)null
                                : Convert.ToInt32(dr["IdPaciente"]);

                            usuario.IdMedico = dr["IdMedico"] == DBNull.Value
                                ? (int?)null
                                : Convert.ToInt32(dr["IdMedico"]);

                            return usuario;
                        }
                    }
                }
            }

            return null;


        }
        public bool ExisteNombreUsuario(string nombreUsuario)
        {
            using (SqlConnection cnx = new SqlConnection(ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                cnx.Open();

                const string sqlQuery =
                    "SELECT COUNT(*) FROM Usuario WHERE NombreUsuario = @NombreUsuario";

                using (SqlCommand cmd = new SqlCommand(sqlQuery, cnx))
                {
                    cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);

                    int existe = Convert.ToInt32(cmd.ExecuteScalar());

                    return existe > 0;
                }
            }
        }
        public bool ExisteCorreoElectronico(string correoElectronico)
        {
            using (SqlConnection cnx = new SqlConnection(ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                cnx.Open();

                const string sqlQuery =
                    "SELECT COUNT(*) FROM Usuario WHERE CorreoElectronico = @CorreoElectronico";

                using (SqlCommand cmd = new SqlCommand(sqlQuery, cnx))
                {
                    cmd.Parameters.AddWithValue("@CorreoElectronico", correoElectronico);

                    int existe = Convert.ToInt32(cmd.ExecuteScalar());

                    return existe > 0;
                }
            }
        }
        public int InsertarUsuario(EUsuario usuario)
        {
            using (SqlConnection cnx = new SqlConnection(
                ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                string query = @"
        INSERT INTO Usuario
        (
            NombreUsuario,
            CorreoElectronico,
            ContrasenaHash,
            IdRol,
            IdPaciente,
            IdMedico
        )
        OUTPUT INSERTED.IdUsuario
        VALUES
        (
            @NombreUsuario,
            @CorreoElectronico,
            @ContrasenaHash,
            @IdRol,
            @IdPaciente,
            @IdMedico
        );";

                using (SqlCommand cmd = new SqlCommand(query, cnx))
                {
                    cmd.Parameters.AddWithValue("@NombreUsuario", usuario.NombreUsuario);
                    cmd.Parameters.AddWithValue("@CorreoElectronico", usuario.CorreoElectronico);
                    cmd.Parameters.AddWithValue("@ContrasenaHash", usuario.ContrasenaHash);
                    cmd.Parameters.AddWithValue("@IdRol", usuario.IdRol);

                    cmd.Parameters.AddWithValue("@IdPaciente",
                        usuario.IdPaciente.HasValue
                            ? (object)usuario.IdPaciente.Value
                            : DBNull.Value);

                    cmd.Parameters.AddWithValue("@IdMedico",
                        usuario.IdMedico.HasValue
                            ? (object)usuario.IdMedico.Value
                            : DBNull.Value);

                    cnx.Open();

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public List<EUsuario> ListarUsuarios()
        {
            List<EUsuario> listaUsuarios = new List<EUsuario>();

            using (SqlConnection cnx = new SqlConnection(
                ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                string query = @"
        SELECT
            U.IdUsuario,
            U.NombreUsuario,
            U.CorreoElectronico,
            U.ContrasenaHash,
            U.IdRol,
            R.NombreRol,
            U.IdPaciente,
            U.IdMedico
        FROM Usuario U
        INNER JOIN Rol R ON U.IdRol = R.IdRol
        ORDER BY U.IdUsuario;";

                using (SqlCommand cmd = new SqlCommand(query, cnx))
                {
                    cnx.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            EUsuario usuario = new EUsuario();

                            usuario.IdUsuario = Convert.ToInt32(dr["IdUsuario"]);
                            usuario.NombreUsuario = dr["NombreUsuario"].ToString();
                            usuario.CorreoElectronico = dr["CorreoElectronico"].ToString();
                            usuario.ContrasenaHash = dr["ContrasenaHash"].ToString();
                            usuario.IdRol = Convert.ToInt32(dr["IdRol"]);
                            usuario.NombreRol = dr["NombreRol"].ToString();

                            usuario.IdPaciente = dr["IdPaciente"] == DBNull.Value
                                ? (int?)null
                                : Convert.ToInt32(dr["IdPaciente"]);

                            usuario.IdMedico = dr["IdMedico"] == DBNull.Value
                                ? (int?)null
                                : Convert.ToInt32(dr["IdMedico"]);

                            listaUsuarios.Add(usuario);
                        }
                    }
                }
            }

            return listaUsuarios;
        }
        public int ActualizarUsuario(EUsuario usuario)
        {
            using (SqlConnection cnx = new SqlConnection(
                ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                string query = @"
        UPDATE Usuario
        SET
            NombreUsuario = @NombreUsuario,
            CorreoElectronico = @CorreoElectronico,
            IdRol = @IdRol,
            IdPaciente = @IdPaciente,
            IdMedico = @IdMedico
        WHERE IdUsuario = @IdUsuario;";

                using (SqlCommand cmd = new SqlCommand(query, cnx))
                {
                    cmd.Parameters.AddWithValue("@NombreUsuario", usuario.NombreUsuario);
                    cmd.Parameters.AddWithValue("@CorreoElectronico", usuario.CorreoElectronico);
                    cmd.Parameters.AddWithValue("@IdRol", usuario.IdRol);

                    cmd.Parameters.AddWithValue("@IdPaciente",
                        usuario.IdPaciente.HasValue
                            ? (object)usuario.IdPaciente.Value
                            : DBNull.Value);

                    cmd.Parameters.AddWithValue("@IdMedico",
                        usuario.IdMedico.HasValue
                            ? (object)usuario.IdMedico.Value
                            : DBNull.Value);

                    cmd.Parameters.AddWithValue("@IdUsuario", usuario.IdUsuario);

                    cnx.Open();

                    return cmd.ExecuteNonQuery();
                }
            }
        }
        public int EliminarUsuario(int idUsuario)
        {
            using (SqlConnection cnx = new SqlConnection(
                ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                string query = @"
        DELETE FROM Usuario
        WHERE IdUsuario = @IdUsuario;";

                using (SqlCommand cmd = new SqlCommand(query, cnx))
                {
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                    cnx.Open();

                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
