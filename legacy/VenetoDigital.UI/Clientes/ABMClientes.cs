using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.EF;
using VenetoDigital.UI.Clientes;
using System.Data;
using VenetoDigital.Busines;


namespace VenetoDigital.UI
{
    public partial class ABMClientes : Form
    {
        PersonaBiz personaBiz;
        private enum CookiesBusqueda { Buscar, Buscador, Tabs }
        private CookiesBusqueda CookiesBusquedaActual;

        public ABMClientes()
        {
            InitializeComponent();
            dtgListado.EditMode = DataGridViewEditMode.EditProgrammatically;
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(ABMClientes_KeyDown);
            dtgListado.AutoGenerateColumns = false;
            personaBiz = new PersonaBiz();
        }

        private void AnclarTab(int indice)
        {
            Cursor.Current = Cursors.WaitCursor;
            if (tabInformacion.SelectedIndex == 28)
            {
                dtgListado.Parent = tabInformacion.TabPages[28];
            }
            else
            {
                CookiesBusquedaActual = CookiesBusqueda.Tabs;
                dtgListado.Parent = tabInformacion.TabPages[indice];
                BuscarXApellidoStartsWith(tabInformacion.SelectedTab.Text);
            }
            Cursor.Current = Cursors.Default;
        }

        private void Accion_Buscar()
        {
            if (txtTextoBusqueda.Text != "")
            {
                tabInformacion.SelectedIndex = 28;
                tabInformacion.SelectedTab.Text = "Busqueda Para : " + txtDomicilioPrincipal.Text;
                dtgListado.Parent = tabInformacion.TabPages["BUSQUEDAS"];
                dtgListado.DataSource = personaBiz.GetClientesXApellido(txtTextoBusqueda.Text);
            }
        }

        private void Accion_Agregar()
        {
            int cliente = 0;
            frmClientesDetalles cliDetalle = new frmClientesDetalles(cliente);
            if (cliDetalle.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                RefrescarGrilla();
        }

        private void RefrescarGrilla()
        {
            switch (CookiesBusquedaActual)
            {
                case (CookiesBusqueda.Buscar):
                    Buscar();
                    break;
                case (CookiesBusqueda.Buscador):
                    Accion_Buscar();
                    break;

                case (CookiesBusqueda.Tabs):
                    BuscarXApellidoStartsWith(tabInformacion.SelectedTab.Text);
                    break;
            }
        }

        private void Accion_Editar()
        {
            if (dtgListado.RowCount > 0 && dtgListado.SelectedRows.Count > 0)
            {
                Cursor.Current = Cursors.WaitCursor;
                Int32 intIdCliente = int.Parse(dtgListado.SelectedRows[0].Cells["Id"].Value.ToString());
                frmClientesDetalles cliDetalle = new frmClientesDetalles(intIdCliente);
                if (cliDetalle.ShowDialog(out intIdCliente) == System.Windows.Forms.DialogResult.OK)
                    RefrescarGrilla();
                Cursor.Current = Cursors.Default;
            }
        }

        private void Accion_Eliminar()
        {
            if (dtgListado.SelectedRows.Count != 0)
            {
                if (MessageBox.Show("Esta seguro que desea eliminar el Cliente " + dtgListado.SelectedRows[0].Cells["Apellido"].Value.ToString().Trim() + " ?", "Atencion", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Cursor.Current = Cursors.WaitCursor;
                    Int32 intIdCliente = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                    personaBiz.DeleteById(intIdCliente);
                    Cursor.Current = Cursors.Default;
                    RefrescarGrilla();
                }
            }
            else
                MessageBox.Show("No Selecciono Cliente");
        }

        private void ABMClientes_KeyDown(object sender, KeyEventArgs e)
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
            }
        }

       

        private void BuscarXApellidoStartsWith(string p)
        {
            if (p != string.Empty)
            {
                var clientes = from c in personaBiz.GetClientesXApellidoStartsWith(p)
                               select new
                               {
                                   Id = c.Id,
                                   Nota = c.Nota,
                                   Apellido = c.Apellido,
                                   Nombre = c.Nombre,
                                   Telefono = c.Telefono.ToString(),
                                   Domicilio = c.Domicilio != null ? c.Domicilio.ToString() : "Domicilio a Confirmar"
                               };

                dtgListado.DataSource = clientes.ToList();
                Global.CambiarTextoCantidadClientesBarraMain(clientes.Count(), this, true);
            }
        }

        private void botonBarraAgregar_Click(object sender, EventArgs e)
        {
            Accion_Agregar();
        }

        private void botonBarraEditar_Click(object sender, EventArgs e)
        {
            Accion_Editar();
        }

        private void botonBarraEliminar_Click(object sender, EventArgs e)
        {
            Accion_Eliminar();
        }

        private void tabInformacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            AnclarTab(tabInformacion.SelectedIndex);
        }

        private void dtgListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Accion_Editar();
        }

        private void txtTextoBusqueda_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                Accion_Buscar();
            }
        }

        private void ABMClientes_Load(object sender, EventArgs e)
        {
            tabInformacion.SelectedIndex = 28;
        }

        private void dtgListado_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                Accion_Editar();
        }

        private void ABMClientes_FormClosed(object sender, FormClosedEventArgs e)
        {
            Global.CambiarTextoCantidadClientesBarraMain(null, this, false);
        }

        private void txtApellido_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Cursor.Current = Cursors.WaitCursor;
                Buscar();
                tabInformacion.SelectedIndex = 28;
                Cursor.Current = Cursors.Default;
            }

        }

        private void Buscar()
        {
            tabInformacion.SelectedIndex = 28;
            tabInformacion.SelectedTab.Text = "Buscar";
            dtgListado.Parent = tabInformacion.TabPages["BUSQUEDAS"];
            dtgListado.DataSource = personaBiz.GetClienteByFilter(txtApellido.Text, txtDomicilioPrincipal.Text, txtTelefonoPrincipal.Text);
        }

        private void txtDomicilioPrincipal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Cursor.Current = Cursors.WaitCursor;
                Buscar();
                tabInformacion.SelectedIndex = 28;
                Cursor.Current = Cursors.Default;
            }
        }

        private void txtTelefonoPrincipal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Cursor.Current = Cursors.WaitCursor;
                Buscar();
                tabInformacion.SelectedIndex = 28;
                Cursor.Current = Cursors.Default;
            }
        }

        private void txtApellido_Enter(object sender, EventArgs e)
        {
         
           
        }

        private void txtDomicilioPrincipal_Enter(object sender, EventArgs e)
        {
         
        }

        private void txtTelefonoPrincipal_Enter(object sender, EventArgs e)
        {
           
        }

        private void txtTextoBusqueda_Enter(object sender, EventArgs e)
        {
            txtApellido.Text = string.Empty;
            txtDomicilioPrincipal.Text = string.Empty;
            txtTelefonoPrincipal.Text = string.Empty;
            CookiesBusquedaActual = CookiesBusqueda.Buscador;
        }

        private void botonBarraBuscar_Click(object sender, EventArgs e)
        {
            Accion_Buscar();
        }

        
    }
}

