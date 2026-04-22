using System;
using System.Collections.Generic;
using System.Windows.Forms;

using VenetoDigital.EF;
using System.Linq;
using System.Data;

namespace VenetoDigital.UI
{
    public partial class ABMSubFamilias : VenetoDigital.UI.ABMBase
    {
        private enum SubEstado { Agregar, Editar, Eliminar }
        private SubEstado subEstado;
        private List<SubFamilia> listadoCompleto = new List<SubFamilia>();
        private List<SubFamilia> listadoBusqueda = null;      
        private DataTable tablaImpresion = new DataTable();

        public ABMSubFamilias()
        {
            InitializeComponent();
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            cmbFamilias.DataSource = context.Familia.ToList();
            context.Dispose();
            cmbFamilias.ValueMember = "Id";
            cmbFamilias.DisplayMember = "Nombre";
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(ABMSubFamilias_KeyDown);
            tablaImpresion.Columns.Add(new DataColumn("Id", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Nombre", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Familia", Type.GetType("System.String")));
        }

        public void OcultarColumnas()
        {
            dtgListado.Columns["Id"].Visible = false;
            dtgListado.Columns["FechaBaja"].Visible = false;
        }

        private void ListarAll()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            listadoCompleto = context.SubFamilia.Include("Familia").OrderBy(o => o.Familia.Nombre).ToList();
            dtgListado.DataSource = listadoCompleto;
            OcultarColumnas();           
            context.Dispose();
        }

        private void Accion_Agregar()
        {
            subEstado = SubEstado.Agregar;
            base.EstablecerEstado(Estado.Edicion);
            msktxtNombre.Focus();
        }

        private void Accion_Editar()
        {
            subEstado = SubEstado.Editar;
            msktxtNombre.Text = dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString().Trim();
            EstablecerEstado(Estado.Edicion);
            msktxtNombre.Focus();
        }

        private void Accion_Eliminar()
        {
            if (MessageBox.Show("Esta seguro que desea eliminar la SUbfamilia " + dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString().Trim() + " ", "Atencion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                SubFamilia obj = context.SubFamilia.Where(s => s.Id == ID).FirstOrDefault();
                context.DeleteObject(obj);
                context.SaveChanges();
                context.Dispose();
            }

            ListarAll();
            txtTextoBusqueda.Focus();
        }

        private void Accion_Aceptar()
        {
            bool existe = false;
            switch (subEstado)
            {
                case SubEstado.Agregar:
                    {
                        existe = listadoCompleto.Any<SubFamilia>(c => c.Nombre == msktxtNombre.Text.Trim());
                        if (existe)
                        {
                            MessageBox.Show("No se puede agregar. Ya existe una familia con dicho nombre.");
                            msktxtNombre.Text = "";
                        }
                        else
                        {
                            if (cmbFamilias.SelectedValue == null)
                            {
                                MessageBox.Show("No existe familia creada", "No existe Familia");
                                msktxtNombre.Text = "";
                                return;
                            }
                            var context = new entidadesVenetoDigital(Conexion.GetConexion());
                            SubFamilia newentidad = new SubFamilia(msktxtNombre.Text, null, context.Familia.Where(f => f.Id == (int)(cmbFamilias.SelectedValue)).FirstOrDefault());
                            context.SubFamilia.AddObject(newentidad);
                            context.SaveChanges();
                            context.Dispose();
                            msktxtNombre.Text = "";
                            ListarAll();
                        }
                        break;
                    }
                case SubEstado.Editar:
                    {
                        var context = new entidadesVenetoDigital(Conexion.GetConexion());
                        int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                        SubFamilia entidadSeleccionada = context.SubFamilia.Where(s => s.Id == ID).FirstOrDefault();
                        entidadSeleccionada.Nombre = msktxtNombre.Text;
                        entidadSeleccionada.Familia = context.Familia.Where(f => f.Id == (Int32)(cmbFamilias.SelectedValue)).FirstOrDefault();
                        context.SaveChanges();
                        context.Dispose();
                        msktxtNombre.Text = "";
                        ListarAll();

                        break;
                    }
            }
            EstablecerEstado(Estado.Informacion);
        }

        private void Accion_Cancelar()
        {
            msktxtNombre.Text = "";
            EstablecerEstado(Estado.Informacion);
        }

        private void Accion_Buscar()
        {
            string textoBusqueda = txtTextoBusqueda.Text;
            Int32 Num;

            if (textoBusqueda != "")
            {
                dtgListado.DataSource = null;

                if (Int32.TryParse(textoBusqueda, out Num))
                {
                    var context = new entidadesVenetoDigital(Conexion.GetConexion());
                    listadoBusqueda = context.SubFamilia.Include("Familia").Where(b => b.Id == Num).OrderBy(o => o.Familia.Nombre).ToList();
                    context.Dispose();
                    dtgListado.DataSource = listadoBusqueda;
                   
                }
                else
                {
                    var context = new entidadesVenetoDigital(Conexion.GetConexion());
                    listadoBusqueda = context.SubFamilia.Include("Familia").Where(b => b.Nombre.Contains(textoBusqueda)).OrderBy(o => o.Familia.Nombre).ToList();
                    dtgListado.DataSource = listadoBusqueda;
                   
                }
                OcultarColumnas();
            }


            txtTextoBusqueda.Focus();
            OcultarColumnas();
        }

        private void txtTextoBusqueda_DoOnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { Accion_Buscar(); }
            else
                dtgListado_DoOnKeyDown(e);
        }

