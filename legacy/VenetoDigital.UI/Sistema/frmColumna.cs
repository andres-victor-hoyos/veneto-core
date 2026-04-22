using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;

namespace VenetoDigital.UI.ABMs_Grales
{
    public partial class frmColumna : Form
    {
        int[] cantidad = new int[2];
        public frmColumna()
        {           
            InitializeComponent();
        }

        public DialogResult ShowDialog(out int[] result)//DEVUELVO EL MOVIL
        {
            DialogResult dialogResult = base.ShowDialog();
            result = cantidad;
            return dialogResult;
        }

        private void frmDineroApertura_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    CargarDatos();                    
                    break;

                case Keys.Escape:
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    this.Close();
                    break;
            }
        }

        private void CargarDatos()
        {
            cantidad[0] = rb1.Checked ? 1 : 2;
            cantidad[1] = Convert.ToInt32(txtCantidad.Text);
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void frmCantidad_Load(object sender, EventArgs e)
        {
            txtCantidad.Focus();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }
    }
}
