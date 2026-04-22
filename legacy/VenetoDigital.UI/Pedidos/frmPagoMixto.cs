using System;
using System.Windows.Forms;

namespace VenetoDigital.UI.Pedidos
{
    public partial class frmPagoMixto : Form
    {
        decimal importeTotal;
        public decimal efectivo
        {
            get
            {
                decimal.TryParse(txtEfectivo.Text, out decimal valor);
                return valor;
            }

        }

        public decimal pagoOnline
        {
            get
            {
                decimal.TryParse(txtTC.Text, out decimal valor);
                return valor;
            }

        }


        public decimal vaucher
        {
            get
            {
                decimal.TryParse(txtVaucher.Text, out decimal valor);
                return valor;
            }

        }

        public decimal Subtotal
        {
            get
            {
                return efectivo + pagoOnline + vaucher;
            }

        }


        public frmPagoMixto(decimal _importe)
        {
            InitializeComponent();
            importeTotal = _importe;
            txtEfectivo.Text = importeTotal.ToString();
        }



        private void btnAceptar_Click(object sender, EventArgs e)
        {
            GuardarDatos();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            AccionCancelar();
        }

        private void frmCobroParcial_Load(object sender, EventArgs e)
        {
            txtEfectivo.Focus();
        }


        private void GuardarDatos()
        {
            if (Validar())
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private bool Validar()
        {
            errorProvider.Clear();

            if ((efectivo + pagoOnline + vaucher) != importeTotal)
            {
                errorProvider.SetError(btnAceptar, "Revisar Montos");
                return false;
            }

            if (efectivo < 0)
            {
                errorProvider.SetError(txtEfectivo, "No permite negativos");
                return false;
            }

            if (pagoOnline < 0)
            {
                errorProvider.SetError(txtTC, "No permite negativos");
                return false;
            }

            if (vaucher < 0)
            {
                errorProvider.SetError(txtVaucher, "No permite negativos");
                return false;
            }

            return true;
        }

        private void frmCobroParcial_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    AccionCancelar();
                    break;
            }
        }

        private void AccionCancelar()
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtEfectivo_Leave(object sender, EventArgs e)
        { 
            txtEfectivo.Text = (importeTotal - (pagoOnline + vaucher)).ToString();
            Validar();
        }

        private void txtVaucher_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txtTC.Focus();    
            }
        }

        private void txtTC_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnAceptar.Focus();
            }
        }
    }
}
