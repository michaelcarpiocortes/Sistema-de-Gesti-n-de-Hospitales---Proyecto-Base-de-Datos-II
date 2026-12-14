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
    public partial class FrmConsultarCitas : Form
    {
        HospitalBLL hospitalBLL = new HospitalBLL();
        CitaBLL citaBLL = new CitaBLL();

        public FrmConsultarCitas()
        {
            InitializeComponent();

            cboHospitales.DataSource = hospitalBLL.ObtenerHospitalesCombo();
            cboHospitales.DisplayMember = "Nombre";
            cboHospitales.ValueMember = "IdHospital";
            cboHospitales.SelectedIndex = -1;
            cboHospitales.Text = "Seleccione un Hospital";
        }

        private void btnCargarCitas_Click(object sender, EventArgs e)
        {

            if (cboHospitales.SelectedValue == null || cboHospitales.SelectedValue is DataRowView)
            {
                MessageBox.Show("Selecciona un Hospital del listado primero.",
                                "Aviso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            int idHospital = Convert.ToInt32(cboHospitales.SelectedValue);
            dgvConsultarMisCitas.DataSource = citaBLL.ConsultarCitasPorHospital(idHospital);

            dgvConsultarMisCitas.Columns["IdCita"].Visible = false;
            dgvConsultarMisCitas.Columns["Fecha"].HeaderText = "Fecha de cita";
            dgvConsultarMisCitas.Columns["Hora"].HeaderText = "Hora";
            dgvConsultarMisCitas.Columns["Paciente"].HeaderText = "Paciente";
            dgvConsultarMisCitas.Columns["Medico"].HeaderText = "Médico";
            dgvConsultarMisCitas.Columns["Especialidad"].HeaderText = "Especialidad";
            dgvConsultarMisCitas.Columns["Diagnostico"].HeaderText = "Diagnóstico";
            dgvConsultarMisCitas.Columns["Diagnostico"].Width = 200;
            dgvConsultarMisCitas.Columns["Paciente"].Width = 280;


            dgvConsultarMisCitas.EnableHeadersVisualStyles = false;
            dgvConsultarMisCitas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(23, 56, 95);
            dgvConsultarMisCitas.ColumnHeadersDefaultCellStyle.Font =
            new Font("Segoe UI", 10, FontStyle.Bold);
            // Llenar ancho
            dgvConsultarMisCitas.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvConsultarMisCitas.DefaultCellStyle.Font =
            new Font("Segoe UI", 8);
            dgvConsultarMisCitas.ScrollBars = ScrollBars.Both;
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
