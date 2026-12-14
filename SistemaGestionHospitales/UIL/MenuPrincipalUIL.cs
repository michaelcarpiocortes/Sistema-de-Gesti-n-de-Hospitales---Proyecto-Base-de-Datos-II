using SistemaGestionHospitales;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UIL
{
    public partial class FrmMenuPrincipal : Form
    {
        public FrmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Sesion.UsuarioActual = null;
            this.Close();
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            string rol = Sesion.UsuarioActual.NombreRol;

            if (rol == "Administrador" || rol == "Personal administrativo")
            {
               FrmConsultarCitas frm = new FrmConsultarCitas();
                frm.ShowDialog();
            }
            else if (rol == "Medico" || rol == "Paciente")
            {
                FrmConsultarMisCitas frm = new FrmConsultarMisCitas();
                frm.ShowDialog();
            }
        }

        private void btnRegistrarPacientes_Click(object sender, EventArgs e)
        {
            FrmAgregarPacientes frm = new FrmAgregarPacientes();
            frm.ShowDialog();
        }

        private void btnRegistrarMedicos_Click(object sender, EventArgs e)
        {
            FrmAgregarMedicos frm = new FrmAgregarMedicos();
            frm.ShowDialog();
        }

        private void btbRegistrarCitas_Click(object sender, EventArgs e)
        {
            FrmAgregarCita frm = new FrmAgregarCita();
            frm.ShowDialog();
        }

        private void btnRegistrarPagos_Click(object sender, EventArgs e)
        {
            FrmRegistrarPagos frm = new FrmRegistrarPagos();
            frm.ShowDialog();
        }

        private void btnPagosPendientes_Click(object sender, EventArgs e)
        {
            FrmPagosPendientesPacientes frm = new FrmPagosPendientesPacientes();
            frm.ShowDialog();
        }

        private void btnVerTratamientos_Click(object sender, EventArgs e)
        {
            FrmConsultarTratamientos frm = new FrmConsultarTratamientos();
            frm.ShowDialog();
        }

        private void btnGestionarUsuarios_Click(object sender, EventArgs e)
        {
            FrmGestionarUsuarios frm = new FrmGestionarUsuarios();
            frm.ShowDialog();
        }
        private void ConfigurarPermisos()
        {
            string rol = Sesion.UsuarioActual.NombreRol;

           

            bool esAdministrador = rol == "Administrador";
            bool esPersonalAdministrativo = rol == "Personal administrativo";

            bool esAdministrativo = esAdministrador || esPersonalAdministrativo;

            // Citas: todos los roles pueden consultar
            btnCitas.Visible = true;

            // Módulos administrativos
            btnRegistrarPacientes.Visible = esAdministrativo;
            btnRegistrarMedicos.Visible = esAdministrativo;
           btnRegistrarCitas.Visible = esAdministrativo;
            btnRegistrarPagos.Visible = esAdministrativo;

            // Solo administrador
            btnGestionarUsuarios.Visible = esAdministrador;

            // Médico y paciente no ven estos módulos
            btnPagosPendientes.Visible = esAdministrativo;
            btnVerTratamientos.Visible = esAdministrativo;

            // Todos pueden cerrar sesión
            btnCerrarSesion.Visible = true;
        }

        private void FrmMenuPrincipal_Load(object sender, EventArgs e)
        {
    
            ConfigurarPermisos();
        }
    }
}
