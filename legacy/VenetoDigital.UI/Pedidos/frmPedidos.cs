using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;
using VenetoDigital.UI.ImpresionComandas;

namespace VenetoDigital.UI.Pedidos
{
    public partial class frmPedidos : Form
    {
        int clienteSeleccionadoId;
        bool isClienteSeleccionado;
        bool isClienteAConfirmar;
        List<Pedido> Pedidos = new List<Pedido>();
        List<PedidoItem> ItemsPedido = new List<PedidoItem>();
        protected Cliente.Estado estadoCliente;
        private bool IsLoad = false;
        PersonaBiz personaBiz;
        PedidoBiz pedidoBiz;
        ErrorBiz errorBiz;
        IPrint Print;

        public frmPedidos()
        {
            InitializeComponent();
            dtgPedidos.AutoGenerateColumns = false;
            menuItemConfirmarPedido.Click += new EventHandler(menuItemConfirmarPedido_Click);
            menuItemCancelarPedido.Click += new EventHandler(menuItemCancelarPedido_Click);
            Print = new Print();
        }

        void menuItemCancelarPedido_Click(object sender, EventArgs e)
        {
            int idPedidoSeleccionado = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
        }

        void menuItemConfirmarPedido_Click(object sender, EventArgs e)
        {
            int idPedidoSeleccionado = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
        }

