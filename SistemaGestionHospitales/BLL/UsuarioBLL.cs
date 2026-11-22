using DAL;
using EDL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class UsuarioBLL
    {
        
        private UsuarioDAL usuarioDAL = new UsuarioDAL();

         public EUsuario ValidarLogin(string correoElectronico, string contrasena)
         {
             if (string.IsNullOrWhiteSpace(correoElectronico))
                 throw new Exception("Debe ingresar el correo electrónico.");

             if (string.IsNullOrWhiteSpace(contrasena))
                 throw new Exception("Debe ingresar la contraseña.");

             EUsuario usuario = usuarioDAL.ConsultarUsuario(correoElectronico);

             if (usuario == null)
                 return null;

             bool contrasenaValida = BCrypt.Net.BCrypt.Verify(
                 contrasena,
                 usuario.ContrasenaHash
             );

             if (!contrasenaValida)
                 return null;

             return usuario;
         }
        public int InsertarUsuario(EUsuario usuario, string contrasena)
        {
            if (usuario == null)
                throw new Exception("Los datos del usuario son obligatorios.");

            if (string.IsNullOrWhiteSpace(usuario.NombreUsuario))
                throw new Exception("Debe ingresar el nombre de usuario.");

            if (string.IsNullOrWhiteSpace(usuario.CorreoElectronico))
                throw new Exception("Debe ingresar el correo electrónico.");

            if (string.IsNullOrWhiteSpace(contrasena))
                throw new Exception("Debe ingresar la contraseña.");

            if (usuario.IdRol <= 0)
                throw new Exception("Debe seleccionar un rol válido.");


            usuario.ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(contrasena);
            if (usuarioDAL.ExisteNombreUsuario(usuario.NombreUsuario))
                throw new Exception("El nombre de usuario ya está registrado.");

            if (usuarioDAL.ExisteCorreoElectronico(usuario.CorreoElectronico))
                throw new Exception("El correo electrónico ya está registrado.");

            return usuarioDAL.InsertarUsuario(usuario);
        }
        public List<EUsuario> ListarUsuarios()
        {
            return usuarioDAL.ListarUsuarios();
        }
        public int ActualizarUsuario(EUsuario usuario)
        {
            if (usuario == null)
                throw new Exception("Los datos del usuario son obligatorios.");

            if (usuario.IdUsuario <= 0)
                throw new Exception("El usuario seleccionado no es válido.");

            if (string.IsNullOrWhiteSpace(usuario.NombreUsuario))
                throw new Exception("Debe ingresar el nombre de usuario.");

            if (string.IsNullOrWhiteSpace(usuario.CorreoElectronico))
                throw new Exception("Debe ingresar el correo electrónico.");

            if (usuario.IdRol <= 0)
                throw new Exception("Debe seleccionar un rol válido.");

            return usuarioDAL.ActualizarUsuario(usuario);
        }


        public int EliminarUsuario(int idUsuario)
        {
            if (idUsuario <= 0)
                throw new Exception("El usuario seleccionado no es válido.");

            return usuarioDAL.EliminarUsuario(idUsuario);
        }

    }
}
