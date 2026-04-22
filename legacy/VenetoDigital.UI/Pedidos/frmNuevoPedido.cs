using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;
using VenetoDigital.EF.Partial_Clasess;
using VenetoDigital.UI.ImpresionComandas;

namespace VenetoDigital.UI.Pedidos
{
    public partial class frmNuevoPedido : Form
    {
        List<DatosItemGusto> gustosSeleccionados;
        int idTipoLista;
        int IdPedido;
        DatosPedido datosPedido;
        protected Cliente.Estado estadoCliente;
        protected Pedido.Modo modo;
        private bool cobrarEnvio;
        private bool IsLoad = false;
        private bool cargandoItem;
        PedidoBiz pedidoBiz;
        private bool entroDesdeRemito;
        private bool DesdeFrmpedidoProgramado;
        SistemasReceptoresBiz SistemasReceptoresBiz;

        #region Carga de Datos
        public frmNuevoPedido(int idPedido, int idCliente, Cliente.Estado _estadocliente, Pedido.Modo _modo, bool desdeFrmPedidoProgramado = false)
        {
            InitializeComponent();
            lblPrecioTotal.Text = "$ 0";
            itemPedidoGrillaStandard.AutoGenerateColumns = false;
            dtgGustos.AutoGenerateColumns = false;
            modo = _modo;
            IdPedido = idPedido;
            estadoCliente = _estadocliente;
            IniciarFormulario(idCliente);
            pedidoBiz = new PedidoBiz();
            entroDesdeRemito = false;
            DesdeFrmpedidoProgramado = desdeFrmPedidoProgramado;
        }

        public frmNuevoPedido(ref DatosPedido _datosPedidoRetiro)
        {
            entroDesdeRemito = true;
            datosPedido = _datosPedidoRetiro;
            InitializeComponent();
            itemPedidoGrillaStandard.AutoGenerateColumns = false;
            dtgGustos.AutoGenerateColumns = false;
            gustosSeleccionados = new List<DatosItemGusto>();
            ListarAll();
            CargarGustos();
            ActualizarMonto();            
            MostrarAvisos();
            //Oculto el combo de sistemas
            cmbSistemas.Visible = false;
            pictureBox1.Visible = false;

        }

        private bool planillaEstaAbierta()
        {
            PlanillaBiz biz = new PlanillaBiz();
            return biz.EstaAbierta(Global.Planilla);
        }

        private void IniciarFormulario(int idCliente)
        {
            datosPedido = new DatosPedido();
            CargarSistemas();

            gustosSeleccionados = new List<DatosItemGusto>();
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            switch (modo)
            {
                case Pedido.Modo.Nuevo:
                    datosPedido.FormaDePago = FormaDePago.Efectivo;
                    datosPedido.EstadoPedido = EstadoPedido.EnPreparacion;
                    datosPedido.EstadoPedidoDescripcion = "EN PREPARACION";

                    cobrarEnvio = context.Configuracion.Where(o => o.Nombre == "CobrarEnvio").FirstOrDefault().Valor == "True" ? true : false;

                    if (cobrarEnvio)
                    {
                        DatosItem datosItem = new DatosItem();
                        Producto producto = context.Producto.Where(o => o.Codigo == "624").FirstOrDefault();
                        datosItem.ProductoNombre = producto.Nombre;
                        datosItem.ProductoCodigo = producto.Codigo;
                        datosItem.IdProducto = producto.Id;
                        datosItem.PrecioUnitario = producto.PrecioDelivery;//TODO: VERIFICAR QUE NO SEA OTRO EL PRECIO
                        datosItem.Cantidad = 1;
                        datosItem.Observacion = txtObservacionItemPedido.Text;
                        datosPedido.DatosItem.Add(datosItem);
                        ListarAll();
                        CargarGustos();
                        ActualizarMonto();
                    }

                    break;

                case Pedido.Modo.Editar:
                    context.ContextOptions.LazyLoadingEnabled = true;
                    context.Pedido.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                    Pedido p = context.Pedido.Where(o => o.Id == IdPedido).FirstOrDefault();
                    datosPedido.Adelanto = p.Adelanto;
                    datosPedido.DeshabilitarAdvertencia = p.DeshabilitarAdvertencia;
                    datosPedido.EstadoPedido = p.EstadoPedido.Nombre;
                    datosPedido.EstadoPedidoDescripcion = p.EstadoPedido.Descripcion;
                    datosPedido.FechaCargaPedido = p.FechaCargaPedido;
                    datosPedido.FechaCobro = p.FechaCobro;
                    datosPedido.FechaEntrega = p.FechaEntrega;
                    datosPedido.FechaEntregaProgramada = p.FechaEntregaProgramada;
                    datosPedido.FechaHoraAviso = p.FechaHoraAviso;
                    datosPedido.FechaMantenerPrecio = p.FechaMantenerPrecio;
                    datosPedido.PrecioTotal = p.PrecioTotal;
                    datosPedido.FormaDePago = p.FormaDePago == null ? "EFECTIVO" : p.FormaDePago.Nombre;
                    switch (p.FormaDePago.Nombre)
                    {
                        case FormaDePago.Tarjeta:
                            datosPedido.PedidoTarjetaDeCredito = p.PedidoTarjetaDeCredito;
                            break;

                        case FormaDePago.Retiro:
                            datosPedido.Retiro = new Retiro();
                            datosPedido.Retiro.Autoriza = p.Retiro.Autoriza;
                            datosPedido.Retiro.Retira = p.Retiro.Retira;
                            datosPedido.Retiro.Concepto = p.Retiro.Concepto;

                            break;

                        case FormaDePago.MercadoPago:
                            SeleccionaMercadoPago();
                            decimal nombreFormaPagoMercadoPago = p.PagoPedido.Any(o => o.FormaDePago.Nombre == FormaDePago.MercadoPago)
                            ? p.PagoPedido.Where(o => o.FormaDePago.Nombre == FormaDePago.MercadoPago).SingleOrDefault().Monto
                            : 0;
                            txtMPEfectivo.Text = (datosPedido.PrecioTotal - nombreFormaPagoMercadoPago).ToString();
                            break;                            
                    }


                    foreach (PedidoItem pitem in p.PedidoItem)
                    {
                        DatosItem dato = new DatosItem();
                        dato.IdProducto = pitem.Producto.Id;
                        dato.Observacion = pitem.Observacion;
                        dato.PrecioModificado = pitem.PrecioModificado;
                        dato.PrecioUnitario = pitem.PrecioUnitario;
                        dato.ProductoNombre = pitem.Producto.Nombre;
                        dato.ProductoCodigo = pitem.Producto.Codigo;
                        dato.Cantidad = pitem.Cantidad;
                        dato.IsPromo = false;

                        if (pitem.PedidoItemGusto != null)
                        {
                            foreach (PedidoItemGusto pedidogusto in pitem.PedidoItemGusto)
                            {
                                DatosItemGusto gusto = new DatosItemGusto();
                                gusto.IdProducto = pedidogusto.Producto.Id;
                                gusto.ProductoNombre = pedidogusto.Producto.Nombre;
                                gusto.ProductoCodigo = pedidogusto.Producto.Codigo;
                                dato.DatosItemGusto.Add(gusto);
                            }
                        }
                        datosPedido.DatosItem.Add(dato);
                    }

                    foreach (PedidoPromocion pedidoPromo in p.PedidoPromocion)
                    {
                        DatosItem promo = new DatosItem();
                        promo.IdPromo = pedidoPromo.Promocion.Id;
                        promo.PrecioPromo = pedidoPromo.Precio;
                        promo.PromoNombre = pedidoPromo.Promocion.Nombre;
                        promo.IsPromo = true;

                        foreach (PedidoPromocionProducto prod in pedidoPromo.PedidoPromocionProducto)
                        {
                            PedidoPromoProducto prodPromo = new PedidoPromoProducto();
                            prodPromo.IdProducto = prod.Producto.Id;
                            prodPromo.ProductoNombre = prod.Producto.Nombre;
                            foreach (PedidoPromoGusto gustoPromo in prod.PedidoPromoGusto)
                            {
                                PedidoPromoGustoTemp promoGusto = new PedidoPromoGustoTemp();
                                promoGusto.IdProducto = gustoPromo.Producto.Id;
                                promoGusto.ProductoNombre = gustoPromo.Producto.Nombre;
                                prodPromo.PromoGusto.Add(promoGusto);
                            }
                            promo.PromoProducto.Add(prodPromo);
                        }

                        datosPedido.DatosItem.Add(promo);
                    }

                    cmbSistemas.SelectedValue = p.Sistema.Id;

                    datosPedido.EstadoPedido = p.EstadoPedido.Nombre;
                    ListarAll();
                    obsevacionesTextBox.Text = p.Obsevaciones;
                    ActualizarMonto();
                    break;

            }

            switch (estadoCliente)
            {
                case Cliente.Estado.Editar:
                    datosPedido.ClienteId = idCliente;
                    if (idCliente > 0)
                    {
                        datosPedido.ClienteApellidoNombre = context.Persona.OfType<Cliente>().Where(o => o.Id == idCliente).FirstOrDefault().ToString();
                        datosPedido.ClienteDomicilio = context.Persona.OfType<Cliente>().Include("Domicilio").Include("Domicilio.Calle").Where(o => o.Id == idCliente).SingleOrDefault().ToStringClienteDomicilio();
                    }
                    break;
                case Cliente.Estado.AConfirmar:
                    datosPedido.ClienteId = 0;
                    datosPedido.ClienteApellidoNombre = "A CONFIRMAR";
                    datosPedido.ClienteDomicilio = "A CONFIRMAR";
                    break;


            }
            context.Dispose();
            MostrarAvisos();
        }

