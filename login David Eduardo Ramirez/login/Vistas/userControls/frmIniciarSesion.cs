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
using Vistas.Formularios;

namespace Vistas.userControls
{
    public partial class frmIniciarSesion : UserControl
    {
        public frmIniciarSesion()
        {
            InitializeComponent();
        }

        private void frmIniciarSesion_Load(object sender, EventArgs e)
        {

        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            if (!(string.IsNullOrEmpty(txtCorreo.Text) || string.IsNullOrEmpty(txtContraseña.Text)))
            {
                string clave = txtContraseña.Text;
                string correo = txtCorreo.Text;
                Usuario usuario = new Usuario();

                if (usuario.VerificarLogin(correo, clave))
                {
                    MessageBox.Show("Inicio de Sesion exitoso");
                     frmDashboard dashboard = new frmDashboard();
                    dashboard.Show();
                    Form parentform = this.FindForm();
                    if (parentform != null)
                    {

                        parentform.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Datos incorrector :c");
                    }

                }
                else
                {
                    MessageBox.Show("Porfa llena los campos requeridos :D");
                }
            }
        }
    }
}
