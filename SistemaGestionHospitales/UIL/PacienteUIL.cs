using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace UIL
{
    public partial class FrmAgregarPacientes : Form
    {
        public FrmAgregarPacientes()
        {
            InitializeComponent();
        }
        private void FrmAgregarPaciente_Load(object sender, EventArgs e)
        {
            if (btnRegistrar.Image != null)
            {
                btnRegistrar.Image = new Bitmap(
                    btnRegistrar.Image,
                    new Size(24, 24)
                );
            }

            btnRegistrar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }
    }
}
