using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VenetoDigital.UI.Pedidos
{
    public partial class frmCobroParcialFecha : Form
    {
        DateTime? fecha;
        public frmCobroParcialFecha()
        {
            InitializeComponent();
        }

        private void frmCobroParcialFecha_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    GuardarFecha();

                    break;

                case Keys.Escape:
                    fecha = null;
                    this.Close();
                    break;
            }
        }

        private void GuardarFecha()
        {
            fecha = dtFehaHoraCobro.Value;
            this.Close();
        }

        public DialogResult ShowDialog(out DateTime? result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = fecha;
            return dialogResult;
        }

        private void dtFehaHoraCobro_ValueChanged(object sender, EventArgs e)
        {
            lblMostrarFecha.Text = dtFehaHoraCobro.Value.ToString();
        }
    }
}
