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
    public class MetodoPagoDAL
    {
        public DataTable ConsultarMetodosPago()
        {
            using (SqlConnection cnx = new SqlConnection(
                ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                string query = @"
            SELECT
                IdMetodoPago,
                NombreMetodo
            FROM MetodoPago
            ORDER BY NombreMetodo;";

                using (SqlCommand cmd = new SqlCommand(query, cnx))
                {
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
