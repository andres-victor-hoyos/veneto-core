using System;
using System.Windows.Forms;

namespace VenetoDigital.UI.Mostrador
{
    public partial class frmMensajePendientes : Form
    {
        public frmMensajePendientes(string mensaje)
        {
            InitializeComponent();
            rtxtMensaje.Text = mensaje;
        }

        private void btnSi_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Yes;
        }

        private void btnNo_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.No;
        }
    }
}
