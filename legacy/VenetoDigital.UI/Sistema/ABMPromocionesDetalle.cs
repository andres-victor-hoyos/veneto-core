using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;

namespace VenetoDigital.UI.ABMs_Grales
{
    public partial class ABMPromocionesDetalle : Form
    {
        bool esNueva;
        List<PromocionSimple> ListaPromocionSimple;
        List<PromocionConSeleccion> ListaPromocionConSeleccion;
        List<PromocionCombo> ListaPromocionCombo;
        Int32 idPromo;

        public ABMPromocionesDetalle(Int32 IdPromo)
        {
            esNueva = false;
            InitializeComponent();
            dtgProductos.AutoGenerateColumns = false;
            idPromo = IdPromo;
        }

        public ABMPromocionesDetalle()
        {
            esNueva = true;
            InitializeComponent();
            dtgProductos.AutoGenerateColumns = false;
        }

        private void frmABMPromocionesDetalle_Load(object sender, EventArgs e)
        {
            ListaPromocionSimple = new List<PromocionSimple>();
            ListaPromocionConSeleccion = new List<PromocionConSeleccion>();
            ListaPromocionCombo = new List<PromocionCombo>();
            if (!esNueva)
            {
                gbTipo.Enabled = false;
                CargarDatosPromocion();
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (rbSimple.Checked)
            {
                if (dtgProductos.SelectedRows.Count > 0)
                {
                    int index = dtgProductos.SelectedRows[0].Index;
                    ListaPromocionSimple.RemoveAt(index);
                    ListarPromocionSimple();
                }
            }
            else if (rbSeleccion.Checked)
            {
                if (dtgSeleccion.SelectedRows.Count > 0)
                {
                    int index = dtgSeleccion.SelectedRows[0].Index;
                    ListaPromocionConSeleccion.RemoveAt(index);
                    ListarPromocionConSeleccion();
                }
            }
            else if (rbCombo.Checked)
            {
                if (dtgCombo.SelectedRows.Count > 0)
                {
                    int index = dtgCombo.SelectedRows[0].Index;
                    ListaPromocionCombo.RemoveAt(index);
                    ListarPromocionCombo();
                }
            }


        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (rbSimple.Checked)
            {
                Pedidos.frmBusquedaProductos busqueda = new Pedidos.frmBusquedaProductos(false);
                Int32 IDproducto;
                DialogResult result = busqueda.ShowDialog(out IDproducto);
                if (result == System.Windows.Forms.DialogResult.OK)
                {
                    var context = new entidadesVenetoDigital(Conexion.GetConexion());
                    PromocionSimple newPPruducto = new PromocionSimple();
                    frmCantidad frcantidad = new frmCantidad();
                    Int32 cantidad;
                    if (frcantidad.ShowDialog(out cantidad) == System.Windows.Forms.DialogResult.OK)
                    {
                        newPPruducto.Cantidad = cantidad;
                    }
                    else
                    {
                        newPPruducto.Cantidad = 1;
                    }
                    Producto prod = new Producto();
                    prod.Id = IDproducto;
                    prod.Nombre = context.Producto.Where(o => o.Id == IDproducto).FirstOrDefault().Nombre;
                    context.Dispose();
                    newPPruducto.Producto = prod;
                    ListaPromocionSimple.Add(newPPruducto);
                }
                ListarPromocionSimple();
            }
            else if (rbSeleccion.Checked)
            {
                Pedidos.frmBusquedaProductos busqueda = new Pedidos.frmBusquedaProductos(false);
                Int32 IDproducto;
                DialogResult result = busqueda.ShowDialog(out IDproducto);
                if (result == System.Windows.Forms.DialogResult.OK)
                {
                    var context = new entidadesVenetoDigital(Conexion.GetConexion());
                    PromocionConSeleccion newPPruducto = new PromocionConSeleccion();                    
                    Producto prod = new Producto();
                    prod.Id = IDproducto;
                    prod.Nombre = context.Producto.Where(o => o.Id == IDproducto).FirstOrDefault().Nombre;
                    context.Dispose();
                    newPPruducto.Producto = prod;
                    ListaPromocionConSeleccion.Add(newPPruducto);
                }
                ListarPromocionConSeleccion();
            }
            else if (rbCombo.Checked)
            {
                Pedidos.frmBusquedaProductos busqueda = new Pedidos.frmBusquedaProductos(false);
                Int32 idProducto;
                DialogResult result = busqueda.ShowDialog(out idProducto);
                if (result == System.Windows.Forms.DialogResult.OK)
                {
                    var context = new entidadesVenetoDigital(Conexion.GetConexion());
                    PromocionCombo newPPruducto = new PromocionCombo();
                    frmColumna frcantidad = new frmColumna();
                    int[] cantidad;
                    if (frcantidad.ShowDialog(out cantidad) == System.Windows.Forms.DialogResult.OK)
                    {
                        newPPruducto.Cantidad = cantidad[1];
                        newPPruducto.Columna = cantidad[0];
                    }
                    else
                    {
                        return;
                    }
                    Producto prod = new Producto();
                    prod.Id = idProducto;
                    prod.Nombre = context.Producto.Where(o => o.Id == idProducto).FirstOrDefault().Nombre;
                    newPPruducto.Producto = prod;
                    ListaPromocionCombo.Add(newPPruducto);
                    context.Dispose();
                }
                ListarPromocionCombo();
            }
        }

        private void ListarPromocionCombo()
        {
            var prod = from r in ListaPromocionCombo
                       select new
                       {
                           Id = r.Id,
                           Nombrep = r.Producto.Nombre,
                           Cantidad = r.Cantidad,
                           Columna = r.Columna
                       };

            dtgCombo.DataSource = prod.ToList();

        }

        private void ListarPromocionConSeleccion()
        {
            var prod = from r in ListaPromocionConSeleccion
                       select new
                       {
                           Id = r.Id,
                           Nombrep = r.Producto.Nombre
                       };

            dtgSeleccion.DataSource = prod.ToList();

        }

        private void CargarDatosPromocion()
        {
            var contextCargaDatos = new entidadesVenetoDigital(Conexion.GetConexion());
            contextCargaDatos.ContextOptions.LazyLoadingEnabled = true;
            Promocion promocion = contextCargaDatos.Promocion.Where(o => o.Id == idPromo).FirstOrDefault();

            if (promocion.PromocionTipo.Nombre == PromocionTipo.Simple)
            {
                rbSimple.Checked = true;
                txtNombre.Text = promocion.Nombre;
                txtPrecioDelivery.Text = promocion.PrecioDelivery.ToString();
                txtPrecioMostrador.Text = promocion.PrecioMostrador.ToString();
                dtFechaInicio.Value = promocion.FechaInicio;
                dtFechaVencimiento.Value = promocion.FechaVencimiento;
                txtDescripcion.Text = promocion.Descripcion;
                ListaPromocionSimple.AddRange(promocion.PromocionSimple);                
                ListarPromocionSimple();
            }
            else if (promocion.PromocionTipo.Nombre == PromocionTipo.Seleccion)
            {
                rbSeleccion.Checked = true;
                txtNombre.Text = promocion.Nombre;
                txtPrecioDelivery.Text = promocion.PrecioDelivery.ToString();
                txtPrecioMostrador.Text = promocion.PrecioMostrador.ToString();
                dtFechaInicio.Value = promocion.FechaInicio;
                dtFechaVencimiento.Value = promocion.FechaVencimiento;
                txtDescripcion.Text = promocion.Descripcion;
                ListaPromocionConSeleccion.AddRange(promocion.PromocionConSeleccion);
                nudCantidad.Value = Convert.ToDecimal( promocion.Cantidad);
                ListarPromocionConSeleccion();            
            }

            else if (promocion.PromocionTipo.Nombre == PromocionTipo.Combo)
            {
                rbCombo.Checked = true;
                txtNombre.Text = promocion.Nombre;
                txtPrecioDelivery.Text = promocion.PrecioDelivery.ToString();
                txtPrecioMostrador.Text = promocion.PrecioMostrador.ToString();
                dtFechaInicio.Value = promocion.FechaInicio;
                dtFechaVencimiento.Value = promocion.FechaVencimiento;
                txtDescripcion.Text = promocion.Descripcion;
                ListaPromocionCombo.AddRange(promocion.PromocionCombo);                
                ListarPromocionCombo();
            }

            contextCargaDatos.Dispose();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            AccionAceptar();
        }

        private void AccionAceptar()
        {
            if (!ValidarCampos(txtPrecioDelivery) || !ValidarCampos(txtNombre))
                return;

            var context = new entidadesVenetoDigital(Conexion.GetConexion());

            if (esNueva)
            {
                if (rbSimple.Checked)
                {
                    if (ListaPromocionSimple.Count == 0)
                    {
                        MessageBox.Show("Selecione al menos 1 producto", "Seleciona productos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    Promocion promocion = new Promocion();
                    promocion.Nombre = txtNombre.Text;
                    promocion.FechaInicio = dtFechaInicio.Value;
                    promocion.FechaVencimiento = dtFechaVencimiento.Value;
                    promocion.Descripcion = txtDescripcion.Text;
                    promocion.PrecioDelivery = Convert.ToDecimal(txtPrecioDelivery.Text);
                    promocion.PrecioMostrador = Convert.ToDecimal(txtPrecioMostrador.Text);

                    promocion.PromocionTipo = context.PromocionTipo.
                        Where(o => o.Nombre == PromocionTipo.Simple).FirstOrDefault();

                    foreach (PromocionSimple prod in ListaPromocionSimple)
                    {
                        PromocionSimple promoprod = new PromocionSimple();
                        promoprod.Producto = context.Producto.Where(o => o.Id == prod.Producto.Id).FirstOrDefault();
                        promoprod.Cantidad = prod.Cantidad;
                        promocion.PromocionSimple.Add(promoprod);
                    }
                    context.Promocion.AddObject(promocion);
                }

                else if (rbSeleccion.Checked)
                {
                    if (ListaPromocionConSeleccion.Count == 0)
                    {
                        MessageBox.Show("Selecione al menos 1 producto", "Seleciona productos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    Promocion promocion = new Promocion();
                    promocion.Nombre = txtNombre.Text;
                    promocion.FechaInicio = dtFechaInicio.Value;
                    promocion.FechaVencimiento = dtFechaVencimiento.Value;
                    promocion.Descripcion = txtDescripcion.Text;
                    promocion.PrecioDelivery = Convert.ToDecimal(txtPrecioDelivery.Text);
                    promocion.PrecioMostrador = Convert.ToDecimal(txtPrecioMostrador.Text);
                    promocion.Cantidad = Convert.ToInt32(nudCantidad.Value);

                    promocion.PromocionTipo = context.PromocionTipo.
                        Where(o => o.Nombre == PromocionTipo.Seleccion).FirstOrDefault();

                    foreach (PromocionConSeleccion prod in ListaPromocionConSeleccion)
                    {
                        PromocionConSeleccion promoprod = new PromocionConSeleccion();
                        promoprod.Producto = context.Producto.Where(o => o.Id == prod.Producto.Id).FirstOrDefault();
                        promocion.PromocionConSeleccion.Add(promoprod);
                    }
                    context.Promocion.AddObject(promocion);
                }
                else if (rbCombo.Checked)
                {
                    if (ListaPromocionCombo.Count == 0)
                    {
                        MessageBox.Show("Selecione al menos 1 producto", "Seleciona productos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    Promocion promocion = new Promocion();
                    promocion.Nombre = txtNombre.Text;
                    promocion.FechaInicio = dtFechaInicio.Value;
                    promocion.FechaVencimiento = dtFechaVencimiento.Value;
                    promocion.Descripcion = txtDescripcion.Text;
                    promocion.PrecioDelivery = Convert.ToDecimal(txtPrecioDelivery.Text);
                    promocion.PrecioMostrador = Convert.ToDecimal(txtPrecioMostrador.Text);
                    promocion.PromocionTipo = context.PromocionTipo.Where(o => o.Nombre
                        == PromocionTipo.Combo).FirstOrDefault();

                    foreach (PromocionCombo prod in ListaPromocionCombo)
                    {
                        PromocionCombo promoprod = new PromocionCombo();
                        promoprod.Producto = context.Producto.Where(o => o.Id == prod.Producto.Id).FirstOrDefault();
                        promoprod.Cantidad = prod.Cantidad;
                        promoprod.Columna = prod.Columna;
                        promocion.PromocionCombo.Add(promoprod);
                    }
                    context.Promocion.AddObject(promocion);
                }
            }
            else
            {
                if (rbSimple.Checked)
                {
                    foreach (PromocionSimple prod in context.PromocionSimple.Where(o => o.Promocion.Id == idPromo).ToList())
                    {
                        context.PromocionSimple.DeleteObject(prod);
                    }
                    context.SaveChanges();

                    Promocion promocion = context.Promocion.Where(o => o.Id == idPromo).FirstOrDefault();
                    promocion.Nombre = txtNombre.Text;
                    promocion.FechaInicio = dtFechaInicio.Value;
                    promocion.FechaVencimiento = dtFechaVencimiento.Value;
                    promocion.Descripcion = txtDescripcion.Text;
                    promocion.PrecioDelivery = Convert.ToDecimal(txtPrecioDelivery.Text);
                    promocion.PrecioMostrador = Convert.ToDecimal(txtPrecioMostrador.Text);

                    foreach (PromocionSimple prod in ListaPromocionSimple)
                    {
                        PromocionSimple promoprod = new PromocionSimple();
                        promoprod.Producto = context.Producto.Where(o => o.Id == prod.Producto.Id).FirstOrDefault();
                        promoprod.Cantidad = prod.Cantidad;
                        promocion.PromocionSimple.Add(promoprod);
                    }

                }
                else if (rbSeleccion.Checked)
                {
                    foreach (PromocionConSeleccion prod in context.PromocionConSeleccion.Where(o => o.Promocion.Id == idPromo).ToList())
                    {
                        context.PromocionConSeleccion.DeleteObject(prod);
                    }
                    context.SaveChanges();

                    Promocion promocion = context.Promocion.Where(o => o.Id == idPromo).FirstOrDefault();
                    promocion.Nombre = txtNombre.Text;
                    promocion.FechaInicio = dtFechaInicio.Value;
                    promocion.FechaVencimiento = dtFechaVencimiento.Value;
                    promocion.Descripcion = txtDescripcion.Text;
                    promocion.PrecioDelivery = Convert.ToDecimal(txtPrecioDelivery.Text);
                    promocion.PrecioMostrador = Convert.ToDecimal(txtPrecioMostrador.Text);
                    promocion.Cantidad = Convert.ToInt32(nudCantidad.Value);

                    foreach (PromocionConSeleccion prod in ListaPromocionConSeleccion)
                    {
                        PromocionConSeleccion promoprod = new PromocionConSeleccion();
                        promoprod.Producto = context.Producto.Where(o => o.Id == prod.Producto.Id).FirstOrDefault();
                        promocion.PromocionConSeleccion.Add(promoprod);
                    }

                }
                else if (rbCombo.Checked)
                {

                    foreach (PromocionCombo prod in context.PromocionCombo.Where(o => o.Promocion.Id == idPromo).ToList())
                    {
                        context.PromocionCombo.DeleteObject(prod);
                    }
                    context.SaveChanges();

                    Promocion promocion = context.Promocion.Where(o => o.Id == idPromo).FirstOrDefault();
                    promocion.Nombre = txtNombre.Text;
                    promocion.FechaInicio = dtFechaInicio.Value;
                    promocion.FechaVencimiento = dtFechaVencimiento.Value;
                    promocion.Descripcion = txtDescripcion.Text;
                    promocion.PrecioDelivery = Convert.ToDecimal(txtPrecioDelivery.Text);
                    promocion.PrecioMostrador = Convert.ToDecimal(txtPrecioMostrador.Text);

                    foreach (PromocionCombo prod in ListaPromocionCombo)
                    {
                        PromocionCombo promoprod = new PromocionCombo();
                        promoprod.Producto = context.Producto.Where(o => o.Id == prod.Producto.Id).FirstOrDefault();
                        promoprod.Cantidad = prod.Cantidad;
                        promoprod.Columna = prod.Columna;
                        promocion.PromocionCombo.Add(promoprod);
                    }
                }
            }

            context.SaveChanges();
            context.Dispose();
            this.Close();
        } 

        private void ListarPromocionSimple()
        {
                var prod = from r in ListaPromocionSimple
                           select new
                           {
                               Id = r.Id,
                               Nombrep = r.Producto.Nombre,
                               Cantidad = r.Cantidad,
                           };

                dtgProductos.DataSource = prod.ToList();

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ABMPromocionesDetalle_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    break;
            }
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            AccionAceptar();
        }

        #region Validaciones de campos
        private bool ValidarCampos(TextBox texbox)
        {
            errorProvider1.Clear();
            bool bStatus = true;
            switch (texbox.Name)
            {
                case "txtPrecio":
                    decimal precio = 0;
                    if (txtPrecioDelivery.Text == "")
                    {
                        errorProvider1.SetError(txtPrecioDelivery, "Ingresar Precio");
                        bStatus = false;
                    }
                    else if (!decimal.TryParse(txtPrecioDelivery.Text, out precio))
                    {
                        errorProvider1.SetError(txtPrecioDelivery, "Ingresar Precio Correcto");
                        bStatus = false;
                    }
                    break;
                case "txtNombre":
                    if (txtNombre.Text == "")
                    {
                        errorProvider1.SetError(txtNombre, "Ingresar Nombre");
                        bStatus = false;
                    }
                    break;
            }
            return bStatus;
        }

        private void txtPrecio_Validating(object sender, CancelEventArgs e)
        {
            ValidarCampos(txtPrecioDelivery);
        }

        private void txtNombre_Validating(object sender, CancelEventArgs e)
        {
            ValidarCampos(txtNombre);
        }

        #endregion

        private void CambiarTipo()
        {
            if (rbSeleccion.Checked)
            {
                nudCantidad.Visible = true;
                lblCantidad.Visible = true;                
                dtgSeleccion.Visible = true;
                dtgProductos.Visible = false;
                dtgCombo.Visible = false;
            }

            if (rbSimple.Checked)
            {
                nudCantidad.Visible = false;
                lblCantidad.Visible = false;
                dtgSeleccion.Visible = false;
                dtgProductos.Visible = true;
                dtgCombo.Visible = false;
            }

            if (rbCombo.Checked)
            {
                nudCantidad.Visible = false;
                lblCantidad.Visible = false;
                dtgSeleccion.Visible = false;
                dtgProductos.Visible = false;
                dtgCombo.Visible = true;
            }
        }

        private void rbSimple_CheckedChanged(object sender, EventArgs e)
        {
            CambiarTipo();
        }

        private void rbSeleccion_CheckedChanged(object sender, EventArgs e)
        {
            CambiarTipo();
        }

        private void rbCombo_CheckedChanged(object sender, EventArgs e)
        {
            CambiarTipo();
        }
    }
}
