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
        public PacienteBLL _PacienteBLL=  new PacienteBLL();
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
                _PacienteBLL.InsertarPaciente(ePaciente);
                MessageBox.Show("Paciente Agredado ",
                    "Exito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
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
            //LLenas cboHospitales
            cboHospitales.DataSource = hospitalBLL.ObtenerHospitalesCombo();
            cboHospitales.DisplayMember = "Nombre";
            cboHospitales.ValueMember = "IdHospital";
            cboHospitales.SelectedIndex = -1;
            cboHospitales.Text = "Selecciones un Hospital";
    
            //Llenar cboGenero
            cboGenero.DataSource = _PacienteBLL.ObtenerGeneros();
            cboGenero.DisplayMember = "Genero";
            cboGenero.ValueMember = "Genero";
            cboGenero.SelectedIndex = -1;
            cboGenero.Text = "Seleccione un Genero";
        
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Guardar();
            
        }

        public void limpiar()
        {
            cboHospitales.SelectedIndex = -1;
            cboGenero.SelectedIndex = -1;
            txtNombre.Text = "";
            txtPrimerApellido.Text = "";
            txtSegundoApellido.Text = "";
            txtTelefono.Text = "";
            txtDireccion.Text = "";
            dtpFechaNacimiento.Value = DateTime.Today;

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
                txtNombre.Focus();
            }
        }

        private void txtNombre_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtPrimerApellido.Focus();
            }

        }

        private void txtPrimerApellido_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtSegundoApellido.Focus();
            }
        }

        private void txtSegundoApellido_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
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
                txtTelefono.Focus();
            }
        }

        private void txtTelefono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtDireccion.Focus();
            }
        }

        private void txtDireccion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!string.IsNullOrWhiteSpace(txtNombre.Text))
                    e.SuppressKeyPress = true;
                Guardar();
            }
        }

      
    }
    
}
