using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Productos
{
    public partial class frmDetalleProductos : Form
    {
        Int32 idProducto;
        Int32 idProductoDependiente;
        string codigoInicial;

        public frmDetalleProductos(Int32 _idProduct)
        {
            InitializeComponent();
            idProducto = _idProduct;
            if (idProducto == 0)
                MostrarCodigosTentativos();
        }

        private void frmDetalleProductos_Load(object sender, EventArgs e)
        {
            CargarCombo();
            CargarDatosProducto();
        }

        private void CargarDatosProducto()
        {
            if (idProducto != 0)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                context.ContextOptions.LazyLoadingEnabled = true;
                Producto producto = context.Producto.Where(o => o.Id == idProducto).FirstOrDefault();
                this.Text = this.Text + " " + producto.Nombre.ToUpper();
                codigoInicial = producto.Codigo;

                if (producto.SubFamilia.Nombre == SubFamilia.AGranel)
                {
                    gbPeso.Enabled = true;
                    txtPeso.Text = producto.Peso.ToString();
                }

                //FAMILIA GUSTOS  NO PUEDE AGREGAR INGREDIENTES Y TIENE EL TOTAL DE BALDES ABIERTOS
                if (producto.SubFamilia.Familia.Nombre == Familia.Gustos)
                {
                    gbDepositos.Enabled = true;
                    txtAbiertos.Text = producto.BaldesAbiertos.ToString();

                    foreach (Control ct in tbpGustosSel.Controls)
                    {
                        ct.Enabled = false;
                    }

                    foreach (Control ct in tbpIngredientes.Controls)
                    {
                        ct.Enabled = false;
                    }
                }
                else
                {
                    gbDepositos.Enabled = false;
                }


                if (!string.IsNullOrEmpty(producto.Descripcion))
                    txtDescripcion.Text = producto.Descripcion;

                txtNombre.Text = producto.Nombre;
                txtCodigo.Text = producto.Codigo;
                txtCodFabrica.Text = producto.CodigoFabrica;
                txtCodigoDeBarras.Text = producto.Codigo_de_Barras;
                //COMBOS
                cmbFamilia.SelectedValue = producto.SubFamilia.Familia.Id;
                cmbSubFamilia.DataSource = context.SubFamilia.Where(o => o.Familia.Id == producto.SubFamilia.Familia.Id).ToList();
                cmbSubFamilia.SelectedValue = producto.SubFamilia.Id;
                txtStockTotal.Text = producto.Stock.ToString();
                txtMinimo.Text = producto.StockMinimo.ToString();
                txtMaximo.Text = producto.StockMaximo.ToString();
                txtPrecioDelivery.Text = producto.PrecioDelivery.ToString();
                txtPrecioMostrador.Text = producto.PrecioMostrador.ToString();
                txtDescuentoMostrador.Text = producto.DescuentoPorcentaje.ToString();
                txtAbreviaturaFiscal.Text = producto.DescripcionAbreviada != null ? producto.DescripcionAbreviada : string.Empty;

                if (producto.ProductoGusto.Count > 0)
                    txtCantidadGustosSeleccionables.Text = producto.CantidadaSeleccionar.ToString();

                if (producto.ProductoDependiente != null)
                {
                    gbStock.Enabled = false;
                    txtStockTotal.Text = string.Empty;
                    txtMinimo.Text = string.Empty;
                    txtMaximo.Text = string.Empty;
                    gbPeso.Enabled = false;
                    ndCantidad.Enabled = true;
                    lblProductoDependiente.Text = producto.ProductoDependiente.ToString();
                    ndCantidad.Value = producto.Descontar;
                }

                //SECCION INGREDIENTES                  
                foreach (Ingrediente ingrediente in producto.Ingrediente)
                {
                    dtgIngredientes.Rows.Add(ingrediente.IngredienteProducto.Id, ingrediente.IngredienteProducto.ToString(), ingrediente.Cantidad);
                }

                if (producto.ProductoGusto.Count > 0)
                {
                    foreach (Producto gusto in producto.ProductoGusto)
                    {
                        dtgGustoSeleccionables.Rows.Add(gusto.Id, gusto.Nombre);
                    }
                }

                context.Dispose();
            }
            gbPeso.Enabled = cmbFamilia.Text == Familia.AGranel;
        }

        private void CargarCombo()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            cmbFamilia.DataSource = context.Familia.ToList();
            Int32 idSubfamilia = Convert.ToInt32(cmbFamilia.SelectedValue);
            cmbSubFamilia.DataSource = context.SubFamilia.Where(o => o.Familia.Id == idSubfamilia).ToList();
            context.Dispose();
        }

        private void frmDetalleProductos_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    break;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnAgregarIngrediente_Click(object sender, EventArgs e)
        {
            Pedidos.frmBusquedaProductos busqueda = new Pedidos.frmBusquedaProductos(false);
            Int32 idP;
            DialogResult result = busqueda.ShowDialog(out idP);
            if (result == System.Windows.Forms.DialogResult.OK)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Producto prod = context.Producto.Where(o => o.Id == idP).FirstOrDefault();
                dtgIngredientes.Rows.Add(prod.Id, prod.Nombre.ToString()
                    , "1");
                context.Dispose();
            }

        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                context.ContextOptions.LazyLoadingEnabled = true;

                if (!(ValidarCampos(txtCodigo) && ValidarCampos(txtNombre)))
                    return;

                if (context.Producto.Any(o => o.Codigo.Equals(txtCodigo.Text.Trim())
                    && o.FechaBaja == null) && idProducto == 0)
                {
                    MessageBox.Show("Ya existe el codigo", "Seleccione codigo diferente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (txtPeso.Text == string.Empty && cmbSubFamilia.Text == SubFamilia.AGranel)
                {
                    MessageBox.Show("Tiene que especificar el peso de los produtos A Granel ", "Ingrese Peso del Producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                errorProvider.Clear();

                if (idProducto != 0)
                {

                    foreach (Ingrediente ing in context.Ingrediente.Where(o => o.Producto.Id == idProducto))
                    {
                        context.Ingrediente.DeleteObject(ing);
                    }

                    Producto producto = context.Producto.Where(o => o.Id == idProducto).FirstOrDefault();

                    producto.Nombre = txtNombre.Text;
                    producto.Codigo = txtCodigo.Text;
                    producto.CodigoFabrica = txtCodFabrica.Text;
                    producto.Codigo_de_Barras = txtCodigoDeBarras.Text;
                    producto.SubFamilia = context.SubFamilia.Where(o => o.Id == (Int32)(cmbSubFamilia.SelectedValue)).FirstOrDefault();
                    producto.DescripcionAbreviada = string.IsNullOrEmpty(txtAbreviaturaFiscal.Text) ? null : txtAbreviaturaFiscal.Text;

                    if (!string.IsNullOrEmpty(txtDescripcion.Text))
                        producto.Descripcion = txtDescripcion.Text;
                    decimal delivery = 0;
                    if (decimal.TryParse(txtPrecioDelivery.Text, out delivery))
                        producto.PrecioDelivery = delivery;

                    decimal mostrador = 0;
                    if (decimal.TryParse(txtPrecioMostrador.Text, out mostrador))
                        producto.PrecioMostrador = mostrador;

                    decimal cantidad = 0;
                    if (decimal.TryParse(txtStockTotal.Text, out cantidad))
                        producto.Stock = cantidad;

                    decimal minimo = 0;
                    if (decimal.TryParse(txtMinimo.Text, out minimo))
                        producto.StockMinimo = minimo;

                    decimal maximo = 0;
                    if (decimal.TryParse(txtMaximo.Text, out maximo))
                        producto.StockMaximo = maximo;

                    decimal peso = 0;
                    if (gbPeso.Enabled && decimal.TryParse(txtPeso.Text, out peso))
                        producto.Peso = peso;

                    decimal descuentoMostrador = 0;
                    if (txtDescuentoMostrador.Text != string.Empty && decimal.TryParse(txtDescuentoMostrador.Text, out descuentoMostrador))
                        producto.DescuentoPorcentaje = descuentoMostrador;

                    if (idProductoDependiente != 0)
                    {
                        producto.ProductoDependiente = context.Producto.Where(o => o.Id == idProductoDependiente).FirstOrDefault();
                        producto.Descontar = Convert.ToInt32(ndCantidad.Value);
                    }
                    else
                        producto.ProductoDependiente = null;

                    foreach (DataGridViewRow rw in dtgIngredientes.Rows)
                    {
                        Ingrediente ing = new Ingrediente();
                        ing.Cantidad = Convert.ToDecimal(rw.Cells["Cantidad"].Value.ToString().Replace(",", "."));
                        Int32 idp = Convert.ToInt32(rw.Cells["_IdProducto"].Value);
                        ing.IngredienteProducto = context.Producto.Where(o => o.Id == idp).FirstOrDefault();
                        producto.Ingrediente.Add(ing);
                    }

                    producto.ProductoGusto.Clear();

                    if (dtgGustoSeleccionables.RowCount > 0)
                    {
                        int cantidadGseleccionable = 1;
                        int.TryParse(txtCantidadGustosSeleccionables.Text, out cantidadGseleccionable);
                        producto.CantidadaSeleccionar = cantidadGseleccionable;

                        foreach (DataGridViewRow rw in dtgGustoSeleccionables.Rows)
                        {
                            Int32 idp = Convert.ToInt32(rw.Cells["_IdProductoGS"].Value);
                            Producto selecc = context.Producto.Where(o => o.Id == idp).FirstOrDefault();
                            producto.ProductoGusto.Add(selecc);
                        }
                    }
                    else
                    {
                        producto.CantidadaSeleccionar = null;
                    }

                    if (producto.SubFamilia.Familia.Nombre == Familia.Gustos)
                        producto.BaldesAbiertos = short.TryParse(txtAbiertos.Text, out short baldesAbiertos) ? baldesAbiertos : (short)0;



                    //GUARDO LOS DATOS
                    context.SaveChanges();
                    this.Close();
                }
                else
                {
                    Producto producto = new Producto();
                    producto.Nombre = txtNombre.Text;
                    producto.Codigo = txtCodigo.Text;
                    producto.CodigoFabrica = txtCodFabrica.Text;
                    producto.Codigo_de_Barras = txtCodigoDeBarras.Text;
                    producto.SubFamilia = context.SubFamilia.Where(o => o.Id == (Int32)(cmbSubFamilia.SelectedValue)).FirstOrDefault();
                    producto.CodigoIntersucursal = Guid.NewGuid();
                    producto.DescripcionAbreviada = string.IsNullOrEmpty(txtAbreviaturaFiscal.Text) ? null : txtAbreviaturaFiscal.Text;

                    if (!string.IsNullOrEmpty(txtDescripcion.Text))
                        producto.Descripcion = txtDescripcion.Text;

                    decimal delivery = 0;
                    if (decimal.TryParse(txtPrecioDelivery.Text, out delivery))
                        producto.PrecioDelivery = delivery;

                    decimal mostrador = 0;
                    if (decimal.TryParse(txtPrecioMostrador.Text, out mostrador))
                        producto.PrecioMostrador = mostrador;


                    decimal cantidad = 0;
                    if (decimal.TryParse(txtStockTotal.Text, out cantidad))
                        producto.Stock = cantidad;

                    decimal minimo = 0;
                    if (decimal.TryParse(txtMinimo.Text, out minimo))
                        producto.StockMinimo = minimo;

                    decimal maximo = 0;
                    if (decimal.TryParse(txtMaximo.Text, out maximo))
                        producto.StockMaximo = maximo;

                    decimal peso = 0;
                    if (gbPeso.Enabled && decimal.TryParse(txtPeso.Text, out peso))
                        producto.Peso = peso;

                    decimal descuentoMostrador = 0;
                    if (txtDescuentoMostrador.Text != string.Empty && decimal.TryParse(txtDescuentoMostrador.Text, out descuentoMostrador))
                        producto.DescuentoPorcentaje = descuentoMostrador;

                    if (idProductoDependiente != 0)
                    {
                        producto.ProductoDependiente = context.Producto.Where(o => o.Id == idProductoDependiente).FirstOrDefault();
                        producto.Descontar = Convert.ToInt32(ndCantidad.Value);
                    }
                    else
                        producto.ProductoDependiente = null;

                    foreach (DataGridViewRow rw in dtgIngredientes.Rows)
                    {
                        Ingrediente ing = new Ingrediente();
                        ing.Cantidad = Convert.ToDecimal(rw.Cells["Cantidad"].Value.ToString().Replace(".", ","));
                        Int32 idp = Convert.ToInt32(rw.Cells["_IdProducto"].Value);
                        ing.IngredienteProducto = context.Producto.Where(o => o.Id == idp).FirstOrDefault();
                        producto.Ingrediente.Add(ing);
                    }


                    if (dtgGustoSeleccionables.RowCount > 0)
                    {
                        int cantidadGseleccionable = 1;
                        int.TryParse(txtCantidadGustosSeleccionables.Text, out cantidadGseleccionable);
                        producto.CantidadaSeleccionar = cantidadGseleccionable;

                        foreach (DataGridViewRow rw in dtgGustoSeleccionables.Rows)
                        {
                            Int32 idp = Convert.ToInt32(rw.Cells["_IdProductoGS"].Value);
                            Producto selecc = context.Producto.Where(o => o.Id == idp).FirstOrDefault();
                            producto.ProductoGusto.Add(selecc);
                        }
                    }

                    context.SaveChanges();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                try
                {
                    var context = new entidadesVenetoDigital(Conexion.GetConexion());
                    Error error = new Error();
                    error.Fecha = DateTime.Now;

                    string innerMsg = ex.InnerException != null ? ex.InnerException.Message : string.Empty;
                    error.Descripcion = ex.Message + " " + innerMsg;
                    error.Pantalla = this.Name;
                    error.UserId = Global.Usuario;
                    context.Error.AddObject(error);
                    context.SaveChanges();
                    context.Dispose();
                }
                catch { }
                MessageBox.Show("Se ha producido un error", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void cmbFamilia_SelectionChangeCommitted(object sender, EventArgs e)
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            cmbSubFamilia.DataSource = context.SubFamilia.Where(o => o.Familia.Id == (Int32)(cmbFamilia.SelectedValue)).ToList();
            context.Dispose();

            gbPeso.Enabled = cmbFamilia.Text == Familia.AGranel;

            if (cmbFamilia.Text == Familia.Gustos)
            {
                foreach (Control ct in tbpGustosSel.Controls)
                {
                    ct.Enabled = false;
                }

                foreach (Control ct in tbpIngredientes.Controls)
                {
                    ct.Enabled = false;
                }
            }
            else
            {
                foreach (Control ct in tbpGustosSel.Controls)
                {
                    ct.Enabled = true;
                }

                foreach (Control ct in tbpIngredientes.Controls)
                {
                    ct.Enabled = true;
                }
            }

        }

        private void btnDescontar_Click(object sender, EventArgs e)
        {
            Pedidos.frmBusquedaProductos busqueda = new Pedidos.frmBusquedaProductos(false);//
            Int32 idProducto;
            DialogResult result = busqueda.ShowDialog(out idProducto);
            if (result == System.Windows.Forms.DialogResult.OK)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                idProductoDependiente = idProducto;
                lblProductoDependiente.Text = context.Producto.Where(o => o.Id == idProducto).FirstOrDefault().ToString();
                gbStock.Enabled = false;
                txtStockTotal.Text = string.Empty;
                txtMinimo.Text = string.Empty;
                txtMaximo.Text = string.Empty;
                gbPeso.Enabled = false;
                ndCantidad.Enabled = true;

            }
            else
                idProductoDependiente = 0;
        }

        private void btnDeseleccionar_Click(object sender, EventArgs e)
        {
            gbStock.Enabled = true;
            txtStockTotal.Text = string.Empty;
            txtMinimo.Text = string.Empty;
            txtMaximo.Text = string.Empty;
            gbPeso.Enabled = true;
            idProductoDependiente = 0;
            lblProductoDependiente.Text = "Sin Producto";
            ndCantidad.Enabled = false;
        }

        public IEnumerable<int> FindMissing(List<int> list)
        {
            if (list.Count == 0)
                list.Add(1);

            // Sorting the list
            list.Sort();

            // First number of the list
            var firstNumber = list.First();

            // Last number of the list
            var lastNumber = list.Last();

            // Range that contains all numbers in the interval
            // [ firstNumber, lastNumber ]
            var range = Enumerable.Range(firstNumber, lastNumber - firstNumber);

            // Getting the set difference
            var missingNumbers = range.Except(list);

            return missingNumbers;
        }

        private bool ValidarCampos(TextBox texbox)
        {
            bool bStatus = true;

            if (texbox.Text == "")
            {
                errorProvider.SetError(texbox, "Ingresar Dato");
                bStatus = false;
            }
            return bStatus;

        }

        private void lstCodigosTentativos_MouseClick(object sender, MouseEventArgs e)
        {
            if (lstCodigosTentativos.SelectedItem != null)
            {
                txtCodigo.Text = lstCodigosTentativos.SelectedItem.ToString();
            }
            txtCodigo.Focus();
        }

        private void btnBorrarIngrediente_Click(object sender, EventArgs e)
        {
            if (dtgIngredientes.SelectedRows.Count > 0)
                dtgIngredientes.Rows.RemoveAt(dtgIngredientes.SelectedRows[0].Index);
        }

        private void btnAgregarGustos_Click(object sender, EventArgs e)
        {
            Pedidos.frmBusquedaProductos busqueda = new Pedidos.frmBusquedaProductos(false);
            Int32 idP;
            DialogResult result = busqueda.ShowDialog(out idP);
            if (result == System.Windows.Forms.DialogResult.OK)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                Producto prod = context.Producto.Where(o => o.Id == idP).FirstOrDefault();
                dtgGustoSeleccionables.Rows.Add(prod.Id, prod.Nombre.ToString());
                context.Dispose();
            }

        }

        private void btnQuitarGusto_Click(object sender, EventArgs e)
        {
            if (dtgGustoSeleccionables.SelectedRows.Count > 0)
                dtgGustoSeleccionables.Rows.RemoveAt(dtgGustoSeleccionables.SelectedRows[0].Index);
        }

        private void MostrarCodigosTentativos()
        {
            if (txtCodigo.TextLength == 0)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                List<Producto> productos = context.Producto.Where(o => o.FechaBaja == null).ToList();
                List<int> lstCodigos = new List<int>();
                int cod;
                foreach (Producto pro in productos)
                {
                    if (int.TryParse(pro.Codigo, out cod))
                    {
                        lstCodigos.Add(cod);
                    }
                }
                List<int> nuevalista = FindMissing(lstCodigos).ToList();
                lstCodigosTentativos.DataSource = nuevalista.Take(50).ToList();
                lstCodigosTentativos.Visible = true;
                lblTentativos.Visible = true;
                context.Dispose();
            }

        }

        private void txtAbreviaturaFiscal_MouseHover(object sender, EventArgs e)
        {
            ttMensaje.SetToolTip(txtAbreviaturaFiscal, "Si este campo no tiene ningún texto, se imprimirá en ticket fiscal el nombre del producto.\rSe pueden ingresar hasta 20 letras.");

        }

        private void txtCodigo_Leave(object sender, EventArgs e)
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                if (txtCodigo.Text != codigoInicial && !string.IsNullOrEmpty(txtCodigo.Text))
                {
                    Producto p = context.Producto.Where(o => o.Codigo == txtCodigo.Text).FirstOrDefault();

                    if (p != null)
                    {
                        MessageBox.Show("El código " + txtCodigo.Text + " esta asociado al producto " + p.Nombre + ".", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtCodigo.Focus();
                        txtCodigo.Text = string.Empty;
                    }
                }
            }

        }
    }
}
