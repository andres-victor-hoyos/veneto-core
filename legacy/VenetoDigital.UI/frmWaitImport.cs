using System;
using System.Windows.Forms;

namespace VenetoDigital.UI
{
    public partial class frmWaitImport : Form
    {
        public frmWaitImport()
        {
            InitializeComponent();
        }

        private void frmWait_Load(object sender, EventArgs e)
        {
            progressBar1.Minimum = 0;
            progressBar1.Step = 1;
            progressBar1.Value = 0;
        }

        internal void PerformStep()
        {
            progressBar1.PerformStep();
        }

        internal void Maximo(int count)
        {
            progressBar1.Maximum = count;
        }

        internal void Mesaje()
        {
            label1.Text = "Guardando Datos...";
        }
    }
}
