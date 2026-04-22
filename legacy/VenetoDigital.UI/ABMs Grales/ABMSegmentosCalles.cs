using System;
using System.Data;
using System.Windows.Forms;
using VenetoDigital.EF;

using System.Linq;
using System.Collections.Generic;
using VenetoDigital.Busines;

namespace VenetoDigital.UI
{
    public partial class ABMSegmentosCalles : ABMBase
    {
        private enum SubEstado { Agregar, Editar, Eliminar }
        private SubEstado subEstado;
        ProvinciaBiz provinciaBiz;
        ConfiguracionBiz confiBiz;
        LocalidadBiz localidadBiz;
        CalleBiz calleBiz;
        SubZonaEntreCallesBiz subZonaEntreCallesBiz;
        SegmentoCalleBiz segmentoCalleBiz;

        public ABMSegmentosCalles()
        {
            InitializeComponent();
            cmbFiltroProvincia.Enabled = true;
            cmbFiltroLocalidad.Enabled = true;
            cmbSubZonas.DropDownStyle = ComboBoxStyle.DropDownList;
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(ABMSegmentoCalless_KeyDown);
            provinciaBiz = new ProvinciaBiz();
            confiBiz = new ConfiguracionBiz();
            localidadBiz = new LocalidadBiz();
            calleBiz = new CalleBiz();
            subZonaEntreCallesBiz = new SubZonaEntreCallesBiz();
            segmentoCalleBiz = new SegmentoCalleBiz();
            dtgListado.AutoGenerateColumns = false;

        }

        private void RellenarComboBoxProv()
        {
            cmbFiltroProvincia.DataSource = provinciaBiz.GetAllProvincia();
            int idProvincia = Convert.ToInt32(confiBiz.GetByNombre("Provincia"));
            cmbFiltroProvincia.SelectedValue = idProvincia;
        }

        private void RellenarComboBoxLoc(string loc)
        {
            CargarComboboxLocalidades();
            cmbFiltroLocalidad.SelectedIndex = cmbFiltroLocalidad.FindStringExact(loc);
        }

        private void CargarComboboxLocalidades()
        {
            cmbFiltroLocalidad.DataSource = localidadBiz.GetByProvincia((int)cmbFiltroProvincia.SelectedValue);
        }

        private void CargarComboboxCalles()
        {
            List<Calle> dv_Calle = calleBiz.GetByLocalidad((int)cmbFiltroLocalidad.SelectedValue);
            cmbCalles.DataSource = dv_Calle;
        }

        private void CargarComboboxSubZonas()
        {
            cmbSubZonas.DataSource = subZonaEntreCallesBiz.GetByLocalidad((int)cmbFiltroLocalidad.SelectedValue);
        }

        private void cmbFiltroProvincia_SelectionChangeCommitted(object sender, EventArgs e)
        {
            RellenarComboBoxLoc(cmbFiltroProvincia.Text);
        }

