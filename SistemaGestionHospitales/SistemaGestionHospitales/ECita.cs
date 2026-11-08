using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDL
{
      public class ECita
        {
            public int IdCita { get; set; }
            public int IdPaciente { get; set; }
            public int IdMedico { get; set; }
            public int IdHospital { get; set; }
            public DateTime FechaCita { get; set; }
            public TimeSpan HoraCita { get; set; }
            public string Diagnostico { get; set; }
        }
}

