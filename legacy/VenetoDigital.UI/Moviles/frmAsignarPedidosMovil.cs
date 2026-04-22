using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;
using VenetoDigital.EF.Partial_Clasess;
using VenetoDigital.UI.Moviles;
using VenetoDigital.UI.Pedidos;


namespace VenetoDigital.UI
{
    public partial class frmAsignarPedidosMovil : Form
    {
        PersonaBiz personaBiz;
        MovilBiz movilBiz;
        PedidoBiz pedidoBiz;
        ConfiguracionBiz configuracionBiz;
        int spiterDistance;

        public frmAsignarPedidosMovil()
        {
            InitializeComponent();
            dtgListado.AutoGenerateColumns = false;
#if (!DEBUG)
            timer1.Tick += new EventHandler(timer1_Tick);
#endif
            timer1.Interval = Properties.Settings.Default.IntervaloRefresco * 1000;
        }

        private void AsignarPedidosMovil_Load(object sender, EventArgs e)
        {
            personaBiz = new PersonaBiz();
            movilBiz = new MovilBiz();
            pedidoBiz = new PedidoBiz();
            configuracionBiz = new ConfiguracionBiz();
            spiterDistance = spcPedidos.SplitterDistance;

            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.Perfil.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
            foreach (ControlDeshabilitado menu in context.Perfil.Include("ControlDeshabilitado")
                .Where(o => o.Id == Global.Perfil).FirstOrDefault()
                .ControlDeshabilitado.Where(o => o.NombreControl == this.Name))
            {
                ((ToolStrip)this.Controls.Find("toolStripAsignar", false).FirstOrDefault()).Items.Find(menu.Nombre, true).FirstOrDefault().Visible = false;
            }
            context.Dispose();
        }

        private void ListarAll()
        {
            try
            {
                timer1.Enabled = false;

                int numeroFila = dtgListado.RowCount > 0 ? dtgListado.SelectedRows[0].Index : 0;
                dtgListado.ClearSelection();

                var pedidos = from r in pedidoBiz.GetPedidosParaAsignacion()
                              select new
                              {
                                  Id = r.Id,
                                  Cliente = r.Cliente != null ? r.Cliente.ToString() : string.Empty,
                                  Telefono = r.Cliente != null ? r.Cliente.Telefono.Numero : string.Empty,
                                  Domicilio = r.Cliente != null ? r.Cliente.Domicilio.ToString() : string.Empty,
                                  IdMovil = r.Movil == null ? -1 : r.Movil.Id,
                                  Precio = "$" + r.PrecioTotal,
                                  Estado = r.EstadoPedido.Descripcion,
                                  Movil = r.Movil == null ? "Sin Móvil" : r.Movil.Numero.ToString(),
                                  Precio_Modificado = r.PrecioModificado == true ? "SI" : "",
                                  FormadePago = r.FormaDePago != null ? r.FormaDePago.Nombre : "",
                                  IdCliente = r.Cliente != null ? r.Cliente.Id : 0,
                                  Demora = (DateTime.Now - r.FechaCargaPedido).ToString(@"hh\:mm"),
                                  tkt = r.F9 ? "***" : string.Empty,
                                  IdSistema = r.Sistema.Id.ToString(),
                                  Sistema = r.Sistema.Id > 1 ? r.Sistema.Nombre.Substring(0, 1) : "",
                                  ImporteFinal = pedidoBiz.GetImporteFinal(r.Id).ToString("C2")
                              } into selection
                              orderby selection.Id
                              select selection;

                dtgListado.DataSource = pedidos.ToList();
                if (pedidos.Count() > 0)
                {
                    RedimencionarSpliter(pedidos.Count());
                    MostrarAdvertencias();
                    ListarItem();
                }

                SeleccionarFilaEditada(numeroFila);


            }
            catch
            {
                MessageBox.Show("Error al listar pedidos, revise la conexión a la base de datos", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                timer1.Enabled = true;

            }
        }

        private void RedimencionarSpliter(int numeroDeFilas)
        {
            if (!spcPedidos.Panel2Collapsed)
            {
                try
                {
                    int row = dtgListado.Rows[0].Height;
                    int alturagrilla = (row * numeroDeFilas) + (row * 3);

                    if (numeroDeFilas >= 10)
                        spcPedidos.SplitterDistance = alturagrilla;
                    else
                        spcPedidos.SplitterDistance = spiterDistance;
                }
                catch { }
            }
        }

        private void dtgListado_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                timer1.Enabled = false;
                if (dtgListado.Rows.Count > 0 && char.IsNumber(e.KeyChar))
                {
                    var cellRectangle = dtgListado.GetCellDisplayRectangle(4, dtgListado.SelectedRows[0].Index, true);
                    txtNumeroMovil.Location = new Point(cellRectangle.Left, cellRectangle.Top);
                    txtNumeroMovil.Text = "";
                    txtNumeroMovil.Text = e.KeyChar.ToString();
                    txtNumeroMovil.Visible = true;
                    txtNumeroMovil.Focus();
                    txtNumeroMovil.Select(1, 0);
                }
                timer1.Enabled = true;
            }
            catch (Exception ex)
            {
                ErrorBiz.SaveError(ex, this.Name + " dtgListado_KeyPress", Global.Usuario);
            }
        }

