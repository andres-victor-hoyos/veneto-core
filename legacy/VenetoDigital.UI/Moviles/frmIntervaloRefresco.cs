using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Moviles
{
    public partial class frmIntervaloRefresco : Form
    {
        int intervalo;
        public frmIntervaloRefresco()
        {
            InitializeComponent();
        }

        public DialogResult ShowDialog(out int result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = intervalo;
            return dialogResult;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            CargarDatos();
            
        }

        private void CargarDatos()
        {
            if (!string.IsNullOrWhiteSpace(txtIntervalo.Text) 
                && !string.IsNullOrEmpty(txtIntervalo.Text) 
                && txtIntervalo.Text != "0")
            {
                intervalo = Convert.ToInt32(txtIntervalo.Text);
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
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

        private void frmDineroApertura_Load(object sender, EventArgs e)
        {
            txtIntervalo.Text = Properties.Settings.Default.IntervaloRefresco.ToString();
            txtIntervalo.Focus();
        }

        private void txtIntervalo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar))
                e.Handled = true;
        }
    }
}
