using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using VenetoDigital.EF;

using System.Linq;
using VenetoDigital.Busines;

namespace VenetoDigital.UI
{
    public partial class ABMMoviles : ABMBase
    {
        private enum SubEstado { Agregar, Editar, Eliminar }
        private SubEstado subEstado;
        private DataTable tablaImpresion = new DataTable();

        public ABMMoviles()
        {
            InitializeComponent();
            dtgListado.EditMode = DataGridViewEditMode.EditProgrammatically;
            dtgListado.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(ABMMovil_KeyDown);
            tablaImpresion.Columns.Add(new DataColumn("Numero", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Nombre", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Direccion", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Telefono1", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Telefono2", Type.GetType("System.String")));

        }

        private void ListarAllMoviles()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            var moviles = from r in context.Persona.OfType<Movil>().Where(o => o.FechaBaja == null).ToList()
                          select new { Id = r.Id, Numero = r.Numero, Nombre = r.Nombre + " " + r.Apellido, Direccion = r.Direccion, Telefono = r.Telefono1, Celular = r.Telefono2 };
            dtgListado.DataSource = moviles.OrderBy(o => o.Numero).ToList();
            OcultarColumnas();
            context.Dispose();
        }

        private void OcultarColumnas()
        {
            if (dtgListado.Rows.Count != 0)
            {
                dtgListado.Columns["Id"].Visible = false;
            }
        }

        private void Accion_Imprimir()
        {
            //Cursor.Current = Cursors.WaitCursor;
            //foreach (DataGridViewRow rw in dtgListado.Rows)
            //{
            //    DataRow dr = tablaImpresion.NewRow();
            //    dr["Numero"] = rw.Cells["Numero"].Value;
            //    dr["Nombre"] = rw.Cells["Nombre"].Value;
            //    dr["Direccion"] = rw.Cells["Direccion"].Value;
            //    dr["Telefono1"] = rw.Cells["Telefono"].Value;
            //    dr["Telefono2"] = rw.Cells["Celular"].Value;
            //    tablaImpresion.Rows.Add(dr);
            //}
            //SimpleReportViewer viewer = new SimpleReportViewer();
            //viewer.dataSource = tablaImpresion;
            //VenetoDigital.UI.Reportes.RptMoviles rpt = new Reportes.RptMoviles();
            //viewer.ShowReport(rpt);
            //Cursor.Current = Cursors.Default;
        }

        private void ABMMovil_KeyDown(object sender, KeyEventArgs e)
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

        private void Accion_Agregar()
        {
            txtNumero.Enabled = true;
            subEstado = SubEstado.Agregar;
            base.EstablecerEstado(Estado.Edicion);
            txtNumero.Focus();
        }