        private void CargarDatosCliente(int idCliente)
        {
            Cliente cliente = personaBiz.GetFullClienteById(idCliente);
            if (cliente != null)
            {
                isClienteSeleccionado = true;
                clienteSeleccionadoId = cliente.Id;
                txtApellido.Text = cliente.Apellido;
                txtTelefono.Text = cliente.Telefono.Numero;
                txtDatosGenerales.Clear();

                btnMapaCliente.Visible = false;

                if (cliente?.Domicilio?.Calle == null)
                {
                    txtDomicilioCalle.Text = "";
                    cliente.EstadoDatosCliente = Cliente.Estado.FaltaDomicilio;

                    txtDatosGenerales.SelectionFont = new Font("Arial", 18f, FontStyle.Regular);
                    txtDatosGenerales.SelectionColor = Color.Red;
                    txtDatosGenerales.AppendText("MIGRAR DATOS DEL DOMICILIO");
                    txtDatosGenerales.AppendText("\r");
                }
                else
                {
                    btnMapaCliente.Visible = true;


                    txtDomicilioCalle.BackColor = Color.White;
                    txtDomicilioCalle.Text = cliente.Domicilio.Calle.Nombre;
                    txtDatosGenerales.SelectionFont = new Font("Arial", 15f, FontStyle.Regular);
                    txtDatosGenerales.AppendText(cliente.Domicilio.Calle.Nombre + " " + cliente.Domicilio.Numero);
                    txtDatosGenerales.AppendText("\r");

                    if (!string.IsNullOrEmpty(cliente.Domicilio.Departamento))
                    {
                        txtDatosGenerales.SelectionFont = new Font("Arial", 15f, FontStyle.Regular);
                        txtDatosGenerales.AppendText(String.Concat("Departamento: ", cliente.Domicilio.Departamento));
                    }

                    if (!string.IsNullOrEmpty(cliente.Domicilio.Piso))
                    {
                        txtDatosGenerales.SelectionFont = new Font("Arial", 15f, FontStyle.Regular);
                        txtDatosGenerales.AppendText(String.Concat("  Piso: ", cliente.Domicilio.Piso));
                    }
                    if (!string.IsNullOrEmpty(cliente.Domicilio.Torre))
                    {
                        txtDatosGenerales.SelectionFont = new Font("Arial", 15f, FontStyle.Regular);
                        txtDatosGenerales.AppendText(String.Concat("  Torre: ", cliente.Domicilio.Torre));
                    }
                    txtDatosGenerales.AppendText("\r");
                    txtDatosGenerales.SelectionFont = new Font("Arial", 15f, FontStyle.Regular);
                    txtDatosGenerales.AppendText(cliente.Domicilio.Calle.Localidad.Nombre);

                    txtDatosGenerales.AppendText("\r");
                    txtDatosGenerales.AppendText("\r");
                }

                if (!string.IsNullOrEmpty(cliente.Nota))
                {
                    txtDatosGenerales.SelectionFont = new Font("Arial", 15f, FontStyle.Regular);
                    txtDatosGenerales.AppendText(cliente.Nota);
                    txtDatosGenerales.AppendText("\r");
                }

                if (cliente.TarjetaDeCredito.Count > 0)
                {
                    txtDatosGenerales.SelectionColor = Color.Red;
                    txtDatosGenerales.SelectionBackColor = Color.Black;
                    txtDatosGenerales.SelectionFont = new Font("Consolas", 9f, FontStyle.Bold);
                    txtDatosGenerales.AppendText("Posee Tarjeta/s de crédito/s.");
                    txtDatosGenerales.AppendText("\r");
                }

                if (cliente.Pedido.Any(o => o.EstadoPedido.Nombre == EstadoPedido.AConfirmar ||
                    o.EstadoPedido.Nombre == EstadoPedido.AsignarMovil || o.EstadoPedido.Nombre == EstadoPedido.EnPreparacion
                    || o.EstadoPedido.Nombre == EstadoPedido.EntregaProgramada))
                {
                    txtDatosGenerales.AppendText("\r");
                    txtDatosGenerales.SelectionColor = Color.Red;
                    txtDatosGenerales.SelectionFont = new Font("Arial", 15f, FontStyle.Bold);
                    txtDatosGenerales.AppendText("Número de pedidos no procesados: " + cliente.Pedido.Where(o => o.EstadoPedido.Nombre == EstadoPedido.AConfirmar ||
                    o.EstadoPedido.Nombre == EstadoPedido.AsignarMovil || o.EstadoPedido.Nombre == EstadoPedido.EnPreparacion
                    || o.EstadoPedido.Nombre == EstadoPedido.EntregaProgramada).Count().ToString());
                    txtDatosGenerales.AppendText("\r");
                }

                if (cliente.Pedido.Where(o => o.EstadoPedido.Nombre == EstadoPedido.CuentaCorriente).Count() > 0)
                {
                    txtDatosGenerales.SelectionColor = Color.Red;
                    txtDatosGenerales.SelectionBackColor = Color.Black;
                    txtDatosGenerales.SelectionFont = new Font("Consolas", 9f, FontStyle.Bold);
                    txtDatosGenerales.AppendText("Posee pedidos en Cta.Cte.(Sin Pagar)");
                }

                StringBuilder domiciliosAlternativos = new StringBuilder();
                foreach (Domicilio dom in cliente.DomicilioAlternativo)
                {
                    domiciliosAlternativos.AppendLine(dom.ToString());
                }

                StringBuilder telefonosAlternativos = new StringBuilder();
                foreach (Telefono tel in cliente.TelefonoAlternativo)
                {
                    telefonosAlternativos.AppendLine(tel.ToString());
                }

                //Advertencias
                ListDictionary advertencia = cliente.GetAdvertencias();

                if (advertencia.Count != 0)
                {
                    MessageBox.Show(advertencia["TextoAdvertencia"].ToString(), "Advertencias del cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private Color GetColorXColorAdvertencia(String colorAdvertencia)
        {
            Color resultado = Color.White;
            //if (colorAdvertencia == Cliente.ColoresAdvertencia.Rojo.ToString()) resultado = Color.Red;

            return resultado;
        }

        private void frmPedidos_Load(object sender, EventArgs e)
        {
            this.Text = this.Text + " - PLANILLA: " + Global.Planilla.ToString();
            personaBiz = new PersonaBiz();
            pedidoBiz = new PedidoBiz();
            errorBiz = new ErrorBiz();

            Usuario usuario = personaBiz.GetUsuarioPerfilById(Global.Usuario);
            foreach (ControlDeshabilitado menu in usuario.Perfil.ControlDeshabilitado.Where(o => o.NombreControl == this.Name))
            {
                try
                {
                    toolMenuMedio.Items.Find(menu.Nombre, true).FirstOrDefault().Enabled = false;
                }
                catch (Exception ex)
                {
                    using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                    {
                        Error error = new Error();
                        error.Descripcion = ex.Message;
                        error.Fecha = DateTime.Now;
                        error.Pantalla = this.Name;
                        error.UserId = Global.Usuario;
                        errorBiz.SaveError(error);
                    }
                }
            }

            txtTelefono.Focus();
        }

        private void CargarPedido()
        {
            if (isClienteAConfirmar)
            {
                frmNuevoPedido frmnuevoPedido = new frmNuevoPedido(0, 0, Cliente.Estado.AConfirmar, Pedido.Modo.Nuevo);
                int idPedidoGuardado;
                if (frmnuevoPedido.ShowDialog(out idPedidoGuardado) == DialogResult.OK)
                {
                    isClienteAConfirmar = false;
                    //RESTAR STOCK
                    RestardeStock(idPedidoGuardado);
                    LimpiarDatos();
                    ListarPedidos();
                }
                else
                {
                    isClienteSeleccionado = false;
                    LimpiarDatos();
                }
            }
            else if (isClienteSeleccionado)
            {
                int idPedidoGuardado;
                frmNuevoPedido frmnuevoPedido = new frmNuevoPedido(0, clienteSeleccionadoId, Cliente.Estado.Editar, Pedido.Modo.Nuevo);

                if (frmnuevoPedido.ShowDialog(out idPedidoGuardado) == DialogResult.OK)
                {
                    pedidoBiz.SaveCliente(idPedidoGuardado, clienteSeleccionadoId);

                    //RESTAR STOCK
                    backgroundWorkerPedidos.RunWorkerAsync(idPedidoGuardado);
                    LimpiarDatos();
                    ListarPedidos();
                }
                else
                {
                    isClienteSeleccionado = false;
                    LimpiarDatos();
                }
            }
        }

        private void LimpiarDatos()
        {
            txtApellido.Text = "";
            txtTelefono.Text = "";
            txtDomicilioCalle.Text = "";
            txtDatosGenerales.Text = "";
            isClienteAConfirmar = false;
            isClienteSeleccionado = false;
            txtDomicilioCalle.BackColor = Color.White;
            txtTelefono.Focus();
            btnMapaCliente.Visible = false;
        }

        private void ListarPedidos()
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.Pedido.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                var pedidos = from r in context.Pedido
                                    .Include("Cliente.Domicilio.Calle")
                                    .Include("Cliente.Telefono")
                                    .Include("EstadoPedido")
                                    .Include("FormadePago")
                                    .Include("Sistema")
                                    .Where(o => o.PedidoTipo.Nombre == PedidoTipo.Delivery
                                        && (o.EstadoPedido.Nombre == EstadoPedido.AConfirmar
                                        || o.EstadoPedido.Nombre == EstadoPedido.EnPreparacion
                                        || (o.EstadoPedido.Nombre == EstadoPedido.EntregaProgramada && o.FechaHoraAviso <= DateTime.Now)
                                        || o.EstadoPedido.Nombre == EstadoPedido.SinDomicilio)).ToList()
                              select new
                              {
                                  Id = r.Id,
                                  ClienteCol = r.Cliente != null ? r.Cliente.ToString() : "A CONFIRMAR",
                                  Domicilio = r.Cliente != null && r.Cliente.Domicilio != null ? r.Cliente.Domicilio.ToString() : "",
                                  Precio = "$ " + r.PrecioTotal,
                                  FechaCargaPedido = r.FechaCargaPedido.ToString("dd/MM/yyyy HH:mm"),
                                  Estado = r.EstadoPedido.Descripcion,
                                  IdEstado = r.EstadoPedido.Nombre,
                                  PrecioModificado = r.PrecioModificado == true ? "SI" : "",
                                  FormadePago = r.FormaDePago != null ? r.FormaDePago.Nombre : "A CONFIRMAR",//TODO: CAMBIAR EL MENSAJE
                                  idCliente = r.Cliente != null ? r.Cliente.Id : 0,
                                  TelefonoCol = r.Cliente != null && r.Cliente.Telefono != null ? r.Cliente.Telefono.ToString() : string.Empty,
                                  IdSistema = r.Sistema.Id.ToString(),
                                  Sistema = r.Sistema.Id > 1 ? r.Sistema.Nombre.Substring(0, 1) : "",
                                  ImporteFinal = pedidoBiz.GetImporteFinal(r.Id).ToString("C2")

                              };

                dtgPedidos.DataSource = pedidos.OrderByDescending(o => o.Id).ToList();
                ListarItem();

                txtDomicilioCalle.TabStop = dtgPedidos.RowCount == 0;
                txtApellido.TabStop = dtgPedidos.RowCount == 0;
                context.Dispose();

                List<int> IdsEntregaProgramada = new List<int>();

                if (pedidos.Any(o => o.IdEstado == EstadoPedido.EntregaProgramada))
                {
                    pedidos.Where(o => o.IdEstado == EstadoPedido.EntregaProgramada).ToList().ForEach(o => IdsEntregaProgramada.Add(o.Id));
                    bgwAvisoPapel.RunWorkerAsync(IdsEntregaProgramada);
                }


                if (pedidoBiz.GetPedidosProgramadosDelDia().Count > 0) btnPedidosProgramados.BackColor = Color.Red;
                else if (pedidoBiz.GetPedidosProgramados().Count > 0) btnPedidosProgramados.BackColor = Color.Yellow;
                else btnPedidosProgramados.BackColor = Color.LightGray;
            }
        }

        private Form MdiChildExist(string name)
        {
            foreach (Form frmExiste in this.MdiParent.MdiChildren)
                if (frmExiste.Name == name)
                    return frmExiste;
            return null;
        }

        private void ListarItem()
        {
            if (dtgPedidos.SelectedRows.Count != 0)
            {
                using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                {
                    context.ContextOptions.LazyLoadingEnabled = true;
                    context.Pedido.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;

                    int idPedidoSeleccionado = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
                    Pedido pedido = context.Pedido.Where(o => o.Id == idPedidoSeleccionado).FirstOrDefault();
                    StringBuilder texto = new StringBuilder();
                    texto.AppendLine("Total pedido: " + pedido.PrecioTotal.ToString("C2"));
                    texto.AppendLine("");
                    texto.AppendLine("Cantidad de Productos: " + (pedido.PedidoItem.Count() + pedido.PedidoPromocion.Count()).ToString());
                    texto.AppendLine();

                    if (!string.IsNullOrEmpty(pedido.Obsevaciones))
                    {
                        texto.AppendLine(pedido.Obsevaciones);
                        texto.AppendLine();
                    }

                    texto.AppendLine(pedido.GetInformacionItems().ToString());
                    if (pedido.Cliente != null)
                        texto.AppendLine(pedido.Cliente.GetInformacionGral().ToString());
                    txtItemsPedido.Text = texto.ToString();
                    context.Dispose();
                }
            }
            else
            {
                txtItemsPedido.Text = string.Empty;
            }
        }

        private void BuscarXDomicilio()
        {
            List<Cliente> listClientes = new List<Cliente>();

            if (!string.IsNullOrEmpty(txtDomicilioCalle.Text))
                listClientes = personaBiz.GetClientesXCalleyNumero(txtDomicilioCalle.Text);


            if (listClientes.Count > 1)
            {
                frmListaClientes frmListadoClientes = new frmListaClientes(listClientes, true);
                int idCliente;
                DialogResult result = frmListadoClientes.ShowDialog(out idCliente);
                if (result == DialogResult.OK)
                    CargarDatosCliente(idCliente);
            }
            else if ((listClientes.Count == 1))
            {
                CargarDatosCliente(listClientes.First().Id);
            }
            else
            {
                MessageBox.Show("No se encuentra el cliente", "Delivery");
                isClienteSeleccionado = false;
            }
        }

        private void ctxMenuOpcionesPedidos_Opening(object sender, CancelEventArgs e)
        {
            if (dtgPedidos.SelectedRows[0].Cells["Estado"].Value.Equals(EstadoPedido.AConfirmar))
            {
                ctxMenuOpcionesPedidos.Enabled = true;
            }
            else
            {
                ctxMenuOpcionesPedidos.Enabled = false;
            }
        }

        private void MostrarAdvertencias()
        {
            if (dtgPedidos.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in this.dtgPedidos.Rows)
                {
                    if (row.Cells["PrecioModificado"].Value != null && row.Cells["PrecioModificado"].Value.ToString() == "SI")
                    {
                        row.Cells["Precio"].Style.ForeColor = Color.Red;
                        row.Cells["Precio"].Style.Font = new Font("Tahoma", 9, FontStyle.Bold);
                    }

                    if (row.Cells["FormaDePago"].Value != null &&
                     (row.Cells["FormaDePago"].Value.ToString() == "MercadoPago"))
                    {
                        row.DefaultCellStyle.ForeColor = Color.Blue;
                    }

                    if (row.Cells["IdSistema"].Value != null && row.Cells["IdSistema"].Value.ToString() != "1")
                    {
                        row.Cells["Sistema"].Style.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
                        row.Cells["Sistema"].Style.BackColor = Color.OrangeRed;
                    }


                }
            }
        }

        #region EVENTOS DE CONTROLES
        private void frmPedidos_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F1:
                    //SI ESTA EN BLANCO EL NUMERO DE TELEFONO Y PRESIONO F1 ES CLIENTE A CONFIRMAR
                    if (String.IsNullOrWhiteSpace(txtTelefono.Text) && !isClienteSeleccionado)
                        CrearNuevoPedido();
                    else
                        CargarPedido();
                    break;

                case Keys.F2:
                    BuscarCliente();
                    break;

                case Keys.F5: //PASO PEDIDO A ESTADO ASIGNAR MOVIL
                    RecepcionarPedido();
                    break;

                case Keys.F9: //PASO PEDIDO A ESTADO ASIGNAR MOVIL
                    Facturar();
                    break;

                case Keys.F4:
                    MostrarDatosClienteSeleccionado();
                    break;

                case Keys.F3:
                    ModificarPedido();
                    break;

                case Keys.F10:
                    ImprimirComanda();
                    break;

                case Keys.Escape:
                    txtTelefono.Focus();
                    break;

                case Keys.F6:
                    frmBusquedaProductosRanking buscarP = new frmBusquedaProductosRanking();
                    buscarP.ShowDialog();
                    break;

            }
        }

