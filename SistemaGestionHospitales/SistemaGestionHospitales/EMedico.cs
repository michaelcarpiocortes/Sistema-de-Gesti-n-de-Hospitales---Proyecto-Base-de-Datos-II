using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDL
{
    public class EMedico
    {
     public int IdMedico { get; set; }  
     public string Nombre { get; set;}
     public string Apellido1 { get; set;}
     public string Apellido2 { get; set;}
     public string Especialidad { get; set;}
     public string Telefono { get; set;} 
     public string CorreoElectronico {  get; set;}   
     public int IdHospital { get; set;}
    }
}
