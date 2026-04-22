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
    public partial class frmNewDomicilio : Form
    {
        Domicilio domicilio;        

        public frmNewDomicilio()
        {            
            InitializeComponent();
            RellenarCombos();           
            CargarDatosClientes();
        }

        public frmNewDomicilio( Domicilio _domicilio)
        {
            domicilio = _domicilio;
            InitializeComponent();
            RellenarCombos();
            CargarDatosClientes();
        }

        private void CargarDatosClientes()
        {
            if (domicilio != null)
            {
                cmbBarrio.SelectedValue = domicilio.Barrio.Id;
                cmbCalles.SelectedValue = domicilio.Calle.Id;                
                txtPiso.Text = domicilio.Piso;
                cmbSubZona.SelectedValue = domicilio.SubZonaEntreCalles.Id;
                txtDepartamento.Text = domicilio.Departamento;
                txtNumero.Text = domicilio.Numero.ToString();
                txtTorre.Text = domicilio.Torre;
            }
            else
            {
                RellenarCombos();
            }
        }

        private void RellenarCombos()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            cmbBarrio.DataSource = context.Barrio.ToList();
            cmbCalles.DataSource = context.Calle.ToList();
            cmbSubZona.DataSource = context.SubZonaEntreCalles.ToList();            
            context.Dispose();
        }

        public DialogResult ShowDialog(out Domicilio result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = domicilio;
            return dialogResult;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (txtNumero.Text == "")
            {
                ValidarCampos(txtNumero);
            }
            else
            {                
                domicilio = new Domicilio();
                domicilio.Barrio =(Barrio)cmbBarrio.SelectedItem;
                domicilio.Calle = (Calle)cmbCalles.SelectedItem;
                domicilio.Departamento = txtDepartamento.Text;
                domicilio.Numero = txtNumero.Text;
                domicilio.Piso = txtPiso.Text;
                Int32 idSubzona = Convert.ToInt32(cmbSubZona.SelectedValue);
                domicilio.SubZonaEntreCalles = (SubZonaEntreCalles)cmbSubZona.SelectedItem;
                TipoDomicilio tipo = new TipoDomicilio();
                tipo.Id = 2;
                domicilio.TipoDomicilio = tipo;
                domicilio.Torre = txtTorre.Text;
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }

        }

        private bool ValidarCampos(TextBox texbox)
        {
            bool bStatus = true;

            if (texbox.Name == "txtNumero")
            {

                if (txtNumero.Text == "")
                {
                    errorProvider.SetError(txtNumero, "Ingresar Numero");
                    bStatus = false;
                }
                return bStatus;
            }

            return bStatus;
        }

        private void txtNumero_Validating(object sender, CancelEventArgs e)
        {
            ValidarCampos(txtNumero);
        }
    }
}
