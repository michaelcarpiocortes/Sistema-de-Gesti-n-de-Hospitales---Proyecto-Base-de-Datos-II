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
    public class PagoDAL
    {
        public DataTable HistorialPagosPendientesPaciente(int idPaciente)
        {
            using (SqlConnection cnx = new SqlConnection(
                ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "sp_HistorialPagosPendientesPaciente", cnx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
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
        public void RegistrarPago(EPagos nuevoPago)
        {
            using (SqlConnection cnx = new SqlConnection(
                ConfigurationManager.ConnectionStrings["cnnString"].ToString()))
            {
                using (SqlCommand cmd = new SqlCommand("sp_RegistrarPago", cnx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdTratamiento", nuevoPago.IdTratamiento);
                    cmd.Parameters.AddWithValue("@Monto", nuevoPago.Monto);
                    cmd.Parameters.AddWithValue("@IdMetodoPago", nuevoPago.IdMetodoPago);

                    cnx.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
