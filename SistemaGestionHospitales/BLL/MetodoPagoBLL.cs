using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class MetodoPagoBLL
    {
        MetodoPagoDAL metodoPagosDal = new MetodoPagoDAL();
        public DataTable ConsultarMetodosPagos()
        {
            return metodoPagosDal.ConsultarMetodosPago();
        }
    }
}