        private void cmbFiltroLocalidad_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbFiltroLocalidad.SelectedValue != null)
            {
                CargarComboboxCalles();
                CargarComboboxSubZonas();
                ListarAll();
            }
            else
            {
                MessageBox.Show("No Selecciono Localidad");
            }
        }

        private void Accion_Agregar()
        {
            msktxtNumeroFin.CausesValidation = true;
            msktxtNumeroInicio.CausesValidation = true;
            subEstado = SubEstado.Agregar;
            base.EstablecerEstado(Estado.Edicion);
            this.cmbCalles.Focus();
        }

        private void Accion_Editar()
        {
            if (dtgListado.SelectedRows.Count != 0)
            {
                subEstado = SubEstado.Editar;

                int id = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                 SegmentoCalles s = segmentoCalleBiz.GetById(id);                
                cmbCalles.SelectedIndex = cmbCalles.FindStringExact(s.Calle.Nombre);
                cmbSubZonas.SelectedIndex = cmbSubZonas.FindStringExact(s.SubZonaEntreCalles.Nombre);
                msktxtNumeroInicio.Text = s.SegmentoInicio_Numero.ToString();
                msktxtNumeroFin.Text = s.SegmentoFin_Numero.ToString();
                EstablecerEstado(Estado.Edicion);
                cmbCalles.Focus();
            }
            else
            {
                MessageBox.Show("No Selecciono Calle");
            }
        }

        private void Accion_Eliminar()
        {

            if (MessageBox.Show("Esta seguro que desea eliminar el Segmento Calle " + dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString().Trim() + " ", "Atencion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {

                int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                segmentoCalleBiz.Delete(ID);
            }

            ListarAll();
            txtTextoBusqueda.Focus();
        }

        private void Accion_Aceptar()
        {
            if (cmbCalles.Items.Count == 0)
            {
                MessageBox.Show("No existen Calles");
            }
            else if (cmbSubZonas.Items.Count == 0)
            {
                MessageBox.Show("No existen Subzonas");
            }
            else if (msktxtNumeroInicio.Text == "")
            {
                MessageBox.Show("Completar Numero Inicio");
            }
            else if (msktxtNumeroFin.Text == "")
            {
                MessageBox.Show("Completar Numero Fin");
            }
            else
            {
                switch (subEstado)
                {
                    case SubEstado.Agregar:
                        {
                            string segmentoNombre = cmbCalles.Text + " (" + msktxtNumeroInicio.Text + " - " + msktxtNumeroFin.Text + ")";

                            // SegmentoCalles newSegmentoCalles = new SegmentoCalles(segmentoNombre, Convert.ToInt32(msktxtNumeroInicio.Text),
                            //Convert.ToInt32(msktxtNumeroFin.Text), null,
                            //calleBiz.GetById((Int32)((cmbCalles.SelectedValue))),
                            //subZonaEntreCallesBiz.GetById((Int32)(cmbSubZonas.SelectedValue)));

                            segmentoCalleBiz.Add(segmentoNombre, Convert.ToInt32(msktxtNumeroInicio.Text),
                                Convert.ToInt32(msktxtNumeroFin.Text), Convert.ToInt32(cmbCalles.SelectedValue), Convert.ToInt32(cmbSubZonas.SelectedValue));

                            msktxtNumeroInicio.Text = "";
                            msktxtNumeroFin.Text = "";
                            ListarAll();
                            break;
                        }

                    case SubEstado.Editar:
                        {
                            Int32 Idsegmento = int.Parse(dtgListado.SelectedRows[0].Cells["Id"].Value.ToString());
                            segmentoCalleBiz.Edit(Idsegmento, Convert.ToInt32(msktxtNumeroInicio.Text), Convert.ToInt32(msktxtNumeroFin.Text), Convert.ToInt32(cmbCalles.SelectedValue), Convert.ToInt32(cmbSubZonas.SelectedValue));

                            msktxtNumeroInicio.Text = "";
                            msktxtNumeroFin.Text = "";
                            ListarAll();
                            break;
                        }
                }

                EstablecerEstado(Estado.Informacion);
            }

        }

        private void Accion_Cancelar()
        {
            msktxtNumeroInicio.Text = "";
            msktxtNumeroFin.Text = "";
            EstablecerEstado(Estado.Informacion);
            txtTextoBusqueda.Focus();
        }

        private void Accion_Buscar()
        {
            string textoBusqueda = txtTextoBusqueda.Text;

            Int32 localidad;
            if (cmbFiltroLocalidad.SelectedValue != null && Int32.TryParse(cmbFiltroLocalidad.SelectedValue.ToString(), out localidad))
            {

                if (textoBusqueda != "")
                {
                    var segmentos = from s in segmentoCalleBiz.GetByNombreAndLocalidad(textoBusqueda, localidad)
                                    select new
                                    {
                                        Id = s.Id,
                                        Nombre = s.Nombre,
                                        Inicio = s.SegmentoInicio_Numero,
                                        Fin = s.SegmentoFin_Numero,
                                        Calle = s.Calle.Nombre,
                                        SubZona = s.SubZonaEntreCalles.Nombre
                                    };

                    dtgListado.DataSource = segmentos.ToList();
                }
                else
                    txtTextoBusqueda.Focus();
            }
            else
            {
                dtgListado.DataSource = null;
            }
        }

        private void txtTextoBusqueda_DoOnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { Accion_Buscar(); }

        }

        private void msktxtCalleInicio_DoOnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { Accion_Aceptar(); }
        }

        private void msktxtCalleFin_DoOnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { Accion_Aceptar(); }
        }

        private void msktxtNumeroInicio_DoOnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { Accion_Aceptar(); }
        }

        private void msktxtNumeroFin_DoOnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { Accion_Aceptar(); }
        }

        private void Accion_Imprimir()
        {
            //Cursor.Current = Cursors.WaitCursor;
            //DataTable tablaImpresion = new DataTable();
            //tablaImpresion.Columns.Add(new DataColumn("Id", Type.GetType("System.String")));
            //tablaImpresion.Columns.Add(new DataColumn("Nombre", Type.GetType("System.String")));

            //foreach (DataGridViewRow rw in dtgListado.Rows)
            //{
            //    DataRow dr = tablaImpresion.NewRow();
            //    dr["Id"] = 1;
            //    dr["Nombre"] = rw.Cells["Nombre"].ToString();
            //    //TODO: TERMINAR

            //    tablaImpresion.Rows.Add(dr);
            //}
            //SimpleReportViewer viewer = new SimpleReportViewer();
            //viewer.dataSource = tablaImpresion;
            //VenetoDigital.UI.Reportes.RptSegmentosCalles rpt = new Reportes.RptSegmentosCalles();
            //viewer.ShowReport(rpt);
            //Cursor.Current = Cursors.Default;
        }

        private void ABMSegmentoCalless_KeyDown(object sender, KeyEventArgs e)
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
            Int32 localidad;
            if (Int32.TryParse(cmbFiltroLocalidad.SelectedValue.ToString(), out localidad))
            {
                var segmentos = from s in  segmentoCalleBiz.GetAllByLocalidad(localidad)
                                select new
                                {
                                    Id = s.Id,
                                    Nombre = s.Nombre,
                                    Inicio = s.SegmentoInicio_Numero,
                                    Fin = s.SegmentoFin_Numero,
                                    Calle = s.Calle.Nombre,
                                    SubZona = s.SubZonaEntreCalles.Nombre
                                };

                dtgListado.DataSource =segmentos.ToList();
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

        private void cmbFiltroProvincia_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    if (cmbFiltroProvincia.SelectedValue != null)
                    {
                        RellenarComboBoxLoc(cmbFiltroProvincia.Text);
                        cmbFiltroLocalidad.Focus();
                    }
                    else
                    {
                        MessageBox.Show("No Selecciono Provincia");
                    }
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
                        CargarComboboxCalles();
                        CargarComboboxSubZonas();
                        ListarAll();
                    }
                    else
                    {
                        MessageBox.Show("No Selecciono Localidad");
                    }

                    break;
            }
        }

        private void msktxtNumeroInicio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar))
            {
                e.Handled = false;
            }
            else if (Char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void msktxtNumeroFin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar))
            {
                e.Handled = false;
            }
            else if (Char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void ABMSegmentosCalles_Load(object sender, EventArgs e)
        {
            Int32 idLocalidad = Convert.ToInt32(confiBiz.GetByNombre("Localidad"));
            RellenarComboBoxProv();
            RellenarComboBoxLoc(cmbFiltroProvincia.Text);

            cmbSubZonas.DataSource = subZonaEntreCallesBiz.GetByLocalidad(Convert.ToInt32(idLocalidad));
            ListarAll();
            CargarComboboxCalles();

        }
    }
}
