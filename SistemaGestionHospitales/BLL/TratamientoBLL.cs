using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class TratamientoBLL
    {
        TratamientoDAL tratamientoDAL = new TratamientoDAL();
        public DataTable ConsultarTratamientosPaciente(int idPaciente)
        {
        
            return tratamientoDAL.ConsultarTratamientosPaciente(idPaciente);
        }
    }
}
