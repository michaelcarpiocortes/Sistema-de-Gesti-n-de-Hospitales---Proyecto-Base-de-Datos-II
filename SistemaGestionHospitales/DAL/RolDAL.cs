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
    public class RolDAL
    {
        public List<ERol> ListarRoles()
        {
            List<ERol> listaRoles = new List<ERol>();

            using (SqlConnection cnx = new SqlConnection(
                ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                string query = @"
        SELECT IdRol, NombreRol
        FROM Rol
        ORDER BY NombreRol;";

                using (SqlCommand cmd = new SqlCommand(query, cnx))
                {
                    cnx.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            ERol rol = new ERol();

                            rol.IdRol = Convert.ToInt32(dr["IdRol"]);
                            rol.NombreRol = dr["NombreRol"].ToString();

                            listaRoles.Add(rol);
                        }
                    }
                }
            }

            return listaRoles;
        }
    }
}