        private void dtgListado_KeyDown(object sender, KeyEventArgs e)
        {
            timer1.Enabled = false;

            if (dtgListado.SelectedRows.Count > 0)
            {
                switch (e.KeyCode)
                {
                    case Keys.F12:
                        int idpedido = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                        Pedido pedido = pedidoBiz.GetPedidoParaAsignacion(idpedido);

                        if (pedido.F9 && pedido.Imprimir)
                        {
                            MessageBox.Show("Pedido pendiente de impresión fiscal.\rImprima primero y despues intente nuevamente.", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ListarAll();
                            return;
                        }

                        if (pedido.EstadoPedido.Nombre != EstadoPedido.PendientedeEntrega && pedido.Movil != null)
                        {
                            MessageBox.Show("Pedido pasado a: " + pedido.EstadoPedido.Descripcion + " en otra terminal.", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ListarAll();
                            return;
                        }

                        if (pedido.Movil == null)//VERIFICO QUE TENGA MOVIL ASIGNADO
                        {
                            MessageBox.Show("No se asigno móvil", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        if (pedido.FormaDePago.Nombre == FormaDePago.Tarjeta)
                        {
                            MessageBox.Show("Recuerde pedir el comprobante firmado", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            pedidoBiz.F12_Tarjeta(idpedido, Global.Usuario);

                            ListarAll();
                        }
                        else if (pedido.FormaDePago.Nombre == FormaDePago.CuentaCorriente)
                        {
                            pedidoBiz.F12_CuentaCorriente(idpedido, Global.Usuario);
                            MessageBox.Show("Pedido agregado a Cta. Cte.", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ListarAll();
                        }
                        else if (pedido.FormaDePago.Nombre == FormaDePago.Retiro)
                        {
                            MessageBox.Show("Retiro grabado", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            pedidoBiz.F12_Retiro(idpedido, Global.Usuario);
                            ListarAll();
                        }
                        else if (pedido.FormaDePago.Nombre == FormaDePago.PagoOnline)
                        {
                            pedidoBiz.F12_PagoOnline(idpedido, Global.Usuario);
                            MessageBox.Show("Pedido Online guardado correctamente", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            ListarAll();
                        }
                        else if (pedido.FormaDePago.Nombre == FormaDePago.Mixto)
                        {
                            pedidoBiz.F12_PagoMixto(idpedido, Global.Usuario);
                            MessageBox.Show("Pedido de pago mixto guardado correctamente", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            ListarAll();
                        }
                        else if (pedido.FormaDePago.Nombre == FormaDePago.Vaucher)
                        {
                            pedidoBiz.F12_Vaucher(idpedido, Global.Usuario);
                            MessageBox.Show("Pedido pagado con vaucher guardado correctamente", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            ListarAll();
                        }
                        else if (pedido.FormaDePago.Nombre == FormaDePago.MercadoPago)
                        {
                            pedidoBiz.F12_MercadoPago(idpedido, Global.Usuario);
                            MessageBox.Show("Pedido pagado con mercado pago guardado correctamente", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            ListarAll();
                        }
                        else
                        {
                            ResultadoF12 resultado = new ResultadoF12();
                            frm_F12_MediosdePago medios = new frm_F12_MediosdePago(pedido.F9, pedido.FormaDePago);
                            DialogResult result = medios.ShowDialog(out resultado);

                            if (result == DialogResult.OK)//SI NO CANCELO, GUARDO
                            {
                                switch (resultado.FormaDePago.Nombre)
                                {
                                    case FormaDePago.Efectivo:
                                        switch (resultado.Rechazo.Nombre)
                                        {
                                            case Rechazo.Entregado:
                                                pedidoBiz.F12_Efectivo(idpedido, resultado, Global.Usuario);
                                                break;
                                        }
                                        break;

                                    case FormaDePago.NoPagado:
                                        switch (resultado.Rechazo.Nombre)
                                        {
                                            case Rechazo.Entregado:
                                                frmCobroParcial cobroParcial = new frmCobroParcial(idpedido, false, pedido.Movil.Id);
                                                cobroParcial.ShowDialog();
                                                break;

                                            case Rechazo.Devuelto:
                                                Pedidos.frmPedidoDevuelto frmPedidoDev = new Pedidos.frmPedidoDevuelto(idpedido);
                                                if (frmPedidoDev.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                                                {
                                                    pedidoBiz.F12_Devuelto(idpedido, resultado, Global.Usuario);
                                                }
                                                break;

                                            case Rechazo.Direccion_no_Encontrada:
                                                Pedidos.frmPedidoDevuelto frmPedidoDev2 = new Pedidos.frmPedidoDevuelto(idpedido);
                                                if (frmPedidoDev2.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                                                {
                                                    pedidoBiz.F12_DireccionNoEncontrada(idpedido, resultado, Global.Usuario);
                                                }
                                                break;
                                        }
                                        break;
                                    case FormaDePago.CuentaCorriente:
                                        frmCobroParcial cobroParcial2 = new frmCobroParcial(idpedido, false, pedido.Movil.Id);
                                        cobroParcial2.ShowDialog();
                                        break;

                                    case FormaDePago.DeliveryPagadoenCaja:
                                        pedidoBiz.F12_DeliveryPagadoEncaja(idpedido, resultado, Global.Usuario);
                                        break;

                                    case FormaDePago.Canje:
                                        switch (resultado.Rechazo.Nombre)
                                        {
                                            case Rechazo.Entregado:
                                                pedidoBiz.F12_Canje(idpedido, resultado, Global.Usuario);
                                                break;
                                        }
                                        break;
                                }

                                ListarAll();
                                break;
                            }
                        }
                        break;

                    case Keys.Delete:
                        CancelarPedido();
                        break;
                    case Keys.Enter:
                        BuscarMovil();
                        break;
                }
            }
            timer1.Enabled = true;
        }

        private void toolStripButtonAsignar_Click(object sender, EventArgs e)
        {
            BuscarMovil();
        }

        private void BuscarMovil()
        {
            timer1.Enabled = false;
            if (dtgListado.RowCount > 0)
            {
                int IdMovil;
                if (movilBiz.ExistenMovilesAbiertos())
                {
                    frmBuscarMovil buscarMovil = new frmBuscarMovil();
                    DialogResult result = buscarMovil.ShowDialog(out IdMovil);

                    if (result == DialogResult.OK)
                    {

                        // VERIFICO SI ESTA HABILITADO EL USO DE VEHICULOS DE VENETO Y PREGUNTO SE EL ENVIO SE LLEVA CON DICHIO VEHICULO
                        bool VehiculoVeneto = false;
                        if (configuracionBiz.GetByNombre("MovilesPropios") == "True")
                        {
                            if (MessageBox.Show("Usa vehículo de la empresa?", "Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                            {
                                VehiculoVeneto = true;
                            }
                        }

                        int idPedido = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                        pedidoBiz.AsignarMovilById(idPedido, IdMovil, Global.Usuario, VehiculoVeneto);
                        ListarAll();
                    }
                }
                else
                    MessageBox.Show("No existen Móviles abiertos", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            timer1.Enabled = true;
        }

        private void txtNumeroMovil_KeyDown(object sender, KeyEventArgs e)
        {
            timer1.Enabled = false;
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    int numeroMovil;
                    if (int.TryParse(txtNumeroMovil.Text, out numeroMovil))
                    {
                        AsignarPedidoAMovil(numeroMovil);
                    }
                    break;

                case Keys.Escape:
                    OcultartxtNumeroMovil();
                    break;
            }
            timer1.Enabled = true;
        }

        private void AsignarPedidoAMovil(int numeroMovil)
        {
            if (dtgListado.RowCount > 0)
            {
                if (movilBiz.EstaAbierto(numeroMovil))
                {
                    // VERIFICO SI ESTA HABILITADO EL USO DE VEHICULOS DE VENETO Y PREGUNTO SE EL ENVIO SE LLEVA CON DICHIO VEHICULO
                    bool VehiculoVeneto = false;
                    if (configuracionBiz.GetByNombre("MovilesPropios") == "True")
                    {
                        if (MessageBox.Show("Usa vehículo de la empresa?", "Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                        {
                            VehiculoVeneto = true;
                        }
                    }

                    int idpedido = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                    pedidoBiz.AsignarMovilByNumero(numeroMovil, idpedido, VehiculoVeneto);
                    OcultartxtNumeroMovil();
                    ListarAll();
                }
                else
                {
                    MessageBox.Show("Móvil Cerrado, hacer apertura", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                OcultartxtNumeroMovil();
            }

        }

        private void OcultartxtNumeroMovil()
        {
            txtNumeroMovil.Text = "";
            txtNumeroMovil.Visible = false;
        }

        private void toolStripButtonCancelar_Click(object sender, EventArgs e)
        {
            if (dtgListado.RowCount > 0 && MessageBox.Show("Desasignar el  Movil del Pedido", "Delivery",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.OK)
            {
                DesasignarMovil();
            }
        }

        private void DesasignarMovil()
        {
            timer1.Enabled = false;
            if (dtgListado.SelectedRows.Count > 0)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                int idPedido = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                Pedido pedidoSeleccionado = context.Pedido.Include("EstadoPedido").Where(o => o.Id == idPedido).FirstOrDefault();
                if (pedidoSeleccionado.EstadoPedido.Nombre != EstadoPedido.AsignarMovil)
                {
                    pedidoSeleccionado.Movil = null;
                    pedidoSeleccionado.VehiculoVeneto = false;

                    EstadoPedido estadoNuevo = context.EstadoPedido.Where(o => o.Nombre == EstadoPedido.AsignarMovil).FirstOrDefault();
                    pedidoSeleccionado.PedidoCambiosEstados.Add(new PedidoCambioEstado()
                    {
                        Fecha = DateTime.Now,
                        Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).SingleOrDefault(),
                        EstadoActual = pedidoSeleccionado.EstadoPedido,
                        EstadoNuevo = estadoNuevo
                    });
                    pedidoSeleccionado.EstadoPedido = estadoNuevo;

                    //BORRO EL MOVIMIENTO
                    MovimientoCajaMovil delCajaMovil = context.MovimientoCaja.OfType<MovimientoCajaMovil>().Where(o => o.Pedido.Id == pedidoSeleccionado.Id).FirstOrDefault();
                    if (delCajaMovil != null)
                        context.MovimientoCaja.DeleteObject(delCajaMovil);

                    context.SaveChanges();
                    context.Dispose();
                    ListarAll();

                }
            }
            timer1.Enabled = true;
        }

        private void toolStripButtonRefrescar_Click(object sender, EventArgs e)
        {
            ListarAll();
        }

        private void MostrarAdvertencias()
        {
            if (dtgListado.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dtgListado.Rows)
                {
                    if (row.Cells["Precio_Modificado"].Value != null && row.Cells["Precio_Modificado"].Value.ToString() == "SI")
                    {
                        row.Cells["Precio_Modificado"].Style.ForeColor = Color.Red;
                        row.Cells["Precio_Modificado"].Style.Font = new Font("Tahoma", 9, FontStyle.Bold);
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

        private void dtgListado_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            MostrarAdvertencias();
        }

        private void ListarItem()
        {
            if (dtgListado.SelectedRows.Count != 0 && !spcPedidos.Panel2Collapsed)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                context.ContextOptions.LazyLoadingEnabled = true;// afectas la performance, chequear que es mejor
                context.Pedido.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                int idPedidoSeleccionado = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                Pedido pedido = context.Pedido.Where(o => o.Id == idPedidoSeleccionado).FirstOrDefault();
                StringBuilder texto = new StringBuilder();




                if (!string.IsNullOrEmpty(pedido.Obsevaciones))
                    texto.AppendLine(pedido.Obsevaciones);

                texto.AppendLine("Total pedido: " + pedido.PrecioTotal.ToString("C2"));
                texto.AppendLine("");

                //agregar pedido pago
                //Voucher
                decimal nombreFormaPagoVoucher = pedido.PagoPedido.Any(o => o.FormaDePago.Nombre == FormaDePago.Vaucher)
                    ? pedido.PagoPedido.Where(o => o.FormaDePago.Nombre == FormaDePago.Vaucher).SingleOrDefault().Monto
                    : 0;
                //Pago Online
                decimal nombreFormaPagoPagoOnline = pedido.PagoPedido.Any(o => o.FormaDePago.Nombre == FormaDePago.PagoOnline)
                    ? pedido.PagoPedido.Where(o => o.FormaDePago.Nombre == FormaDePago.PagoOnline).SingleOrDefault().Monto
                    : 0;

                //Pago MercadoPAgo
                decimal nombreFormaPagoMercadoPago = pedido.PagoPedido.Any(o => o.FormaDePago.Nombre == FormaDePago.MercadoPago)
                    ? pedido.PagoPedido.Where(o => o.FormaDePago.Nombre == FormaDePago.MercadoPago).SingleOrDefault().Monto
                    : 0;

                //decimal resta = 0;

                //if (nombreFormaPagoVoucher > 0) {
                //    resta += nombreFormaPagoVoucher;
                //}
                //if (nombreFormaPagoPagoOnline > 0)
                //{
                //    resta += nombreFormaPagoPagoOnline;
                //}


                decimal final = pedidoBiz.GetImporteFinal(pedido.Id);


                //var resta = pedido.PagoPedido.Where(o => o.FormaDePago.Nombre == FormaDePago.PagoOnline).SingleOrDefault().Monto + pedido.PagoPedido.Where(o => o.FormaDePago.Nombre == FormaDePago.Vaucher).SingleOrDefault().Monto; ;
                //decimal precioFinal = pedido.PrecioTotal - resta;     
                if (nombreFormaPagoVoucher != 0) { texto.AppendLine("Voucher: $" + nombreFormaPagoVoucher); };
                if (nombreFormaPagoPagoOnline != 0) { texto.AppendLine("Pago Online: $ " + nombreFormaPagoPagoOnline); };
                if (nombreFormaPagoMercadoPago != 0) { texto.AppendLine("MercadoPago: $ " + nombreFormaPagoMercadoPago); };
                texto.AppendLine("");
                //texto.AppendLine("Importe Final $" + precioFinal.ToString());
                texto.AppendLine("Importe Final $" + final.ToString());
                texto.AppendLine("");
                texto.AppendLine("Cantidad de Productos: " + (pedido.PedidoItem.Count() + pedido.PedidoPromocion.Count()).ToString());
                texto.AppendLine("");
                if (pedido.F9)
                {
                    texto.AppendLine("Imprimir Ticket");
                    texto.AppendLine("");
                }

                texto.AppendLine(pedido.GetInformacionItems().ToString());
                if (pedido.Cliente != null)
                    texto.AppendLine(pedido.Cliente.GetInformacionGral().ToString());



                txtItemsPedido.Text = texto.ToString();
                context.Dispose();
            }
            else
            {
                txtItemsPedido.Text = string.Empty;
            }
        }


        private void dtgListado_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ListarItem();
        }

        private void SeleccionarFilaEditada(int numeroFila)
        {
            if (dtgListado.RowCount > 0)
            {
                if (dtgListado.RowCount > numeroFila)
                {
                    dtgListado.Rows[numeroFila].Selected = true;
                    dtgListado.Rows[numeroFila].Cells[2].Selected = true;
                }
                else if (dtgListado.RowCount == numeroFila)
                {
                    dtgListado.Rows[numeroFila - 1].Selected = true;
                    dtgListado.Rows[numeroFila - 1].Cells[2].Selected = true;
                }
                dtgListado.Focus();
            }
            else
                txtItemsPedido.Text = string.Empty;

        }

        void timer1_Tick(object sender, EventArgs e)
        {
            if (!txtNumeroMovil.Visible)
            {
                ListarAll();
            }
        }

        private void lblCancelarPedido_Click(object sender, EventArgs e)
        {
            CancelarPedido();
        }

        private void CancelarPedido()
        {
            if (dtgListado.SelectedRows.Count > 0 && lblCancelarPedido.Visible)
            {
                if (MessageBox.Show("Desea cancelar el pedido?", "Delivery", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.OK)
                {
                    int idPedido = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                    var context = new entidadesVenetoDigital(Conexion.GetConexion());
                    Pedido pedido = context.Pedido.Include("EstadoPedido").Where(o => o.Id == idPedido).FirstOrDefault();

                    EstadoPedido estadoNuevo = context.EstadoPedido.Where(o => o.Nombre == EstadoPedido.Cancelado).FirstOrDefault();
                    pedido.PedidoCambiosEstados.Add(new PedidoCambioEstado()
                    {
                        Fecha = DateTime.Now,
                        Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).SingleOrDefault(),
                        EstadoActual = pedido.EstadoPedido,
                        EstadoNuevo = estadoNuevo
                    });
                    pedido.EstadoPedido = estadoNuevo;

                    pedido.Imprimir = false;
                    pedido.Movil = null;
                    pedido.VehiculoVeneto = false;
                    //BORRO EL MOVIMIENTO                  

                    foreach (MovimientoCaja mov in context.MovimientoCaja.OfType<MovimientoCajaMovil>().Where(o => o.Pedido.Id == idPedido))
                    {
                        context.MovimientoCaja.DeleteObject(mov);
                    }

                    foreach (PedidoPago pp in context.PedidoPago.Where(o => o.Pedido.Id == idPedido))
                    {
                        context.PedidoPago.DeleteObject(pp);
                    }

                    context.SaveChanges();

                    Pedido pStock = pedidoBiz.GetFullPedido(idPedido);
                    ActualizarStock(new EdicionStock() { pedidoStock = pStock, Cancelar = true });
                    context.Dispose();
                }
                ListarAll();
            }

        }

        private void backgroundWorkerPedidos_DoWork(object sender, DoWorkEventArgs e)
        {
            StockBiz.RestarDelStockporProducto(Convert.ToInt32(e.Argument));
        }

        private void bWorkerActualizarStock_DoWork(object sender, DoWorkEventArgs e)
        {
            EdicionStock estock = ((EdicionStock)e.Argument);
            StockBiz.ActualizarStock(estock.pedidoStock, estock.Cancelar, Global.Usuario);
        }

        private void RestardeStock(int idPedidoGuardado)
        {
            backgroundWorkerPedidos.RunWorkerAsync(idPedidoGuardado);
        }

        private void ActualizarStock(EdicionStock eStok)
        {
            bWorkerActualizarStock.RunWorkerAsync(eStok);
        }

        private void btnIntervalo_Click(object sender, EventArgs e)
        {
            frmIntervaloRefresco frm = new frmIntervaloRefresco();
            int interv;
            if (frm.ShowDialog(out interv) == DialogResult.OK)
            {
                Properties.Settings.Default.IntervaloRefresco = interv;
                timer1.Interval = Properties.Settings.Default.IntervaloRefresco * 1000;
            }
        }

        private void btnDesmarcar_Click(object sender, EventArgs e)
        {
            if (dtgListado.RowCount > 0 && dtgListado.SelectedRows.Count > 0)
            {
                int idPedido = Convert.ToInt32(dtgListado.SelectedRows[0].Cells[0].Value);
                if (MessageBox.Show("Desea desmarcar el pedido número: " + idPedido.ToString(), "Delivery", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.Yes)
                {
                    pedidoBiz.Desmarcar(EstadoPedido.EnPreparacion, idPedido, Global.Usuario);
                    ListarAll();
                }
            }
        }

        private void frmAsignarPedidosMovil_Leave(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            txtNumeroMovil.Visible = false;
            txtNumeroMovil.Text = string.Empty;
        }

        private void frmAsignarPedidosMovil_Enter(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            ListarAll();
        }

        private void dtgListado_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            ListarItem();
        }

        private void toolBtnMapa_Click(object sender, EventArgs e)
        {
            if (dtgListado.Rows.Count > 0)
            {
                int id = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["idCliente"].Value);
                string cliente = personaBiz.GetDomicilioForMaps(id);

                Maps.frmBingMap map = new Maps.frmBingMap(cliente);
                map.ShowDialog();
            }
        }

        private void toolBtVerDetalle_Click(object sender, EventArgs e)
        {
            spcPedidos.Panel2Collapsed = !spcPedidos.Panel2Collapsed;
        }

        private void toolBtnPantallaCompleta_Click(object sender, EventArgs e)
        {
            frmAsignarPedidosMovil frm = new frmAsignarPedidosMovil();
            frm.WindowState = FormWindowState.Maximized;
            frm.TopMost = true;
            frm.FormBorderStyle = FormBorderStyle.None;
            ((ToolStrip)frm.Controls.Find("toolStripAsignar", false).FirstOrDefault()).Items.Find("toolBtnPantallaCompleta", true).FirstOrDefault().Visible = false;
            ((ToolStrip)frm.Controls.Find("toolStripAsignar", false).FirstOrDefault()).Items.Find("toolBtnPantallaCompletaClose", true).FirstOrDefault().Visible = true;

            frm.ShowDialog();
            ListarAll();
        }

        private void toolBtnPantallaCompletaClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
