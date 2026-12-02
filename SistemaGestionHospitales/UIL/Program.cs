using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UIL
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //  Application.EnableVisualStyles();
            //Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new FrmAgregarMedicos());
            //   Application.Run(new FrmAgregarPacientes());
            //Application.Run(new FrmAgregarCita());
            //  Application.Run(new FrmConsultarTratamientos());
            // Application.Run(new FrmPagosPendientesPacientes());
           // Application.Run(new FrmRegistrarPagos());
           // Application.Run(new FrmLogin());
        //  Application.Run(new FrmGestionarUsuarios());
        Application.Run(new FrmMenuPrincipal());
            Application.Run(new ConsusltarCitasUIL());
        
        }
    }
}
