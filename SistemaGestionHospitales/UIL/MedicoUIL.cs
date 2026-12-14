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
    public partial class FrmAgregarMedicos : Form
    {
        
        public EMedico eMedico;
        public MedicoBLL _MedicoBLL = new MedicoBLL();
        private HospitalBLL hospitalBLL = new HospitalBLL();
        public FrmAgregarMedicos()
        {
            InitializeComponent();
        }

        private void FrmAgregarMedicos_Load(object sender, EventArgs e)
        {
            cboHospitales.DataSource = hospitalBLL.ObtenerHospitalesCombo();
            cboHospitales.DisplayMember = "Nombre";
            cboHospitales.ValueMember = "IdHospital";
            cboHospitales.SelectedIndex = -1;
            cboHospitales.Text = "Seleccione un Hospital";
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
               
                
                if (eMedico == null)
                    eMedico = new EMedico();
                eMedico.IdHospital = Convert.ToInt32(cboHospitales.SelectedValue);
                eMedico.Nombre = txtNombre.Text.Trim();
                eMedico.Apellido1 = txtPrimerApellido.Text.Trim();
                eMedico.Apellido2 = txtSegundoApellido.Text.Trim();
                eMedico.CorreoElectronico = txtCorreoElectronico.Text.Trim();
                eMedico.Telefono = txtTelefono.Text.Trim();
                eMedico.Especialidad = txtEspecialidad.Text.Trim();
                DialogResult respuesta = MessageBox.Show(
               "¿Está seguro de que desea registrar este médico?",
                "Confirmar registro",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
                );

                if (respuesta == DialogResult.Yes)
                { 
                    _MedicoBLL.InsertarMedico(eMedico);
                MessageBox.Show("Medico Agredado ",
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

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Guardar();
         
        }
        public void limpiar()
        {
            cboHospitales.SelectedIndex = -1;
          
            txtNombre.Text = "";
            txtPrimerApellido.Text = "";
            txtSegundoApellido.Text = "";
            txtTelefono.Text = "";
            txtCorreoElectronico.Text = "";
            txtEspecialidad.Text = "";
            cboHospitales.SelectedIndex = -1;
            cboHospitales.Text = "Seleccione un Hospital";



        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiar();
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

        private void cboHospitales_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (cboHospitales.SelectedIndex != -1)
                    txtNombre.Focus();
            }
        }

        private void txtNombre_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (!string.IsNullOrWhiteSpace(txtNombre.Text))
                    txtPrimerApellido.Focus();
            }


        }

        private void txtPrimerApellido_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (!string.IsNullOrWhiteSpace(txtPrimerApellido.Text))
                    txtSegundoApellido.Focus();
            }

        }

        private void txtSegundoApellido_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (!string.IsNullOrWhiteSpace(txtSegundoApellido.Text))
                    txtEspecialidad.Focus();
            }

        }

        private void txtEspecialidad_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (!string.IsNullOrWhiteSpace(txtEspecialidad.Text))
                    txtTelefono.Focus();
            }
        }

        private void txtTelefono_KeyDown_1(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
                    txtCorreoElectronico.Focus();
            }
        }

        private void txtCorreoElectronico_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (!string.IsNullOrWhiteSpace(txtCorreoElectronico.Text))
                    btnRegistrar.Focus();
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
