using DAL; 
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class PagosBLL
    {
        PagoDAL pagosDAL = new PagoDAL();
        public DataTable HistorialPagosPendientesPaciente(int idPaciente)
        {
            return pagosDAL.HistorialPagosPendientesPaciente(idPaciente);
        }
    }
}
