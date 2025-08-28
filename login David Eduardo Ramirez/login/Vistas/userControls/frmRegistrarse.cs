using Modelos.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vistas.userControls
{
    public partial class frmRegistrarse : UserControl
    {
        public frmRegistrarse()
        {
            InitializeComponent();
        }

        private void btnCrearCuenta_Click(object sender, EventArgs e)
        {


            Usuario user = new Usuario();
            user.Nombre = txtNombre.Text;
            user.Email = txtCorreo.Text;
            user.Clave = BCrypt.Net.BCrypt.HashPassword(txtClave.Text);
            user.RolId = Convert.ToInt32(cbxAsignarRol.SelectedValue);
            if (user.RegistrarUsuario() == true)
            {
                MessageBox.Show("Usuario Registrado :D" + user.Nombre);
            }
        }


        private void cargarRoles()
        {
            cbxAsignarRol.DataSource = null;
            cbxAsignarRol.DataSource = Usuario.cargharRoles();
            cbxAsignarRol.DisplayMember = "Nombre";
            cbxAsignarRol.ValueMember = "idroles";
        }

        private void frmRegistrarse_Load(object sender, EventArgs e)
        {
            cargarRoles();
        }
    }
}
