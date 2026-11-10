using EDL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class CitaBLL

    {
         private CitaDAL citaDAL = new CitaDAL();
        public void InsertarCita(ECita nuevaCita)
        {
           citaDAL.InsertarCita(nuevaCita);
        }
    }
}