        private void Accion_Editar()
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                subEstado = SubEstado.Editar;
                int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                Movil m = context.Persona.OfType<Movil>().Where(o => o.Id == ID).SingleOrDefault();
                txtNumero.Text = m.Numero.ToString();
                txtNombre.Text = m.Nombre;
                txtApellido.Text = m.Apellido;
                txtDireccion.Text = m.Direccion;
                txtTelefono1.Text = m.Telefono1;
                txtTelefono2.Text = m.Telefono2;
                txtEmail.Text = m.Email;
                EstablecerEstado(Estado.Edicion);
                txtNumero.Focus();
            }
        }

        private void Accion_Cancelar()
        {
            LimpiarTXT();
            EstablecerEstado(Estado.Informacion);
            txtTextoBusqueda.Focus();
        }

        private void LimpiarTXT()
        {
            txtNumero.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtDireccion.Text = string.Empty;
            txtTelefono1.Text = string.Empty;
            txtTelefono2.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtApellido.Text = string.Empty;
            txtNumero.Enabled = false;
        }

        private void Accion_Aceptar()
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                switch (subEstado)
                {
                    case SubEstado.Agregar:
                        {
                            Int32 numero = Convert.ToInt32(txtNumero.Text);
                            if (context.Persona.OfType<Movil>().Any(c => c.FechaBaja == null && c.Numero == numero))
                            {
                                MessageBox.Show("No se puede agregar. Ya existe una Movil con dicho nombre y/o número.");
                                LimpiarTXT();
                            }
                            else
                            {
                                Movil newentidad = new Movil();
                                newentidad.Direccion = txtDireccion.Text;
                                newentidad.Telefono1 = txtTelefono1.Text;
                                newentidad.Telefono2 = txtTelefono2.Text;
                                newentidad.Apellido = txtApellido.Text;
                                newentidad.Email = txtEmail.Text;
                                newentidad.Nombre = txtNombre.Text;
                                newentidad.Numero = Convert.ToInt32(txtNumero.Text);
                                context.Persona.AddObject(newentidad);
                                context.SaveChanges();
                                context.Dispose();
                                LimpiarTXT();
                                ListarAllMoviles();
                            }
                            break;
                        }
                    case SubEstado.Editar:
                        {

                            int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                            Movil entidadSeleccionada = context.Persona.OfType<Movil>().Where(s => s.Id == ID).FirstOrDefault();
                            entidadSeleccionada.Direccion = txtDireccion.Text;
                            entidadSeleccionada.Telefono1 = txtTelefono1.Text;
                            entidadSeleccionada.Telefono2 = txtTelefono2.Text;
                            entidadSeleccionada.Apellido = txtApellido.Text;
                            entidadSeleccionada.Email = txtEmail.Text;
                            entidadSeleccionada.Nombre = txtNombre.Text;
                            context.SaveChanges();
                            context.Dispose();
                            LimpiarTXT();
                            ListarAllMoviles();
                            break;
                        }
                }
                EstablecerEstado(Estado.Informacion);
            }
        }

        private void Accion_Eliminar()
        {
            if (MessageBox.Show("Esta seguro que desea eliminar el Movil " + dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString().Trim() + " ", "Atencion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                {
                    int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                    MovilBiz biz = new MovilBiz();

                    if (biz.GetMovilesAbiertos().Any(o => o.Id == ID))
                        MessageBox.Show("El Móvil " + dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString().Trim() + " se encuentra abierto.\rEs necesario cerrarlo antes de borrarlo.", "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                    {
                        Movil obj = context.Persona.OfType<Movil>().Where(s => s.Id == ID).FirstOrDefault();
                        obj.FechaBaja = DateTime.Now;
                        obj.Numero = -obj.Numero;
                        context.SaveChanges();
                    }
                }
            }

            ListarAllMoviles();
            txtTextoBusqueda.Focus();
        }

        private void Accion_Buscar()
        {
            string textoBusqueda = txtTextoBusqueda.Text;
            Int32 Num;

            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {

                if (textoBusqueda != "")
                {
                    dtgListado.DataSource = null;

                    if (Int32.TryParse(textoBusqueda, out Num))
                    {
                        var moviles = from r in context.Persona.OfType<Movil>().Where(o => o.FechaBaja == null
                            && o.Numero == Num).ToList()
                                      select new
                                      {
                                          Id = r.Id,
                                          Numero = r.Numero,
                                          Nombre = r.Nombre + " " + r.Apellido,
                                          Direccion = r.Direccion,
                                          Telefono = r.Telefono1,
                                          Celular = r.Telefono2
                                      };
                        dtgListado.DataSource = moviles.OrderBy(o => o.Numero).ToList();

                    }
                    else
                    {
                        var moviles = from r in context.Persona.OfType<Movil>().Where(o => o.FechaBaja == null
                            && o.Nombre.Contains(textoBusqueda)).ToList()
                                      select new
                                      {
                                          Id = r.Id,
                                          Numero = r.Numero,
                                          Nombre = r.Nombre + " " + r.Apellido,
                                          Direccion = r.Direccion,
                                          Telefono = r.Telefono1,
                                          Celular = r.Telefono2
                                      };
                        dtgListado.DataSource = moviles.OrderBy(o => o.Numero).ToList();
                    }

                }
                else
                {
                    ListarAllMoviles();
                    txtTextoBusqueda.Focus();
                }
            }

            if (dtgListado.RowCount > 0)
                OcultarColumnas();
        }

        private void txtTextoBusqueda_DoOnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { Accion_Buscar(); }

        }

        private void txtNombre_DoOnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { Accion_Aceptar(); }
        }


        protected override void botonBarraAgregar_Click(object sender, EventArgs e) { Accion_Agregar(); }

        protected override void botonBarraEditar_Click(object sender, EventArgs e) { Accion_Editar(); }

        protected override void botonBarraEliminar_Click(object sender, EventArgs e) { Accion_Eliminar(); }

        protected override void botonBarraBuscar_Click(object sender, EventArgs e) { Accion_Buscar(); }

        protected override void botonBarraImprimir_Click(object sender, EventArgs e) { Accion_Imprimir(); }

        protected override void botonBarraAceptar_Click(object sender, EventArgs e) { Accion_Aceptar(); }

        protected override void botonBarraCancelar_Click(object sender, EventArgs e) { Accion_Cancelar(); }

        protected override void txtTextoBusqueda_KeyDown(object sender, KeyEventArgs e) { txtTextoBusqueda_DoOnKeyDown(e); }

        private void txtNombre_KeyDown(object sender, KeyEventArgs e) { txtNombre_DoOnKeyDown(e); }

        private void ABMMoviles_Load(object sender, EventArgs e)
        {
            ListarAllMoviles();
        }
    }
}
