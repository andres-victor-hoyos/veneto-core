using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;
using VenetoDigital.UI.ImpresionComandas;

namespace VenetoDigital.UI.Moviles
{
    public partial class frmMovimientos : Form
    {        
        Int32 Idmovil;
        public frmMovimientos(Int32 idMovil)
        {
            Idmovil= idMovil;
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtEmpresaaMovil_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    GuardarDatos();                    
                    break;

                case Keys.Escape:
                    this.Close();
                    break;
            }
        }

        private void GuardarDatos()
        {           
            if (tabMovimientos.SelectedTab.Name == "tabRM")
            {
                if (!Validar(txtEmpresaaMovil))
                    return;
            }
            else
            {
                if (!Validar(txtMovilaEmpresa))
                    return;
            }        

            frmAutorizar frmlogin = new UI.frmAutorizar();
            frmlogin.Text = "Ingregar Usuario Movimiento";
            Int32 idusuario;            
            string importeMovimiento;
            var context = new entidadesVenetoDigital(Conexion.GetConexion());           

            if (frmlogin.ShowDialog(out idusuario) != System.Windows.Forms.DialogResult.Cancel)
            {

                MovimientoCajaMovil mov = new MovimientoCajaMovil();
                mov.Fecha = DateTime.Now;
                mov.Concepto = context.Concepto.Where(o => o.Nombre == Concepto.MOVIMIENTO_EN_CAJA).FirstOrDefault();
                mov.Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == idusuario).FirstOrDefault();               
                mov.Movil = context.Persona.OfType<Movil>().Where(o => o.Id == Idmovil).FirstOrDefault();
                mov.Caja = context.Caja.Where(o => o.FechaCierre == null).FirstOrDefault();
                mov.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.Efectivo).FirstOrDefault();
                
                mov.Importe = tabMovimientos.SelectedTab.Name == "tabRM" ? -Convert.ToDecimal(txtEmpresaaMovil.Text):
                        Convert.ToDecimal(txtMovilaEmpresa.Text);
                importeMovimiento = mov.Importe.ToString("C2");
               
                context.MovimientoCaja.AddObject(mov);
                context.SaveChanges();


                if (MessageBox.Show("Desea generar el comprobante del Movimiento?", "Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                {                    
                    Print print = new Print();
                    print.PrintComprobantedeMovimiento(context.Persona.OfType<Movil>().Where(o => o.Id == Idmovil).FirstOrDefault(), importeMovimiento);
                }

                context.Dispose();
                this.Close();
            }
        }

        private void txtMovilaEmpresa_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    GuardarDatos();                    
                    break;

                case Keys.Escape:
                    this.Close();
                    break;
            }
        }

        public DialogResult ShowDialog(out Int32 result)
        {
            txtMovilaEmpresa.Focus();
            DialogResult dialogResult = base.ShowDialog();
            result = Idmovil;
            return dialogResult;
        }

        private void tabRM_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabMovimientos.SelectedTab.Name == "tabRM")
            {
                txtEmpresaaMovil.Focus();
            }
            else
            {
                txtMovilaEmpresa.Focus();
            }
        }

        private void frmMovimientos_Load(object sender, EventArgs e)
        {
            txtMovilaEmpresa.Focus();
        }

        private bool Validar(TextBox textBox)
        {
            bool bStatus = true;
            if (textBox.Text == "")
            {
                errorProvider.SetError(textBox, "Ingresar importe");
                bStatus = false;
            }
            return bStatus;
        }
    }
}
