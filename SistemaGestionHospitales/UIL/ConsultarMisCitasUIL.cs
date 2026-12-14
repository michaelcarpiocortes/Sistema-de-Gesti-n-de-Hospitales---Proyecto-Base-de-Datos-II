using BLL;
using EDL;
using SistemaGestionHospitales;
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
    public partial class FrmConsultarMisCitas : Form
    {
        CitaBLL citaBLL = new CitaBLL();
        public FrmConsultarMisCitas()
        {
            InitializeComponent();
        }

        private void ConsultarMisCitas_Load(object sender, EventArgs e)
        {
            EUsuario usuario = Sesion.UsuarioActual;
            DataTable dt = null;

            if (usuario.IdMedico.HasValue)
            {
                dt = citaBLL.ConsultarCitasPorMedico(usuario.IdMedico.Value);
            }
            else if (usuario.IdPaciente.HasValue)
            {
                dt = citaBLL.ConsultarCitasPorPaciente(usuario.IdPaciente.Value);
            }
            if (dt == null || dt.Rows.Count == 0)
            {
                dgvConsultarCitas.Visible = false;
                lblSinCitas.Visible = true;

                lblSinCitas.Text = "No tienes citas registradas.";

                return;
            }

            lblSinCitas.Visible = false;
            dgvConsultarCitas.Visible = true;

            dgvConsultarCitas.DataSource = dt;

            ConfigurarDgv();

        }
        private void ConfigurarDgv()
        {
            //agregar estas dos lienas a otors dgv
            dgvConsultarCitas.EnableHeadersVisualStyles = false;
            dgvConsultarCitas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(23, 54, 93);
            dgvConsultarCitas.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvConsultarCitas.DefaultCellStyle.Font =
                new Font("Segoe UI", 8);

            dgvConsultarCitas.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
