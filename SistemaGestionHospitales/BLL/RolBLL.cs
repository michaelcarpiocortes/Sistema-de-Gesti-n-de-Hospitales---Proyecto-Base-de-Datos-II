using DAL;
using EDL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class RolBLL
    {
        private RolDAL rolDAL = new RolDAL();

        public List<ERol> ListarRoles()
        {
            return rolDAL.ListarRoles();
        }
        /*private RolBLL rolBLL = new RolBLL();

private void CargarRoles()
{
    cmbRol.DataSource = rolBLL.ListarRoles();

    cmbRol.DisplayMember = "NombreRol";
    cmbRol.ValueMember = "IdRol";

    cmbRol.SelectedIndex = -1;
}*/ //PARA EL CBO PARA ROLES

    }
}
