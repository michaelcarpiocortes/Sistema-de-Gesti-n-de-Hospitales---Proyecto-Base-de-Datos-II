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
    public partial class FrmAgregarPacientes : Form
    {
        public EPaciente ePaciente;
        public PacienteBLL _PacienteBLL = new PacienteBLL();
        private HospitalBLL hospitalBLL = new HospitalBLL();

        public FrmAgregarPacientes()

        {
            InitializeComponent();
        }
        public void Guardar()
        {
            try
            {

                if (cboHospitales.SelectedValue == null || cboHospitales.SelectedValue is DataRowView)
                {
                    MessageBox.Show("Selecciona un Hospital del listado primero.",
                                    "Aviso",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }
                if (cboGenero.SelectedValue == null || cboGenero.SelectedValue is DataRowView)
                {
                    MessageBox.Show("Selecciona un Genero del listado primero.",
                                       "Aviso",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Warning);
                    return;
                }
                if (ePaciente == null)
                    ePaciente = new EPaciente();
                ePaciente.IdHospital = Convert.ToInt32(cboHospitales.SelectedValue);
                ePaciente.Nombre = txtNombre.Text.Trim();
                ePaciente.Apellido1 = txtPrimerApellido.Text.Trim();
                ePaciente.Apellido2 = txtSegundoApellido.Text.Trim();
                ePaciente.FechaNacimiento = dtpFechaNacimiento.Value;
                ePaciente.Genero = Convert.ToString(cboGenero.SelectedValue);
                ePaciente.Telefono = txtTelefono.Text.Trim();
                ePaciente.Direccion = txtDireccion.Text.Trim();
                if (dtpFechaNacimiento.Value.Date > DateTime.Today)
                {
                    MessageBox.Show(
                        "La fecha de nacimiento no puede ser mayor a la fecha actual.",
                        "Fecha inválida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    dtpFechaNacimiento.Focus();
                    return;
                }
                DialogResult respuesta = MessageBox.Show(
                 "¿Está seguro de que desea registrar este paciente?",
                "Confirmar registro",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
                );

                if (respuesta == DialogResult.Yes)
                {
                    _PacienteBLL.InsertarPaciente(ePaciente);
                    MessageBox.Show("Paciente Agredado ",
                        "Exito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                limpiar();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
            }
        }



        private void FrmAgregarPacientes_Load(object sender, EventArgs e)
        {
            dtpFechaNacimiento.MaxDate = DateTime.Today;
            //LLenas cboHospitales
            cboHospitales.DataSource = hospitalBLL.ObtenerHospitalesCombo();
            cboHospitales.DisplayMember = "Nombre";
            cboHospitales.ValueMember = "IdHospital";
            cboHospitales.SelectedIndex = -1;
            cboHospitales.Text = "Seleccione un Hospital";

            //Llenar cboGenero
            cboGenero.DataSource = _PacienteBLL.ObtenerGeneros();
            cboGenero.DisplayMember = "Genero";
            cboGenero.ValueMember = "Genero";
            cboGenero.SelectedIndex = -1;
            cboGenero.Text = "Seleccione un Genero";

            dtpFechaNacimiento.MaxDate = DateTime.Today;

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Guardar();


        }

        public void limpiar()
        {

            cboGenero.SelectedIndex = -1;
            txtNombre.Text = "";
            txtPrimerApellido.Text = "";
            txtSegundoApellido.Text = "";
            txtTelefono.Text = "";
            txtDireccion.Text = "";
            dtpFechaNacimiento.Value = DateTime.Today;
            cboHospitales.SelectedIndex = -1;
            cboHospitales.Text = "Seleccione un Hospital";

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiar();
        }

        private void cboHospitales_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (cboHospitales.SelectedIndex != -1)
                    txtNombre.Focus();
            }
        }

        private void txtNombre_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (!string.IsNullOrWhiteSpace(txtNombre.Text))
                    txtPrimerApellido.Focus();
            }
        }

        private void txtPrimerApellido_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (!string.IsNullOrWhiteSpace(txtPrimerApellido.Text))
                    txtSegundoApellido.Focus();
            }
        }

        private void txtSegundoApellido_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (!string.IsNullOrWhiteSpace(txtSegundoApellido.Text))
                    dtpFechaNacimiento.Focus();
            }
        }

        private void dtpFechaNacimiento_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                cboGenero.Focus();
            }
        }

        private void cboGenero_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (cboGenero.SelectedIndex != -1)
                    txtTelefono.Focus();
            }
        }

        private void txtTelefono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
                    txtDireccion.Focus();
            }
        }

        private void txtDireccion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (!string.IsNullOrWhiteSpace(txtDireccion.Text))
                    btnRegistrar.Focus();
            }
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
            !char.IsControl(e.KeyChar) &&
            e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    
    }
    
}
