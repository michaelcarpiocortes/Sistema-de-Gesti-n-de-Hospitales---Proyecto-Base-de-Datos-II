using System;


namespace EDL
{
    public class EPagos
    {
        public int IdPago { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }
        public int IdMetodoPago { get; set; }
        public int IdTratamiento { get; set; }
    }
}