        private void dtgListado_DoOnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2) { Accion_Agregar(); }
            else
                if (e.KeyCode == Keys.F4) { Accion_Editar(); }
            else
                    if (e.KeyCode == Keys.F6) { Accion_Eliminar(); }
        }

        private void msktxtNombre_DoOnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { Accion_Aceptar(); }
        }

        private void Accion_Imprimir()
        {
            Cursor.Current = Cursors.WaitCursor;
            //foreach (SubFamilia item in (esListadoCompleto ? listadoCompleto : listadoBusqueda))
            //{
            //    DataRow dr = tablaImpresion.NewRow();
            //    dr["Id"] = 1;
            //    dr["Nombre"] = item.Nombre;
            //    dr["Familia"] = item.Familia.Nombre;
            //    tablaImpresion.Rows.Add(dr);
            //}
            //SimpleReportViewer viewer = new SimpleReportViewer();
            //viewer.dataSource = tablaImpresion;
            //VenetoDigital.UI.Reportes.RptSubFamilias rpt = new Reportes.RptSubFamilias();
            //viewer.ShowReport(rpt);
            Cursor.Current = Cursors.Default;

        }

        private void ABMSubFamilias_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F2:
                    Accion_Agregar();
                    break;
                case Keys.F4:
                    Accion_Editar();
                    break;
                case Keys.F6:
                    Accion_Eliminar();
                    break;
                case Keys.Escape:
                    Accion_Cancelar();
                    break;
            }
        }

        protected override void botonBarraAgregar_Click(object sender, EventArgs e) { Accion_Agregar(); }

        protected override void botonBarraImprimir_Click(object sender, EventArgs e) { Accion_Imprimir(); }

        protected override void botonBarraEditar_Click(object sender, EventArgs e) { Accion_Editar(); }

        protected override void botonBarraEliminar_Click(object sender, EventArgs e) { Accion_Eliminar(); }

        protected override void botonBarraAceptar_Click(object sender, EventArgs e) { Accion_Aceptar(); }

        protected override void botonBarraCancelar_Click(object sender, EventArgs e) { Accion_Cancelar(); }

        protected override void menuItemAgregar_Click(object sender, EventArgs e) { Accion_Agregar(); }

        protected override void menuItemEditar_Click(object sender, EventArgs e) { Accion_Editar(); }

        protected override void menuItemEliminar_Click(object sender, EventArgs e) { Accion_Eliminar(); }

        protected override void menuItemAceptar_Click(object sender, EventArgs e) { Accion_Aceptar(); }

        protected override void menuItemCancelar_Click(object sender, EventArgs e) { Accion_Cancelar(); }

        protected override void txtTextoBusqueda_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Return) { Accion_Buscar(); } }

        private void dtgListado_KeyDown(object sender, KeyEventArgs e) { dtgListado_DoOnKeyDown(e); }

        private void msktxtNombre_KeyDown(object sender, KeyEventArgs e) { msktxtNombre_DoOnKeyDown(e); }

        private void ABMSubFamilias_Load(object sender, EventArgs e)
        {
            ListarAll();
        }
    }
}
