using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class HospitalBLL
     
    {
        public HospitalDAL _hospitalDAL = new HospitalDAL();
        public DataTable ObtenerHospitalesCombo()
        {
            return _hospitalDAL.ObtenerHospitalesCombo();
        }
    }
}
