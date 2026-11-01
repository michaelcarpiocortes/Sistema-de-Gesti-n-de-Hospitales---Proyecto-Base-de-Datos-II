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
    public class HospitalDAL
    {
        public DataTable ObtenerHospitalesCombo()
        {
            using (SqlConnection cnx = new SqlConnection(ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                cnx.Open();

                const string sqlQuery =
                    "SELECT IdHospital, Nombre " +
                    "FROM Hospital " +
                    "ORDER BY Nombre";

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
