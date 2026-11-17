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
    public partial class FrmRegistrarPagos : Form
    {
        private HospitalBLL hospitalBLL = new HospitalBLL();
        private PacienteBLL pacienteBLL = new PacienteBLL();
        private PagosBLL pagosBLL = new PagosBLL();
        private MetodoPagoBLL metodoPagoBLL = new MetodoPagoBLL();
        
        public FrmRegistrarPagos()
        {
            InitializeComponent();
        }

        private void RegistrarPagos_Load(object sender, EventArgs e)
        {

            cboHospitales.DataSource = hospitalBLL.ObtenerHospitalesCombo();
            cboHospitales.DisplayMember = "Nombre";
            cboHospitales.ValueMember = "IdHospital";
            cboHospitales.SelectedIndex = -1;
            cboHospitales.Text = "Seleccione un Hospital";

            cboMetodoPago.DataSource = metodoPagoBLL.ConsultarMetodosPagos();
            cboMetodoPago.DisplayMember = "NombreMetodo";
            cboMetodoPago.ValueMember = "IdMetodoPago";
            cboMetodoPago.SelectedIndex = -1;
            cboMetodoPago.Text = "Metodo de pago";
        }

        private void cboHospitales_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboHospitales.SelectedValue == null || cboHospitales.SelectedValue is DataRowView)
                return;

            int idHospitalPaciente = Convert.ToInt32(cboHospitales.SelectedValue);

            DataTable dtPagos = pacienteBLL.ObtenerPacientesComboPorHospital(idHospitalPaciente);

            cboPaciente.DataSource = null;
            cboPaciente.Items.Clear();

            cboPaciente.DataSource = dtPagos;
            cboPaciente.DisplayMember = "NombreCompleto";
            cboPaciente.ValueMember = "IdPaciente";
            cboPaciente.SelectedIndex = -1;
            cboPaciente.Text = "Paciente";
        }
        public void TraerPagosPendientes(int idPaciente)
        {
            if (cboHospitales.SelectedValue == null ||
                cboHospitales.SelectedValue is DataRowView)
            {
                MessageBox.Show("Selecciona un Hospital del listado primero.",
                                "Aviso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (cboPaciente.SelectedValue == null ||
                cboPaciente.SelectedValue is DataRowView)
            {
                MessageBox.Show("Selecciona un Paciente del listado primero.",
                                "Aviso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            int PacienteID = Convert.ToInt32(cboPaciente.SelectedValue);

            // CONSULTAR PAGOS PENDIENTES
            DataTable dt = pagosBLL.HistorialPagosPendientesPaciente(PacienteID);

            // VALIDAR SI HAY RESULTADOS
            if (dt.Rows.Count == 0)
            {
                dgvHistorialPagosPendientes.DataSource = null;

                MessageBox.Show("El paciente no tiene tratamientos pendientes registrados.",
                                "Información",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return;
            }


            dgvHistorialPagosPendientes.DataSource = dt;

            // Nombres de columnas
            dgvHistorialPagosPendientes.Columns["Paciente"].HeaderText = "Nombre del paciente";
            dgvHistorialPagosPendientes.Columns["Descripcion"].HeaderText = "Tratamiento";
            dgvHistorialPagosPendientes.Columns["Costo"].HeaderText = "Costo total (₡)";
            dgvHistorialPagosPendientes.Columns["TotalPagado"].HeaderText = "Total pagado (₡)";
            dgvHistorialPagosPendientes.Columns["SaldoPendiente"].HeaderText = "Saldo pendiente (₡)";

            // Ajustar encabezados
            dgvHistorialPagosPendientes.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            // Llenar ancho
            dgvHistorialPagosPendientes.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvHistorialPagosPendientes.DefaultCellStyle.Font =
                new Font("Segoe UI", 8);
        }

        private void cboPaciente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPaciente.SelectedValue == null ||
        cboPaciente.SelectedValue is DataRowView)
            {
                return;
            }

            TraerPagosPendientes(0);
        }
    }
}
