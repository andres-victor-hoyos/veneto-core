using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;
using VenetoDigital.UI.Clientes;

namespace VenetoDigital.UI.Clientes
{
    public partial class frmNewTelefono : Form
    {
        Telefono tel = new Telefono();

        public frmNewTelefono()
        {           
            InitializeComponent();
        }

        public frmNewTelefono(Telefono telefono)
        {            
            InitializeComponent();
            CargarDatosTelefono(telefono);
        }

        private void CargarDatosTelefono(Telefono telefono)
        {           
            txtNumero.Text = telefono.Numero;
        }
       

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtNumero.Text == "")
            {                
                if (txtNumero.Text == "") ValidarTXTs(txtNumero);
            }
            else
            {   
                tel.Numero = txtNumero.Text;               
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }
        }

        public DialogResult ShowDialog(out Telefono result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = tel;
            return dialogResult;
        } 

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            tel = null;
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private bool ValidarTXTs(MaskedTextBox texbox)
        {
            bool bStatus = true;
            
            if (texbox.Name == "txtNumero")
            {
                
                if (txtNumero.Text == "")
                {
                    errorProv.SetError(txtNumero, "Ingresar Numero");
                    bStatus = false;
                }
                return bStatus;
            }
            return bStatus;
        }       

        private void txtNumero_Validating(object sender, CancelEventArgs e)
        {
            ValidarTXTs(txtNumero);
        }
       
    }
}
