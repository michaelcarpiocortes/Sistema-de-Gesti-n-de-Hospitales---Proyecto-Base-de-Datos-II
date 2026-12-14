using BLL;
using EDL;
using System;

using System.Data;
using System.Drawing;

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
        private int idUsuarioSeleccionado = 0;
        private bool cargandoDatos = false;
        public FrmGestionarUsuarios()
        {
           
            InitializeComponent();
            btnRegistrar.Enabled = true;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            btnVerUsuarios.Enabled = true;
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

            if (!cargandoDatos)
            {
                cboMedico.SelectedIndex = -1;
                cboMedico.Text = "Medico";

                cboPaciente.SelectedIndex = -1;
                cboPaciente.Text = "Paciente";

                txtNombreUsuario.Clear();
            }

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
            LimpiarCampos();
        }
        private void ListarUsuarios()
        {
            try
            {
                dgvUsuarios.DataSource = usuarioBLL.ListarUsuarios();
                ConfigurarDgvUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
        private void ConfigurarDgvUsuarios()
        {
            // Encabezados
            dgvUsuarios.Columns["IdUsuario"].HeaderText = "ID Usuario";
            dgvUsuarios.Columns["NombreUsuario"].HeaderText = "Nombre";
            dgvUsuarios.Columns["CorreoElectronico"].HeaderText = "Correo";
            dgvUsuarios.Columns["NombreRol"].HeaderText = "Rol";

            // Ocultar columnas
            dgvUsuarios.Columns["ContrasenaHash"].Visible = false;
            dgvUsuarios.Columns["IdMedico"].Visible = false;
            dgvUsuarios.Columns["IdPaciente"].Visible = false;
            dgvUsuarios.Columns["IdRol"].Visible = false;

            // Ajustar tamaños
            dgvUsuarios.Columns["IdUsuario"].Width = 85;
            dgvUsuarios.Columns["NombreUsuario"].Width = 180;
            dgvUsuarios.Columns["CorreoElectronico"].Width = 230;
            dgvUsuarios.Columns["NombreRol"].Width = 160;

            // Alinear el identificador
            dgvUsuarios.Columns["IdUsuario"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Ajustar encabezados
            dgvUsuarios.EnableHeadersVisualStyles = false;
            dgvUsuarios.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(23, 54, 93);
            dgvUsuarios.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;


            dgvUsuarios.ColumnHeadersDefaultCellStyle.Font =
               new Font("Segoe UI", 10, FontStyle.Bold);

            // Llenar ancho
            dgvUsuarios.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.DefaultCellStyle.Font =
                new Font("Segoe UI", 8);
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idUsuarioSeleccionado <= 0)
                {
                    MessageBox.Show("Seleccione un usuario primero.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                EUsuario usuario = new EUsuario();

                usuario.IdUsuario = idUsuarioSeleccionado;
                usuario.CorreoElectronico = txtCorreoElectronico.Text.Trim();

                int resultado = usuarioBLL.ActualizarUsuario(
                    usuario,
                    txtContrasena.Text
                );

                if (resultado > 0)
                {
                    MessageBox.Show("Usuario actualizado correctamente.",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LimpiarCampos();
                    ListarUsuarios();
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

        private void btnVerUsuarios_Click(object sender, EventArgs e)
        {
            ListarUsuarios();
            LimpiarCampos();
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
       

            btnRegistrar.Enabled = false;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
            btnVerUsuarios.Enabled = true;
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];

            cargandoDatos = true;

            try
            {
                idUsuarioSeleccionado = Convert.ToInt32(
                    fila.Cells["IdUsuario"].Value
                );

                txtNombreUsuario.Text =
                    fila.Cells["NombreUsuario"].Value.ToString();

                txtCorreoElectronico.Text =
                    fila.Cells["CorreoElectronico"].Value.ToString();

                cboRoles.SelectedValue =
                    Convert.ToInt32(fila.Cells["IdRol"].Value);
                cboRoles.Enabled = false;

                // Recuperar las asociaciones
                int? idMedico = fila.Cells["IdMedico"].Value == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(fila.Cells["IdMedico"].Value);

                int? idPaciente = fila.Cells["IdPaciente"].Value == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(fila.Cells["IdPaciente"].Value);

                // Seleccionar la asociación correspondiente
                if (idMedico.HasValue)
                    cboMedico.SelectedValue = idMedico.Value;

                if (idPaciente.HasValue)
                    cboPaciente.SelectedValue = idPaciente.Value;
                txtNombreUsuario.ReadOnly = true;
                cboRoles.Enabled = false;
                cboHospitales.Enabled = false;
                cboMedico.Enabled = false;
                cboPaciente.Enabled = false;
                cboHospitales.Enabled = false;
                txtContrasena.Clear();
            }
            finally
            {
                cargandoDatos = false;

            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idUsuarioSeleccionado <= 0)
                {
                    MessageBox.Show("Selecciona un usuario de la lista primero.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Está seguro de que desea eliminar este usuario?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (respuesta == DialogResult.Yes)
                {
                    usuarioBLL.EliminarUsuario(idUsuarioSeleccionado);

                    MessageBox.Show("Usuario eliminado correctamente.",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    idUsuarioSeleccionado = 0;

                    ListarUsuarios();
                    LimpiarCampos();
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
        private void LimpiarCampos()
        {
            btnRegistrar.Enabled = true;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            btnVerUsuarios.Enabled = true;
            idUsuarioSeleccionado = 0;

            txtNombreUsuario.Clear();
            txtCorreoElectronico.Clear();
            txtContrasena.Clear();

            txtNombreUsuario.ReadOnly = false;

            cboRoles.SelectedIndex = -1;
            cboRoles.Text = "Seleccione un rol";
            cboRoles.Enabled = true;

            cboHospitales.SelectedIndex = -1;
            cboHospitales.Text = "Seleccione un Hospital";
            cboHospitales.Enabled = true;

            cboMedico.SelectedIndex = -1;
            cboMedico.Text = "Medico";
            cboMedico.Enabled = false;

            cboPaciente.SelectedIndex = -1;
            cboPaciente.Text = "Paciente";
            cboPaciente.Enabled = false;
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
