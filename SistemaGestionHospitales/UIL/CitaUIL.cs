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
    public partial class FrmAgregarCita : Form
    {
        private HospitalBLL hospitalBLL = new HospitalBLL();
        private PacienteBLL pacienteBLL = new PacienteBLL();
        private MedicoBLL medicoBLL = new MedicoBLL();
        private ECita eCita = new ECita();
        private CitaBLL citaBLL = new CitaBLL();
        public FrmAgregarCita()
        {
            InitializeComponent();
        }

        private void FrmAgregarCita_Load(object sender, EventArgs e)
        {
            dtpFecha.MinDate = DateTime.Today;
            cboHospitales.DataSource = hospitalBLL.ObtenerHospitalesCombo();
            cboHospitales.DisplayMember = "Nombre";
            cboHospitales.ValueMember = "IdHospital";
            cboHospitales.SelectedIndex = -1;
            cboHospitales.Text = "Seleccione un Hospital";
            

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
            cboMedico.DisplayMember = "NombreCompleto";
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
                
                if (cboPaciente.SelectedValue == null || cboPaciente.SelectedValue is DataRowView)
                {
                    MessageBox.Show("Selecciona un Paciente del listado primero.",
                                    "Aviso",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }
        
                if (cboMedico.SelectedValue == null || cboMedico.SelectedValue is DataRowView)
                {
                    MessageBox.Show("Selecciona un Medico del listado primero.",
                                    "Aviso",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }
                if (cboHora.SelectedValue == null || cboHora.SelectedValue is DataRowView)
                {
                    MessageBox.Show("Selecciona una Hora del listado primero.",
                                    "Aviso",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }


                if (eCita == null)
                    eCita = new ECita();
                eCita.IdHospital = Convert.ToInt32(cboHospitales.SelectedValue);
                eCita.IdMedico = Convert.ToInt32(cboMedico.SelectedValue);
                eCita.IdPaciente = Convert.ToInt32(cboPaciente.SelectedValue);
                eCita.FechaCita = dtpFecha.Value;
                eCita.HoraCita = TimeSpan.Parse(cboHora.SelectedValue.ToString());
                eCita.Diagnostico = txtDiagnostico.Text.Trim();
                
                DialogResult respuesta = MessageBox.Show(
               "¿Está seguro de que desea registrar esta cita?",
                "Confirmar registro",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
                );

                if (respuesta == DialogResult.Yes)
                {
                    citaBLL.InsertarCita(eCita);
                    MessageBox.Show("Cita Agredada ",
                        "Exito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
            }
            limpiar();

        }
        public void limpiar()
        {
            cboHospitales.SelectedIndex = -1;
            cboMedico.SelectedIndex = -1;
            cboPaciente.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Today;
            cboHora.SelectedIndex = -1;
            txtDiagnostico.Text = "";
            cboHospitales.SelectedIndex = -1;
            cboHospitales.Text = "Seleccione un Hospital";


        }

  
      
        private void CargarHorasDisponibles()
        {
            DateTime fecha = dtpFecha.Value.Date;

            cboHora.DataSource = null;
            cboHora.Items.Clear();
            cboHora.Text = "Seleccione una hora";

            if (cboMedico.SelectedValue == null ||
                cboMedico.SelectedValue is DataRowView)
            {
                return;
            }

            if (fecha.DayOfWeek == DayOfWeek.Saturday ||
                fecha.DayOfWeek == DayOfWeek.Sunday)
            {
                cboHora.Text = "Doctor no disponible";
                return;
            }

            int idMedico = Convert.ToInt32(cboMedico.SelectedValue);

            DataTable dt = citaBLL.ObtenerHorasDisponibles(idMedico, fecha);

            cboHora.DataSource = dt;
            cboHora.DisplayMember = "Hora";
            cboHora.ValueMember = "Hora";
            cboHora.SelectedIndex = -1;

            cboHora.Text = dt.Rows.Count > 0
                ? "Seleccione una hora"
                : "No hay horarios disponibles";
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        private void cboMedico_SelectedIndexChanged(object sender, EventArgs e)
        {
          if (cboMedico.SelectedValue == null ||
        cboMedico.SelectedValue is DataRowView)
    {
        return;
    }

    CargarHorasDisponibles();
        }

   

        private void cboHospitales_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cboMedico.Focus();
            }

        }

        private void cboMedico_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cboPaciente.Focus();
            }
        }

        private void cboPaciente_KeyDown_1(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                dtpFecha.Focus();
            }

        }

        private void dtpFecha_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cboHora.Focus();
            }
        }

        private void cboHora_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtDiagnostico.Focus();
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dtpFecha_ValueChanged_1(object sender, EventArgs e)
        {

            if (dtpFecha.Value.Date < DateTime.Today)
            {
                MessageBox.Show(
                    "No puede seleccionar una fecha anterior al día de hoy.",
                    "Fecha inválida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                dtpFecha.Value = DateTime.Today;
                return;
            }

            CargarHorasDisponibles();

        }
    }

}
