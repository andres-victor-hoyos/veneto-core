using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.UI;
using VenetoDigital.EF;
using VenetoDigital.CrossCutting.Security;

namespace VenetoDigital.UI.Clientes
{
    public partial class frmNewTarjetas : Form
    {
        TarjetaDeCredito tarjetadeCredito;        
        Crypto cripto;

        public frmNewTarjetas(TarjetaDeCredito tTarjeta)
        {
            tarjetadeCredito = tTarjeta;
            InitializeComponent();
            RellenarCombos();
            cripto = new Crypto();
            CargarDatos();
        }

        public frmNewTarjetas()
        {
            tarjetadeCredito = new TarjetaDeCredito();
            InitializeComponent();
            RellenarCombos();
            cripto = new Crypto();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            tarjetadeCredito = null;
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {

            if (ValidarTXTs(txtCodigoSeguridad) || ValidarTXTs(txtNumero))
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                tarjetadeCredito = new TarjetaDeCredito();
                tarjetadeCredito.Banco = context.Banco.Where(o => o.Id == (Int32)(cmbBanco.SelectedValue)).FirstOrDefault();
                tarjetadeCredito.CodigoSeguridad = cripto.Encrypt(txtCodigoSeguridad.Text);
                tarjetadeCredito.EntidadFinanciera = context.EntidadFinanciera.Where(o => o.Id == (Int32)(cmbEntidadFinanciera.SelectedValue)).FirstOrDefault();
                tarjetadeCredito.Nota = txtNota.Text;
                tarjetadeCredito.Numero = cripto.Encrypt(txtNumero.Text);
                tarjetadeCredito.UltimaActualizacion = DateTime.Now;
                tarjetadeCredito.VencimientoDesde = dateDesde.Value;
                tarjetadeCredito.VencimientoHasta = dateHasta.Value;
                tarjetadeCredito.RegistracionAutorizada = true;
                context.Dispose();

                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }
            else
            {
                btnAceptar.Enabled = false;
            }
        }

        private void RellenarCombos()
        {            
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            cmbBanco.DataSource = context.Banco.ToList();
            cmbEntidadFinanciera.DataSource = context.EntidadFinanciera.ToList();
            context.Dispose();
        }

        public DialogResult ShowDialog(out TarjetaDeCredito result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = tarjetadeCredito;
            return dialogResult;
        }

        private bool ValidarTXTs(MaskedTextBox texbox)
        {
            bool bStatus = true;

            if (texbox.Name == "txtNumero")
            {

                if (txtNumero.Text == "    -    -    -" || txtNumero.Text.Length != 19 )
                {
                    errorProvider.SetError(txtNumero, "Ingresar Numero");
                    bStatus = false;
                }
                return bStatus;
            }
            return bStatus;
        }

        private bool ValidarTXTs(TextBox texbox)
        {
            bool bStatus = true;

            if (texbox.Name == "txtCodigoSeguridad")
            {

                if ( txtCodigoSeguridad.Text.Length < 3|| string.IsNullOrEmpty(txtCodigoSeguridad.Text))
                {
                    errorProvider.SetError(txtCodigoSeguridad, "Ingresar Codigo de Seguridad");
                    bStatus = false;
                }
                return bStatus;
            }
            return bStatus;
        }

        private void txtNumero_Validating(object sender, CancelEventArgs e)
        {
            if (ValidarTXTs(txtNumero))
            {
                errorProvider.Clear();
                btnAceptar.Enabled = true;
            }
            else
            {
                btnAceptar.Enabled = false;
            }
        }

        private void frmNewTarjetas_Load(object sender, EventArgs e)
        {             
            txtNumero.Focus();
        }

        private void CargarDatos()
        {
            txtNumero.Text = cripto.Decrypt(tarjetadeCredito.Numero);
            txtCodigoSeguridad.Text = cripto.Decrypt(tarjetadeCredito.CodigoSeguridad);
            txtNota.Text = tarjetadeCredito.Nota;
            cmbBanco.SelectedIndex = cmbBanco.FindString(tarjetadeCredito.Banco.Nombre); ;
            cmbEntidadFinanciera.SelectedIndex = cmbEntidadFinanciera.FindString(tarjetadeCredito.EntidadFinanciera.Nombre); ;
            dateDesde.Value = tarjetadeCredito.VencimientoDesde;
            dateHasta.Value = tarjetadeCredito.VencimientoHasta;

        }

        private void frmNewTarjetas_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    break;
            }
        }

        private void txtCodigoSeguridad_Validating(object sender, CancelEventArgs e)
        {
            if (ValidarTXTs(txtCodigoSeguridad))
            {
                errorProvider.Clear();
                btnAceptar.Enabled = true;
            }
            else
            {
                btnAceptar.Enabled = false;
            }
        }

    }
}
