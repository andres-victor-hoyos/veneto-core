using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.EF;

namespace VenetoDigital.UI
{
    public partial class ABMEntidadesFinancieras : ABMBase
    {
        private DataTable tablaImpresion = new DataTable();
        private enum SubEstado { Agregar, Editar, Eliminar }
        private SubEstado subEstado;
        private List<EntidadFinanciera> listadoCompleto = new List<EntidadFinanciera>();
        private List<EntidadFinanciera> listadoBusqueda = null;
        private bool esListadoCompleto;


        public ABMEntidadesFinancieras()
        {
            InitializeComponent();
            dtgListado.EditMode = DataGridViewEditMode.EditProgrammatically;
            dtgListado.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(ABMEntidadesFinancieras_KeyDown);
            tablaImpresion.Columns.Add(new DataColumn("Id", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Nombre", Type.GetType("System.String")));

        }

        private void Accion_Agregar()
        {
            subEstado = SubEstado.Agregar;
            base.EstablecerEstado(Estado.Edicion);
            msktxtNombre.Focus();
            msktxtNombre.Text = "";
        }

        private void Accion_Editar()
        {
            subEstado = SubEstado.Editar;
            String mskTexto = dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString();
            msktxtNombre.Text = mskTexto.Trim();
            EstablecerEstado(Estado.Edicion);
            msktxtNombre.Focus();
        }

        private void Accion_Eliminar()
        {
            if (MessageBox.Show("Esta seguro que desea eliminar la familia " + dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString().Trim() + " ", "Atencion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                EntidadFinanciera obj = context.EntidadFinanciera.Where(s => s.Id == ID).FirstOrDefault();
                context.DeleteObject(obj);
                context.SaveChanges();
                context.Dispose();
            }

            ListarAllEntidadesFinancieras();
            txtTextoBusqueda.Focus();
        }

        private void Accion_Aceptar()
        {
            bool existe = false;
            switch (subEstado)
            {
                case SubEstado.Agregar:
                    {
                        existe = listadoCompleto.Any<EntidadFinanciera>(c => c.Nombre == msktxtNombre.Text.Trim());
                        if (existe)
                        {
                            MessageBox.Show("No se puede agregar. Ya existe una Entidad financiera con dicho nombre.");
                            msktxtNombre.Text = "";
                        }
                        else
                        {

                            var context = new entidadesVenetoDigital(Conexion.GetConexion());
                            EntidadFinanciera newEntidad = new EntidadFinanciera(msktxtNombre.Text, null);
                            context.EntidadFinanciera.AddObject(newEntidad);
                            context.SaveChanges();
                            context.Dispose();
                            msktxtNombre.Text = "";
                            ListarAllEntidadesFinancieras();
                        }
                        break;
                    }
                case SubEstado.Editar:
                    {
                        existe = listadoCompleto.Any<EntidadFinanciera>(c => c.Nombre == msktxtNombre.Text.Trim());

                        if (existe)
                        {
                            MessageBox.Show("No se puede modificar. Ya existe una familia con dicho nombre.");
                            msktxtNombre.Text = "";
                        }
                        else
                        {
                            var context = new entidadesVenetoDigital(Conexion.GetConexion());
                            int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                            EntidadFinanciera entidad = context.EntidadFinanciera.Where(s => s.Id == ID).FirstOrDefault();
                            entidad.Nombre = msktxtNombre.Text;
                            context.SaveChanges();
                            context.Dispose();
                            msktxtNombre.Text = "";
                            ListarAllEntidadesFinancieras();
                        }
                        break;
                    }
            }
            EstablecerEstado(Estado.Informacion);

        }

        private void Accion_Cancelar()
        {
            msktxtNombre.Text = "";
            EstablecerEstado(Estado.Informacion);
            txtTextoBusqueda.Focus();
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
                    listadoBusqueda = context.EntidadFinanciera.Where(b => b.Id == Num).ToList();
                    context.Dispose();
                    dtgListado.DataSource = listadoBusqueda;
                    esListadoCompleto = false;
                }
                else
                {
                    var context = new entidadesVenetoDigital(Conexion.GetConexion());
                    listadoBusqueda = context.EntidadFinanciera.Where(b => b.Nombre.Contains(textoBusqueda)).ToList();
                    dtgListado.DataSource = listadoBusqueda;
                    esListadoCompleto = false;
                }
            }
            else

                txtTextoBusqueda.Focus();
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
            //foreach (EntidadFinanciera item in (esListadoCompleto ? listadoCompleto : listadoBusqueda))
            //{
            //    DataRow dr = tablaImpresion.NewRow();
            //    dr["Id"] = 1;
            //    dr["Nombre"] = item.Nombre;               
            //    tablaImpresion.Rows.Add(dr);
            //}

            //SimpleReportViewer viewer = new SimpleReportViewer();
            //viewer.dataSource = tablaImpresion;
            //VenetoDigital.UI.Reportes.RptEntidadesFinancieras rpt = new Reportes.RptEntidadesFinancieras();
            //viewer.ShowReport(rpt);
        }

        private void ABMEntidadesFinancieras_KeyDown(object sender, KeyEventArgs e)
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

        private void ListarAllEntidadesFinancieras()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            listadoCompleto = context.EntidadFinanciera.ToList();
            dtgListado.DataSource = listadoCompleto;
            // OcultarColumnas();
            esListadoCompleto = true;
            context.Dispose();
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

        private void ABMEntidadesFinancieras_Load(object sender, EventArgs e)
        {

            ListarAllEntidadesFinancieras();
        }









    }


}









