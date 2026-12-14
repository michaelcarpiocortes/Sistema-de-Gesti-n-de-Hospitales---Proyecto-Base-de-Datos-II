using BLL;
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
    public partial class FrmConsultarTratamientos : Form
    {
        private HospitalBLL hospitalBLL = new HospitalBLL();
        private PacienteBLL pacienteBLL = new PacienteBLL();
        private TratamientoBLL tratamientoBLL = new TratamientoBLL();
        public FrmConsultarTratamientos()
        {
            InitializeComponent();
        }

        private void FrmConsultarTratamientos_Load(object sender, EventArgs e)
        {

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


            int idHospitalPaciente = Convert.ToInt32(cboHospitales.SelectedValue);

            DataTable dtPaciente = pacienteBLL.ObtenerPacientesComboPorHospital(idHospitalPaciente);

            cboPaciente.DataSource = null;
            cboPaciente.Items.Clear();

            cboPaciente.DataSource = dtPaciente;
            cboPaciente.DisplayMember = "NombreCompleto";
            cboPaciente.ValueMember = "IdPaciente";
            cboPaciente.SelectedIndex = -1;
            cboPaciente.Text = "Paciente";
        }
        public void TraerTratamientosPorPaciente (int IdPaciente)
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
            int PacienteId = Convert.ToInt32(cboPaciente.SelectedValue);
            DataTable dt = tratamientoBLL.ConsultarTratamientosPaciente(PacienteId);
            if (dt.Rows.Count == 0)
            {
                dgvHistorialTratamientos.DataSource = null;

                MessageBox.Show("El paciente no tiene tratamientos registrados.",
                                "Información",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return;
            }
            int PacienteID = Convert.ToInt32(cboPaciente.SelectedValue);
          dgvHistorialTratamientos.DataSource =  tratamientoBLL.ConsultarTratamientosPaciente(PacienteID);
            dgvHistorialTratamientos.Columns["Fecha"].HeaderText = "Fecha de consulta";
            dgvHistorialTratamientos.Columns["Hora"].HeaderText = "Hora";
            dgvHistorialTratamientos.Columns["Diagnostico"].HeaderText = "Diagnóstico";
            dgvHistorialTratamientos.Columns["Descripcion"].HeaderText = "Tratamiento";
            dgvHistorialTratamientos.Columns["Costo"].HeaderText = "Costo (₡)";

            // Ocultar ID
            dgvHistorialTratamientos.Columns["IdCita"].Visible = false;
            dgvHistorialTratamientos.Columns["IdTratamiento"].Visible = false;

            // Ajustar encabezados
            dgvHistorialTratamientos.EnableHeadersVisualStyles = false;
            dgvHistorialTratamientos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(23, 54, 93);
            dgvHistorialTratamientos.ColumnHeadersDefaultCellStyle.Font =
            new Font("Segoe UI", 10, FontStyle.Bold);
            // Llenar ancho
            dgvHistorialTratamientos.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistorialTratamientos.DefaultCellStyle.Font =
            new Font("Segoe UI", 8);
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            TraerTratamientosPorPaciente(
         Convert.ToInt32(cboPaciente.SelectedValue));
           
        }
        public void limpiar()
        {
            cboHospitales.Text = "Seleccione un Hospital";
            cboPaciente.SelectedIndex = -1;
            dgvHistorialTratamientos.DataSource = null; 

        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