        private void frmNuevoPedido_Load(object sender, EventArgs e)
        {
            txtCodProducto.Focus();
            CargarGustos();
            SetPrecioMostrador();
        }

        private void CargarSistemas()
        {
            SistemasReceptoresBiz = new SistemasReceptoresBiz();
            cmbSistemas.DataSource = SistemasReceptoresBiz.GetAll();
        }

        private void ListarAll()
        {

            var items = from item in datosPedido.DatosItem.ToList()
                        select new DatosPedido
                        {
                            Producto = item.IsPromo ? item.PromoNombre : item.ProductoNombre,
                            PrecioUnitario = item.IsPromo ? item.PrecioPromo.ToString() : item.PrecioUnitario.ToString(),
                            Cantidad = item.IsPromo ? "1" : item.Cantidad.ToString(),
                            Observacion = item.IsPromo ? "Promocion" : item.Observacion,
                            esPromo = item.IsPromo,
                            PrecioModificado = item.PrecioModificado,
                            SubTotal = item.IsPromo ? (item.PrecioPromo * item.Cantidad).ToString() : (item.PrecioUnitario * item.Cantidad).ToString()
                        };

            itemPedidoGrillaStandard.DataSource = items.ToList();
        }

        private void frmNuevoPedido_Shown(object sender, EventArgs e)
        {
            CargarGustos();
            IsLoad = true;
        }

        private void CargarGustos()
        {
            if (itemPedidoGrillaStandard.SelectedRows.Count > 0)
            {
                int idDato = itemPedidoGrillaStandard.SelectedRows[0].Index;
                if (datosPedido.DatosItem.ElementAt(idDato).IsPromo)
                {
                    List<string> Gustos = new List<string>();

                    foreach (PedidoPromoProducto item in datosPedido.DatosItem.ElementAt(idDato).PromoProducto)
                    {
                        Gustos.Add(item.ProductoNombre);
                        foreach (PedidoPromoGustoTemp gusto in item.PromoGusto)
                        {
                            Gustos.Add("* " + gusto.ProductoNombre);
                        }
                    }
                    var g = from r in Gustos.ToList()
                            select new
                            {
                                Nombre = r
                            };
                    dtgGustos.DataSource = g.ToList();
                }
                else
                {
                    if (datosPedido.DatosItem.ElementAt(idDato).DatosItemGusto.Count > 0)
                    {
                        var Gustos = from r in datosPedido.DatosItem.ElementAt(idDato).DatosItemGusto.ToList()
                                     select new
                                     {
                                         Nombre = r.ProductoNombre
                                     };
                        dtgGustos.DataSource = Gustos.ToList();
                    }
                    else
                        dtgGustos.DataSource = null;
                }

            }
            else
                dtgGustos.DataSource = null;
        }

        #endregion

        private void ActualizarMonto()
        {
            datosPedido.PrecioTotal = datosPedido.DatosItem.Sum(x => x.PrecioUnitario * x.Cantidad + (x.PrecioPromo));
            lblPrecioTotal.Text = datosPedido.PrecioTotal.ToString("C2");
        }        

        private void MostrarAdvertencias()
        {
            if (itemPedidoGrillaStandard.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in this.itemPedidoGrillaStandard.Rows)
                {
                    if (row.Cells["PrecioModificado"].Value != null && Convert.ToBoolean(row.Cells["PrecioModificado"].Value) == true)
                    {
                        row.Cells["PrecioUnitario"].Style.ForeColor = Color.Red;
                        row.Cells["PrecioUnitario"].Style.Font = new Font("Tahoma", 9, FontStyle.Bold);

                        row.Cells["SubTotal"].Style.ForeColor = Color.Red;
                        row.Cells["SubTotal"].Style.Font = new Font("Tahoma", 9, FontStyle.Bold);
                    }
                }
            }
        }

        public DialogResult ShowDialog(out int result)
        {
            DialogResult dialogResult = ShowDialog();
            result = IdPedido;
            return dialogResult;
        }

