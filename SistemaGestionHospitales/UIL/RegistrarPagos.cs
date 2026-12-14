using BLL;
using EDL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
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
        private EPagos EPagos = new EPagos();
        private int IdTratamientoSeleccionado = 0;
        private decimal SaldoPendienteSeleccionado = 0;
        private bool cargandoPacientes = false;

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

            cargandoPacientes = true;
            cboPaciente.DataSource = null;

            // Aquí ejecutás tu método que carga los pacientes del hospital

            if (cboHospitales.SelectedValue == null || cboHospitales.SelectedValue is DataRowView)
                return;

            int idHospitalPaciente = Convert.ToInt32(cboHospitales.SelectedValue);

            DataTable dtPagos = pacienteBLL.ObtenerPacientesComboPorHospital(idHospitalPaciente);

            cboPaciente.DataSource = null;
            cboPaciente.Items.Clear();

            cboPaciente.DataSource = dtPagos;

            cboPaciente.SelectedIndex = -1;
            cboPaciente.DisplayMember = "NombreCompleto";
            cboPaciente.ValueMember = "IdPaciente";
            cboPaciente.SelectedIndex = -1;
            cboPaciente.Text = "Paciente";

            cboPaciente.SelectedIndex = -1;

            cargandoPacientes = false;

            dgvHistorialPagos.DataSource = null;
        }
        public void TraerPagosPendientes(int idPaciente)
        {
            if (cboPaciente.SelectedIndex == -1)
            {
                dgvHistorialPagos.DataSource = null;
                return;
            }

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
                dgvHistorialPagos.DataSource = null;

                MessageBox.Show("El paciente no tiene tratamientos pendientes registrados.",
                                "Información",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return;
            }


            dgvHistorialPagos.DataSource = dt;

  ;
            // Nombres de columnas
         
            dgvHistorialPagos.Columns["IdTratamiento"].Visible = false;
            dgvHistorialPagos.Columns["Paciente"].HeaderText = "Nombre del paciente";
            dgvHistorialPagos.Columns["Descripcion"].HeaderText = "Tratamiento";
            dgvHistorialPagos.Columns["Costo"].HeaderText = "Costo total (₡)";
            dgvHistorialPagos.Columns["TotalPagado"].HeaderText = "Total pagado (₡)";
            dgvHistorialPagos.Columns["SaldoPendiente"].HeaderText = "Saldo pendiente (₡)";

            // Ajustar encabezados

            dgvHistorialPagos.EnableHeadersVisualStyles = false;
            dgvHistorialPagos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(23, 54, 93);
            dgvHistorialPagos.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            // Llenar ancho
            dgvHistorialPagos.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvHistorialPagos.DefaultCellStyle.Font =
                new Font("Segoe UI", 8);
        }

        private void cboPaciente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargandoPacientes)
                return;

            if (cboPaciente.SelectedIndex == -1 ||
                cboPaciente.SelectedValue == null ||
                cboPaciente.SelectedValue is DataRowView)
                return;

            TraerPagosPendientes(0);
        }

        private void dgvHistorialPagosPendientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            IdTratamientoSeleccionado = Convert.ToInt32(
                dgvHistorialPagos.Rows[e.RowIndex].Cells["IdTratamiento"].Value);

            SaldoPendienteSeleccionado = Convert.ToDecimal(
                dgvHistorialPagos.Rows[e.RowIndex].Cells["SaldoPendiente"].Value);
        }
        public void Guardar()
        {
            try
            {
                if (cboHospitales.SelectedValue == null || cboHospitales.SelectedValue is DataRowView)
                {
                    MessageBox.Show("Selecciona un Hospital del listado primero.",
                                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cboMetodoPago.SelectedValue == null || cboMetodoPago.SelectedValue is DataRowView)
                {
                    MessageBox.Show("Selecciona un Metodo de pago del listado primero.",
                                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cboPaciente.SelectedValue == null || cboPaciente.SelectedValue is DataRowView)
                {
                    MessageBox.Show("Selecciona un Paciente del listado primero.",
                                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (IdTratamientoSeleccionado <= 0)
                {
                    MessageBox.Show("Selecciona un tratamiento de la tabla primero.",
                                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (EPagos == null)
                    EPagos = new EPagos();

                EPagos.IdTratamiento = IdTratamientoSeleccionado;
                EPagos.Monto = Convert.ToDecimal(txtMonto.Text);
                EPagos.IdMetodoPago = Convert.ToInt32(cboMetodoPago.SelectedValue);

                DialogResult respuesta = MessageBox.Show(
                    "¿Está seguro de que desea registrar este pago?",
                    "Confirmar registro",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (respuesta == DialogResult.Yes)
                {
                    pagosBLL.RegistrarPago(EPagos, SaldoPendienteSeleccionado);

                    MessageBox.Show("Pago registrado correctamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            limpiar();
        }

        public void limpiar()
        {
            cboHospitales.Text = "Seleccione un Hospital";
            cboPaciente.SelectedIndex = -1;
            dgvHistorialPagos.DataSource = null;
            txtMonto.Text = "";
            cboMetodoPago.SelectedIndex = -1;
        }

        private void btnPagar_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiar();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
