using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;
using VenetoDigital.Busines;

namespace VenetoDigital.UI.CajaChicaYGastos
{
    public partial class frmNuevoIngreso : Form
    {       

        public frmNuevoIngreso()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void CargarDatos()
        {
            cmbTipoIngreso.DataSource = CajaBiz.GetTiposIngreso();    
        }
        

        private void btnAceptar_Click(object sender, EventArgs e)
        {  
            if (Validar())
            {
                int selectedTipoIngreso = Int32.Parse(cmbTipoIngreso.SelectedValue.ToString());
                Ingreso ingreso = new Ingreso();
                ingreso.Importe = Decimal.Parse(txtMonto.Text);
                ingreso.Fecha = DateTime.Now;
                ingreso.Nota = txtNota.Text;
                CajaBiz.AddIngreso(ingreso, Global.Usuario, selectedTipoIngreso);
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private void frmNuevoIngreso_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private bool Validar()
        {
            bool bStatus = true;
            if (txtMonto.Text == "")
            {
                errorProvider.SetError(txtMonto, "Ingresar importe");
                bStatus = false;
            }
            return bStatus;
        }      

        private void btnAgregarTipoIngreso_Click(object sender, EventArgs e)
        {
            string texto;            
            frmNuevoTexto frmNuevo = new frmNuevoTexto();
            if (frmNuevo.ShowDialog(out  texto) == System.Windows.Forms.DialogResult.OK)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                TipoIngreso tipo = new TipoIngreso();
                tipo.Nombre = texto;               
                context.TiposIngreso.AddObject(tipo);
                context.SaveChanges();
                context.Dispose();
                CargarDatos();
            }
        }
    }
}
