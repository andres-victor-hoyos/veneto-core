using System;
using System.Data;
using System.Windows.Forms;
using VenetoDigital.EF;
using System.Linq;
using System.Collections.Generic;
using VenetoDigital.Busines;

namespace VenetoDigital.UI
{
    public partial class ABMCalles : ABMBase
    {
        private enum SubEstado { Agregar, Editar, Eliminar }
        private SubEstado subEstado;
        private DataTable tablaImpresion = new DataTable();
        CalleBiz calleBiz;
        ConfiguracionBiz configBiz;
        ProvinciaBiz provinciaBiz;
        LocalidadBiz localidadBiz;

        public ABMCalles()
        {
            InitializeComponent();
            tablaImpresion.Columns.Add(new DataColumn("Id", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Nombre", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Localidad", Type.GetType("System.String")));
            calleBiz = new CalleBiz();
            configBiz = new ConfiguracionBiz();
            provinciaBiz = new ProvinciaBiz();
            localidadBiz = new LocalidadBiz();
            dtgListado.AutoGenerateColumns = false;
        }

        private void RellenarComboBoxProv()
        {
            cmbFiltroProvincia.DataSource = provinciaBiz.GetAllProvincia();
            int idProvincia = Convert.ToInt32(configBiz.GetByNombre("Provincia"));
            cmbFiltroProvincia.SelectedValue = idProvincia;
        }

        private void RellenarComboBoxLoc()
        {
            if (cmbFiltroProvincia.SelectedValue != null)
            {
                int prov;
                if (int.TryParse(cmbFiltroProvincia.SelectedValue.ToString(), out prov))
                {
                    cmbFiltroLocalidad.DataSource = localidadBiz.GetByProvincia(prov);
                }
            }
        }

        private void cmbFiltroProvincia_SelectionChangeCommitted(object sender, EventArgs e)
        {
            dtgListado.DataSource = null;
            RellenarComboBoxLoc();
        }

        private void cmbFiltroLocalidad_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ListarAllCalles();
        }

        private void ListarAllCalles()
        {
            if (cmbFiltroLocalidad.SelectedValue != null)
            {
                int idLocalidad;
                if (int.TryParse(cmbFiltroLocalidad.SelectedValue.ToString(), out idLocalidad))
                {
                    var calles = from r in calleBiz.GetCallesByProvincia(idLocalidad)
                                 select new
                                        {
                                            Id = r.Id,
                                            Nombre = r.Nombre
                                        };

                    dtgListado.DataSource = calles.ToList();
                }
            }
            else
                MessageBox.Show("No Selecciono Localidad");
        }

        private void Accion_Editar()
        {
            if (dtgListado.SelectedRows.Count != 0)
            {
                subEstado = SubEstado.Editar;
                txtNombre.Text = dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString();
                panelFiltro.Enabled = false;
                EstablecerEstado(Estado.Edicion);
            }
            else
                MessageBox.Show("No Selecciono Calle");
        }

        private void Accion_Eliminar()
        {
            if (dtgListado.SelectedRows.Count != 0)
            {
                if (MessageBox.Show("Esta seguro que desea eliminar la Calle " + dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString().Trim() + " ", "Atencion", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    calleBiz.DeleteCalle(Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value));
                }

                ListarAllCalles();
                txtTextoBusqueda.Focus();
            }
            else
                MessageBox.Show("No Selecciono Calle");

        }

        private void Accion_Agregar()
        {
            subEstado = SubEstado.Agregar;
            base.EstablecerEstado(Estado.Edicion);
            txtNombre.Focus();
        }

        private void Accion_Aceptar()
        {
            bool existe = false;

            if (cmbFiltroLocalidad.SelectedValue == null)
            {
                MessageBox.Show("Seleccione una localidad");
                return;
            }

            switch (subEstado)
            {
                case SubEstado.Agregar:
                    {
                        existe = calleBiz.ExisteCalle(txtNombre.Text.Trim());
                        if (existe)
                        {
                            MessageBox.Show("No se puede agregar. Ya existe una Calle con dicho nombre.");
                            Limpiar();
                        }
                        else
                        {
                            int localidad;
                            if (int.TryParse(cmbFiltroLocalidad.SelectedValue.ToString(), out localidad))
                            {
                                calleBiz.AddCalle(txtNombre.Text, localidad);
                                Limpiar();
                                ListarAllCalles();
                            }
                        }
                        break;
                    }
                case SubEstado.Editar:
                    {
                        int localidad;
                        if (int.TryParse(cmbFiltroLocalidad.SelectedValue.ToString(), out localidad))
                        {
                            int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                            calleBiz.EditCalle(ID, txtNombre.Text, localidad);
                            ListarAllCalles();
                        }
                        Limpiar();

                        break;
                    }
            }

            EstablecerEstado(Estado.Informacion);
        }

        private void Limpiar()
        {
            txtNombre.Text = string.Empty;
        }
        private void Accion_Cancelar()
        {

            EstablecerEstado(Estado.Informacion);
            panelFiltro.Enabled = true;
            Limpiar();
        }

        private void Accion_Buscar()
        {
            string textoBusqueda = txtTextoBusqueda.Text;

            if (textoBusqueda != "")
            {

                var listadoBusqueda = from r in calleBiz.GetByNombre(textoBusqueda)
                                      select new
                                      {
                                          Id = r.Id,
                                          Nombre = r.Nombre

                                      }; ;
                dtgListado.DataSource = listadoBusqueda.ToList();
            }
            txtTextoBusqueda.Focus();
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

        protected override void botonBarraAgregar_Click(object sender, EventArgs e) { Accion_Agregar(); }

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

        private void msktxtNombre_KeyDown(object sender, KeyEventArgs e) { msktxtNombre_DoOnKeyDown(e); }

        private void cmbFiltroProvincia_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    dtgListado.DataSource = null;
                    RellenarComboBoxLoc();
                    cmbFiltroLocalidad.Focus();
                    break;
            }
        }

        private void cmbFiltroLocalidad_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    if (cmbFiltroLocalidad.SelectedValue != null)
                    {
                        ListarAllCalles();
                    }
                    else
                    {
                        MessageBox.Show("No Selecciono Localidad");
                    }

                    break;
            }
        }

        private void ABMCalles_Load(object sender, EventArgs e)
        {

            RellenarComboBoxProv();
            RellenarComboBoxLoc();
            cmbFiltroLocalidad.SelectedValue = Convert.ToInt32(configBiz.GetByNombre("Localidad"));
            ListarAllCalles();
        }

        private void ABMCalles_KeyDown(object sender, KeyEventArgs e)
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
    }
}
