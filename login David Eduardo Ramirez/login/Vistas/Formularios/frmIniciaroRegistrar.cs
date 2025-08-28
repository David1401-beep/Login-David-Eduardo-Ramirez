using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vistas.userControls;

namespace Vistas.Formularios
{
    public partial class frmIniciaroRegistrar : Form
    {
        public frmIniciaroRegistrar()
        {
            InitializeComponent();
        }

        frmRegistrarse registrarUsuario = new frmRegistrarse();
        frmIniciarSesion frmLoginUser = new frmIniciarSesion();


        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            pnlCentral.Controls.Clear();
            pnlCentral.Controls.Add(frmLoginUser);
        }

        private void btnRegistrarse_Click(object sender, EventArgs e)
        {
            pnlCentral.Controls.Clear();
          pnlCentral.Controls.Add(registrarUsuario);
        }

        private void frmIniciaroRegistrar_Load(object sender, EventArgs e)
        {
            pnlCentral.Controls.Clear();
            pnlCentral.Controls.Add(frmLoginUser);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
