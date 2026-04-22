using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using VenetoDigital.EF;
using System.Linq;

namespace VenetoDigital.UI
{
    public partial class ABMBancos : ABMBase
    {
        private enum SubEstado { Agregar, Editar, Eliminar }
        private SubEstado subEstado;
        private DataTable tablaImpresion = new DataTable();
        private List<Banco> listadoCompleto = new List<Banco>();
        private List<Banco> listadoBusqueda = null;
        private Boolean esListadoCompleto;


        public ABMBancos()
        {
            InitializeComponent();                        
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(ABMBancos_KeyDown);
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
            if (MessageBox.Show("Esta seguro que desea eliminar Banco " + dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString().Trim() + " ", "Atencion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                Banco obj = context.Banco.Where(s => s.Id == ID).FirstOrDefault();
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
                        existe = listadoCompleto.Any<Banco>(c => c.Nombre == msktxtNombre.Text.Trim());
                        if (existe)
                        {
                            MessageBox.Show("No se puede agregar. Ya existe una familia con dicho nombre.");
                            msktxtNombre.Text = "";
                        }
                        else
                        {
                            var context = new entidadesVenetoDigital(Conexion.GetConexion());
                            Banco newBanco = new Banco(msktxtNombre.Text,null);
                            context.Banco.AddObject(newBanco);
                            context.SaveChanges();
                            context.Dispose();
                            msktxtNombre.Text = "";
                            ListarAll();
                        }
                        break;
                    }
                case SubEstado.Editar:
                    {
                        existe = listadoCompleto.Any<Banco>(c => c.Nombre == msktxtNombre.Text.Trim());

                        if (existe)
                        {
                            MessageBox.Show("No se puede modificar. Ya existe un Banco con dicho nombre.");
                            msktxtNombre.Text = "";
                        }
                        else
                        {
                            var context = new entidadesVenetoDigital(Conexion.GetConexion());
                            int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                            Banco bancoSeleccionada = context.Banco.Where(s => s.Id == ID).FirstOrDefault();
                            bancoSeleccionada.Nombre = msktxtNombre.Text;
                            context.SaveChanges();
                            context.Dispose();
                            msktxtNombre.Text = "";
                            ListarAll();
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
                    listadoBusqueda = context.Banco.Where(b => b.Id == Num).ToList();
                    context.Dispose();
                    dtgListado.DataSource = listadoBusqueda;
                    esListadoCompleto = false;
                }
                else
                {
                    var context = new entidadesVenetoDigital(Conexion.GetConexion());
                    listadoBusqueda = context.Banco.Where(b => b.Nombre.Contains(textoBusqueda)).ToList();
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
            foreach (Banco item in (esListadoCompleto ? listadoCompleto : listadoBusqueda))
            {
                DataRow dr = tablaImpresion.NewRow();
                dr["Id"] = item.Id;
                dr["Nombre"] = item.Nombre;
                tablaImpresion.Rows.Add(dr);
            }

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
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            listadoCompleto = context.Banco.ToList();
            dtgListado.DataSource = listadoCompleto;            
            esListadoCompleto = true;
            context.Dispose();
            OcultarColumnas();
        }

        private void OcultarColumnas()
        {
            if (dtgListado.Rows.Count != 0)
            {
                dtgListado.Columns["Id"].Visible = false;
               // dtgListado.Columns["FechaBaja"].Visible = false;
                dtgListado.Columns["TarjetaDeCredito"].Visible = false;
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