        private void ImprimirComanda()
        {
            if (dtgPedidos.SelectedRows.Count > 0 && dtgPedidos.SelectedRows[0].Cells["idEstado"].Value.ToString() == EstadoPedido.EntregaProgramada
                       && (Global.Perfil == Perfil.Administrador || Global.Perfil == Perfil.Auditor))
            {
                int idPedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
                bool pedidoImpresoProgramado = pedidoBiz.IsImpresoProgramado(idPedido);
                string mensaje = string.Empty;
                if (pedidoImpresoProgramado)
                    mensaje = "Desea imprimir la comanda programada?\rEsta comanda no tendrá los items del pedido porque ya fue impresa.";
                else
                    mensaje = "Desea imprimir la comanda programada?";
                if (MessageBox.Show(mensaje, "Delivery",
              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Cursor.Current = Cursors.WaitCursor;
                    TipoComanda.Tipo tipo = TipoComanda.Tipo.Pedido;
                    if (pedidoImpresoProgramado)
                        tipo = TipoComanda.Tipo.ReservaPreparada;

                    //IMPRIMO COMANDA                   
                    if (!Print.PrintComanda(idPedido, tipo).Estado)
                        MessageBox.Show("Error al imprimir comanda", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
                        pedidoBiz.MarcarImpresionPedidoProgramado(idPedido);
                    Cursor.Current = Cursors.Default;
                }
            }
        }

        private void RecepcionarPedido()
        {
            if (dtgPedidos.SelectedRows.Count > 0)
            {
                Cursor.Current = Cursors.WaitCursor;
                if (dtgPedidos.SelectedRows[0].Cells["Estado"].Value.Equals("EN PREPARACION"))
                {
                    if (MessageBox.Show("Desea Recepcionar Pedido", "Recepcion de Pedido",
                        MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK
                        && !bgwImprimirComanda.IsBusy)
                    {
                        int idPedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
                        if (pedidoBiz.GetEstado(idPedido) != EstadoPedido.EnPreparacion)
                            MessageBox.Show("Cambiado de estado en otra terminal.", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                        {
                            if (!dtgPedidos.SelectedRows[0].Cells["FormadePago"].Value.Equals(FormaDePago.Retiro) 
                                && !dtgPedidos.SelectedRows[0].Cells["FormadePago"].Value.Equals(FormaDePago.Mixto)
                                && !dtgPedidos.SelectedRows[0].Cells["FormadePago"].Value.Equals(FormaDePago.Vaucher)
                                && !dtgPedidos.SelectedRows[0].Cells["FormadePago"].Value.Equals(FormaDePago.PagoOnline)
                                && !dtgPedidos.SelectedRows[0].Cells["FormadePago"].Value.Equals(FormaDePago.MercadoPago))
                                pedidoBiz.EditFormaDePago(idPedido, FormaDePago.Efectivo);
                            pedidoBiz.SaveEstadoAndImprimir(idPedido, EstadoPedido.AsignarMovil, false, false, Global.Usuario);
                            ImprimirComanda(idPedido);
                        }
                        ListarPedidos();
                        txtTelefono.Focus();
                    }
                }
                else if (dtgPedidos.SelectedRows[0].Cells["Estado"].Value.Equals("ENTREGA PROGRAMADA"))
                {
                    if (MessageBox.Show("Desea Recepcionar Pedido en estado ENTREGA PROGRAMADA? \rRecuerde que al pasarlo, el aviso no va a ser mostrado",
                        "Recepcion de Pedido", MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Information) == DialogResult.OK
                        && !bgwImprimirComanda.IsBusy)
                    {
                        int idPedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
                        pedidoBiz.EditFormaDePago(idPedido, FormaDePago.Efectivo);
                        pedidoBiz.SaveEstadoAndImprimir(idPedido, EstadoPedido.AsignarMovil, false, false, Global.Usuario);
                        pedidoBiz.SetPlanilla(idPedido, Global.Planilla);
                        //ImprimirComanda(idPedido);
                        ListarPedidos();
                    }
                }
                else if (dtgPedidos.SelectedRows[0].Cells["Estado"].Value.Equals("SIN DOMICILIO"))
                {
                    MessageBox.Show("Confirmar Domicilio del Cliente", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (dtgPedidos.SelectedRows[0].Cells["FormadePago"].Value.Equals(FormaDePago.Retiro))
                {
                    if (MessageBox.Show("Desea Recepcionar el retiro", "Recepcion de Retiro",
                         MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK
                         && !bgwImprimirComanda.IsBusy)
                    {
                        int idPedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
                        pedidoBiz.SaveEstadoAndImprimir(idPedido, EstadoPedido.AsignarMovil, false, false, Global.Usuario);
                        ImprimirComanda(idPedido);
                        ListarPedidos();
                        txtTelefono.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Confirmar Cliente", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            Cursor.Current = Cursors.Default;
        }

        private void CrearNuevoPedido()
        {
            if (MessageBox.Show("Esta seguro que desea crear un pedido a confirmar ? El pedido se registrara.", "Atencion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                isClienteAConfirmar = true;
                CargarPedido();
            }
        }

        private void BuscarCliente()
        {
            List<Cliente> listClientes;
            if (txtApellido.Text == "")
                listClientes = new List<Cliente>();
            else
                listClientes = personaBiz.GetClientesXApellido(txtApellido.Text);

            frmListaClientes frmListadoClientes = new frmListaClientes(listClientes, false);
            int idCliente;
            DialogResult result = frmListadoClientes.ShowDialog(out idCliente);
            if (result == DialogResult.OK)
                CargarDatosCliente(idCliente);
        }

        private void Facturar()
        {
            if (dtgPedidos.SelectedRows.Count > 0)
            {
                if (dtgPedidos.SelectedRows[0].Cells["Estado"].Value.Equals("EN PREPARACION"))
                {
                    Cursor.Current = Cursors.WaitCursor;
                    if (MessageBox.Show("Desea Recepcionar Pedido", "Recepcion de Pedido", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                    {
                        int idPedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
                        if (!pedidoBiz.SaveEstadoAndImprimir(idPedido, EstadoPedido.AsignarMovil, true, false, true, Global.Usuario))
                            MessageBox.Show("Ya se imprimió el TKT fiscal en una operación anterior.\rPresione F5.", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                        {                            
                            if (!Print.PrintComanda(idPedido, TipoComanda.Tipo.Pedido).Estado)
                                MessageBox.Show("Error al imprimir comanda", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    ListarPedidos();
                }
                else if (dtgPedidos.SelectedRows[0].Cells["Estado"].Value.Equals("ENTREGA PROGRAMADA"))
                {
                    if (MessageBox.Show("Desea Recepcionar Pedido en estado ENTREGA PROGRAMADA? \rRecuerde que al pasarlo, el aviso no va a ser mostrado",
                        "Recepcion de Pedido", MessageBoxButtons.OKCancel, MessageBoxIcon.Information)
                        == DialogResult.OK
                        && !bgwImprimirComanda.IsBusy)
                    {
                        int idPedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
                        if (!pedidoBiz.SaveEstadoAndImprimir(idPedido, EstadoPedido.AsignarMovil, true, false, true, Global.Usuario))
                            MessageBox.Show("Ya se imprimió el TKT fiscal en una operación anterior.\rPresione F5.", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            ImprimirComanda(idPedido);

                        ListarPedidos();
                    }
                }
                else
                {
                    MessageBox.Show("Confirmar Cliente", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                Cursor.Current = Cursors.Default;
            }
        }

        private void ModificarPedido()
        {
            try
            {
                if (dtgPedidos.SelectedRows.Count > 0)
                {
                    Cursor.Current = Cursors.WaitCursor;
                    int idPedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
                    int idCliente = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["IdCliente"].Value);

                    Cliente.Estado estado = Cliente.Estado.Editar;
                    if (idCliente == 0)
                    {
                        estado = Cliente.Estado.AConfirmar;
                    }
                    else
                    {
                        if (personaBiz.TieneDomicilio(idCliente))
                        {
                            estado = Cliente.Estado.FaltaDomicilio;
                        }
                    }


                    Pedido pedido = pedidoBiz.GetFullPedido(idPedido);

                    if (pedido.Usuario.Id == Global.Usuario || Global.Perfil == Perfil.Administrador || Global.Perfil == Perfil.Auditor)
                    {
                        frmNuevoPedido frmnuevoPedido = new frmNuevoPedido(idPedido, idCliente, estado, Pedido.Modo.Editar);

                        if (frmnuevoPedido.ShowDialog(out idPedido) == DialogResult.OK)
                        {
                            ActualizarStock(new EdicionStock { pedidoStock = pedido, Cancelar = false });
                        }

                        LimpiarDatos();
                        ListarPedidos();
                    }
                    else
                    {
                        MessageBox.Show("No posee permisos de edición, es un pedido de otro usuario", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }
            }
            catch (Exception ex)
            {
                Cursor.Current = Cursors.Default;
                Error error = new Error();
                error.Descripcion = ex.Message;
                error.Fecha = DateTime.Now;
                error.Pantalla = this.Name;
                error.UserId = Global.Usuario;
                errorBiz.SaveError(error);
                MessageBox.Show("Se ha producido un error", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void txtApellido_KeyDown(object sender, KeyEventArgs e)
        {
            List<Cliente> listClientes = new List<Cliente>();
            if (e.KeyCode == Keys.Return && txtApellido.Text != "")
            {
                listClientes = personaBiz.GetClientesXApellido(txtApellido.Text);

                if (listClientes.Count > 1)
                {
                    frmListaClientes frmListadoClientes = new frmListaClientes(listClientes, false);
                    int idCliente;
                    DialogResult result = frmListadoClientes.ShowDialog(out idCliente);
                    if (result == DialogResult.OK)
                        CargarDatosCliente(idCliente);
                }
                else if ((listClientes.Count == 1))
                {
                    CargarDatosCliente(listClientes.First().Id);
                }
                else
                {
                    MessageBox.Show("No se encuentra el cliente", "No encuentro el cliente");
                    isClienteSeleccionado = false;
                }
            }
        }

        private void txtTelefono_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Return:
                    if (string.IsNullOrEmpty(txtTelefono.Text))
                        return;

                    var contextBusqueda = new entidadesVenetoDigital(Conexion.GetConexion());
                    contextBusqueda.ContextOptions.LazyLoadingEnabled = true;
                    List<Cliente> listClientes = contextBusqueda.Persona.OfType<Cliente>()
                        .Where(o => (o.Telefono.Numero.Equals(txtTelefono.Text) || o.TelefonoAlternativo.Any(t => t.Numero.Contains(txtTelefono.Text))) && o.FechaBaja == null).ToList();

                    if (listClientes.Count > 1)
                    {
                        frmListaClientes frmListadoClientes = new frmListaClientes(listClientes, false);
                        int idCliente;
                        DialogResult result = frmListadoClientes.ShowDialog(out idCliente);
                        if (result == DialogResult.OK)
                            CargarDatosCliente(idCliente);
                    }
                    else if ((listClientes.Count == 1))
                    {
                        CargarDatosCliente(listClientes.First().Id);
                    }
                    else
                    {
                        if (MessageBox.Show("No se encuentra el cliente. \nDesea Crearlo? ", "Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                        {
                            frmConfirmarCliente frm = new frmConfirmarCliente(clienteSeleccionadoId, Cliente.Estado.AgregarCliente, txtTelefono.Text);
                            int idCliente;
                            if (frm.ShowDialog(out idCliente) == DialogResult.Yes)
                            {
                                CargarDatosCliente(idCliente);
                            }
                        }
                        else
                        {
                            isClienteSeleccionado = false;
                        }
                    }

                    break;

                case Keys.Escape:
                    LimpiarDatos();
                    isClienteSeleccionado = false;
                    break;
            }
        }

        private void txtDomicilioCalle_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                BuscarXDomicilio();
        }

        private void dtgPedidos_SelectionChanged(object sender, EventArgs e)
        {
            if (dtgPedidos.SelectedRows.Count > 0 && dtgPedidos.SelectedRows[0].Cells["idEstado"].Value.ToString() == EstadoPedido.EntregaProgramada)
            {
                lblF10.Visible = true;
                toolBtnImprimirComanda.Visible = true;
            }
            else
            {
                lblF10.Visible = false;
                toolBtnImprimirComanda.Visible = false;
            }
        }

        private void dtgPedidos_DataBindingComplete_1(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            MostrarAdvertencias();
        }

        private void btnDatosClienteSeleccionado_Click(object sender, EventArgs e)
        {
            MostrarDatosClienteSeleccionado();
        }

        private void MostrarDatosClienteSeleccionado()
        {
            if (isClienteSeleccionado)
            {
                Cliente cliente = personaBiz.GetClienteById(clienteSeleccionadoId);
                frmConfirmarCliente frm;

                if (cliente.Domicilio == null || cliente.Domicilio.Calle == null)
                    frm = new frmConfirmarCliente(clienteSeleccionadoId, Cliente.Estado.FaltaDomicilio);
                else
                    frm = new frmConfirmarCliente(clienteSeleccionadoId, Cliente.Estado.Editar);

                if (frm.ShowDialog(out clienteSeleccionadoId) == DialogResult.Yes)
                    CargarDatosCliente(clienteSeleccionadoId);

            }
            else
            {
                if (dtgPedidos.SelectedRows.Count > 0)
                {
                    int id = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["idCliente"].Value);
                    int idPedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
                    frmConfirmarCliente frm;

                    if (id > 0)
                    {
                        Cliente cliente = personaBiz.GetClienteById(id);
                        if (cliente.Domicilio == null || cliente.Domicilio.Calle == null)
                        {
                            frm = new frmConfirmarCliente(id, Cliente.Estado.FaltaDomicilio);
                            if (frm.ShowDialog(out id) == DialogResult.Yes)
                            {
                                pedidoBiz.SaveEstadoAndImprimir(idPedido, EstadoPedido.EnPreparacion, false, false, Global.Usuario);
                                CargarDatosCliente(id);
                            }
                        }
                        else
                        {
                            frm = new frmConfirmarCliente(id, Cliente.Estado.Editar);
                            if (frm.ShowDialog(out id) == DialogResult.Yes)
                            {
                                CargarDatosCliente(id);
                            }
                        }
                    }
                    else
                    {
                        frm = new frmConfirmarCliente(id, Cliente.Estado.AConfirmar);
                        if (frm.ShowDialog(out id) == DialogResult.Yes)
                        {
                            pedidoBiz.SaveCliente(idPedido, id);
                            pedidoBiz.SaveEstadoAndImprimir(idPedido, EstadoPedido.EnPreparacion, false, false, Global.Usuario);
                        }
                    }
                }

            }
            ListarPedidos();
        }

        #endregion

        private void backgroundWorkerPedidos_DoWork(object sender, DoWorkEventArgs e)
        {
            StockBiz.RestarDelStockporProducto(Convert.ToInt32(e.Argument));
        }

        private void RestardeStock(int idPedidoGuardado)
        {
            backgroundWorkerPedidos.RunWorkerAsync(idPedidoGuardado);
        }

        private void bWorkerActualizarStock_DoWork(object sender, DoWorkEventArgs e)
        {
            EdicionStock estock = ((EdicionStock)e.Argument);
            StockBiz.ActualizarStock(estock.pedidoStock, estock.Cancelar, Global.Usuario);
        }

        private void ActualizarStock(EdicionStock eStok)
        {
            bWorkerActualizarStock.RunWorkerAsync(eStok);
        }

        private void CancelarPedido()
        {
            if (dtgPedidos.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Desea cancelar el pedido?", "Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int idPedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
                    using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                    {
                        Pedido p = context.Pedido.Include("EstadoPedido").Where(o => o.Id == idPedido).FirstOrDefault();
                        EstadoPedido estadoNuevo = context.EstadoPedido.Where(o => o.Nombre == EstadoPedido.Cancelado).FirstOrDefault();
                        p.PedidoCambiosEstados.Add(new PedidoCambioEstado()
                        {
                            Fecha = DateTime.Now,
                            Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).SingleOrDefault(),
                            EstadoActual = p.EstadoPedido,
                            EstadoNuevo = estadoNuevo
                        });
                        p.EstadoPedido = estadoNuevo;
                        p.Imprimir = false;
                        context.SaveChanges();
                    }

                    Pedido pStock = pedidoBiz.GetFullPedido(idPedido);
                    ActualizarStock(new EdicionStock() { pedidoStock = pStock, Cancelar = true });
                }

                ListarPedidos();
            }
        }

        private void dtgPedidos_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Delete:
                    CancelarPedido();
                    break;
            }
        }

        private void ImprimirComanda(int idComanda)
        {
            bgwImprimirComanda.RunWorkerAsync(idComanda);
        }

        private void bgwImprimirComanda_DoWork(object sender, DoWorkEventArgs e)
        {           
            int idPedido = Convert.ToInt32(e.Argument);
            ConfiguracionBiz configuracionBiz = new ConfiguracionBiz();

            // SI ES DE UN SISTEMA DIFERNTE A ESTE
            bool imprimir = false;
            if (pedidoBiz.EsSistemaVeneto(idPedido))
                imprimir = true;
            else
            {
                if (configuracionBiz.GetByNombre("ImprimirComandaOtrosSistemas") == "True")
                    imprimir = true;
                else
                    imprimir = false;
            }

            if (imprimir && !Print.PrintComanda(idPedido, TipoComanda.Tipo.Pedido).Estado)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Pedido pedido = context.Pedido.Include("EstadoPedido").Where(o => o.Id == idPedido).FirstOrDefault();
                EstadoPedido estadoNuevo = context.EstadoPedido.Where(o => o.Nombre == EstadoPedido.EnPreparacion).FirstOrDefault();
                pedido.PedidoCambiosEstados.Add(new PedidoCambioEstado()
                {
                    Fecha = DateTime.Now,
                    Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).SingleOrDefault(),
                    EstadoActual = pedido.EstadoPedido,
                    EstadoNuevo = estadoNuevo
                });
                pedido.EstadoPedido = estadoNuevo;

                pedido.Imprimir = false;
                context.SaveChanges();
                context.Dispose();
                MessageBox.Show("Error al imprimir comanda", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmPedidos_Enter(object sender, EventArgs e)
        {
            ListarPedidos();
        }

        private void dtgPedidos_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            ListarItem();
            if (IsLoad)
            {
                dtgPedidos.DefaultCellStyle.SelectionBackColor = Color.Black;
                dtgPedidos.DefaultCellStyle.SelectionForeColor = Color.White;
                dtgPedidos.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.Black;
                dtgPedidos.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
            }
        }

        private void dtgPedidos_RowLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (IsLoad)
            {
                dtgPedidos.DefaultCellStyle.SelectionBackColor = Color.LightGray;
                dtgPedidos.DefaultCellStyle.SelectionForeColor = Color.Black;
                dtgPedidos.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.White;
                dtgPedidos.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.Black;
            }
        }

        private void frmPedidos_Shown(object sender, EventArgs e)
        {
            IsLoad = true;
        }

        private void dtgPedidos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            ModificarPedido();
        }

        private void toolBtnNuevoPedido_Click(object sender, EventArgs e)
        {
            CrearNuevoPedido();
        }

        private void toolBtnPrecios_Click(object sender, EventArgs e)
        {
            frmBusquedaProductos frm = new frmBusquedaProductos(true);
            DialogResult result = frm.ShowDialog();
        }

        private void toolBtnMapa_Click(object sender, EventArgs e)
        {
            if (dtgPedidos.Rows.Count > 0)
            {
                int id = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["idCliente"].Value);
                string cliente = personaBiz.GetDomicilioForMaps(id);

                Maps.frmBingMap map = new Maps.frmBingMap(cliente);
                map.ShowDialog();
            }
        }

        private void toolBtnCancelarPedido_Click(object sender, EventArgs e)
        {
            CancelarPedido();
        }

        private void toolBtnEditarPedido_Click(object sender, EventArgs e)
        {
            ModificarPedido();
        }

        private void toolBtnFacturar_Click(object sender, EventArgs e)
        {
            Facturar();
        }

        private void toolBtnBuscarCliente_Click(object sender, EventArgs e)
        {
            BuscarCliente();
        }

        private void toolBtnDatosCliente_Click(object sender, EventArgs e)
        {
            MostrarDatosClienteSeleccionado();
        }

        private void toolBtnImprimirComanda_Click(object sender, EventArgs e)
        {
            ImprimirComanda();
        }

        private void toolbtnRefrescar_Click(object sender, EventArgs e)
        {
            ListarPedidos();
        }

        private void txtNumero_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                BuscarXDomicilio();
        }

        private void toolPedidosProgramados_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            frmPedidosProgramados pp = new frmPedidosProgramados();
            pp.ShowDialog();
            ListarPedidos();
        }

        private void btnMapaCliente_Click(object sender, EventArgs e)
        {

            string DireccionCliente = personaBiz.GetDomicilioForMaps(clienteSeleccionadoId);

            Maps.frmBingMap map = new Maps.frmBingMap(DireccionCliente);
            map.ShowDialog();
        }

        private void bgwAvisoPapel_DoWork(object sender, DoWorkEventArgs e)
        {
            List<int> ids = (List<int>)e.Argument;
           

            foreach (int p in ids)
            {
                bool imprimir;
                TipoComanda.Tipo tipo = pedidoBiz.AvisoEnPapel(p, out imprimir);
                if (imprimir)
                    Print.PrintComanda(p, tipo);
            }
        }
    }
}

class EdicionStock
{
    public Pedido pedidoStock { get; set; }

    public bool Cancelar { get; set; }

}