        #region Eventos de Controles
        private void btnBuscarProductos_Click(object sender, EventArgs e)
        {
            KeyEventArgs keyEventArg = new KeyEventArgs(Keys.F8);
            this.frmNuevoPedido_KeyDown(sender, keyEventArg);
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {

            if (itemPedidoGrillaStandard.RowCount != 0)
            {
                datosPedido.Observacion = obsevacionesTextBox.Text;
                GuardarDatos();
            }
            else
            {
                MessageBox.Show("Tiene que seleccionar al menos 1 producto", "Seleccionar Producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void GuardarDatos()
        {
            Cursor.Current = Cursors.WaitCursor;

            if (datosPedido.FormaDePago == FormaDePago.Retiro && entroDesdeRemito)
            {
                this.DialogResult = DialogResult.OK;
                return;
            }

            if (!planillaEstaAbierta())
            {
                MessageBox.Show("Planilla: " + Global.Planilla.ToString() + " ya se encuentra cerrada.\rPor favor cerrar y volver a abrir la pantalla de delivery", "Delivery");
                this.DialogResult = DialogResult.Cancel;
                return;
            }

            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            try
            {
                switch (modo)
                {
                    case Pedido.Modo.Nuevo:
                        context.ContextOptions.LazyLoadingEnabled = true;
                        Pedido p = new Pedido();

                        if ((int)cmbSistemas.SelectedValue != PedidoSistema.Local)
                        {
                            frmPagoMixto frmPagoMixto = new frmPagoMixto(datosPedido.PrecioTotal);
                            if (frmPagoMixto.ShowDialog() == DialogResult.OK)
                            {

                                if (frmPagoMixto.efectivo > 0)
                                {
                                    PedidoPago pago = new PedidoPago();
                                    pago.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.Efectivo).SingleOrDefault();
                                    pago.Monto = frmPagoMixto.efectivo;
                                    p.PagoPedido.Add(pago);
                                }

                                if (frmPagoMixto.pagoOnline > 0)
                                {
                                    PedidoPago pago = new PedidoPago();
                                    pago.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.PagoOnline).SingleOrDefault();
                                    pago.Monto = frmPagoMixto.pagoOnline;
                                    p.PagoPedido.Add(pago);
                                }

                                if (frmPagoMixto.vaucher > 0)
                                {
                                    PedidoPago pago = new PedidoPago();
                                    pago.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.Vaucher).SingleOrDefault();
                                    pago.Monto = frmPagoMixto.vaucher;
                                    p.PagoPedido.Add(pago);
                                }

                                if (datosPedido.PrecioTotal == frmPagoMixto.efectivo)
                                    datosPedido.FormaDePago = FormaDePago.Efectivo;
                                else if (datosPedido.PrecioTotal == frmPagoMixto.pagoOnline)
                                    datosPedido.FormaDePago = FormaDePago.PagoOnline;
                                else if (datosPedido.PrecioTotal == frmPagoMixto.vaucher)
                                    datosPedido.FormaDePago = FormaDePago.Vaucher;
                                else
                                    datosPedido.FormaDePago = FormaDePago.Mixto;
                            }
                            else
                            {
                                return;
                            }
                        }
                        else if (lblFormadePago.Text == "MERCADOPAGO")
                        {
                            PedidoPago pago = new PedidoPago();
                            pago.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.MercadoPago).SingleOrDefault();
                            decimal.TryParse(txtMPEfectivo.Text, out decimal valorEfectivo);
                            pago.Monto = datosPedido.PrecioTotal - valorEfectivo;
                            p.PagoPedido.Add(pago);

                            datosPedido.FormaDePago = FormaDePago.MercadoPago;
                        }

                        
                        p.Adelanto = datosPedido.Adelanto;
                        p.DeshabilitarAdvertencia = datosPedido.DeshabilitarAdvertencia;
                        p.FechaCargaPedido = DateTime.Now;
                        p.FechaEntregaProgramada = datosPedido.FechaEntregaProgramada;
                        p.FechaHoraAviso = datosPedido.FechaHoraAviso;
                        p.FechaMantenerPrecio = datosPedido.FechaMantenerPrecio;
                        p.FormaDePago = context.FormaDePago.Where(o => o.Nombre == datosPedido.FormaDePago).FirstOrDefault();
                        p.Imprimir = datosPedido.Imprimir;
                        p.Obsevaciones = datosPedido.Observacion;
                        p.Pagado = datosPedido.Pagado;
                        p.PedidoTarjetaDeCredito = datosPedido.PedidoTarjetaDeCredito;
                        p.PedidoTipo = context.PedidoTipo.Where(o => o.Nombre == PedidoTipo.Delivery).FirstOrDefault();
                        p.PrecioModificado = datosPedido.PrecioModificado;
                        p.PrecioTotal = datosPedido.PrecioTotal;
                        p.Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).FirstOrDefault();
                        p.Cliente = context.Persona.OfType<Cliente>().Where(o => o.Id == datosPedido.ClienteId).FirstOrDefault();
                        p.EstadoPedido = context.EstadoPedido.Where(o => o.Nombre == datosPedido.EstadoPedido).FirstOrDefault();
                        p.Sistema = context.PedidoSistema.Where(o => o.Id == ((PedidoSistema)cmbSistemas.SelectedItem).Id).SingleOrDefault();

                        if (datosPedido.EstadoPedido != EstadoPedido.EntregaProgramada)
                            p.Planilla = context.Planilla.Where(o => o.Id == Global.Planilla).SingleOrDefault();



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

                        if (datosPedido.FormaDePago == FormaDePago.Retiro)
                        {
                            p.Retiro = new Retiro();
                            p.Retiro.Autoriza = context.Persona.OfType<Usuario>().Where(o => o.Id == datosPedido.Retiro.Autoriza.Id).FirstOrDefault();
                            p.Retiro.Retira = context.Persona.Where(o => o.Id == datosPedido.Retiro.Retira.Id).FirstOrDefault();
                            p.Retiro.Concepto = datosPedido.Retiro.Concepto;
                            p.Retiro.Fecha = DateTime.Now;
                        }


                        context.Pedido.AddObject(p);
                        context.SaveChanges();
                        IdPedido = p.Id;
                        break;

                    case Pedido.Modo.Editar:

                        foreach (PedidoPago item in context.PedidoPago.Where(o => o.Pedido.Id == IdPedido).ToList())
                        {
                            context.PedidoPago.DeleteObject(item);
                        }

                        foreach (PedidoItem item in context.PedidoItem.Where(o => o.Pedido.Id == IdPedido).ToList())
                        {
                            context.PedidoItem.DeleteObject(item);
                        }

                        foreach (PedidoPromocion promo in context.PedidoPromocion.Where(o => o.Pedido.Id == IdPedido).ToList())
                        {
                            context.PedidoPromocion.DeleteObject(promo);
                        }

                        if (datosPedido.PedidoTarjetaDeCredito != null && context.PedidoTarjetaDeCredito.Any(o => o.Pedido.Id == IdPedido))
                        {
                            PedidoTarjetaDeCredito trje = context.PedidoTarjetaDeCredito.Where(o => o.Pedido.Id == IdPedido).FirstOrDefault();
                            context.PedidoTarjetaDeCredito.DeleteObject(trje);
                        }

                        Pedido pedidoSave = context.Pedido
                            .Include("Retiro")
                            .Include("EstadoPedido")
                            .Where(o => o.Id == IdPedido).FirstOrDefault();



                        if ((int)cmbSistemas.SelectedValue != PedidoSistema.Local)
                        {
                            frmPagoMixto frmPagoMixto = new frmPagoMixto(datosPedido.PrecioTotal);
                            if (frmPagoMixto.ShowDialog() == DialogResult.OK)
                            {

                                if (frmPagoMixto.efectivo > 0)
                                {
                                    PedidoPago pago = new PedidoPago();
                                    pago.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.Efectivo).SingleOrDefault();
                                    pago.Monto = frmPagoMixto.efectivo;
                                    pedidoSave.PagoPedido.Add(pago);
                                }

                                if (frmPagoMixto.pagoOnline > 0)
                                {
                                    PedidoPago pago = new PedidoPago();
                                    pago.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.PagoOnline).SingleOrDefault();
                                    pago.Monto = frmPagoMixto.pagoOnline;
                                    pedidoSave.PagoPedido.Add(pago);
                                }

                                if (frmPagoMixto.vaucher > 0)
                                {
                                    PedidoPago pago = new PedidoPago();
                                    pago.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.Vaucher).SingleOrDefault();
                                    pago.Monto = frmPagoMixto.vaucher;
                                    pedidoSave.PagoPedido.Add(pago);
                                }

                                if (datosPedido.PrecioTotal == frmPagoMixto.efectivo)
                                    datosPedido.FormaDePago = FormaDePago.Efectivo;
                                else if (datosPedido.PrecioTotal == frmPagoMixto.pagoOnline)
                                    datosPedido.FormaDePago = FormaDePago.PagoOnline;
                                else if (datosPedido.PrecioTotal == frmPagoMixto.vaucher)
                                    datosPedido.FormaDePago = FormaDePago.Vaucher;
                                else
                                    datosPedido.FormaDePago = FormaDePago.Mixto;
                            }                            
                            else
                            {
                                return;
                            }
                        }
                        else if (lblFormadePago.Text == "MERCADOPAGO")
                        {
                            PedidoPago pago = new PedidoPago();
                            pago.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.MercadoPago).SingleOrDefault();
                            decimal.TryParse(txtMPEfectivo.Text, out decimal valorEfectivo);
                            pago.Monto = datosPedido.PrecioTotal - valorEfectivo;
                            pedidoSave.PagoPedido.Add(pago);

                            datosPedido.FormaDePago = FormaDePago.MercadoPago;
                        }

                        pedidoSave.Adelanto = datosPedido.Adelanto;
                        pedidoSave.DeshabilitarAdvertencia = datosPedido.DeshabilitarAdvertencia;
                        pedidoSave.FechaEntregaProgramada = datosPedido.FechaEntregaProgramada;
                        pedidoSave.FechaHoraAviso = datosPedido.FechaHoraAviso;
                        pedidoSave.FechaMantenerPrecio = datosPedido.FechaMantenerPrecio;
                        pedidoSave.FormaDePago = context.FormaDePago.Where(o => o.Nombre == datosPedido.FormaDePago).FirstOrDefault();
                        pedidoSave.Imprimir = datosPedido.Imprimir;
                        pedidoSave.Obsevaciones = datosPedido.Observacion;
                        pedidoSave.Pagado = datosPedido.Pagado;
                        pedidoSave.PedidoTipo = context.PedidoTipo.Where(o => o.Nombre == PedidoTipo.Delivery).FirstOrDefault();
                        pedidoSave.PrecioModificado = datosPedido.PrecioModificado;
                        pedidoSave.PrecioTotal = datosPedido.PrecioTotal;
                        pedidoSave.Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).FirstOrDefault();
                        pedidoSave.Cliente = context.Persona.OfType<Cliente>().Where(o => o.Id == datosPedido.ClienteId).FirstOrDefault();
                        pedidoSave.Sistema = context.PedidoSistema.Where(o => o.Id == ((PedidoSistema)cmbSistemas.SelectedItem).Id).SingleOrDefault();

                        EstadoPedido estadoNuevo = context.EstadoPedido.Where(o => o.Nombre == datosPedido.EstadoPedido).FirstOrDefault();
                        pedidoSave.PedidoCambiosEstados.Add(new PedidoCambioEstado()
                        {
                            Fecha = DateTime.Now,
                            Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).SingleOrDefault(),
                            EstadoActual = pedidoSave.EstadoPedido,
                            EstadoNuevo = estadoNuevo
                        });
                        pedidoSave.EstadoPedido = estadoNuevo;

                        if (datosPedido.PedidoTarjetaDeCredito != null)
                        {
                            pedidoSave.PedidoTarjetaDeCredito = new PedidoTarjetaDeCredito();
                            pedidoSave.PedidoTarjetaDeCredito.Banco = datosPedido.PedidoTarjetaDeCredito.Banco;
                            pedidoSave.PedidoTarjetaDeCredito.CodigoSeguridad = datosPedido.PedidoTarjetaDeCredito.CodigoSeguridad;
                            pedidoSave.PedidoTarjetaDeCredito.EntidadFinanciera = datosPedido.PedidoTarjetaDeCredito.EntidadFinanciera;
                            pedidoSave.PedidoTarjetaDeCredito.Numero = datosPedido.PedidoTarjetaDeCredito.Numero;
                            pedidoSave.PedidoTarjetaDeCredito.Pagos = datosPedido.PedidoTarjetaDeCredito.Pagos;
                            pedidoSave.PedidoTarjetaDeCredito.Vencimiento = datosPedido.PedidoTarjetaDeCredito.Vencimiento;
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
                                pedidoSave.PedidoPromocion.Add(pedidoPromo);
                            }
                            else
                            {
                                PedidoItem newpedidoitem = new PedidoItem();
                                newpedidoitem.Cantidad = item.Cantidad;
                                newpedidoitem.Observacion = item.Observacion;
                                newpedidoitem.PrecioModificado = item.PrecioModificado;
                                newpedidoitem.PrecioUnitario = item.PrecioUnitario;
                                newpedidoitem.Producto = context.Producto.Where(o => o.Id == item.IdProducto).FirstOrDefault();
                                foreach (DatosItemGusto gusto in item.DatosItemGusto)
                                {
                                    PedidoItemGusto gustosave = new PedidoItemGusto();
                                    gustosave.Producto = context.Producto.Where(o => o.Id == gusto.IdProducto).FirstOrDefault();
                                    newpedidoitem.PedidoItemGusto.Add(gustosave);
                                }

                                pedidoSave.PedidoItem.Add(newpedidoitem);
                            }
                        }

                        if (datosPedido.FormaDePago == FormaDePago.Retiro)
                        {
                            if (pedidoSave.Retiro == null)
                            {
                                pedidoSave.Retiro = new Retiro();
                                pedidoSave.Retiro.Fecha = DateTime.Now;
                            }
                            pedidoSave.Retiro.Autoriza = context.Persona.OfType<Usuario>().Where(o => o.Id == datosPedido.Retiro.Autoriza.Id).FirstOrDefault();
                            pedidoSave.Retiro.Retira = context.Persona.Where(o => o.Id == datosPedido.Retiro.Retira.Id).FirstOrDefault();
                            pedidoSave.Retiro.Concepto = datosPedido.Retiro.Concepto;

                        }
                        else
                        {
                            Retiro ret = context.Retiro.Where(o => o.Pedido.Id == IdPedido).SingleOrDefault();
                            if (ret != null)
                                context.Retiro.DeleteObject(ret);
                        }

                        IdPedido = pedidoSave.Id;
                        //CREAR LOG DE CAMBIO DE PRECIO, QUIEN CUANDO, ETC 

                        context.SaveChanges();

                        break;
                }

                EvaluarEstadoPedido(IdPedido);
                this.DialogResult = DialogResult.OK;


                if (datosPedido.EstadoPedido == EstadoPedido.EntregaProgramada)
                {
                    bool pedidoImpresoProgramado = pedidoBiz.IsImpresoProgramado(IdPedido);

                    string mensajeImpresion = (pedidoImpresoProgramado) ? "La comanda de reserva de pedido ya fue impresa, desea volver a imprimirla?" :
                                                                          "Desea Imprimir comanda de reserva de pedido?";

                    if (MessageBox.Show(mensajeImpresion, "Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        bgwImprimirComanda.RunWorkerAsync(IdPedido);
                        pedidoBiz.MarcarImpresionPedidoProgramado(IdPedido);
                    }
                }
            }

            catch (Exception ex)
            {
                ErrorBiz.SaveError(ex, this.Name, Global.Usuario);
                throw ex;
            }
            finally
            {
                context.Dispose();
                Cursor.Current = Cursors.Default;
            }

            this.Close();

        }

        private void EvaluarEstadoPedido(int _idPedido)
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.ContextOptions.LazyLoadingEnabled = true;
                Pedido pedido = context.Pedido.Where(o => o.Id == _idPedido).FirstOrDefault();

                if (pedido.Cliente == null)
                {
                    EstadoPedido estadoNuevo = context.EstadoPedido.Where(o => o.Nombre == EstadoPedido.AConfirmar).FirstOrDefault();
                    pedido.PedidoCambiosEstados.Add(new PedidoCambioEstado()
                    {
                        Fecha = DateTime.Now,
                        Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).SingleOrDefault(),
                        EstadoActual = pedido.EstadoPedido,
                        EstadoNuevo = estadoNuevo
                    });
                    pedido.EstadoPedido = estadoNuevo;
                    context.SaveChanges();
                    context.Dispose();
                }
                else if (pedido.Cliente.Domicilio == null)
                {
                    EstadoPedido estadoNuevo = context.EstadoPedido.Where(o => o.Nombre == EstadoPedido.SinDomicilio).FirstOrDefault();
                    pedido.PedidoCambiosEstados.Add(new PedidoCambioEstado()
                    {
                        Fecha = DateTime.Now,
                        Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).SingleOrDefault(),
                        EstadoActual = pedido.EstadoPedido,
                        EstadoNuevo = estadoNuevo
                    });
                    pedido.EstadoPedido = estadoNuevo;
                    context.SaveChanges();
                    context.Dispose();
                }
                else if (pedido.EstadoPedido != null && pedido.EstadoPedido.Nombre == EstadoPedido.AsignarMovil)
                {
                    EstadoPedido estadoNuevo = context.EstadoPedido.Where(o => o.Nombre == EstadoPedido.AsignarMovil).FirstOrDefault();
                    pedido.PedidoCambiosEstados.Add(new PedidoCambioEstado()
                    {
                        Fecha = DateTime.Now,
                        Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).SingleOrDefault(),
                        EstadoActual = pedido.EstadoPedido,
                        EstadoNuevo = estadoNuevo
                    });
                    pedido.EstadoPedido = estadoNuevo;
                    context.SaveChanges();
                    context.Dispose();
                }


            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            CancelarPedido();
        }

        private void btnPromociones_Click(object sender, EventArgs e)
        {
            AgregarPromocionAlPedido();
        }

        private void btnPagoTarjeta_Click(object sender, EventArgs e)
        {
            frmPagoTarjeta frmPago = new frmPagoTarjeta(datosPedido);
            frmPago.ShowDialog(out datosPedido);
            MostrarAdvertencias();
            MostrarAvisos();
        }

        private void itemPedidoGrillaStandard_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            MostrarAdvertencias();
        }

        private void itemPedidoGrillaStandard_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            CargarGustos();
        }

        private void btnEntregaProgramada_Click(object sender, EventArgs e)
        {
            frmEntregaProgramada frmEntregaProg = new frmEntregaProgramada(datosPedido);
            frmEntregaProg.Invisible_chBoxhabilitarProgramacion(DesdeFrmpedidoProgramado);
            frmEntregaProg.ShowDialog(out datosPedido);
            MostrarAvisos();
        }

        #endregion

        #region Carga de Items Pedido - Secuencia
        //1ER PASO
        private void txtCodProducto_KeyDown(object sender, KeyEventArgs e)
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
                        OcultarDetalleProducto();
                        return;
                    }
                    else
                    {
                        HabilitarControles(false);

                        Producto producto = context.Producto
                            .Include("SubFamilia")
                            .Include("SubFamilia.Familia")
                            .Include("ProductoGusto")
                            .Include("ProductoDependiente")
                            .Where(o => o.Codigo == codProducto && o.FechaBaja == null).FirstOrDefault();


                        if (!Global.VentaGranelHabilitada
                           && producto.SubFamilia.Nombre == SubFamilia.AGranel)
                        {
                            lblProducto.Text = "No existe";
                            lblStock.Text = string.Empty;
                            lblImagenAdvertencia.Visible = false;
                            OcultarDetalleProducto();
                            return;
                        }

                        if (!string.IsNullOrEmpty(producto.Descripcion))
                        {
                            pbDetalle.Visible = true;
                            ttDetalle.SetToolTip(this.pbDetalle, producto.Descripcion);
                        }
                        else
                            OcultarDetalleProducto();

                        lblStock.Text = producto.ProductoDependiente == null ? producto.Stock.ToString() : producto.ProductoDependiente.Stock.ToString();
                        lblImagenAdvertencia.Visible = producto.Stock <= producto.StockMinimo;

                        lblProducto.Text = producto.Nombre;
                        if (producto.SubFamilia.Nombre == SubFamilia.AGranel)
                        {
                            List<Producto> gustos = new List<Producto>();

                            if (btnAgregar.Text == "Editar" || (gustosSeleccionados != null && gustosSeleccionados.Count > 0))
                            {
                                foreach (DatosItemGusto g in gustosSeleccionados)
                                {
                                    Producto p = new Producto(g.IdProducto, g.ProductoNombre, g.ProductoCodigo);
                                    gustos.Add(p);
                                }
                            }


                            frmGustos frm = new frmGustos(gustos, producto.Nombre, producto.PrecioMostrador, producto.PrecioDelivery, datosPedido.ClienteDomicilio, producto.Descripcion);
                            if (frm.ShowDialog(out gustos) == DialogResult.Cancel)
                            {
                                CancelarPedido();
                                txtCantidad.Text = string.Empty;
                                txtPrecio.Text = string.Empty;
                                txtCodProducto.Text = "";
                                lblProducto.Text = "";
                                OcultarDetalleProducto();
                                return;
                            }
                            else
                            {
                                gustosSeleccionados.Clear();
                                foreach (Producto prod in gustos)
                                {
                                    DatosItemGusto gusto = new DatosItemGusto();
                                    gusto.IdProducto = prod.Id;
                                    gusto.ProductoNombre = prod.Nombre;
                                    gusto.ProductoCodigo = prod.Codigo;
                                    gustosSeleccionados.Add(gusto);
                                }
                            }
                        }
                        else if (producto.ProductoGusto.Count() > 0)
                        {
                            List<Producto> gustos = new List<Producto>();
                            if (btnAgregar.Text == "Editar")
                            {
                                foreach (DatosItemGusto g in gustosSeleccionados)
                                {
                                    Producto p = new Producto(g.IdProducto, g.ProductoNombre, g.ProductoCodigo);
                                    gustos.Add(p);
                                }
                            }

                            frmGustos frm = new frmGustos(gustos, producto.Nombre, producto.PrecioMostrador, producto.PrecioDelivery, producto.ProductoGusto, (int)producto.CantidadaSeleccionar, datosPedido.ClienteDomicilio, producto.Descripcion);
                            if (frm.ShowDialog(out gustos) == DialogResult.Cancel)
                            {
                                txtCantidad.Text = string.Empty;
                                txtPrecio.Text = string.Empty;
                                txtCodProducto.Text = "";
                                lblProducto.Text = "";
                                OcultarDetalleProducto();
                                return;
                            }
                            else
                            {
                                gustosSeleccionados.Clear();
                                foreach (Producto prod in gustos)
                                {
                                    DatosItemGusto gusto = new DatosItemGusto();
                                    gusto.IdProducto = prod.Id;
                                    gusto.ProductoNombre = prod.Nombre;
                                    gusto.ProductoCodigo = prod.Codigo;
                                    gustosSeleccionados.Add(gusto);
                                }
                            }
                        }
                        else
                        {
                            gustosSeleccionados.Clear();
                        }


                        //MUESTRO EL PRECIO EN EL TXT
                        decimal precioUnitario = PrecioBiz.GetPrecioProducto(cmbLista.SelectedValue.ToString(), producto);
                        txtPrecio.Text = precioUnitario.ToString();
                        //SETEO CANTIDAD DEFAULT                    
                        txtCantidad.Enabled = true;
                        txtCantidad.Text = "1";
                        txtCantidad.Focus();
                        context.Dispose();
                        break;
                    }
            }
        }

        private void HabilitarControles(bool estado)
        {
            cargandoItem = !estado;
            itemPedidoGrillaStandard.Enabled = estado;
            btnAceptar.Enabled = estado;
            obsevacionesTextBox.Enabled = estado;
        }

        //2DO PASO
        private void txtCantidad_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    txtPrecio.Enabled = true;
                    txtPrecio.Focus();
                    break;
            }
        }

        //3ER PASO
        private void txtPrecio_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    txtObservacionItemPedido.Focus();
                    if (txtObservacionItemPedido.TextLength > 0)
                        txtObservacionItemPedido.Select(txtObservacionItemPedido.TextLength, 0);
                    break;
            }

        }

        //4ER PASO Guardo LA OBSERVACION DEL ITEM
        private void txtObservacionItemPedido_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    btnAgregar.Focus();
                    break;
            }
        }

        //5TO PASO Guardo el Item
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!cargandoItem)
            {
                MessageBox.Show("Seleccione un Producto");
                return;
            }


            if (btnAgregar.Text == "Agregar")
            {
                DatosItem datosItem = new DatosItem();

                using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                {
                    context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                    String codProducto = txtCodProducto.Text;

                    if (!context.Producto.Any(o => o.Codigo == codProducto && o.FechaBaja == null))
                    {
                        MessageBox.Show("Seleccione un Producto");
                        return;
                    }
                    else
                    {
                        Producto producto = context.Producto.Include("SubFamilia")
                                    .Include("SubFamilia.Familia")
                                    .Include("ProductoGusto")
                                    .Where(o => o.Codigo == codProducto && o.FechaBaja == null).FirstOrDefault();


                        datosItem.ProductoNombre = producto.Nombre;
                        datosItem.IdProducto = producto.Id;
                        datosItem.ProductoCodigo = producto.Codigo;

                        int cantidad;
                        if (int.TryParse(txtCantidad.Text, out cantidad))
                            datosItem.Cantidad = cantidad;
                        else
                        {
                            datosItem.Cantidad = 1;
                            txtCantidad.Text = "1";
                        }


                        //LE AGREGO EL IMPORTE QUE  CORRESPONDE SEGUN EL TIPO DE LISTADO
                        decimal precioUnitario = PrecioBiz.GetPrecioProducto(cmbLista.SelectedValue.ToString(), producto);

                        datosItem.PrecioUnitario = precioUnitario;
                        if (txtPrecio.Text != precioUnitario.ToString())
                        {
                            datosItem.PrecioUnitario = Convert.ToDecimal(txtPrecio.Text);
                            datosItem.PrecioModificado = true;
                            datosPedido.PrecioModificado = true;
                        }

                        datosItem.Observacion = txtObservacionItemPedido.Text.Replace("\n", String.Empty).Replace("\t", String.Empty).Replace("\r", String.Empty);
                        datosItem.DatosItemGusto.AddRange(new List<DatosItemGusto>(gustosSeleccionados));
                        datosPedido.DatosItem.Add(datosItem);
                    }

                    LimpiarTXT();
                    ListarAll();
                    CargarGustos();
                    lblImagenAdvertencia.Visible = false;
                    lblStock.Text = "0";
                    //AGREGO EL MONTO TOTAL DEL PEDIDO
                    datosPedido.PrecioTotal = datosPedido.PrecioTotal + (datosItem.PrecioUnitario * datosItem.Cantidad);
                    ActualizarMonto();
                    txtCodProducto.Focus();
                }
            }
            else//Modificar
            {
                btnAgregar.Text = "Agregar";

                HabilitarControles(true);

                int index = itemPedidoGrillaStandard.SelectedRows[0].Index;
                DatosItem datosItem = datosPedido.DatosItem.ElementAt(index);

                using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                {
                    context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                    String codProducto = txtCodProducto.Text;

                    if (!context.Producto.Any(o => o.Codigo == codProducto && o.FechaBaja == null))
                    {
                        MessageBox.Show("Seleccione un Producto");
                        return;
                    }
                    else
                    {

                        Producto producto = context.Producto.Include("SubFamilia")
                                    .Include("SubFamilia.Familia")
                                    .Include("ProductoGusto")
                                    .Where(o => o.Codigo == codProducto && o.FechaBaja == null).FirstOrDefault();

                        datosItem.ProductoNombre = producto.Nombre;
                        datosItem.IdProducto = producto.Id;
                        datosItem.ProductoCodigo = producto.Codigo;

                        int cantidad;
                        if (int.TryParse(txtCantidad.Text, out cantidad))
                            datosItem.Cantidad = cantidad;
                        else
                        {
                            datosItem.Cantidad = 1;
                            txtCantidad.Text = "1";
                        }


                        //LE AGREGO EL IMPORTE QUE  CORRESPONDE SEGUN EL TIPO DE LISTADO
                        decimal precioUnitario = PrecioBiz.GetPrecioProducto(cmbLista.SelectedValue.ToString(), producto);

                        datosItem.PrecioUnitario = precioUnitario;
                        if (txtPrecio.Text != precioUnitario.ToString())
                        {
                            datosItem.PrecioUnitario = Convert.ToDecimal(txtPrecio.Text);
                            datosItem.PrecioModificado = true;
                            datosPedido.PrecioModificado = true;
                        }

                        datosItem.Observacion = txtObservacionItemPedido.Text.Replace("\n", String.Empty).Replace("\t", String.Empty).Replace("\r", String.Empty);
                        datosItem.DatosItemGusto.Clear();
                        datosItem.DatosItemGusto.AddRange(new List<DatosItemGusto>(gustosSeleccionados));

                    }
                }

                LimpiarTXT();
                ListarAll();
                CargarGustos();
                lblImagenAdvertencia.Visible = false;
                lblStock.Text = "0";
                //AGREGO EL MONTO TOTAL DEL PEDIDO
                datosPedido.PrecioTotal = datosPedido.PrecioTotal + (datosItem.PrecioUnitario * datosItem.Cantidad);
                ActualizarMonto();
                txtCodProducto.Focus();

            }
            gustosSeleccionados.Clear();
        }

        private void LimpiarTXT()
        {
            txtCodProducto.Focus();

            //BLANQUEO LOS DATOS PARA BUSCAR UN ITEM NUEVO
            txtCodProducto.Text = String.Empty;
            txtCantidad.Text = String.Empty;
            txtPrecio.Text = String.Empty;
            txtObservacionItemPedido.Text = String.Empty;
            lblStock.Text = String.Empty;
            //DESHABILITO NUEVAMNETE LOS TXTS
            txtCantidad.Enabled = false;
            txtPrecio.Enabled = false;
            HabilitarControles(true);
            OcultarDetalleProducto();
            lblProducto.Text = string.Empty;
        }

        //Opcional
        private void frmNuevoPedido_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    CancelarPedido();
                    break;
                case Keys.F8: //OPCIONAL 1ER PASO--- F8
                    var context = new entidadesVenetoDigital(Conexion.GetConexion());
                    context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                    int idProducto;
                    frmBusquedaProductos buscarProductos = new frmBusquedaProductos(false);

                    if (buscarProductos.ShowDialog(out idProducto) == DialogResult.OK)
                    {
                        HabilitarControles(false);

                        Producto producto = context.Producto.Include("SubFamilia")
                            .Include("SubFamilia.Familia")
                            .Include("ProductoGusto")
                            .Include("ProductoDependiente")
                            .Where(o => o.Id == idProducto).FirstOrDefault();
                        lblStock.Text = producto.ProductoDependiente == null ? producto.Stock.ToString() : producto.ProductoDependiente.Stock.ToString();
                        lblImagenAdvertencia.Visible = producto.Stock <= producto.StockMinimo;

                        if (!string.IsNullOrEmpty(producto.Descripcion))
                        {
                            pbDetalle.Visible = true;
                            ttDetalle.SetToolTip(this.pbDetalle, producto.Descripcion);
                        }
                        else
                        {
                            OcultarDetalleProducto();
                        }

                        lblProducto.Text = producto.Nombre;
                        txtCodProducto.Text = producto.Codigo;

                        if (producto.SubFamilia.Nombre == SubFamilia.AGranel)
                        {
                            List<Producto> gustos = new List<Producto>();

                            if (btnAgregar.Text == "Editar")
                            {
                                foreach (DatosItemGusto g in gustosSeleccionados)
                                {
                                    Producto p = new Producto(g.IdProducto, g.ProductoNombre, g.ProductoCodigo);
                                    gustos.Add(p);
                                }
                            }


                            frmGustos frm = new frmGustos(gustos, producto.Nombre, producto.PrecioMostrador, producto.PrecioDelivery, datosPedido.ClienteDomicilio, producto.Descripcion);
                            if (frm.ShowDialog(out gustos) == DialogResult.Cancel)
                            {
                                txtCantidad.Text = string.Empty;
                                txtPrecio.Text = string.Empty;
                                txtCodProducto.Text = "";
                                lblProducto.Text = "";
                                OcultarDetalleProducto();
                                return;
                            }
                            else
                            {
                                gustosSeleccionados.Clear();
                                foreach (Producto prod in gustos)
                                {
                                    DatosItemGusto gusto = new DatosItemGusto();
                                    gusto.IdProducto = prod.Id;
                                    gusto.ProductoNombre = prod.Nombre;
                                    gusto.ProductoCodigo = prod.Codigo;
                                    gustosSeleccionados.Add(gusto);
                                }
                            }
                        }
                        else if (producto.ProductoGusto.Count() > 0)
                        {
                            List<Producto> gustos = new List<Producto>();
                            if (btnAgregar.Text == "Editar")
                            {
                                foreach (DatosItemGusto g in gustosSeleccionados)
                                {
                                    Producto p = new Producto(g.IdProducto, g.ProductoNombre, g.ProductoCodigo);
                                    gustos.Add(p);
                                }
                            }

                            frmGustos frm = new frmGustos(gustos, producto.Nombre, producto.PrecioMostrador, producto.PrecioDelivery, producto.ProductoGusto, (int)producto.CantidadaSeleccionar, datosPedido.ClienteDomicilio, producto.Descripcion);
                            if (frm.ShowDialog(out gustos) == DialogResult.Cancel)
                            {
                                txtCantidad.Text = string.Empty;
                                txtPrecio.Text = string.Empty;
                                txtCodProducto.Text = "";
                                lblProducto.Text = "";
                                OcultarDetalleProducto();
                                return;
                            }
                            else
                            {
                                gustosSeleccionados.Clear();
                                foreach (Producto prod in gustos)
                                {
                                    DatosItemGusto gusto = new DatosItemGusto();
                                    gusto.IdProducto = prod.Id;
                                    gusto.ProductoNombre = prod.Nombre;
                                    gusto.ProductoCodigo = prod.Codigo;
                                    gustosSeleccionados.Add(gusto);
                                }
                            }
                        }


                        //MUESTRO EL PRECIO EN EL TXT
                        decimal precioUnitario = PrecioBiz.GetPrecioProducto(cmbLista.SelectedValue.ToString(), producto);
                        txtPrecio.Text = precioUnitario.ToString();
                        //SETEO CANTIDAD DEFAULT                    
                        txtCantidad.Enabled = true;
                        txtCantidad.Text = "1";
                        txtCantidad.Focus();
                        context.Dispose();
                    }
                    break;

                case Keys.F9:
                    if (!entroDesdeRemito)//ES RETIRO
                    {
                        frmEntregaProgramada frmEntregaProg = new frmEntregaProgramada(datosPedido);
                        frmEntregaProg.Invisible_chBoxhabilitarProgramacion(DesdeFrmpedidoProgramado);
                        frmEntregaProg.ShowDialog(out datosPedido);
                        MostrarAvisos();
                    }
                    break;

                case Keys.F10:
                    if (!entroDesdeRemito)//ES RETIRO
                    {
                        frmPagoTarjeta frmPago = new frmPagoTarjeta(datosPedido);
                        frmPago.ShowDialog(out datosPedido);
                        MostrarAvisos();
                        MostrarAdvertencias();
                    }
                    break;

                case Keys.F11:
                    AgregarPromocionAlPedido();
                    MostrarAvisos();
                    break;
                case Keys.F7:
                    if (!entroDesdeRemito)//ES RETIRO
                    {
                        SeleccionaEfectivo();

                        datosPedido.FormaDePago = FormaDePago.Efectivo;
                        MostrarAvisos();
                    }
                    break;

                case Keys.F4:
                    if (!entroDesdeRemito)//ES RETIRO
                    {
                        var contextf4 = new entidadesVenetoDigital(Conexion.GetConexion());
                        frmConfirmarCliente frmagregardatos;
                        int _idCliente = datosPedido.ClienteId;

                        switch (estadoCliente)
                        {
                            case Cliente.Estado.AConfirmar:

                                frmagregardatos = new frmConfirmarCliente(datosPedido.ClienteId, Cliente.Estado.AConfirmar);

                                if (frmagregardatos.ShowDialog(out _idCliente) == DialogResult.Yes)
                                {
                                    datosPedido.ClienteId = _idCliente;
                                    datosPedido.ClienteApellidoNombre = contextf4.Persona.OfType<Cliente>().Where(o => o.Id == _idCliente).FirstOrDefault().ToString();
                                    datosPedido.ClienteDomicilio = contextf4.Persona.OfType<Cliente>().Include("Domicilio").Include("Domicilio.Calle").Where(o => o.Id == _idCliente).SingleOrDefault().ToStringClienteDomicilio();
                                    datosPedido.EstadoPedido = EstadoPedido.EnPreparacion;
                                    datosPedido.EstadoPedidoDescripcion = "EN PREPARACION";
                                    estadoCliente = Cliente.Estado.Editar;
                                }
                                break;

                            case Cliente.Estado.FaltaDomicilio:
                                frmagregardatos = new frmConfirmarCliente(datosPedido.ClienteId, Cliente.Estado.FaltaDomicilio);
                                if (frmagregardatos.ShowDialog(out _idCliente) == DialogResult.Yes)
                                {
                                    Cliente cliente = contextf4.Persona.OfType<Cliente>().Where(o => o.Id == _idCliente && o.FechaBaja == null).FirstOrDefault();
                                    if (datosPedido.EstadoPedido == EstadoPedido.AConfirmar)//SI ERA UN PEDIDO A CONFIRMAR, LE CONFIRMO EL CLIENTE
                                        datosPedido.EstadoPedido = EstadoPedido.EnPreparacion;
                                    else if (datosPedido.EstadoPedido == EstadoPedido.SinDomicilio && cliente.Domicilio != null)
                                        datosPedido.EstadoPedido = EstadoPedido.EnPreparacion;

                                }
                                break;

                            case Cliente.Estado.Editar:
                                frmagregardatos = new frmConfirmarCliente(datosPedido.ClienteId, Cliente.Estado.Editar);
                                if (frmagregardatos.ShowDialog(out _idCliente) == DialogResult.Yes)
                                {
                                    Cliente cliente = contextf4.Persona.OfType<Cliente>().Where(o => o.Id == _idCliente && o.FechaBaja == null).FirstOrDefault();
                                    if (datosPedido.EstadoPedido == EstadoPedido.AConfirmar)//SI ERA UN PEDIDO A CONFIRMAR, LE CONFIRMO EL CLIENTE
                                        datosPedido.EstadoPedido = EstadoPedido.EnPreparacion;
                                    else if (datosPedido.EstadoPedido == EstadoPedido.SinDomicilio && cliente.Domicilio != null)
                                        datosPedido.EstadoPedido = EstadoPedido.EnPreparacion;

                                }
                                break;
                        }


                        contextf4.Dispose();
                    }
                    break;

                case Keys.F12:
                    if (!entroDesdeRemito)//ES RETIRO
                    {
                        if (datosPedido.ClienteId > 0)
                        {
                            string concepto = datosPedido.Retiro != null ? datosPedido.Retiro.Concepto : string.Empty;
                            int idUsuarioRetiro = datosPedido.Retiro != null ? datosPedido.Retiro.Autoriza.Id : 0;

                            frmPedidoRetiros frmR = new frmPedidoRetiros(datosPedido.ClienteId, concepto, idUsuarioRetiro);
                            Retiro retiro = new Retiro();
                            if (frmR.ShowDialog(out retiro) == DialogResult.OK)
                            {
                                datosPedido.Retiro = new Retiro();
                                datosPedido.Retiro.Concepto = retiro.Concepto;
                                datosPedido.Retiro.Retira = retiro.Retira;
                                datosPedido.Retiro.Autoriza = retiro.Autoriza;
                                datosPedido.EstadoPedido = EstadoPedido.EnPreparacion;
                                datosPedido.EstadoPedidoDescripcion = "EN PREPARACION";
                                datosPedido.FormaDePago = FormaDePago.Retiro;
                                MostrarAvisos();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Seleccione un cliente", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }

                    break;

                case Keys.F6: //OPCIONAL 1ER PASO--- F8
                    using (var contextf6 = new entidadesVenetoDigital(Conexion.GetConexion()))
                    {
                        contextf6.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                        int idProductof6 = 0;
                        frmBusquedaProductosRanking buscarP = new frmBusquedaProductosRanking();

                        if (buscarP.ShowDialog(out idProductof6) == DialogResult.OK)
                        {
                            HabilitarControles(false);

                            Producto producto = contextf6.Producto.Include("SubFamilia")
                                .Include("SubFamilia.Familia")
                                .Include("ProductoGusto")
                                .Include("ProductoDependiente")
                                .Where(o => o.Id == idProductof6).SingleOrDefault();
                            lblStock.Text = producto.ProductoDependiente == null ? producto.Stock.ToString() : producto.ProductoDependiente.Stock.ToString();
                            lblImagenAdvertencia.Visible = producto.Stock <= producto.StockMinimo;

                            if (!string.IsNullOrEmpty(producto.Descripcion))
                            {
                                pbDetalle.Visible = true;
                                ttDetalle.SetToolTip(this.pbDetalle, producto.Descripcion);
                            }
                            else
                            {
                                OcultarDetalleProducto();
                            }

                            lblProducto.Text = producto.Nombre;
                            txtCodProducto.Text = producto.Codigo;

                            if (producto.SubFamilia.Nombre == SubFamilia.AGranel)
                            {
                                List<Producto> gustos = new List<Producto>();

                                if (btnAgregar.Text == "Editar")
                                {
                                    foreach (DatosItemGusto g in gustosSeleccionados)
                                    {
                                        Producto p = new Producto(g.IdProducto, g.ProductoNombre, g.ProductoCodigo);
                                        gustos.Add(p);
                                    }
                                }


                                frmGustos frm = new frmGustos(gustos, producto.Nombre, producto.PrecioMostrador, producto.PrecioDelivery, datosPedido.ClienteDomicilio, producto.Descripcion);
                                if (frm.ShowDialog(out gustos) == DialogResult.Cancel)
                                {
                                    txtCantidad.Text = string.Empty;
                                    txtPrecio.Text = string.Empty;
                                    txtCodProducto.Text = "";
                                    lblProducto.Text = "";
                                    OcultarDetalleProducto();
                                    return;
                                }
                                else
                                {
                                    gustosSeleccionados.Clear();
                                    foreach (Producto prod in gustos)
                                    {
                                        DatosItemGusto gusto = new DatosItemGusto();
                                        gusto.IdProducto = prod.Id;
                                        gusto.ProductoNombre = prod.Nombre;
                                        gusto.ProductoCodigo = prod.Codigo;
                                        gustosSeleccionados.Add(gusto);
                                    }
                                }
                            }
                            else if (producto.ProductoGusto.Count() > 0)
                            {
                                List<Producto> gustos = new List<Producto>();
                                if (btnAgregar.Text == "Editar")
                                {
                                    foreach (DatosItemGusto g in gustosSeleccionados)
                                    {
                                        Producto p = new Producto(g.IdProducto, g.ProductoNombre, g.ProductoCodigo);
                                        gustos.Add(p);
                                    }
                                }

                                frmGustos frm = new frmGustos(gustos, producto.Nombre, producto.PrecioMostrador, producto.PrecioDelivery, producto.ProductoGusto, (int)producto.CantidadaSeleccionar, datosPedido.ClienteDomicilio, producto.Descripcion);
                                if (frm.ShowDialog(out gustos) == DialogResult.Cancel)
                                {
                                    txtCantidad.Text = string.Empty;
                                    txtPrecio.Text = string.Empty;
                                    txtCodProducto.Text = "";
                                    lblProducto.Text = "";
                                    OcultarDetalleProducto();
                                    return;
                                }
                                else
                                {
                                    gustosSeleccionados.Clear();
                                    foreach (Producto prod in gustos)
                                    {
                                        DatosItemGusto gusto = new DatosItemGusto();
                                        gusto.IdProducto = prod.Id;
                                        gusto.ProductoNombre = prod.Nombre;
                                        gusto.ProductoCodigo = prod.Codigo;
                                        gustosSeleccionados.Add(gusto);
                                    }
                                }
                            }


                            //MUESTRO EL PRECIO EN EL TXT
                            decimal precioUnitario = PrecioBiz.GetPrecioProducto(cmbLista.SelectedValue.ToString(), producto);
                            txtPrecio.Text = precioUnitario.ToString();
                            //SETEO CANTIDAD DEFAULT                    
                            txtCantidad.Enabled = true;
                            txtCantidad.Text = "1";
                            txtCantidad.Focus();
                            contextf6.Dispose();
                        }
                    }
                    break;

                case Keys.F2: //MercadoPago
                    {
                        SeleccionaMercadoPago();

                        datosPedido.FormaDePago = FormaDePago.MercadoPago;
                        MostrarAvisos();
                    }
                    break;
            }

            MostrarAvisos();
        }

        private void SeleccionaEfectivo()
        {
            lblCC.Font = new Font(Label.DefaultFont, FontStyle.Bold);
            lblMercadoPago.Font = new Font(Label.DefaultFont, FontStyle.Regular);

            lblFormadePago.ForeColor = Color.Black;

            lblMPEfectivo.Visible = false;
            txtMPEfectivo.Visible = false;
        }

        private void SeleccionaMercadoPago()
        {
            lblCC.Font = new Font(Label.DefaultFont, FontStyle.Regular);
            lblMercadoPago.Font = new Font(Label.DefaultFont, FontStyle.Bold);

            lblFormadePago.ForeColor = Color.Blue;

            lblMPEfectivo.Visible = true;                
            txtMPEfectivo.Visible = true;
            lblMPEfectivo.Focus();
        }
            

        private void OcultarDetalleProducto()
        {
            pbDetalle.Visible = false;
            ttDetalle.RemoveAll();
        }

        #endregion

        private void MostrarAvisos()
        {
            if (datosPedido.FormaDePago != null)            
                lblFormadePago.Text = datosPedido.FormaDePago.ToUpper();            
            else            
                lblFormadePago.Text = "EFECTIVO";
            

            lblEstadoPedido.Text = datosPedido.EstadoPedidoDescripcion != null ? datosPedido.EstadoPedidoDescripcion.ToUpper() : "A Confirmar";
            StringBuilder stbdatosclientes = new StringBuilder();
            if (datosPedido.ClienteApellidoNombre != null)
            {
                stbdatosclientes.AppendLine(datosPedido.ClienteApellidoNombre.ToUpper());
                stbdatosclientes.AppendLine(datosPedido.ClienteDomicilio.ToUpper());
            }
            else
                stbdatosclientes.AppendLine("A CONFIRMAR");

            lblDatosPedidoCliente.Text = stbdatosclientes.ToString();
        }

        private void CancelarPedido()
        {
            if (cargandoItem)
            {
                btnAgregar.Text = "Agregar";

                gustosSeleccionados.Clear();

                LimpiarTXT();
                ListarAll();
                CargarGustos();
                lblImagenAdvertencia.Visible = false;
                lblStock.Text = "0";
                ActualizarMonto();
                cargandoItem = false;
            }
            else
            {
                if (modo == Pedido.Modo.Nuevo)
                {
                    if (MessageBox.Show("Desea Cancelar el pedido?", "Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    {
                        this.DialogResult = DialogResult.Cancel;
                        this.Close();
                    }
                }
                else
                {
                    if (MessageBox.Show("Desea Cancelar la modificación del pedido?", "Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    {
                        this.DialogResult = DialogResult.Cancel;
                        this.Close();
                    }
                }
            }
        }

        private void itemPedidoGrillaStandard_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Delete:
                    if (MessageBox.Show("Desea Borrar el Item Seleccionado??", "Borrado de Item", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        int indexItem = itemPedidoGrillaStandard.SelectedRows[0].Index;
                        //if (cobrarEnvio)
                        //{
                        //    datosPedido.DatosItem.Where(o
                        //}

                        datosPedido.DatosItem.RemoveAt(indexItem);
                        ListarAll();
                        CargarGustos();
                        ActualizarMonto();
                    }

                    break;

                case Keys.F3:

                    if (itemPedidoGrillaStandard.SelectedRows.Count > 0)
                    {
                        int index = itemPedidoGrillaStandard.SelectedRows[0].Index;
                        DatosItem EditItem = datosPedido.DatosItem.ElementAt(index);

                        if (!EditItem.IsPromo)
                        {
                            HabilitarControles(false);
                            gustosSeleccionados = new List<DatosItemGusto>(EditItem.DatosItemGusto);
                            txtCodProducto.Text = EditItem.ProductoCodigo;
                            txtCantidad.Text = EditItem.Cantidad.ToString();
                            lblProducto.Text = EditItem.ProductoNombre;
                            txtPrecio.Text = EditItem.PrecioUnitario.ToString();
                            txtObservacionItemPedido.Text = EditItem.Observacion;
                            btnAgregar.Text = "Editar";
                            datosPedido.PrecioTotal = datosPedido.PrecioTotal - (EditItem.PrecioUnitario * EditItem.Cantidad);
                            txtCodProducto.Focus();
                        }
                        else
                            MessageBox.Show("Es un item de tipo Promoción, borrar y cargar nuevamente", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    break;
            }
        }

        private void AgregarPromocionAlPedido()
        {
            idTipoLista = Convert.ToInt32(cmbLista.SelectedValue);
            List<DatosItem> lists = datosPedido.DatosItem;
            frmSeleccionarPromocion frmPedido = new frmSeleccionarPromocion(lists, idTipoLista, true);
            DialogResult result = frmPedido.ShowDialog(out lists);
            if (result == DialogResult.OK)
            {
                datosPedido.DatosItem = lists;
                ActualizarMonto();
                ListarAll();
                CargarGustos();
            }
        }

        #region EVENTOS DE CAMBIO DE COLOR DE CONTROLES

        private void txtCodProducto_Enter(object sender, EventArgs e)
        {
            txtCodProducto.BackColor = Color.Black;
            txtCodProducto.ForeColor = Color.White;

        }

        private void txtCodProducto_Leave(object sender, EventArgs e)
        {
            txtCodProducto.BackColor = Color.White;
            txtCodProducto.ForeColor = Color.Black;

        }

        private void txtCantidad_Enter(object sender, EventArgs e)
        {
            txtCantidad.BackColor = Color.Black;
            txtCantidad.ForeColor = Color.White;
        }

        private void txtCantidad_Leave(object sender, EventArgs e)
        {
            txtCantidad.BackColor = Color.White;
            txtCantidad.ForeColor = Color.Black;
        }

        private void txtPrecio_Enter(object sender, EventArgs e)
        {
            txtPrecio.BackColor = Color.Black;
            txtPrecio.ForeColor = Color.White;
        }

        private void txtPrecio_Leave(object sender, EventArgs e)
        {
            txtPrecio.BackColor = Color.White;
            txtPrecio.ForeColor = Color.Black;
        }

        private void txtObservacionItemPedido_Enter(object sender, EventArgs e)
        {
            txtObservacionItemPedido.BackColor = Color.Black;
            txtObservacionItemPedido.ForeColor = Color.White;
        }

        private void txtObservacionItemPedido_Leave(object sender, EventArgs e)
        {
            txtObservacionItemPedido.BackColor = Color.White;
            txtObservacionItemPedido.ForeColor = Color.Black;
        }

        private void obsevacionesTextBox_Leave(object sender, EventArgs e)
        {
            obsevacionesTextBox.BackColor = Color.White;
            obsevacionesTextBox.ForeColor = Color.Black;
        }

        private void obsevacionesTextBox_Enter(object sender, EventArgs e)
        {
            obsevacionesTextBox.BackColor = Color.Black;
            obsevacionesTextBox.ForeColor = Color.White;
        }


        private void itemPedidoGrillaStandard_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (IsLoad)
            {
                itemPedidoGrillaStandard.DefaultCellStyle.SelectionBackColor = Color.Black;
                itemPedidoGrillaStandard.DefaultCellStyle.SelectionForeColor = Color.White;
                itemPedidoGrillaStandard.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.Black;
                itemPedidoGrillaStandard.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
                CargarGustos();
            }
        }

        private void itemPedidoGrillaStandard_RowLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (IsLoad)
            {
                itemPedidoGrillaStandard.DefaultCellStyle.SelectionBackColor = Color.LightGray;
                itemPedidoGrillaStandard.DefaultCellStyle.SelectionForeColor = Color.Black;
                itemPedidoGrillaStandard.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.White;
                itemPedidoGrillaStandard.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.Black;
            }
        }

        private void btnAceptar_Enter(object sender, EventArgs e)
        {
            btnAceptar.BackColor = Color.Black;
            btnAceptar.ForeColor = Color.White;
        }

        private void btnAceptar_Leave(object sender, EventArgs e)
        {
            btnAceptar.BackColor = Color.White;
            btnAceptar.ForeColor = Color.Black;
        }

        private void itemPedidoGrillaStandard_DataSourceChanged(object sender, EventArgs e)
        {
            itemPedidoGrillaStandard.DefaultCellStyle.SelectionBackColor = Color.LightGray;
            itemPedidoGrillaStandard.DefaultCellStyle.SelectionForeColor = Color.Black;
            itemPedidoGrillaStandard.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.White;
            itemPedidoGrillaStandard.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.Black;
        }

        private void btnAgregar_Enter(object sender, EventArgs e)
        {
            btnAgregar.BackColor = Color.Black;
            btnAgregar.ForeColor = Color.White;
        }

        private void btnAgregar_Leave(object sender, EventArgs e)
        {
            btnAgregar.BackColor = Color.White;
            btnAgregar.ForeColor = Color.Black;
        }
        #endregion

        public bool _setPrecioMostrador { get; set; }

        private void SetPrecioMostrador()
        {
            if (_setPrecioMostrador)
            {
                cmbLista.SelectedIndex = 1;
                cmbLista.Enabled = false;
            }

        }

        private void pbDetalle_MouseHover(object sender, EventArgs e)
        {
            ttDetalle.Show(ttDetalle.GetToolTip(pbDetalle), pbDetalle);
        }

        private void bgwImprimirComanda_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            int idPedido = Convert.ToInt32(e.Argument);
            //IMPRIMO COMANDA
            Print print = new Print();
            PrintResult result = print.PrintComanda(idPedido, TipoComanda.Tipo.Reserva);
            if (!result.Estado)
                ErrorBiz.SaveError(new Exception(result.MensajeError), this.Name, Global.Usuario);
        }

        private void cmbSistemas_SelectedValueChanged(object sender, EventArgs e)
        {
            if (((PedidoSistema)cmbSistemas.SelectedItem).Id == PedidoSistema.Local)
                datosPedido.FormaDePago = FormaDePago.Efectivo;
        }

        private void txtMPEfectivo_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMPEfectivo.Text))
            {
                txtMPEfectivo.Text = "0";
            }           
        }
    }
}
