using DAL;
using EDL;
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
        public void RegistrarPago(EPagos nuevoPago, decimal saldoPendiente)
        {
            if (nuevoPago.IdTratamiento <= 0)
            {
                throw new Exception("Debe seleccionar un tratamiento válido.");
            }

            if (nuevoPago.Monto <= 0)
            {
                throw new Exception("El monto debe ser mayor que cero.");
            }

            if (nuevoPago.Monto > saldoPendiente)
            {
                throw new Exception("El monto no puede superar el saldo pendiente.");
            }

            pagosDAL.RegistrarPago(nuevoPago);
        }
    }
}
