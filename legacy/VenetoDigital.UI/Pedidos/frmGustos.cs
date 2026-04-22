using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Objects.DataClasses;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Pedidos
{
    public partial class frmGustos : Form
    {
        List<Producto> GustosSeleccionados;
        Int32 cantidad;
        bool tieneGustosSeleccionables;
        string DescripcionProducto;


        public frmGustos(List<Producto> gustos, string nombreProducto, decimal precioMostrador, decimal precioDelivery, string Domicilio, string _DescripcionProducto)
        {
            GustosSeleccionados = gustos;
            InitializeComponent();
            DoActualizarGrilla();
            lblProducto.Text = nombreProducto;
            lblDomicilio.Text = Domicilio;
            lblPrecioMostrador.Text = precioMostrador.ToString("C2");
            lblPrecioDelivery.Text = precioDelivery.ToString("C2");
            ListarProductos();
            DescripcionProducto = _DescripcionProducto;
        }

        public frmGustos(List<Producto> gustosSeleccionados, string nombreProducto, decimal precioMostrador, decimal precioDelivery, EntityCollection<Producto> gustosSeleccionables, int _cantidad, string Domicilio, string _DescripcionProducto)
        {
            GustosSeleccionados = gustosSeleccionados;
            tieneGustosSeleccionables = true;
            cantidad = _cantidad;
            InitializeComponent();
            GustosSeleccionados = gustosSeleccionados;
            lblProducto.Text = nombreProducto;
            lblDomicilio.Text = Domicilio;
            lblPrecioMostrador.Text = precioMostrador.ToString("C2");
            lblPrecioDelivery.Text = precioDelivery.ToString("C2");
            DoActualizarGrilla();
            ListarProductos(gustosSeleccionables);
            DescripcionProducto = _DescripcionProducto;
        }

        private void ListarProductos(EntityCollection<Producto> gustos)
        {

            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            var ProductosFiltrados = from r in gustos
                                     select new { Id = r.Id, Codigo = r.Codigo, Nombre = r.Nombre };

            dtgListadoGustos.DataSource = ProductosFiltrados.ToList();
            lblCantidad.Text = ProductosFiltrados.Count().ToString();
            context.Dispose();

        }

        private void frmGustos_Load(object sender, EventArgs e)
        {
            txtCodigo.Focus();
            dtgListadoGustos.AutoGenerateColumns = false;
            dtgListadoSeleccionados.AutoGenerateColumns = false;
            VerificarInfo();

            if (!string.IsNullOrEmpty(DescripcionProducto))
            {
                pbDetalle.Visible = true;
                ttDetalle.SetToolTip(this.pbDetalle, DescripcionProducto);
            }
            else
            {
                pbDetalle.Visible = false;
                ttDetalle.RemoveAll();
            }
        }

        private void ListarProductos()
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                var ProductosFiltrados = from r in context.Producto.Where(o => o.SubFamilia.Familia.Nombre == Familia.Gustos && o.FechaBaja == null).ToList()
                                         select new { Id = r.Id, Codigo = r.Codigo, Nombre = r.Nombre };

                dtgListadoGustos.DataSource = ProductosFiltrados.ToList();
                lblCantidad.Text = ProductosFiltrados.Count().ToString();
            }
        }

        private void DoActualizarGrilla()
        {
            if (GustosSeleccionados.Count > 0)
            {
                var listprod = from p in GustosSeleccionados.ToList()
                               select new
                               {
                                   Id = p.Id,
                                   Codigo = p.Codigo,
                                   Nombre = p.Nombre
                               };
                dtgListadoSeleccionados.DataSource = listprod.ToList();
            }
            else
            {
                dtgListadoSeleccionados.DataSource = null;
            }
        }

        private void txtCodigo_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    AgregarGusto();
                    break;

                case Keys.Escape:
                    this.Close();
                    break;
            }
        }

        public DialogResult ShowDialog(out List<Producto> result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = GustosSeleccionados;
            return dialogResult;
        }

        private void dtgListadoGustos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (tieneGustosSeleccionables && GustosSeleccionados.Count < cantidad)
            {
                int idprod = Convert.ToInt32(dtgListadoGustos.SelectedRows[0].Cells["Id"].Value);
                AgregarGusto(idprod);
                txtCodigo.Focus();
            }
            else if (!tieneGustosSeleccionables)
            {
                int idprod = Convert.ToInt32(dtgListadoGustos.SelectedRows[0].Cells["Id"].Value);
                AgregarGusto(idprod);
                txtCodigo.Focus();
            }
        }

        private void AgregarGusto()
        {
            lblImagenAdvertencia.Visible = false;
            lblStock.Text = "";
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;

                if (!tieneGustosSeleccionables)
                {
                    int codigo = 0;
                    if (int.TryParse(txtCodigo.Text, out codigo))
                    {
                        Producto producto = context.Producto
                            .Where(o => o.FechaBaja == null && o.Codigo.Equals(txtCodigo.Text)
                            && o.SubFamilia.Familia.Nombre == Familia.Gustos).FirstOrDefault();

                        if (producto != null)
                        {
                            decimal baldes = Math.Round(producto.Stock / Global.PromedioBalde, 2);
                            lblStock.Text = producto.Stock.ToString() + "Kgs. / " + baldes.ToString() + " Baldes aprox.";
                            lblImagenAdvertencia.Visible = producto.Stock <= producto.StockMinimo;
                            GustosSeleccionados.Add(producto);
                            txtCodigo.Text = "";
                            DoActualizarGrilla();
                            VerificarInfo();
                        }

                    }
                    else
                    {
                        var listaBusqueda = from r in context.Producto
                            .Where(o => o.FechaBaja == null && o.Nombre.Contains(txtCodigo.Text)
                            && o.SubFamilia.Familia.Nombre == Familia.Gustos).ToList()
                                            select new { Id = r.Id, Codigo = r.Codigo, Nombre = r.Nombre };

                        dtgListadoGustos.DataSource = listaBusqueda.ToList();
                        lblCantidad.Text = listaBusqueda.Count().ToString();
                    }
                }
                else if (tieneGustosSeleccionables && GustosSeleccionados.Count < cantidad)
                {

                    bool estaEnGrilla = false; ;
                    foreach (DataGridViewRow row in dtgListadoGustos.Rows)
                    {
                        if (row.Cells["Codigo"].Value.ToString().Equals(txtCodigo.Text))
                        {
                            estaEnGrilla = true;
                            break;
                        }
                    }

                    if (estaEnGrilla)
                    {
                        Producto producto = context.Producto
                        .Where(o => o.FechaBaja == null && o.Codigo.Equals(txtCodigo.Text)).FirstOrDefault();

                        if (producto != null)
                        {
                            lblStock.Text = producto.Stock.ToString();
                            lblImagenAdvertencia.Visible = producto.Stock <= producto.StockMinimo;
                            GustosSeleccionados.Add(producto);
                            txtCodigo.Text = "";
                            DoActualizarGrilla();
                            VerificarInfo();
                        }
                    }
                }
                context.Dispose();
            }
        }

        private void AgregarGusto(int IdProd)
        {
            lblImagenAdvertencia.Visible = false;
            lblStock.Text = "";
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                Producto producto = context.Producto
                                                .Where(o => o.Id == IdProd).SingleOrDefault();

                if (!tieneGustosSeleccionables)
                {
                    if (producto != null)
                    {
                        decimal baldes = Math.Round(producto.Stock / Global.PromedioBalde, 2);
                        lblStock.Text = producto.Stock.ToString() + "Kgs. / " + baldes.ToString() + " Baldes aprox.";
                        lblImagenAdvertencia.Visible = producto.Stock <= producto.StockMinimo;
                        GustosSeleccionados.Add(producto);
                        txtCodigo.Text = "";
                        DoActualizarGrilla();
                        VerificarInfo();
                    }
                }
                else if (tieneGustosSeleccionables && GustosSeleccionados.Count < cantidad)
                {

                    bool estaEnGrilla = false; ;
                    foreach (DataGridViewRow row in dtgListadoGustos.Rows)
                    {
                        if (row.Cells["Id"].Value.ToString() == IdProd.ToString())
                        {
                            estaEnGrilla = true;
                            break;
                        }
                    }

                    if (estaEnGrilla)
                    {

                        if (producto != null)
                        {
                            lblStock.Text = producto.Stock.ToString();
                            lblImagenAdvertencia.Visible = producto.Stock <= producto.StockMinimo;
                            GustosSeleccionados.Add(producto);
                            txtCodigo.Text = "";
                            DoActualizarGrilla();
                            VerificarInfo();
                        }
                    }
                }
                context.Dispose();
            }

        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (GustosSeleccionados.Count == 0)
            {
                MessageBox.Show("Seleccione al menos 1 gusto", "Seleccionar gustos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (tieneGustosSeleccionables && GustosSeleccionados.Count < cantidad)
            {
                MessageBox.Show("Tiene que seleccionar " + cantidad.ToString() + " gustos", "Seleccionar gustos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void dtgListadoGustos_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    if (dtgListadoGustos.SelectedRows.Count != 0)
                    {
                        if (tieneGustosSeleccionables && GustosSeleccionados.Count < cantidad)
                        {
                            int idprod = Convert.ToInt32(dtgListadoGustos.SelectedRows[0].Cells["Id"].Value);
                            AgregarGusto(idprod);
                            txtCodigo.Focus();
                        }
                        else if (!tieneGustosSeleccionables)
                        {
                            int idprod = Convert.ToInt32(dtgListadoGustos.SelectedRows[0].Cells["Id"].Value);
                            AgregarGusto(idprod);
                            txtCodigo.Focus();
                        }

                    }
                    break;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private void dtgListadoSeleccionados_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Delete:
                    Int32 idGusto = dtgListadoSeleccionados.SelectedRows[0].Index;
                    GustosSeleccionados.RemoveAt(idGusto);
                    DoActualizarGrilla();
                    break;
            }

            VerificarInfo();
        }

        private void frmGustos_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    this.Close();
                    break;
            }
        }

        void VerificarInfo()
        {
            lblInfo.Visible = dtgListadoSeleccionados.Rows.Count > 0 ? true : false;
        }

        private void pbDetalle_MouseHover(object sender, EventArgs e)
        {
            ttDetalle.Show(ttDetalle.GetToolTip(pbDetalle), pbDetalle);
        }
    }
}
