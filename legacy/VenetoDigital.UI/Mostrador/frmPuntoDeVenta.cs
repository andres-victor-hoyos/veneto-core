using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.CrossCutting.Security;
using VenetoDigital.EF;
using VenetoDigital.EF.Partial_Clasess;
using VenetoDigital.UI.Fiscal;
using VenetoDigital.UI.ImpresionComandas;
using VenetoDigital.UI.Moviles;
using VenetoDigital.UI.Pedidos;

namespace VenetoDigital.UI.Mostrador
{
    public partial class frmPuntoDeVenta : Form
    {
        private const string LedLimpiar = "0C";
        private const string LedAbajo = "0A";
        List<DatosItemGusto> gustosSeleccionados;
        int idTipoLista;
        DatosPedido datosPedido;
        DatosItem datosItem;
        bool stockUnico;
        Control control;
        bool verDelivery;
        PedidoBiz pedidoBiz;
        PersonaBiz personaBiz;

        public frmPuntoDeVenta()
        {
            InitializeComponent();
            dtgListado.AutoGenerateColumns = false;
            dtgPedidos.AutoGenerateColumns = false;


#if (!DEBUG)
            if (Seteos.Default.ServidorDeTickets)
            {
                timer1.Enabled = true;
                timer1.Tick += new EventHandler(timer1_Tick);
            }
#endif

        }

        //1ER PASO
        private void txtCodigo_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    var context = new entidadesVenetoDigital(Conexion.GetConexion());
                    context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                    String codProducto = txtCodProducto.Text;

