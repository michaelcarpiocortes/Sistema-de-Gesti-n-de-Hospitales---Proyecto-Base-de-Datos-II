using BLL;
using EDL;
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
    public partial class FrmGestionarUsuarios : Form
    {
        private HospitalBLL hospitalBLL = new HospitalBLL();
        private PacienteBLL pacienteBLL = new PacienteBLL();
        private MedicoBLL medicoBLL = new MedicoBLL();
        private RolBLL rolBLL = new RolBLL();
        private UsuarioBLL usuarioBLL = new UsuarioBLL();
        public FrmGestionarUsuarios()
        {
            InitializeComponent();
            cboHospitales.DataSource = hospitalBLL.ObtenerHospitalesCombo();
            cboHospitales.DisplayMember = "Nombre";
            cboHospitales.ValueMember = "IdHospital";
            cboHospitales.SelectedIndex = -1;
            cboHospitales.Text = "Seleccione un Hospital";

            cboRoles.DataSource =  rolBLL.ListarRoles();
            cboRoles.DisplayMember = "NombreRol";
            cboRoles.ValueMember = "IdRol";
            cboRoles.SelectedIndex = -1;
            cboRoles.Text = "Seleccione un rol";

        }

        private void cboHospitales_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cboHospitales.SelectedValue == null || cboHospitales.SelectedValue is DataRowView)
                return;
            int idHospitalMedico = Convert.ToInt32(cboHospitales.SelectedValue);

            DataTable dtMedico = medicoBLL.ObtenerMedicoComboPorHospital(idHospitalMedico);

            cboMedico.DataSource = null;
            cboMedico.Items.Clear();

            cboMedico.DataSource = dtMedico;
            cboMedico.DisplayMember = "NombreUsuario";
            cboMedico.ValueMember = "IdMedico";
            cboMedico.SelectedIndex = -1;
            cboMedico.Text = "Medico";



            //Cargar combo pacientes mediante el hospital


            int idHospitalPaciente = Convert.ToInt32(cboHospitales.SelectedValue);

            DataTable dtPaciente = pacienteBLL.ObtenerPacientesComboPorHospital(idHospitalMedico);

            cboPaciente.DataSource = null;
            cboPaciente.Items.Clear();

            cboPaciente.DataSource = dtPaciente;
            cboPaciente.DisplayMember = "NombreCompleto";
            cboPaciente.ValueMember = "IdPaciente";
            cboPaciente.SelectedIndex = -1;
            cboPaciente.Text = "Paciente";
        }

        private void cboRoles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboRoles.SelectedValue == null || cboRoles.SelectedValue is DataRowView)
                return;

            string nombreRol = cboRoles.Text;

            cboMedico.Enabled = nombreRol == "Medico";
            cboPaciente.Enabled = nombreRol == "Paciente";

            cboMedico.SelectedIndex = -1;
            cboMedico.Text = "Medico";
            cboPaciente.SelectedIndex = -1;
            cboPaciente.Text = "Paciente";

            txtNombreUsuario.Clear();

            txtNombreUsuario.ReadOnly =
                nombreRol == "Medico" || nombreRol == "Paciente";
        }

        private void cboMedico_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMedico.SelectedIndex == -1 || cboMedico.SelectedValue is DataRowView)
                return;

            DataRowView fila = (DataRowView)cboMedico.SelectedItem;

            txtNombreUsuario.Text = fila["NombreUsuario"].ToString();
        }

        private void cboPaciente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPaciente.SelectedIndex == -1 || cboPaciente.SelectedValue is DataRowView)
                return;

            DataRowView fila = (DataRowView)cboPaciente.SelectedItem;

            txtNombreUsuario.Text = fila["NombreCompleto"].ToString();
        }
        public void Guardar()
        {
            try
            {
                // Validar rol
                if (cboRoles.SelectedValue == null || cboRoles.SelectedValue is DataRowView)
                {
                    MessageBox.Show("Selecciona un rol del listado primero.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Validar nombre de usuario
                if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text))
                {
                    MessageBox.Show("Debes ingresar o seleccionar un nombre de usuario.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Validar correo
                if (string.IsNullOrWhiteSpace(txtCorreoElectronico.Text))
                {
                    MessageBox.Show("Debes ingresar el correo electrónico.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Validar contraseña
                if (string.IsNullOrWhiteSpace(txtContrasena.Text))
                {
                    MessageBox.Show("Debes ingresar una contraseña.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string nombreRol = cboRoles.Text;

                int? idMedico = null;
                int? idPaciente = null;

                if (nombreRol == "Medico")
                {
                    if (cboMedico.SelectedValue == null || cboMedico.SelectedValue is DataRowView)
                    {
                        MessageBox.Show("Selecciona un médico del listado primero.",
                            "Aviso",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    idMedico = Convert.ToInt32(cboMedico.SelectedValue);
                }
                else if (nombreRol == "Paciente")
                {
                    if (cboPaciente.SelectedValue == null || cboPaciente.SelectedValue is DataRowView)
                    {
                        MessageBox.Show("Selecciona un paciente del listado primero.",
                            "Aviso",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    idPaciente = Convert.ToInt32(cboPaciente.SelectedValue);
                }

                EUsuario usuario = new EUsuario();

                usuario.NombreUsuario = txtNombreUsuario.Text.Trim();
                usuario.CorreoElectronico = txtCorreoElectronico.Text.Trim();
                usuario.IdRol = Convert.ToInt32(cboRoles.SelectedValue);
                usuario.IdMedico = idMedico;
                usuario.IdPaciente = idPaciente;

                DialogResult respuesta = MessageBox.Show(
                    "¿Está seguro de que desea registrar este usuario?",
                    "Confirmar registro",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (respuesta == DialogResult.Yes)
                {
                    usuarioBLL.InsertarUsuario(usuario, txtContrasena.Text);

                    MessageBox.Show("Usuario agregado correctamente.",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Guardar();
        }
        private void ListarUsuarios()
        {
            try
            {
                dgvUsuarios.DataSource = usuarioBLL.ListarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            ListarUsuarios();
        }
    }
}
