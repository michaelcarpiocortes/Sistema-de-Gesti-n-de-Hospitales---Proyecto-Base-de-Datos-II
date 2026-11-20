
namespace EDL
{
    public class EUsuario
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string CorreoElectronico { get; set; }
        public string ContrasenaHash { get; set; }
        public int IdRol { get; set; }
        public string NombreRol { get; set; }
        public int? IdPaciente { get; set; }
        public int? IdMedico { get; set; }
    }
}