                    //SI NO EXISTE RETORNO
                    if (string.IsNullOrEmpty(codProducto) || !context.Producto.Any(o => o.Codigo == codProducto && o.FechaBaja == null))
                    {
                        lblProducto.Text = "No existe";
                        lblStock.Text = string.Empty;
                        lblImagenAdvertencia.Visible = false;
                        pbDetalle.Visible = false;
                        ttDetalle.RemoveAll();
                        return;
                    }
                    else
                    {
                        Producto producto = context.Producto
                            .Include("SubFamilia")
                            .Include("SubFamilia.Familia")
                            .Include("ProductoGusto")
                            .Include("ProductoDependiente")
                            .Where(o => o.Codigo == codProducto && o.FechaBaja == null).FirstOrDefault();

                        if (!string.IsNullOrEmpty(producto.Descripcion))
                        {
                            pbDetalle.Visible = true;
                            ttDetalle.SetToolTip(this.pbDetalle, producto.Descripcion);
                        }
                        else
                        {
                            pbDetalle.Visible = false;
                            ttDetalle.RemoveAll();
                        }


                        if (!Global.VentaGranelHabilitada
                            && producto.SubFamilia.Nombre == SubFamilia.AGranel)
                        {
                            lblProducto.Text = "No existe";
                            lblStock.Text = string.Empty;
                            lblImagenAdvertencia.Visible = false;
                            pbDetalle.Visible = false;
                            ttDetalle.RemoveAll();
                            return;
                        }

                        lblStock.Text = producto.ProductoDependiente == null ? producto.Stock.ToString() : producto.ProductoDependiente.Stock.ToString();
                        lblImagenAdvertencia.Visible = producto.Stock <= producto.StockMinimo;

                        datosItem = new DatosItem();

                        lblProducto.Text = producto.Nombre;
                        if (producto.SubFamilia.Nombre == SubFamilia.AGranel)
                        {
                            if (stockUnico)
                            {

                                if (gustosSeleccionados != null && gustosSeleccionados.Count > 0)
                                    datosItem.DatosItemGusto = gustosSeleccionados.ToList();

                                List<Producto> gustos = new List<Producto>();
                                frmGustos frm = new frmGustos(gustos, producto.Nombre, producto.PrecioMostrador, producto.PrecioDelivery, string.Empty, producto.Descripcion);
                                if (frm.ShowDialog(out gustos) == DialogResult.Cancel)
                                {
                                    txtCantidad.Text = string.Empty;
                                    txtPrecio.Text = string.Empty;
                                    txtCodProducto.Text = "";
                                    lblProducto.Text = "";
                                    return;
                                }
                                else
                                {
                                    foreach (Producto prod in gustos)
                                    {
                                        DatosItemGusto gusto = new DatosItemGusto();
                                        gusto.IdProducto = prod.Id;
                                        gusto.ProductoNombre = prod.Nombre;
                                        datosItem.DatosItemGusto.Add(gusto);
                                    }
                                }
                            }
                        }
                        else if (producto.ProductoGusto.Count() > 0)
                        {
                            List<Producto> gustos = new List<Producto>();
                            frmGustos frm = new frmGustos(new List<Producto>(), producto.Nombre, producto.PrecioMostrador, producto.PrecioDelivery, producto.ProductoGusto, (int)producto.CantidadaSeleccionar, string.Empty, producto.Descripcion);
                            if (frm.ShowDialog(out gustos) == DialogResult.Cancel)
                            {
                                txtCantidad.Text = string.Empty;
                                txtPrecio.Text = string.Empty;
                                txtCodProducto.Text = "";
                                lblProducto.Text = "";
                                return;
                            }
                            else
                            {
                                foreach (Producto prod in gustos)
                                {
                                    DatosItemGusto gusto = new DatosItemGusto();
                                    gusto.IdProducto = prod.Id;
                                    gusto.ProductoNombre = prod.Nombre;
                                    datosItem.DatosItemGusto.Add(gusto);
                                }
                            }
                        }

                        datosItem.ProductoNombre = producto.Nombre;
                        datosItem.IdProducto = producto.Id;
                        datosItem.ProductoCodigo = producto.Codigo;
                        datosItem.DescripcionAbreviada = producto.DescripcionAbreviada;
                        //LE AGREGO EL IMPORTE QUE  CORRESPONDE SEGUN EL TIPO DE LISTADO
                        string tipoLista = cmbLista.SelectedValue.ToString();
                        decimal precioUnitario = PrecioBiz.GetPrecioProducto(tipoLista, producto);

                        //Cargas los gustos en temporal para no perderlos
                        gustosSeleccionados = new List<DatosItemGusto>(datosItem.DatosItemGusto);

                        lblInfoDescuento.Text = Strings.TextoDescuentoAhorroProducto;
                        lblInfoDescuento.Visible = false;

                        decimal descuentoPorcentaje = producto.DescuentoPorcentaje;
                        if (tipoLista == "2" && descuentoPorcentaje > 0)
                        {
                            decimal importeOriginal = precioUnitario;
                            decimal importeADescontar = (descuentoPorcentaje * precioUnitario) / 100;
                            decimal importeFinalConDescuento = precioUnitario - importeADescontar;

                            precioUnitario = importeFinalConDescuento;
                            lblInfoDescuento.Visible = true;
                            lblInfoDescuento.Text = string.Format(Strings.TextoDescuentoAhorroProducto, importeOriginal.ToString("C2"),
                                                                                                        descuentoPorcentaje.ToString(),
                                                                                                        importeADescontar.ToString("C2"));
                        }

                        datosItem.PrecioUnitario = precioUnitario;
                        //MUESTRO EL PRECIO EN EL TXT
                        txtPrecio.Text = precioUnitario.ToString("C2");


                        //SETEO CANTIDAD DEFAULT                    
                        txtCantidad.ReadOnly = false;
                        txtCantidad.Text = "1";
                        txtCantidad.Focus();

                        break;
                    }
            }
        }

        //2DO PASO
        private void txtCantidad_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    if (datosPedido == null)
                        datosPedido = new DatosPedido();
                    datosPedido.FormaDePago = FormaDePago.Efectivo;

                    Int32 cantidad;
                    if (Int32.TryParse(txtCantidad.Text, out cantidad))
                    {
                        datosItem.Cantidad = cantidad;
                    }
                    else
                    {
                        datosItem.Cantidad = 1;
                        txtCantidad.Text = "1";
                    }

                    //BLANQUEO LOS DATOS PARA BUSCAR UN ITEM NUEVO
                    txtCodProducto.Text = String.Empty;
                    txtCantidad.Text = String.Empty;
                    txtPrecio.Text = String.Empty;
                    //DESHABILITO NUEVAMNETE LOS TXTS
                    txtCantidad.ReadOnly = true;
                    //AGREGO AL PEDIDO
                    datosPedido.DatosItem.Add(datosItem);
                    //AGREGO EL MONTO TOTAL DEL PEDIDO
                    datosPedido.PrecioTotal = datosPedido.PrecioTotal + (datosItem.PrecioUnitario * datosItem.Cantidad);
                    ActualizarMonto();
                    //LIMPIO EL NUMBRE DEL PROD DEL LBL
                    lblProducto.Text = String.Empty;
                    lblStock.Text = string.Empty;
                    lblInfoDescuento.Visible = false;
                    lblImagenAdvertencia.Visible = false;
                    ListarAll();
                    txtCodProducto.Focus();
                    break;
            }
        }

        private void ListarAll()
        {
            var items = from item in datosPedido.DatosItem.ToList()
                        select new DatosPedido
                        {
                            Producto = item.IsPromo ? item.PromoNombre : item.ProductoNombre,
                            PrecioUnitario = item.IsPromo ? item.PrecioPromo.ToString("C2") : item.PrecioUnitario.ToString("C2"),
                            Cantidad = item.IsPromo ? "1" : item.Cantidad.ToString(),
                            Observacion = item.IsPromo ? "Promocion" : item.Observacion,
                            esPromo = item.IsPromo,
                            PrecioModificado = item.PrecioModificado,
                            SubTotal = item.Subtotal.ToString("C2")
                        };

            dtgListado.DataSource = items.ToList();
        }

        private void ActualizarMonto()
        {
            lblPrecio.Text = datosPedido.PrecioTotal.ToString("C2");
            MostarTotalEnLed(datosPedido.PrecioTotal.ToString("C2"));
        }

        private void DeshabilitarControles()
        {
            dtgListado.DataSource = null;
            lblPrecio.Text = "0.00";
            txtCodProducto.Focus();
            datosPedido = null;
            txtCodProducto.Text = string.Empty;
            txtCantidad.Text = string.Empty;
            txtPrecio.Text = string.Empty;
            LimpiarTotalEnLed();
        }

        private void LimpiarTotalEnLed()
        {
            try
            {
                if (Seteos.Default.LedActivo)
                {
                    SerialPort sport = new SerialPort(Seteos.Default.PuertoLed, 9600, Parity.None, 8, StopBits.One);
                    try
                    {
                        sport.Open();
                        sport.Write(FromHex(LedLimpiar));
                        sport.Write("heladosveneto.com");
                    }
                    catch (Exception ex)
                    {
                        ErrorBiz.SaveError(ex, "Impresion de precion en led", Global.Usuario);
                    }
                    finally
                    {
                        sport.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorBiz.SaveError(ex, "Impresion de precion en led", Global.Usuario);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Desea cancelar el ticket en edición?", "Mostrador", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                datosPedido = null;
                DeshabilitarControles();
            }
        }

        private void frmPuntoDeVenta_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {

                case Keys.F5:
                    CerrarTicket();
                    break;

                case Keys.F3:

                    if (MessageBox.Show("Desea cancelar el ticket en edición?", "Mostrador", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        datosPedido = null;
                        DeshabilitarControles();
                    }
                    break;

                case Keys.F8:
                    BuscarProductos();
                    break;

                case Keys.F6:
                    BuscarProductosRanking();
                    break;

                case Keys.F11:
                    AgregarPromocionAlPedido();
                    break;

                case Keys.F2:
                    AbrirDelivery();
                    break;

                case Keys.F12:
                    ImprimirPendientesFiscales();
                    break;
            }
        }

        private void BuscarProductosRanking()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
            datosItem = new DatosItem();
            Int32 idProducto;
            frmBusquedaProductosRanking buscarProductos = new frmBusquedaProductosRanking();

            if (buscarProductos.ShowDialog(out idProducto) == DialogResult.OK)
            {
                Producto producto = context.Producto
                    .Include("SubFamilia")
                    .Include("ProductoGusto")
                    .Include("ProductoDependiente")
                    .Where(o => o.Id == idProducto).FirstOrDefault();
                lblProducto.Text = producto.Nombre;
                txtCodProducto.Text = producto.Codigo;
                datosItem = new DatosItem();

                if (producto.SubFamilia.Nombre == SubFamilia.AGranel)
                {
                    if (stockUnico)//VALIDA STOCK UNICO
                    {
                        if (gustosSeleccionados != null && gustosSeleccionados.Count > 0)
                            datosItem.DatosItemGusto = gustosSeleccionados.ToList();

                        List<Producto> gustos = new List<Producto>();
                        frmGustos frm = new frmGustos(gustos, producto.Nombre, producto.PrecioMostrador, producto.PrecioDelivery, string.Empty, producto.Descripcion);
                        if (frm.ShowDialog(out gustos) == DialogResult.Cancel)
                        {
                            txtCantidad.Text = string.Empty;
                            txtPrecio.Text = string.Empty;
                            txtCodProducto.Text = "";
                            lblProducto.Text = "";
                            return;
                        }
                        else
                        {
                            foreach (Producto prod in gustos)
                            {
                                DatosItemGusto gusto = new DatosItemGusto();
                                gusto.IdProducto = prod.Id;
                                gusto.ProductoNombre = prod.Nombre;
                                datosItem.DatosItemGusto.Add(gusto);
                            }
                        }
                    }
                }
                else if (producto.ProductoGusto.Count() > 0)
                {
                    List<Producto> gustos = new List<Producto>();
                    frmGustos frm = new frmGustos(new List<Producto>(), producto.Nombre, producto.PrecioMostrador, producto.PrecioDelivery, producto.ProductoGusto, (int)producto.CantidadaSeleccionar, string.Empty, producto.Descripcion);
                    if (frm.ShowDialog(out gustos) == DialogResult.Cancel)
                    {
                        txtCantidad.Text = string.Empty;
                        txtPrecio.Text = string.Empty;
                        txtCodProducto.Text = "";
                        lblProducto.Text = "";
                        return;
                    }
                    else
                    {
                        foreach (Producto prod in gustos)
                        {
                            DatosItemGusto gusto = new DatosItemGusto();
                            gusto.IdProducto = prod.Id;
                            gusto.ProductoNombre = prod.Nombre;
                            datosItem.DatosItemGusto.Add(gusto);
                        }
                    }
                }

                datosItem.ProductoNombre = producto.Nombre;
                datosItem.IdProducto = producto.Id;
                datosItem.PrecioUnitario = PrecioBiz.GetPrecioProducto(cmbLista.SelectedValue.ToString(), producto);
                datosItem.DescripcionAbreviada = producto.DescripcionAbreviada;

                //Cargas los gustos en temporal para no perderlos
                //gustosSeleccionados = new List<DatosItemGusto>(datosItem.DatosItemGusto);

                //LE AGREGO EL IMPORTE QUE  CORRESPONDE SEGUN EL TIPO DE LISTADO
                decimal precioUnitario = PrecioBiz.GetPrecioProducto(cmbLista.SelectedValue.ToString(), producto);

                lblInfoDescuento.Text = Strings.TextoDescuentoAhorroProducto;
                lblInfoDescuento.Visible = false;

                decimal descuentoPorcentaje = producto.DescuentoPorcentaje;
                string tipoLista = cmbLista.SelectedValue.ToString();
                if (tipoLista == "2" && descuentoPorcentaje > 0)
                {
                    decimal importeOriginal = precioUnitario;
                    decimal importeADescontar = (descuentoPorcentaje * precioUnitario) / 100;
                    decimal importeFinalConDescuento = precioUnitario - importeADescontar;

                    precioUnitario = importeFinalConDescuento;
                    lblInfoDescuento.Visible = true;
                    lblInfoDescuento.Text = string.Format(Strings.TextoDescuentoAhorroProducto, importeOriginal.ToString("C2"),
                                                                                                descuentoPorcentaje.ToString(),
                                                                                                importeADescontar.ToString("C2"));
                }

                datosItem.PrecioUnitario = precioUnitario;
                //MUESTRO EL PRECIO EN EL TXT
                txtPrecio.Text = precioUnitario.ToString("C2");
                //SETEO CANTIDAD DEFAULT                    
                txtCantidad.ReadOnly = false;
                txtCantidad.Text = "1";
                txtCantidad.Focus();

                lblStock.Text = producto.ProductoDependiente == null ? producto.Stock.ToString() : producto.ProductoDependiente.Stock.ToString();
                lblImagenAdvertencia.Visible = producto.Stock <= producto.StockMinimo;

                if (!string.IsNullOrEmpty(producto.Descripcion))
                {
                    pbDetalle.Visible = true;
                    ttDetalle.SetToolTip(this.pbDetalle, producto.Descripcion);
                }
                else
                {
                    pbDetalle.Visible = false;
                    ttDetalle.RemoveAll();
                }

            }
            context.Dispose();

        }

        private void BuscarProductos()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
            datosItem = new DatosItem();
            Int32 idProducto;
            frmBusquedaProductos buscarProductos = new frmBusquedaProductos(false);

            if (buscarProductos.ShowDialog(out idProducto) == DialogResult.OK)
            {
                Producto producto = context.Producto
                    .Include("SubFamilia")
                    .Include("ProductoGusto")
                    .Include("ProductoDependiente")
                    .Where(o => o.Id == idProducto).FirstOrDefault();
                lblProducto.Text = producto.Nombre;
                txtCodProducto.Text = producto.Codigo;
                datosItem = new DatosItem();

                if (producto.SubFamilia.Nombre == SubFamilia.AGranel)
                {
                    if (stockUnico)//VALIDA STOCK UNICO
                    {
                        if (gustosSeleccionados != null && gustosSeleccionados.Count > 0)
                            datosItem.DatosItemGusto = gustosSeleccionados.ToList();

                        List<Producto> gustos = new List<Producto>();
                        frmGustos frm = new frmGustos(gustos, producto.Nombre, producto.PrecioMostrador, producto.PrecioDelivery, string.Empty, producto.Descripcion);
                        if (frm.ShowDialog(out gustos) == DialogResult.Cancel)
                        {
                            txtCantidad.Text = string.Empty;
                            txtPrecio.Text = string.Empty;
                            txtCodProducto.Text = "";
                            lblProducto.Text = "";
                            return;
                        }
                        else
                        {
                            foreach (Producto prod in gustos)
                            {
                                DatosItemGusto gusto = new DatosItemGusto();
                                gusto.IdProducto = prod.Id;
                                gusto.ProductoNombre = prod.Nombre;
                                datosItem.DatosItemGusto.Add(gusto);
                            }
                        }
                    }
                }
                else if (producto.ProductoGusto.Count() > 0)
                {
                    List<Producto> gustos = new List<Producto>();
                    frmGustos frm = new frmGustos(new List<Producto>(), producto.Nombre, producto.PrecioMostrador, producto.PrecioDelivery, producto.ProductoGusto, (int)producto.CantidadaSeleccionar, string.Empty, producto.Descripcion);
                    if (frm.ShowDialog(out gustos) == DialogResult.Cancel)
                    {
                        txtCantidad.Text = string.Empty;
                        txtPrecio.Text = string.Empty;
                        txtCodProducto.Text = "";
                        lblProducto.Text = "";
                        return;
                    }
                    else
                    {
                        foreach (Producto prod in gustos)
                        {
                            DatosItemGusto gusto = new DatosItemGusto();
                            gusto.IdProducto = prod.Id;
                            gusto.ProductoNombre = prod.Nombre;
                            datosItem.DatosItemGusto.Add(gusto);
                        }
                    }
                }

                datosItem.ProductoNombre = producto.Nombre;
                datosItem.IdProducto = producto.Id;
                datosItem.PrecioUnitario = PrecioBiz.GetPrecioProducto(cmbLista.SelectedValue.ToString(), producto);
                datosItem.DescripcionAbreviada = producto.DescripcionAbreviada;

                //Cargas los gustos en temporal para no perderlos
                //gustosSeleccionados = new List<DatosItemGusto>(datosItem.DatosItemGusto);

                //LE AGREGO EL IMPORTE QUE  CORRESPONDE SEGUN EL TIPO DE LISTADO
                decimal precioUnitario = PrecioBiz.GetPrecioProducto(cmbLista.SelectedValue.ToString(), producto);

                lblInfoDescuento.Text = Strings.TextoDescuentoAhorroProducto;
                lblInfoDescuento.Visible = false;

                decimal descuentoPorcentaje = producto.DescuentoPorcentaje;
                string tipoLista = cmbLista.SelectedValue.ToString();
                if (tipoLista == "2" && descuentoPorcentaje > 0)
                {
                    decimal importeOriginal = precioUnitario;
                    decimal importeADescontar = (descuentoPorcentaje * precioUnitario) / 100;
                    decimal importeFinalConDescuento = precioUnitario - importeADescontar;

                    precioUnitario = importeFinalConDescuento;
                    lblInfoDescuento.Visible = true;
                    lblInfoDescuento.Text = string.Format(Strings.TextoDescuentoAhorroProducto, importeOriginal.ToString("C2"),
                                                                                                descuentoPorcentaje.ToString(),
                                                                                                importeADescontar.ToString("C2"));
                }

                datosItem.PrecioUnitario = precioUnitario;
                //MUESTRO EL PRECIO EN EL TXT
                txtPrecio.Text = precioUnitario.ToString("C2");
                //SETEO CANTIDAD DEFAULT                    
                txtCantidad.ReadOnly = false;
                txtCantidad.Text = "1";
                txtCantidad.Focus();

                lblStock.Text = producto.ProductoDependiente == null ? producto.Stock.ToString() : producto.ProductoDependiente.Stock.ToString();
                lblImagenAdvertencia.Visible = producto.Stock <= producto.StockMinimo;

                if (!string.IsNullOrEmpty(producto.Descripcion))
                {
                    pbDetalle.Visible = true;
                    ttDetalle.SetToolTip(this.pbDetalle, producto.Descripcion);
                }
                else
                {
                    pbDetalle.Visible = false;
                    ttDetalle.RemoveAll();
                }

            }
            context.Dispose();
        }

        private void frmPuntoDeVenta_Load(object sender, EventArgs e)
        {
            pedidoBiz = new PedidoBiz();
            personaBiz = new PersonaBiz();
            control = txtCodProducto;
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.Configuracion.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                context.ControlDeshabilitado.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                stockUnico = context.Configuracion.Where(o => o.Nombre == "HabilitarStockUnico").FirstOrDefault().Valor == "True" ? true : false;
                cmbLista.SelectedIndex = 1;
                verDelivery = !context.ControlDeshabilitado.Any(o => o.Nombre == "bRecepciondePedidos" && o.Perfil.Any(r => r.Id == Global.Perfil));
                btnDelivery.Visible = verDelivery;
                lblf2.Visible = verDelivery;
                cmbLista.Enabled = verDelivery;
            }


            CargarUltimasVentas();

            if (!Seteos.Default.ServidorDeTickets)
            {
                gbFotter.Visible = false;
                lblImpresionTicket.Visible = false;
            }

            txtCodProducto.Focus();

            try
            {
                var fiscalContext = new Context(new Print());
                fiscalContext.SetStrategy((TipoFacturacion)FiscalInfo.Default.TipoFacturacion);
                fiscalContext.SetearUsuarioenTiquetFiscal(Global.UsuarioNombre);


            }
            catch (Exception ex)
            {
                ErrorBiz.SaveError(ex, this.Name, Global.Usuario);
            }

            LimpiarTotalEnLed();

        }

        private void CargarUltimasVentas()
        {
            List<Venta> ultimasVentas = CajaBiz.GetUltimasVentas(4);
            int cont = 0;
            rbtUltimasVentas.Clear();
            foreach (Venta v in ultimasVentas)
            {
                if (cont == 0)
                {
                    rbtUltimasVentas.SelectionColor = Color.Red;
                    rbtUltimasVentas.AppendText((v.Importe.ToString("C2") + " " + GetProductosStringFromPedido(v.Pedido)).PadRight(55, ' ').Substring(0, 51));
                }
                else
                {
                    rbtUltimasVentas.SelectionColor = Color.FromArgb(0, 199, 0);
                    rbtUltimasVentas.AppendText((Environment.NewLine + v.Importe.ToString("C2") + " " + GetProductosStringFromPedido(v.Pedido)).PadRight(55, ' ').Substring(0, 51));
                }
                cont++;
            }
        }

        private string GetProductosStringFromPedido(Pedido pedido)
        {
            string productos = "";
            foreach (PedidoItem item in pedido.PedidoItem)
            {
                productos = (productos == "") ? item.Producto.Nombre :
                                                String.Format("{0} + {1}", productos, item.Producto.Nombre);
            }
            return productos;
        }

        private void btnCerrarTicket_Click(object sender, EventArgs e)
        {
            CerrarTicket();
        }

        private void CerrarTicket()
        {
            if (dtgListado.RowCount > 0)
            {
                frmPago pago = new frmPago(datosPedido);
                DialogResult result = pago.ShowDialog();
                if (result == DialogResult.OK)
                {
                    DateTime fechaActual = DateTime.Now;
                    var context = new entidadesVenetoDigital(Conexion.GetConexion());
                    Pedido p = new Pedido();
                    p.FechaCargaPedido = fechaActual;
                    p.FechaEntrega = fechaActual;
                    p.FormaDePago = context.FormaDePago.Where(o => o.Nombre == datosPedido.FormaDePago).FirstOrDefault();
                    p.PedidoTipo = context.PedidoTipo.Where(o => o.Nombre == PedidoTipo.Mostrador).FirstOrDefault();
                    p.PrecioModificado = datosPedido.PrecioModificado;
                    p.PrecioTotal = datosPedido.PrecioTotal;
                    p.Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).FirstOrDefault();
                    p.Rechazo = context.Rechazos.Where(o => o.Nombre == Rechazo.Entregado).FirstOrDefault();
                    p.EstadoPedido = context.EstadoPedido.Where(o => o.Nombre == EstadoPedido.EntregadoyPagado).FirstOrDefault();
                    p.Pagado = true;
                    p.Sistema = context.PedidoSistema.Where(o => o.Id == PedidoSistema.Local).FirstOrDefault();

                    switch (datosPedido.FormaDePago)
                    {
                        case FormaDePago.Bono:
                            p.Bono = new Bono();
                            p.Bono.Fecha = fechaActual;
                            p.Bono.Nombre = datosPedido.Bono.Nombre;
                            p.Bono.Apellido = datosPedido.Bono.Apellido;
                            p.Bono.Email = datosPedido.Bono.Email;
                            p.Bono.Importe = datosPedido.PrecioTotal;
                            p.Bono.Legajo = datosPedido.Bono.Legajo;
                            p.Bono.Cobrado = false;
                            p.Bono.BonoEmisor = context.BonoEmisor.Where(o => o.Id == datosPedido.Bono.Emisor).SingleOrDefault();


                            //SI EL IMPORTE TOTAL ES MAYOR AL BONO, LA DIFERENCIA ES UNA VENTA EN EFECTIVO
                            if (datosPedido.Bono.Importe < datosPedido.PrecioTotal)
                            {
                                Venta ventaParcialEfectivo = new Venta();
                                ventaParcialEfectivo.Fecha = fechaActual;
                                ventaParcialEfectivo.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.Efectivo).FirstOrDefault();
                                ventaParcialEfectivo.Importe = p.PrecioTotal - datosPedido.Bono.Importe;
                                ventaParcialEfectivo.Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).FirstOrDefault();
                                ventaParcialEfectivo.Caja = context.Caja.Where(o => o.FechaCierre == null).Select(x => x).SingleOrDefault();

                                ventaParcialEfectivo.Comprobante = datosPedido.NumeroComprobante;
                                ventaParcialEfectivo.CAE = datosPedido.CAE;


                                p.Venta.Add(ventaParcialEfectivo);

                                Venta ventaBono = new Venta();
                                ventaBono.Fecha = fechaActual;
                                ventaBono.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.Bono).FirstOrDefault();
                                ventaBono.Importe = p.Bono.Importe;
                                ventaBono.Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).FirstOrDefault();
                                ventaBono.Caja = context.Caja.Where(o => o.FechaCierre == null).Select(x => x).SingleOrDefault();


                                ventaBono.Comprobante = datosPedido.NumeroComprobante;
                                ventaBono.CAE = datosPedido.CAE;


                                p.Venta.Add(ventaBono);

                            }
                            else
                            {
                                Venta ventaBonoTotal = new Venta();
                                ventaBonoTotal.Fecha = fechaActual;
                                ventaBonoTotal.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.Bono).FirstOrDefault();
                                ventaBonoTotal.Importe = p.PrecioTotal;
                                ventaBonoTotal.Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).FirstOrDefault();
                                ventaBonoTotal.Caja = context.Caja.Where(o => o.FechaCierre == null).Select(x => x).SingleOrDefault();

                                ventaBonoTotal.Comprobante = datosPedido.NumeroComprobante;
                                ventaBonoTotal.CAE = datosPedido.CAE;


                                p.Venta.Add(ventaBonoTotal);
                            }

                            break;

                        case FormaDePago.Tarjeta:

                            if (datosPedido.DiferenciaEfectivoConOtrosPagos > 0)
                            {
                                Venta ventaParcialEfectivo = new Venta();
                                ventaParcialEfectivo.Fecha = fechaActual;
                                ventaParcialEfectivo.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.Efectivo).FirstOrDefault();
                                ventaParcialEfectivo.Importe = datosPedido.DiferenciaEfectivoConOtrosPagos;
                                ventaParcialEfectivo.Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).FirstOrDefault();
                                ventaParcialEfectivo.Caja = context.Caja.Where(o => o.FechaCierre == null).Select(x => x).SingleOrDefault();

                                ventaParcialEfectivo.Comprobante = datosPedido.NumeroComprobante;
                                ventaParcialEfectivo.CAE = datosPedido.CAE;

                                p.Venta.Add(ventaParcialEfectivo);

                                Venta ventaBono = new Venta();
                                ventaBono.Fecha = fechaActual;
                                ventaBono.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.Tarjeta).FirstOrDefault();
                                ventaBono.Importe = p.PrecioTotal - datosPedido.DiferenciaEfectivoConOtrosPagos;
                                ventaBono.Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).FirstOrDefault();
                                ventaBono.Caja = context.Caja.Where(o => o.FechaCierre == null).Select(x => x).SingleOrDefault();

                                ventaBono.Comprobante = datosPedido.NumeroComprobante;
                                ventaBono.CAE = datosPedido.CAE;

                                p.Venta.Add(ventaBono);
                            }
                            else
                            {
                                Venta ventaBonoTotal = new Venta();
                                ventaBonoTotal.Fecha = fechaActual;
                                ventaBonoTotal.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.Tarjeta).FirstOrDefault();
                                ventaBonoTotal.Importe = p.PrecioTotal;
                                ventaBonoTotal.Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).FirstOrDefault();
                                ventaBonoTotal.Caja = context.Caja.Where(o => o.FechaCierre == null).Select(x => x).SingleOrDefault();

                                ventaBonoTotal.Comprobante = datosPedido.NumeroComprobante;
                                ventaBonoTotal.CAE = datosPedido.CAE;

                                p.Venta.Add(ventaBonoTotal);
                            }

                            break;

                        case FormaDePago.MercadoPago:

                            if (datosPedido.DiferenciaEfectivoConOtrosPagos > 0)
                            {
                                Venta ventaParcialEfectivo = new Venta();
                                ventaParcialEfectivo.Fecha = fechaActual;
                                ventaParcialEfectivo.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.Efectivo).FirstOrDefault();
                                ventaParcialEfectivo.Importe = datosPedido.DiferenciaEfectivoConOtrosPagos;
                                ventaParcialEfectivo.Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).FirstOrDefault();
                                ventaParcialEfectivo.Caja = context.Caja.Where(o => o.FechaCierre == null).Select(x => x).SingleOrDefault();

                                ventaParcialEfectivo.Comprobante = datosPedido.NumeroComprobante;
                                ventaParcialEfectivo.CAE = datosPedido.CAE;

                                p.Venta.Add(ventaParcialEfectivo);

                                Venta ventaBono = new Venta();
                                ventaBono.Fecha = fechaActual;
                                ventaBono.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.MercadoPago).FirstOrDefault();
                                ventaBono.Importe = p.PrecioTotal - datosPedido.DiferenciaEfectivoConOtrosPagos;
                                ventaBono.Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).FirstOrDefault();
                                ventaBono.Caja = context.Caja.Where(o => o.FechaCierre == null).Select(x => x).SingleOrDefault();

                                ventaBono.Comprobante = datosPedido.NumeroComprobante;
                                ventaBono.CAE = datosPedido.CAE;

                                p.Venta.Add(ventaBono);
                            }
                            else
                            {
                                Venta ventaBonoTotal = new Venta();
                                ventaBonoTotal.Fecha = fechaActual;
                                ventaBonoTotal.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.MercadoPago).FirstOrDefault();
                                ventaBonoTotal.Importe = p.PrecioTotal;
                                ventaBonoTotal.Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).FirstOrDefault();
                                ventaBonoTotal.Caja = context.Caja.Where(o => o.FechaCierre == null).Select(x => x).SingleOrDefault();

                                ventaBonoTotal.Comprobante = datosPedido.NumeroComprobante;
                                ventaBonoTotal.CAE = datosPedido.CAE;

                                p.Venta.Add(ventaBonoTotal);
                            }

                            break;

                        case FormaDePago.Efectivo:
                            Venta ventaEfectivo = new Venta();
                            ventaEfectivo.Fecha = fechaActual;
                            ventaEfectivo.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.Efectivo).FirstOrDefault();
                            ventaEfectivo.Importe = p.PrecioTotal;
                            ventaEfectivo.Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).FirstOrDefault();
                            ventaEfectivo.Caja = context.Caja.Where(o => o.FechaCierre == null).Select(x => x).SingleOrDefault();

                            ventaEfectivo.Comprobante = datosPedido.NumeroComprobante;
                            ventaEfectivo.CAE = datosPedido.CAE;

                            p.Venta.Add(ventaEfectivo);
                            break;
                    }



                    foreach (DatosItem item in datosPedido.DatosItem)
                    {
                        if (item.IsPromo)
                        {
                            PedidoPromocion pedidoPromo = new PedidoPromocion();
                            pedidoPromo.Promocion = context.Promocion.Where(o => o.Id == item.IdPromo).FirstOrDefault();
                            pedidoPromo.Precio = item.PrecioPromo;
                            foreach (PedidoPromoProducto prodPromo in item.PromoProducto)
                            {
                                PedidoPromocionProducto promoprod = new PedidoPromocionProducto();
                                promoprod.Producto = context.Producto.Where(o => o.Id == prodPromo.IdProducto).FirstOrDefault();
                                foreach (PedidoPromoGustoTemp itemGusto in prodPromo.PromoGusto)
                                {
                                    PedidoPromoGusto gustoPromo = new PedidoPromoGusto();
                                    gustoPromo.Producto = context.Producto.Where(o => o.Id == itemGusto.IdProducto).FirstOrDefault();
                                    promoprod.PedidoPromoGusto.Add(gustoPromo);
                                }
                                pedidoPromo.PedidoPromocionProducto.Add(promoprod);
                            }
                            p.PedidoPromocion.Add(pedidoPromo);
                        }
                        else
                        {
                            PedidoItem newpedidoitem = new PedidoItem();
                            newpedidoitem.Cantidad = item.Cantidad;
                            newpedidoitem.Observacion = item.Observacion;
                            newpedidoitem.PrecioModificado = item.PrecioModificado;
                            newpedidoitem.PrecioUnitario = item.PrecioUnitario;
                            newpedidoitem.Producto = context.Producto.Where(o => o.Id == item.IdProducto).FirstOrDefault();

                            if (item.DatosItemGusto != null)
                            {
                                foreach (DatosItemGusto gusto in item.DatosItemGusto)
                                {
                                    PedidoItemGusto gustosave = new PedidoItemGusto();
                                    gustosave.Observacion = "";
                                    gustosave.Producto = context.Producto.Where(o => o.Id == gusto.IdProducto).FirstOrDefault();
                                    newpedidoitem.PedidoItemGusto.Add(gustosave);
                                }
                            }
                            p.PedidoItem.Add(newpedidoitem);
                        }
                    }

                    context.Pedido.AddObject(p);
                    context.SaveChanges();
                    DeshabilitarControles();
                    datosPedido = null;
                    CargarUltimasVentas();
                    //RESTAR STOCK
                    backgroundWorkerPedidos.RunWorkerAsync(p.Id);
                }
            }
            else
            {
                MessageBox.Show("Seleccione al menos 1 producto", "Mostrador", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            txtCodProducto.Focus();
        }

        private void MostarTotalEnLed(string total)
        {
            try
            {
                if (Seteos.Default.LedActivo)
                {
                    SerialPort sport = new SerialPort(Seteos.Default.PuertoLed, 9600, Parity.None, 8, StopBits.One);
                    try
                    {

                        sport.Open();
                        sport.Write(FromHex(LedLimpiar));
                        sport.Write("TOTAL:");
                        sport.Write(FromHex(LedAbajo));
                        sport.Write(total);

                    }
                    catch (Exception ex)
                    {
                        ErrorBiz.SaveError(ex, "Impresion de precion en led", Global.Usuario);
                    }
                    finally
                    {
                        sport.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorBiz.SaveError(ex, "Impresion de precion en led", Global.Usuario);
            }
        }

        public static string FromHex(string hex)
        {
            hex = hex.Replace("-", "");
            byte[] raw = new byte[hex.Length / 2];
            for (int i = 0; i < raw.Length; i++)
            {
                raw[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return Encoding.ASCII.GetString(raw);
        }

        private void AgregarPromocionAlPedido()
        {
            if (datosPedido == null)
                datosPedido = new DatosPedido();

            datosPedido.FormaDePago = FormaDePago.Efectivo;

            idTipoLista = Convert.ToInt32(cmbLista.SelectedValue);
            List<DatosItem> lists = datosPedido.DatosItem;
            frmSeleccionarPromocion frmPedido = new frmSeleccionarPromocion(lists, idTipoLista, stockUnico);
            if (frmPedido.ShowDialog(out lists) == DialogResult.OK)
            {
                datosPedido.DatosItem = lists;
                datosPedido.PrecioTotal = datosPedido.DatosItem.Sum(x => x.PrecioUnitario * x.Cantidad) + datosPedido.DatosItem.Sum(x => x.PrecioPromo);
                ActualizarMonto();
                ListarAll();
            }
        }

        void timer1_Tick(object sender, EventArgs e)
        {
            ActualizarPedidosPendientes();
            if (control != null)
                control.Focus();
        }

        private void dtgListado_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Delete:
                    if (dtgListado.SelectedRows.Count > 0)
                    {
                        if (MessageBox.Show("Desea Borrar el Item Seleccionado??", "Borrado de Item", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            Int32 indexItem = dtgListado.SelectedRows[0].Index;
                            datosPedido.PrecioTotal = datosPedido.PrecioTotal - (datosPedido.DatosItem.ElementAt(indexItem).PrecioUnitario * datosPedido.DatosItem.ElementAt(indexItem).Cantidad);
                            txtCodProducto.Focus();
                            datosPedido.DatosItem.RemoveAt(indexItem);
                            ListarAll();
                            ActualizarMonto();
                        }
                    }
                    break;
            }
        }

        private void btnDelivery_Click(object sender, EventArgs e)
        {
            AbrirDelivery();
        }

        private void AbrirDelivery()
        {
            if (!verDelivery)
                return;

            Form frm = Application.OpenForms["frmPedidos"];
            try
            {
                if (frm == null)
                {
                    frmPlanillas frmPlanilla = new frmPlanillas();
                    frmPlanilla.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Ya se encuentra abierto", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose();
                frm.Close();
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void backgroundWorkerPedidos_DoWork(object sender, DoWorkEventArgs e)
        {
            StockBiz.RestarDelStockporProducto(Convert.ToInt32(e.Argument));
        }

        private void ImprimirPendientesFiscales()
        {
            try
            {
                if (dtgPedidos.SelectedRows.Count > 0)
                {
                    int idP = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["_Id"].Value);
                    Pedido p = pedidoBiz.GetPedidoAFacturar(idP);
                    if (p != null)
                    {

                        string mensaje = p.Cliente.ToString() + "\r" + p.Cliente.Domicilio.ToString() + "\r" +
                            p.PrecioTotal.ToString("C2");


                        if (p.FormaDePago.Nombre == FormaDePago.Tarjeta)
                        {
                            Crypto crypto = new Crypto();
                            mensaje = p.Cliente.ToString() + "\r" + p.Cliente.Domicilio.ToString() + "\r\r" +
                            p.PrecioTotal.ToString("C2") + "\r\r Datos Tarjeta de Crédito:" +
                            "\r Número: " + crypto.Decrypt(p.PedidoTarjetaDeCredito.Numero)
                            + "\r Código:" + crypto.Decrypt(p.PedidoTarjetaDeCredito.CodigoSeguridad)
                            + "\r Cuotas: " + p.PedidoTarjetaDeCredito.Pagos.ToString()
                            + "\r Fecha Vencimiento: " + p.PedidoTarjetaDeCredito.Vencimiento.ToString("dd-MM-yyyy");

                        }

                        frmMensajePendientes frmMensaje = new frmMensajePendientes(mensaje);
                        DialogResult dialog = frmMensaje.ShowDialog();

                        if (dialog == DialogResult.Yes)
                        {
                            DatosPedido datos = pedidoBiz.GetFullDatoPedido(idP);

                            frmPago pago = new frmPago(datos);
                            if (pago.ShowDialog() == DialogResult.OK)
                            {
                                if (datos.FormaDePago == FormaDePago.Tarjeta || datos.FormaDePago == FormaDePago.Efectivo)
                                {
                                    Venta ventaTarjeta = new Venta();
                                    ventaTarjeta.Importe = p.PrecioTotal;
                                    ventaTarjeta.Comprobante = datos.NumeroComprobante;
                                    ventaTarjeta.CAE = datos.CAE;
                                    // ventaTarjeta.Entrenamiento = FiscalInfo.Default.TipoFacturacion == (short)TipoFacturacion.ElectronicaHomologacion;

                                    CajaBiz.AddVenta(ventaTarjeta, Global.Usuario, datos.FormaDePago, idP);
                                }

                                pedidoBiz.SaveImprimir(idP, false, true);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Se cambio de estado el pedido");
                    }
                }

                ActualizarPedidosPendientes();
            }
            catch (Exception ex)
            {
                ErrorBiz.SaveError(ex, this.Name, Global.Usuario);
                MessageBox.Show("Error, intente nuevamente");
            }
        }

        private void ActualizarPedidosPendientes()
        {
            int numeroFila = dtgPedidos.RowCount > 0 ? dtgPedidos.SelectedRows[0].Index : 0;
            dtgPedidos.ClearSelection();

            var pedidos = from r in pedidoBiz.GetAllPedidosAFacturar()
                          select new
                          {
                              _Id = r.Id,
                              _Cliente = r.Cliente.ToString(),
                              _Telefono = r.Cliente.Telefono.Numero,
                              _Domicilio = r.Cliente.Domicilio.ToString(),
                              _Precio = r.PrecioTotal.ToString("C2"),
                              _Estado = r.EstadoPedido.Descripcion,
                              _Precio_Modificado = r.PrecioModificado == true ? "SI" : "",
                              _FormaPago = r.FormaDePago != null ? r.FormaDePago.Nombre : ""
                          }
                              into selection
                          orderby selection._Id
                          select selection;

            dtgPedidos.DataSource = pedidos.ToList();
            SeleccionarFilaEditada(numeroFila);
        }

        private void frmPuntoDeVenta_Enter(object sender, EventArgs e)
        {
            timer1.Enabled = true;
        }

        private void frmPuntoDeVenta_Leave(object sender, EventArgs e)
        {
            timer1.Enabled = false;
        }

        private void SeleccionarFilaEditada(Int32 numeroFila)
        {
            if (dtgPedidos.RowCount > 0)
            {
                if (dtgPedidos.RowCount > numeroFila)
                {
                    dtgPedidos.Rows[numeroFila].Selected = true;
                    dtgPedidos.Rows[numeroFila].Cells[0].Selected = true;
                }
                else if (dtgPedidos.RowCount == numeroFila)
                {
                    dtgPedidos.Rows[numeroFila - 1].Selected = true;
                    dtgPedidos.Rows[numeroFila - 1].Cells[0].Selected = true;
                }
                dtgPedidos.Focus();
            }
        }

        private void txtCodProducto_Enter(object sender, EventArgs e)
        {
            control = txtCodProducto;
        }

        private void txtCantidad_Enter(object sender, EventArgs e)
        {
            control = txtCantidad;
        }

        private void cmbLista_Enter(object sender, EventArgs e)
        {
            control = cmbLista;
        }

        private void dtgListado_Enter(object sender, EventArgs e)
        {
            control = dtgListado;
        }


    }
}

