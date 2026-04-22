using System;
using System.Windows.Forms;
using VenetoDigital.Busines;

namespace VenetoDigital.UI
{
    public partial class ABMSistemasReceptores : ABMBase
    {
        private enum SubEstado { Agregar, Editar, Eliminar }
        private SubEstado subEstado;
        private SistemasReceptoresBiz biz;


        public ABMSistemasReceptores()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(ABMBancos_KeyDown);
            biz = new SistemasReceptoresBiz();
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
            if (dtgListado.SelectedRows[0].Cells["Id"].Value.ToString() == "1")
            {
                MessageBox.Show("No se puede borrar el sistema seleccionado");
                Limpiar();
                return;
            }

            if (MessageBox.Show("Esta seguro que desea eliminar el sistema " + dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString().Trim() + "? ", "Atencion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                biz.Delete(ID);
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
                        biz.Add(msktxtNombre.Text);
                        Limpiar();
                        ListarAll();

                        break;
                    }
                case SubEstado.Editar:
                    {
                        int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                        if (ID == 1)
                        {
                            MessageBox.Show("No se puede editar el sistema seleccionado");
                            Limpiar();
                        }
                        else
                        {

                            biz.Edit(ID, msktxtNombre.Text);
                            Limpiar();
                            ListarAll();
                        }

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
            dtgListado.DataSource = biz.GetByText(textoBusqueda);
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
            dtgListado.DataSource = biz.GetAll();
            OcultarColumnas();
        }

        private void OcultarColumnas()
        {
            if (dtgListado.Rows.Count != 0)
            {
                dtgListado.Columns["Id"].Visible = false;
                dtgListado.Columns["FechaBaja"].Visible = false;
                dtgListado.Columns["Pedido"].Visible = false;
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









