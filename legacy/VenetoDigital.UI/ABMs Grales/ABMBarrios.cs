using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using VenetoDigital.EF;
using System.Linq;
using VenetoDigital.Busines;

namespace VenetoDigital.UI
{
    public partial class ABMBarrios : ABMBase
    {
        private DataTable tablaImpresion = new DataTable();
        private enum SubEstado { Agregar, Editar, Eliminar }
        private SubEstado subEstado;
        ProvinciaBiz provinciaBiz;
        ConfiguracionBiz configBiz;
        ZonaBiz zonaBiz;
        BarrioBiz barrioBiz;
        LocalidadBiz localidadBiz;

        public ABMBarrios()
        {
            InitializeComponent(); ;
            tablaImpresion.Columns.Add(new DataColumn("Id", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Nombre", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Localidad", Type.GetType("System.String")));
            provinciaBiz = new ProvinciaBiz();
            configBiz = new ConfiguracionBiz();
            zonaBiz = new ZonaBiz();
            barrioBiz = new BarrioBiz();
            localidadBiz = new LocalidadBiz();
            dtgListado.AutoGenerateColumns = false;
        }

        private void ABMBarrios_Load(object sender, EventArgs e)
        {
            ListarProvincia();
            cmbFiltroProvincia.SelectedValue = Convert.ToInt32(configBiz.GetByNombre("Provincia")); ;
            ListarLocalidad();
            RellenarComboBoxZonas();
            ListarBarrios();
        }

        private void RellenarComboBoxZonas()
        {
            Zona z = new Zona("SIN ZONA ASOCIADA", "", null);
            cmbZonas.Items.Clear();
            cmbZonas.Items.Add(z);
            cmbZonas.Items.AddRange(zonaBiz.GetAll().ToArray());
            cmbZonas.SelectedItem = z;
        }

        private void ListarBarrios()
        {
            var lista = from l in barrioBiz.GetByProvincia((Int32)cmbFiltroLocalidad.SelectedValue).ToList()
                        select new
                        {
                            Id = l.Id,
                            Nombre = l.Nombre,
                            Zona = l.Zona != null ? l.Zona.Nombre : "SIN ZONA ASOCIADA",
                            Localidad = l.Localidad.Nombre
                        };
            dtgListado.DataSource = lista.ToList();
            OcultarColumnas();
        }

        private void OcultarColumnas()
        {
            if (dtgListado.Rows.Count != 0)
            {
                dtgListado.Columns["Id"].Visible = false; ;
            }
        }

        private void Accion_Agregar()
        {
            subEstado = SubEstado.Agregar;
            base.EstablecerEstado(Estado.Edicion);
            msktxtNombre.Focus();
            Limpiar();
        }

        private void Accion_Aceptar()
        {
            bool existe = false;
            switch (subEstado)
            {
                case SubEstado.Agregar:
                    {
                        existe = barrioBiz.Existe(msktxtNombre.Text.Trim());
                        if (existe)
                        {
                            MessageBox.Show("No se puede agregar. Ya existe un barrio con dicho nombre.");
                        }
                        else
                        {
                            barrioBiz.Add(msktxtNombre.Text, ((Zona)cmbZonas.SelectedItem).Id, (int)(cmbFiltroLocalidad.SelectedValue));
                            ListarBarrios();
                        }

                        Limpiar();
                        break;
                    }
                case SubEstado.Editar:
                    {
                        int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                        barrioBiz.Edit(ID, msktxtNombre.Text, (int)(cmbZonas.SelectedValue), (int)(cmbFiltroLocalidad.SelectedValue));
                        Limpiar();
                        ListarBarrios();
                        break;
                    }
            }
            EstablecerEstado(Estado.Informacion);

        }

        private void Limpiar()
        {
            msktxtNombre.Text = string.Empty;
        }

        private void Accion_Editar()
        {
            subEstado = SubEstado.Editar;
            msktxtNombre.Text = dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString();
            EstablecerEstado(Estado.Edicion);
            msktxtNombre.Focus();
            cmbZonas.SelectedIndex = cmbZonas.FindStringExact(dtgListado.SelectedRows[0].Cells["Zona"].Value.ToString());
        }

        private void Accion_Cancelar()
        {
            Limpiar();
            EstablecerEstado(Estado.Informacion);
            txtTextoBusqueda.Focus();
        }

        private void Accion_Eliminar()
        {
            String strNombre = dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString();
            if (MessageBox.Show("Esta seguro que desea eliminar la Zona " + strNombre.Trim() + " ?", "Atencion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                barrioBiz.Delete(ID);
                ListarBarrios();
            }

            txtTextoBusqueda.Focus();
        }

        private void msktxtNombre_DoOnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { Accion_Aceptar(); }
        }

        private void txtTextoBusqueda_DoOnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { Accion_Buscar(); }
        }

        private void Accion_Buscar()
        {
            string textoBusqueda = txtTextoBusqueda.Text;

            if (textoBusqueda != "")
            {
                var barrios = from l in barrioBiz.GetByLocalidadAndText((Int32)cmbFiltroLocalidad.SelectedValue, textoBusqueda)
                              select new
                                     {
                                         Id = l.Id,
                                         Nombre = l.Nombre,
                                         Zona = l.Zona != null ? l.Zona.Nombre : "SIN ZONA ASOCIADA",
                                         Localidad = l.Localidad.Nombre
                                     };

                dtgListado.DataSource = barrios.ToList();
            }

            txtTextoBusqueda.Focus();
        }

        private void ABMZonas_KeyDown(object sender, KeyEventArgs e)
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

        private void Accion_Imprimir()
        {
            //foreach (Barrio item in  )
            //{
            //    DataRow dr = tablaImpresion.NewRow();
            //    dr["Id"] = 1;
            //    dr["Nombre"] = item.Nombre;
            //    dr["Localidad"] = item.Localidad.Nombre;
            //    tablaImpresion.Rows.Add(dr);
            //}
          
        }

        private void ListarProvincia()
        {
            cmbFiltroProvincia.DataSource = provinciaBiz.GetAllProvincia();
        }

        private void ListarLocalidad()
        {
            cmbFiltroLocalidad.DataSource = localidadBiz.GetByProvincia((Int32)cmbFiltroProvincia.SelectedValue);
            // cmbFiltroLocalidad.SelectedValue = idLocalidad;
        }

        private void cmbProvincia_SelectionChangeCommitted(object sender, EventArgs e)
        {
            cmbFiltroLocalidad.DataSource = localidadBiz.GetByProvincia((Int32)cmbFiltroProvincia.SelectedValue);
        }

        private void cmbFiltroProvincia_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ListarLocalidad();
        }

        private void cmbFiltroLocalidad_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ListarBarrios();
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

        private void cmbFiltroLocalidad_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    if (cmbFiltroLocalidad.SelectedValue != null)
                    {
                        ListarBarrios();
                    }
                    else
                    {
                        MessageBox.Show("No Selecciono Localidad");
                    }

                    break;
            }
        }

        private void cmbFiltroProvincia_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    if (cmbFiltroProvincia.SelectedValue != null)
                    {
                        ListarLocalidad();
                        cmbFiltroLocalidad.Focus();
                    }
                    else
                    {
                        MessageBox.Show("No Selecciono Provincia");
                    }
                    break;
            }
        }
    }
}
