using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using VenetoDigital.EF;
using System.Linq;
using VenetoDigital.Busines;

namespace VenetoDigital.UI
{
    public partial class ABMBonos : ABMBase
    {
        private enum SubEstado { Agregar, Editar, Eliminar }
        private SubEstado subEstado;
        private DataTable tablaImpresion = new DataTable();
        private BonoBiz bonoBiz;


        public ABMBonos()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(ABMBancos_KeyDown);
            tablaImpresion.Columns.Add(new DataColumn("Id", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Nombre", Type.GetType("System.String")));
            bonoBiz = new BonoBiz();


        }

        private void Accion_Agregar()
        {
            subEstado = SubEstado.Agregar;
            base.EstablecerEstado(Estado.Edicion);
            msktxtNombre.Focus();
            Limpiar();
        }

        private void Limpiar()
        {
            msktxtNombre.Text = "";
            txtDescripcion.Text = string.Empty;
            txtDescuanto.Text = string.Empty;
            cbActivo.Checked = false;

        }

        private void Accion_Editar()
        {
            subEstado = SubEstado.Editar;
            String mskTexto = dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString();
            msktxtNombre.Text = mskTexto.Trim();
            txtDescripcion.Text = dtgListado.SelectedRows[0].Cells["Descripcion"].Value.ToString();
            txtDescuanto.Text = dtgListado.SelectedRows[0].Cells["Descuento"].Value.ToString();
            cbActivo.Checked = bool.Parse(dtgListado.SelectedRows[0].Cells["Activo"].Value.ToString());
            EstablecerEstado(Estado.Edicion);
            msktxtNombre.Focus();
        }

        private void Accion_Eliminar()
        {
            if (MessageBox.Show("Esta seguro que desea eliminar la entidad emisora de bonos " + dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString().Trim() + "? ", "Atencion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                bonoBiz.Delete(ID);
            }

            ListarAll();
            txtTextoBusqueda.Focus();
        }

        private void Accion_Aceptar()
        {
            switch (subEstado)
            {
                case SubEstado.Agregar:
                    {
                        bonoBiz.Add(msktxtNombre.Text, txtDescripcion.Text, txtDescuanto.Text, cbActivo.Checked);
                        Limpiar();
                        ListarAll();

                        break;
                    }
                case SubEstado.Editar:
                    {
                        int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                        bonoBiz.Edit(ID, msktxtNombre.Text, txtDescripcion.Text, txtDescuanto.Text, cbActivo.Checked);
                        Limpiar();
                        ListarAll();

                        break;
                    }
            }
            EstablecerEstado(Estado.Informacion);

        }

        private void Accion_Cancelar()
        {
            Limpiar();
            EstablecerEstado(Estado.Informacion);
            txtTextoBusqueda.Focus();
        }

        private void Accion_Buscar()
        {
            string textoBusqueda = txtTextoBusqueda.Text;
            dtgListado.DataSource = bonoBiz.GetEmisoresByText(textoBusqueda);
        }

        private void txtTextoBusqueda_DoOnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { Accion_Buscar(); }

        }



        private void msktxtNombre_DoOnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { Accion_Aceptar(); }
        }



        private void Accion_Imprimir()
        {
            //foreach (Banco item in (esListadoCompleto ? listadoCompleto : listadoBusqueda))
            //{
            //    DataRow dr = tablaImpresion.NewRow();
            //    dr["Id"] = item.Id;
            //    dr["Nombre"] = item.Nombre;
            //    tablaImpresion.Rows.Add(dr);
            //}

            //SimpleReportViewer viewer = new SimpleReportViewer();
            //viewer.dataSource = tablaImpresion;
            //VenetoDigital.UI.Reportes.RptBancos rpt = new Reportes.RptBancos();
            //viewer.ShowReport(rpt);
        }

        private void ABMBancos_KeyDown(object sender, KeyEventArgs e)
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

        private void ListarAll()
        {
            dtgListado.DataSource = bonoBiz.GetAllEmisores();
            OcultarColumnas();
        }

        private void OcultarColumnas()
        {
            if (dtgListado.Rows.Count != 0)
            {
                dtgListado.Columns["Id"].Visible = false;
                dtgListado.Columns["FechaBaja"].Visible = false;
                dtgListado.Columns["Bono"].Visible = false;
                dtgListado.Columns["Activo"].DisplayIndex = 4;

            }
        }

        protected override void botonBarraAgregar_Click(object sender, EventArgs e) { Accion_Agregar(); }

        protected override void botonBarraEditar_Click(object sender, EventArgs e) { Accion_Editar(); }

        protected override void botonBarraEliminar_Click(object sender, EventArgs e) { Accion_Eliminar(); }

        protected override void botonBarraBuscar_Click(object sender, EventArgs e) { Accion_Buscar(); }

        protected override void botonBarraImprimir_Click(object sender, EventArgs e) { Accion_Imprimir(); }

        protected override void botonBarraAceptar_Click(object sender, EventArgs e) { Accion_Aceptar(); }

        protected override void botonBarraCancelar_Click(object sender, EventArgs e) { Accion_Cancelar(); }

        protected override void txtTextoBusqueda_KeyDown(object sender, KeyEventArgs e) { txtTextoBusqueda_DoOnKeyDown(e); }

        private void msktxtNombre_KeyDown(object sender, KeyEventArgs e) { msktxtNombre_DoOnKeyDown(e); }

        private void ABMBancos_Load(object sender, EventArgs e)
        {
            ListarAll();
        }









    }


}









