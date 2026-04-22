using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VenetoDigital.UI.CajaChicaYGastos
{
    public partial class frmCambiarMontoInicial : Form
    {
        decimal importe;
        public frmCambiarMontoInicial()
        {
            InitializeComponent();
        }

        private void frmNuevaCaja_Load(object sender, EventArgs e)
        {
           // lblFechaApertura.Text = DateTime.Now.ToString();//@"hh\:mm");
        }

        public DialogResult ShowDialog(out decimal result)
        {           
            DialogResult dialogResult = base.ShowDialog();

            if (!decimal.TryParse(textBoxStandardDecimals1.Text, out importe))
                importe = 0;

            result = importe;
            return dialogResult;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBoxStandardDecimals1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    this.Close();
                    break;
            }
        }
    }
}
