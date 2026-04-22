using System;
using System.Windows.Forms;

namespace VenetoDigital.UI.CajaChicaYGastos
{
    public partial class frmMsgForm : Form
    {
        private readonly string[] _mensaje;
        public frmMsgForm(string[] mensaje)
        {
            InitializeComponent();
            _mensaje = mensaje;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmMsgForm_Load(object sender, EventArgs e)
        {

            foreach (string m in _mensaje)
            {
                rtxtMensaje.AppendText(m + "\n");
            }
        }
    }
}
