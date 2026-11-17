using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDL
{
    public class Epagos
    {
        public int IdPago { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }
        public int IdMetodoPago { get; set; }
        public int IdTratamiento { get; set; }
    }
}
