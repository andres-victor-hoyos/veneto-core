using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Entity;
using VenetoDigital.EF;
using VenetoDigital.Busines;

namespace VenetoDigital.UI.CajaChicaYGastos
{
    public partial class frmNuevoEgreso : Form
    {      
        
        public frmNuevoEgreso()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void CargarDatos()
        {
            cmbCategoria.DataSource = CajaBiz.GetCategoriasEgreso();
            cmbSubcategoria.DataSource = CajaBiz.GetSubCategoriasEgreso(Int32.Parse(cmbCategoria.SelectedValue.ToString()));
            cmbTipoGasto.DataSource = CajaBiz.GetTiposEgreso(Int32.Parse(cmbSubcategoria.SelectedValue.ToString()));            
        }

        //public DialogResult ShowDialog(out Egreso result)
        //{
        //    DialogResult dialogResult = base.ShowDialog();
        //    result = egreso;
        //    return dialogResult;
        //}

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (Validar())
            {
                int selectedTipoGasto = Int32.Parse(cmbTipoGasto.SelectedValue.ToString());
                Egreso egreso = new Egreso();
                egreso.Importe = - Decimal.Parse(txtMonto.Text);
                egreso.Fecha = DateTime.Now;
                egreso.Nota = txtNota.Text;
                CajaBiz.AddEgreso(egreso, Global.Usuario, selectedTipoGasto);
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }
        }

        private void frmNuevoEgreso_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    break;
            }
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

        private void txtMonto_Validating(object sender, CancelEventArgs e)
        {
            Validar();
        }

        private void btnAgregarTipoEgreso_Click(object sender, EventArgs e)
        {
            string texto;
            int selectedSubCategoriaId = Int32.Parse(cmbSubcategoria.SelectedValue.ToString());
            frmNuevoTexto frmNuevo = new frmNuevoTexto();
            if (frmNuevo.ShowDialog(out  texto) == System.Windows.Forms.DialogResult.OK)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                TipoEgreso tipo = new TipoEgreso();
                tipo.Nombre = texto;
                tipo.SubCategoriaEgreso = context.SubCategoriasEgreso.Select(t => t).Where(s => s.Id.Equals(selectedSubCategoriaId)).FirstOrDefault();
                context.TiposEgreso.AddObject(tipo);
                context.SaveChanges();
                context.Dispose();
                cmbTipoGasto.DataSource = CajaBiz.GetTiposEgreso(Int32.Parse(cmbSubcategoria.SelectedValue.ToString()));            
            }
        }

        private void btnAgregarSubCategoria_Click(object sender, EventArgs e)
        {
            string texto;
            int selectedCategoriaId = Int32.Parse(cmbCategoria.SelectedValue.ToString());
            frmNuevoTexto frmNuevo = new frmNuevoTexto();
            if (frmNuevo.ShowDialog(out  texto) == System.Windows.Forms.DialogResult.OK)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                SubCategoriaEgreso subCategoria = new SubCategoriaEgreso();
                subCategoria.Nombre = texto;
                subCategoria.CategoriaEgreso = context.CategoriasEgreso.Select(t => t).Where(s => s.Id.Equals(selectedCategoriaId)).FirstOrDefault();
                context.SubCategoriasEgreso.AddObject(subCategoria);
                context.SaveChanges();
                context.Dispose();
                cmbSubcategoria.DataSource = CajaBiz.GetSubCategoriasEgreso(Int32.Parse(cmbCategoria.SelectedValue.ToString()));
            }
        }

        private void btnAgregarCategoria_Click(object sender, EventArgs e)
        {
            string texto;            
            frmNuevoTexto frmNuevo = new frmNuevoTexto();
            if (frmNuevo.ShowDialog(out  texto) == System.Windows.Forms.DialogResult.OK)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                CategoriaEgreso categoria = new CategoriaEgreso();
                categoria.Nombre = texto;                
                context.CategoriasEgreso.AddObject(categoria);
                context.SaveChanges();
                context.Dispose();
                cmbCategoria.DataSource = CajaBiz.GetCategoriasEgreso();
            }
        }

        private void cmbCategoria_SelectedValueChanged(object sender, EventArgs e)
        {
            cmbSubcategoria.DataSource = CajaBiz.GetSubCategoriasEgreso(Int32.Parse(cmbCategoria.SelectedValue.ToString()));
            //cmbTipoGasto.DataSource = logica.GetTiposEgreso(Int32.Parse(cmbSubcategoria.SelectedValue.ToString()));            
        }

        private void cmbSubcategoria_SelectedValueChanged(object sender, EventArgs e)
        {
            cmbTipoGasto.DataSource = CajaBiz.GetTiposEgreso(Int32.Parse(cmbSubcategoria.SelectedValue.ToString()));            
        }
    }
}
