using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;


namespace VenetoDigital.UI.Mostrador
{
    public partial class frmBono : Form
    {
        Bono _bono;
        decimal Total;
        BonoBiz bonoBiz;
        public frmBono(Bono bono, decimal _total)
        {
            _bono = bono;
            Total = _total;
            InitializeComponent();
            bonoBiz = new BonoBiz();
        }

        public DialogResult ShowDialog(out Bono result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = _bono;
            return dialogResult;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            AccionAceptar();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Cancelar();
        }

        private void frmBono_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {

                case Keys.Escape:
                    Cancelar();
                    break;
            }
        }

        private void Cancelar()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private void frmBono_Load(object sender, EventArgs e)
        {
            cbbEmisor.DataSource = bonoBiz.GetEmisores();

            if (_bono != null)
            {
                cbbEmisor.SelectedValue = _bono.Emisor;
                txtApellido.Text = _bono.Apellido;
                txtEmail.Text = _bono.Email;
                txtImporte.Text = _bono.Importe.ToString();
                txtLegajo.Text = _bono.Legajo;
                txtNombre.Text = _bono.Nombre;
                txtTotal.Text = Total.ToString();
            }
        }

        private bool Validar()
        {
            bool bStatus = true;

            if (string.IsNullOrEmpty(txtLegajo.Text))
            {
                lblAdvertencias.Text = "Ingresar Legajo";
                txtLegajo.Focus();
                bStatus = false;
            }

            if (string.IsNullOrEmpty(txtNombre.Text))
            {
                lblAdvertencias.Text = "Ingresar Nombre";
                txtNombre.Focus();
                bStatus = false;
            }

            if (string.IsNullOrEmpty(txtApellido.Text))
            {
                lblAdvertencias.Text = "Ingresar Apellido";
                txtApellido.Focus();
                bStatus = false;
            } 
           

            if (string.IsNullOrEmpty(txtImporte.Text))
            {
                lblAdvertencias.Text = "Ingresar Pago";
                txtImporte.Focus();
                bStatus = false;
            }

            if (!string.IsNullOrEmpty(txtEmail.Text))
            {
                System.Text.RegularExpressions.Regex reg = new System.Text.RegularExpressions.Regex("^[^@]+@([-\\w]+\\.)+[A-Za-z]{2,4}$");
                if (!reg.IsMatch(txtEmail.Text))
                {
                    lblAdvertencias.Text = "Ingresar email válido";
                    txtEmail.Focus();
                    bStatus = false;
                }
            }

            lblAdvertencias.Visible = !bStatus;
            return bStatus;
        }

        private void cbbEmisor_SelectedValueChanged(object sender, EventArgs e)
        {
            ComboBox cmb = (ComboBox)sender;
            int selectedIndex = cmb.SelectedIndex;
            int selectedValue = (int)cmb.SelectedValue;
            short des = bonoBiz.GetEmisorDescuentoById(selectedValue);
            if (des > 0)
            {
                lblDescuento.Text = "Descuento del " + des + " %";
                txtTotal.Text = (Total - (Total * des / 100)).ToString();
                txtImporte.Text = (Total - (Total * des / 100)).ToString();
            }
            else
            {
                lblDescuento.Text = string.Empty;
                txtTotal.Text = Total.ToString();
                txtImporte.Text = Total.ToString();
            }
        }

        private void txtImporte_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    AccionAceptar();
                    break;
            }
        }

        private void AccionAceptar()
        {
            if (Validar())
            {
                _bono = new Bono();
                _bono.Apellido = txtApellido.Text;
                _bono.Nombre = txtNombre.Text;
                _bono.Legajo = txtLegajo.Text;
                _bono.Email = txtEmail.Text;
                _bono.Emisor = ((BonoEmisor)cbbEmisor.SelectedItem).Id;

                decimal totalModificado = 0;
                if (decimal.TryParse(txtTotal.Text, out totalModificado))
                {
                    _bono.TotalModificado = totalModificado;
                }
                else
                {
                    lblAdvertencias.Text = "Importe total inválido.";
                }

                decimal importe = 0;
                if (decimal.TryParse(txtImporte.Text, out importe))
                {
                    _bono.Importe = importe;
                }
                else
                {
                    lblAdvertencias.Text = "Ingresar importe válido";
                }

                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }
        }
    }
}
