using BLL;
using EDL;
using SistemaGestionHospitales;
using System;
using System.Windows.Forms;


namespace UIL
{
    public partial class FrmLogin : Form
    {
        private UsuarioBLL usuarioBLL = new UsuarioBLL();

        public EUsuario UsuarioAutenticado { get; private set; }

        public FrmLogin()
        {
            InitializeComponent();
            
        }
      



        private void btnIniciarSesion_Click_1(object sender, EventArgs e)
        {
            try
            {
                string correo = txtCorreoElectronico.Text.Trim();
                string contrasena = txtContrasena.Text;

                EUsuario usuario = usuarioBLL.ValidarLogin(correo, contrasena);

                if (usuario == null)
                {
                    MessageBox.Show(
                        "El correo electrónico o la contraseña son incorrectos.",
                        "Inicio de sesión",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtContrasena.Clear();
                    txtContrasena.Focus();
                    return;
                }

                UsuarioAutenticado = usuario;
                Sesion.UsuarioActual = usuario;

                MessageBox.Show(
                    "Inicio de sesión exitoso. Bienvenido " + usuario.NombreUsuario,
                    "Bienvenido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.Hide();

                FrmMenuPrincipal menu = new FrmMenuPrincipal();
                menu.ShowDialog();

                this.Show();
                txtContrasena.Clear();
                txtCorreoElectronico.Clear();
                txtCorreoElectronico.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void txtCorreoElectronico_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (!string.IsNullOrWhiteSpace(txtCorreoElectronico.Text))
                    txtContrasena.Focus();
            }
        }
    }
}
