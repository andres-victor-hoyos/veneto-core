using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Pedidos
{
    public partial class frmBusquedadePedidos : Form
    {
        PedidoBiz pedidoBiz;
        PersonaBiz personaBiz;
        SistemasReceptoresBiz sistemasReceptoresBiz;
        ControlDeshabilitadoBiz controlDeshabilidadoBiz;
        public frmBusquedadePedidos()
        {
            InitializeComponent();
            pedidoBiz = new PedidoBiz();
            personaBiz = new PersonaBiz();
            sistemasReceptoresBiz = new SistemasReceptoresBiz();
            controlDeshabilidadoBiz = new ControlDeshabilitadoBiz();
        }

        private void ListarPedidos()
        {
            if (cbListSistema.CheckedItems.Count == 0)
            {
                MessageBox.Show("Seleccione al menos un sistema receptivo", "Informe", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            Cursor.Current = Cursors.WaitCursor;
            string calle = string.Empty;
            string numero = string.Empty;

            if (!string.IsNullOrEmpty(txtDomicilioCalle.Text))
            {
                string calleyNumero = txtDomicilioCalle.Text;
                string[] desc = calleyNumero.Split(' ');//espacio en blanco
                if (!string.IsNullOrEmpty(desc.LastOrDefault()))
                {
                    int numeroInt = 0;
                    if (int.TryParse(desc.LastOrDefault(), out numeroInt))
                    {
                        //asumo que es el numero
                        numero = desc.LastOrDefault();
                        //el resto es la calle
                        calle = calleyNumero.Remove(calleyNumero.Length - numero.Length, numero.Length);
                    }
                    else
                        calle = calleyNumero;
                }
                calle = calle.Trim();
                numero = numero.Trim();
            }

            //FILTRO FECHAS
            DateTime d = new DateTime(dtpFechaDesde.Value.Year, dtpFechaDesde.Value.Month, dtpFechaDesde.Value.Day,
                                      dtpFechaDesde.Value.Hour, dtpFechaDesde.Value.Minute, dtpFechaDesde.Value.Second);
            DateTime h = new DateTime(dtpFechaHasta.Value.Year, dtpFechaHasta.Value.Month, dtpFechaHasta.Value.Day,
                                      dtpFechaHasta.Value.Hour, dtpFechaHasta.Value.Minute, dtpFechaHasta.Value.Second);


            // filtro de SISTEMAS

            List<int> sistems = new List<int>();
            foreach (PedidoSistema item in cbListSistema.CheckedItems)
            {
                sistems.Add(item.Id);
            }
            

            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.Pedido.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                bool planillaAbierta = cbPlanillasActivas.Checked;

                string nombreMovil = ((Movil)cmbMoviles.SelectedItem).Nombre;
                int idMovil = ((Movil)cmbMoviles.SelectedItem).Id;
                

                if (nombreMovil == "TODOS")
                {
                    switch (((EstadoPedido)cmbEstados.SelectedItem).Nombre)
                    {
                        case EstadoPedido.CuentaCorriente:

                            var pedidosCP = from r in context.Pedido
                                            .Include("Cliente")
                                            .Include("Cliente.Telefono")
                                            .Include("Cliente.Domicilio")
                                            .Include("Cliente.Domicilio.Calle")
                                            .Include("EstadoPedido")
                                            .Include("Movil")
                                            .Include("PagoPedido")
                                            .Include("Sistema")
                                            .Where(o => o.EstadoPedido.Nombre == EstadoPedido.CuentaCorriente
                                                && o.FechaCargaPedido >= d
                                                && o.FechaCargaPedido <= h
                                                && o.PedidoTipo.Nombre == PedidoTipo.Delivery
                                                && o.Planilla != null
                                                && o.Planilla.FechaCierre.HasValue == !planillaAbierta
                                                && (o.Cliente.Domicilio.Calle.Nombre.Contains(calle)
                                                    && o.Cliente.Domicilio.Numero.Contains(numero)
                                                        || txtDomicilioCalle.Text == "")
                                                    && (o.Cliente.Telefono.Numero.StartsWith(txtTelefono.Text)
                                                        || txtTelefono.Text == "")
                                                    && (o.Cliente.Apellido.Contains(txtApellido.Text) || txtApellido.Text == "")
                                                    && sistems.Contains(o.Sistema.Id)).ToList()
                                            select new
                                            {
                                                P = r.Sistema.Nombre == "PEDIDO YA" ? "P" : string.Empty,
                                                Numero_Pedido = r.Id,
                                                Cliente = r.Cliente.ToString(),
                                                Telefono = r.Cliente.Telefono.Numero,
                                                Domicilio = r.Cliente != null && r.Cliente.Domicilio != null ? r.Cliente.Domicilio.ToString() : "",
                                                Movil = r.Movil != null ? r.Movil.Numero.ToString() : "Sin Movil Asociado",
                                                Precio = r.PrecioTotal.ToString("C2"),
                                                Importe_Final = pedidoBiz.GetImporteFinal(r.Id).ToString("C2"),
                                                Voucher = pedidoBiz.getVoucher(r.Id),
                                                Pago_Onlie = pedidoBiz.getPagoOnline(r.Id),
                                                Debe = (r.PrecioTotal - r.PagoPedido.Sum(x => x.Monto)).ToString("C2"),
                                                Estado = r.EstadoPedido.Descripcion,
                                                Fecha_Cobro = r.FechaCobro.ToString(),
                                                Fecha_Pedido = r.FechaCargaPedido.ToString("dd/MM/yyyy HH:mm"),
                                                Demora = r.FechaEntrega != null ? ((DateTime)r.FechaEntrega - r.FechaCargaPedido).ToString(@"hh\:mm") : "",
                                                Tkt = r.F9 ? "***" : string.Empty,                                       
                                                Sistema = r.Sistema.Nombre
                                            }
                                                into selection
                                            orderby selection.Numero_Pedido
                                            select selection;

                            dtgListado.DataSource = pedidosCP.ToList();
                      
                            break;

                        case EstadoPedido.Devuelto:

                            var pedidosDev = from r in context.Pedido
                                              .Include("Cliente")
                                              .Include("Cliente.Telefono")
                                              .Include("Cliente.Domicilio")
                                              .Include("Cliente.Domicilio.Calle")
                                              .Include("EstadoPedido")
                                              .Include("FormaDePago")
                                              .Include("Movil")
                                              .Include("Rechazo")
                                               .Include("Sistema")
                                              .Where(o => o.EstadoPedido.Nombre == EstadoPedido.Devuelto
                                                    && o.FechaCargaPedido >= d
                                                    && o.FechaCargaPedido <= h
                                                    && o.PedidoTipo.Nombre == PedidoTipo.Delivery
                                                    && o.Planilla != null
                                                    && o.Planilla.FechaCierre.HasValue == !planillaAbierta
                                                    && (o.Cliente.Domicilio.Calle.Nombre.Contains(calle)
                                                    && o.Cliente.Domicilio.Numero.Contains(numero)
                                                        || txtDomicilioCalle.Text == "")
                                                    && (o.Cliente.Telefono.Numero.StartsWith(txtTelefono.Text)
                                                        || txtTelefono.Text == "")
                                                    && (o.Cliente.Apellido.Contains(txtApellido.Text) || txtApellido.Text == "")
                                                    && sistems.Contains(o.Sistema.Id)).ToList()
                                             select new
                                             {
                                                 P = r.Sistema.Nombre == "PEDIDO YA" ? "P" : string.Empty,
                                                 Numero_Pedido = r.Id,
                                                 Cliente = r.Cliente.ToString(),
                                                 Telefono = r.Cliente.Telefono.Numero,
                                                 Domicilio = r.Cliente != null && r.Cliente.Domicilio != null ? r.Cliente.Domicilio.ToString() : "",
                                                 Movil = r.Movil != null ? r.Movil.Numero.ToString() : "Sin Movil Asociado",
                                                 Precio = r.PrecioTotal.ToString("C2"),
                                                 Importe_Final = pedidoBiz.GetImporteFinal(r.Id).ToString("C2"),
                                                 Voucher = pedidoBiz.getVoucher(r.Id),
                                                 Pago_Onlie = pedidoBiz.getPagoOnline(r.Id),
                                                 Fecha_Pedido = r.FechaCargaPedido.ToString("dd/MM/yyyy HH:mm"),
                                                 Estado = r.EstadoPedido.Descripcion,
                                                 Forma_de_Pago = r.FormaDePago.Nombre,
                                                 Rechazo = r.Rechazo.Nombre,
                                                 Demora = r.FechaEntrega != null ? ((DateTime)r.FechaEntrega - r.FechaCargaPedido).ToString(@"hh\:mm") : "",
                                                 Tkt = r.F9 ? "***" : string.Empty,
                                                 Sistema = r.Sistema.Nombre
                                             }
                                                 into selection
                                             orderby selection.Numero_Pedido
                                             select selection;

                            dtgListado.DataSource = pedidosDev.ToList();
                            
                            break;

                        case EstadoPedido.Todos:
                            var pedidosTodos = from r in context.Pedido
                                              .Include("Cliente")
                                              .Include("Cliente.Telefono")
                                              .Include("Cliente.Domicilio")
                                              .Include("Cliente.Domicilio.Calle")
                                              .Include("EstadoPedido")
                                              .Include("FormaDePago")
                                              .Include("Movil")
                                              .Include("Rechazo")
                                               .Include("Sistema")
                                              .Where(o => o.EstadoPedido.VisibleBusquedaPedidos == true
                                                    && o.FechaCargaPedido >= d
                                                    && o.FechaCargaPedido <= h
                                                    && o.PedidoTipo.Nombre == PedidoTipo.Delivery
                                                    && o.Planilla != null
                                                    && o.Planilla.FechaCierre.HasValue == !planillaAbierta
                                                    && (o.Cliente.Domicilio.Calle.Nombre.Contains(calle)
                                                    && o.Cliente.Domicilio.Numero.Contains(numero)
                                                        || txtDomicilioCalle.Text == "")
                                                    && (o.Cliente.Telefono.Numero.StartsWith(txtTelefono.Text)
                                                        || txtTelefono.Text == "")
                                                    && (o.Cliente.Apellido.Contains(txtApellido.Text) || txtApellido.Text == "")
                                                    && sistems.Contains(o.Sistema.Id)).ToList()
                                               select new
                                               {
                                                   P = r.Sistema.Nombre == "PEDIDO YA" ? "P" : string.Empty,
                                                   Numero_Pedido = r.Id,
                                                   Cliente = r.Cliente != null ? r.Cliente.ToString() : "",
                                                   Telefono = r.Cliente != null ? r.Cliente.Telefono.Numero : "",
                                                   Domicilio = r.Cliente != null && r.Cliente.Domicilio != null ? r.Cliente.Domicilio.ToString() : "",
                                                   Movil = r.Movil != null ? r.Movil.Numero.ToString() : "",
                                                   Precio = r.PrecioTotal.ToString("C2"),
                                                   Importe_Final = pedidoBiz.GetImporteFinal(r.Id).ToString("C2"),
                                                   Voucher = pedidoBiz.getVoucher(r.Id),
                                                   Pago_Onlie = pedidoBiz.getPagoOnline(r.Id),
                                                   Fecha_Pedido = r.FechaCargaPedido.ToString("dd/MM/yyyy HH:mm"),
                                                   Estado = r.EstadoPedido.Descripcion,
                                                   Forma_de_Pago = r.FormaDePago != null ? r.FormaDePago.Nombre : "",
                                                   Rechazo = r.Rechazo != null ? r.Rechazo.Nombre : "",
                                                   Demora = r.FechaEntrega != null ? ((DateTime)r.FechaEntrega - r.FechaCargaPedido).ToString(@"hh\:mm") : "",
                                                   Tkt = r.F9 ? "***" : string.Empty,
                                                   Sistema = r.Sistema.Nombre
                                               }
                                                   into selection
                                               orderby selection.Numero_Pedido
                                               select selection;

                            dtgListado.DataSource = pedidosTodos.ToList();
                         
                            break;

                        default:

                            string estado = ((EstadoPedido)cmbEstados.SelectedItem).Nombre;
                            var pedidos = from r in context.Pedido
                                          .Include("Cliente")
                                          .Include("Cliente.Telefono")
                                          .Include("Cliente.Domicilio")
                                          .Include("Cliente.Domicilio.Calle")
                                          .Include("EstadoPedido")
                                          .Include("FormaDePago")
                                          .Include("Movil")
                                          .Include("Rechazo")
                                           .Include("Sistema")
                                          .Where(o => o.EstadoPedido.Nombre.Equals(estado)
                                                    && o.FechaCargaPedido >= d
                                                    && o.FechaCargaPedido <= h
                                                    && o.PedidoTipo.Nombre == PedidoTipo.Delivery
                                                    && o.Planilla != null
                                                    && o.Planilla.FechaCierre.HasValue == !planillaAbierta
                                                    && (o.Cliente.Domicilio.Calle.Nombre.Contains(calle)
                                                    && o.Cliente.Domicilio.Numero.Contains(numero)
                                                        || txtDomicilioCalle.Text == "")
                                                    && (o.Cliente.Telefono.Numero.StartsWith(txtTelefono.Text)
                                                        || txtTelefono.Text == "")
                                                    && (o.Cliente.Apellido.Contains(txtApellido.Text) || txtApellido.Text == "")
                                                    && sistems.Contains(o.Sistema.Id)).ToList()

                                          select new
                                          {
                                              P = r.Sistema.Nombre == "PEDIDO YA" ? "P" : string.Empty,
                                              Numero_Pedido = r.Id,
                                              Cliente = r.Cliente != null ? r.Cliente.ToString() : "",
                                              Telefono = r.Cliente != null ? r.Cliente.Telefono.Numero : "",
                                              Domicilio = r.Cliente != null && r.Cliente.Domicilio != null ? r.Cliente.Domicilio.ToString() : "",
                                              Movil = r.Movil != null ? r.Movil.Numero.ToString() : "",
                                              Precio = r.PrecioTotal.ToString("C2"),
                                              Importe_Final = pedidoBiz.GetImporteFinal(r.Id).ToString("C2"),
                                              Voucher = pedidoBiz.getVoucher(r.Id),
                                              Pago_Onlie = pedidoBiz.getPagoOnline(r.Id),
                                              Fecha_Pedido = r.FechaCargaPedido.ToString("dd/MM/yyyy HH:mm"),
                                              Estado = r.EstadoPedido.Descripcion,
                                              Forma_de_Pago = r.FormaDePago != null ? r.FormaDePago.Nombre : "",
                                              Rechazo = r.Rechazo != null ? r.Rechazo.Nombre : "",
                                              Demora = r.FechaEntrega != null ? ((DateTime)r.FechaEntrega - r.FechaCargaPedido).ToString(@"hh\:mm") : "",
                                              Tkt = r.F9 ? "***" : string.Empty,
                                              Sistema = r.Sistema.Nombre
                                          }
                                              into selection
                                          orderby selection.Numero_Pedido
                                          select selection;

                            dtgListado.DataSource = pedidos.ToList();
                    
                            break;
                    }
                }
                else
                {
                    switch (((EstadoPedido)cmbEstados.SelectedItem).Nombre)
                    {
                        case EstadoPedido.CuentaCorriente:

                            var pedidosCP = from r in context.Pedido
                                            .Include("Cliente")
                                            .Include("Cliente.Telefono")
                                            .Include("Cliente.Domicilio")
                                            .Include("Cliente.Domicilio.Calle")
                                            .Include("EstadoPedido")
                                            .Include("Movil")
                                            .Include("PagoPedido")
                                             .Include("Sistema")
                                            .Where(o => o.EstadoPedido.Nombre == EstadoPedido.CuentaCorriente
                                                && o.FechaCargaPedido >= d
                                                && o.FechaCargaPedido <= h
                                                && o.PedidoTipo.Nombre == PedidoTipo.Delivery
                                                && o.Movil.Id == idMovil
                                                && o.Planilla != null
                                                && o.Planilla.FechaCierre.HasValue == !planillaAbierta
                                                && (o.Cliente.Domicilio.Calle.Nombre.Contains(calle)
                                                    && o.Cliente.Domicilio.Numero.Contains(numero)
                                                        || txtDomicilioCalle.Text == "")
                                                    && (o.Cliente.Telefono.Numero.StartsWith(txtTelefono.Text)
                                                        || txtTelefono.Text == "")
                                                    && (o.Cliente.Apellido.Contains(txtApellido.Text) || txtApellido.Text == "")
                                                    && sistems.Contains(o.Sistema.Id)).ToList()
                                            select new
                                            {
                                                P = r.Sistema.Nombre == "PEDIDO YA" ? "P" : string.Empty,
                                                Numero_Pedido = r.Id,
                                                Cliente = r.Cliente.ToString(),
                                                Telefono = r.Cliente.Telefono.Numero,
                                                Domicilio = r.Cliente != null && r.Cliente.Domicilio != null ? r.Cliente.Domicilio.ToString() : "",
                                                Movil = r.Movil != null ? r.Movil.Numero.ToString() : "Sin Movil Asociado",
                                                Precio = r.PrecioTotal.ToString("C2"),
                                                Importe_Final = pedidoBiz.GetImporteFinal(r.Id).ToString("C2"),
                                                Voucher = pedidoBiz.getVoucher(r.Id),
                                                Pago_Onlie = pedidoBiz.getPagoOnline(r.Id),
                                                Debe = (r.PrecioTotal - r.PagoPedido.Sum(x => x.Monto)).ToString("C2"),
                                                Estado = r.EstadoPedido.Descripcion,
                                                Fecha_Cobro = r.FechaCobro.ToString(),
                                                Fecha_Pedido = r.FechaCargaPedido.ToString("dd/MM/yyyy HH:mm"),
                                                Demora = r.FechaEntrega != null ? ((DateTime)r.FechaEntrega - r.FechaCargaPedido).ToString(@"hh\:mm") : "",
                                                Tkt = r.F9 ? "***" : string.Empty,
                                                Sistema = r.Sistema.Nombre
                                            }
                                                into selection
                                            orderby selection.Numero_Pedido
                                            select selection;

                            dtgListado.DataSource = pedidosCP.ToList();
                   
                            break;

                        case EstadoPedido.Devuelto:

                            var pedidosDev = from r in context.Pedido
                                              .Include("Cliente")
                                              .Include("Cliente.Telefono")
                                              .Include("Cliente.Domicilio")
                                              .Include("Cliente.Domicilio.Calle")
                                              .Include("EstadoPedido")
                                              .Include("FormaDePago")
                                              .Include("Movil")
                                              .Include("Rechazo")
                                               .Include("Sistema")
                                              .Where(o => o.EstadoPedido.Nombre == EstadoPedido.Devuelto
                                                    && o.FechaCargaPedido >= d
                                                    && o.FechaCargaPedido <= h
                                                    && o.PedidoTipo.Nombre == PedidoTipo.Delivery
                                                    && o.Movil.Id == idMovil
                                                    && o.Planilla != null
                                                    && o.Planilla.FechaCierre.HasValue == !planillaAbierta
                                                    && (o.Cliente.Domicilio.Calle.Nombre.Contains(calle)
                                                    && o.Cliente.Domicilio.Numero.Contains(numero)
                                                        || txtDomicilioCalle.Text == "")
                                                    && (o.Cliente.Telefono.Numero.StartsWith(txtTelefono.Text)
                                                        || txtTelefono.Text == "")
                                                    && (o.Cliente.Apellido.Contains(txtApellido.Text) || txtApellido.Text == "")
                                                    && sistems.Contains(o.Sistema.Id)).ToList()
                                             select new
                                             {
                                                 P = r.Sistema.Nombre == "PEDIDO YA" ? "P" : string.Empty,
                                                 Numero_Pedido = r.Id,
                                                 Cliente = r.Cliente.ToString(),
                                                 Telefono = r.Cliente.Telefono.Numero,
                                                 Domicilio = r.Cliente != null && r.Cliente.Domicilio != null ? r.Cliente.Domicilio.ToString() : "",
                                                 Movil = r.Movil != null ? r.Movil.Numero.ToString() : "Sin Movil Asociado",
                                                 Precio = r.PrecioTotal.ToString("C2"),
                                                 Importe_Final = pedidoBiz.GetImporteFinal(r.Id).ToString("C2"),
                                                 Voucher = pedidoBiz.getVoucher(r.Id),
                                                 Pago_Onlie = pedidoBiz.getPagoOnline(r.Id),
                                                 Fecha_Pedido = r.FechaCargaPedido.ToString("dd/MM/yyyy HH:mm"),
                                                 Estado = r.EstadoPedido.Descripcion,
                                                 Forma_de_Pago = r.FormaDePago.Nombre,
                                                 Rechazo = r.Rechazo.Nombre,
                                                 Demora = r.FechaEntrega != null ? ((DateTime)r.FechaEntrega - r.FechaCargaPedido).ToString(@"hh\:mm") : "",
                                                 Tkt = r.F9 ? "***" : string.Empty,
                                                 Sistema = r.Sistema.Nombre
                                             }
                                                 into selection
                                             orderby selection.Numero_Pedido
                                             select selection;

                            dtgListado.DataSource = pedidosDev.ToList();
                   
                            break;

                        case EstadoPedido.Todos:
                            var pedidosTodos = from r in context.Pedido
                                              .Include("Cliente")
                                              .Include("Cliente.Telefono")
                                              .Include("Cliente.Domicilio")
                                              .Include("Cliente.Domicilio.Calle")
                                              .Include("EstadoPedido")
                                              .Include("FormaDePago")
                                              .Include("Movil")
                                              .Include("Rechazo")
                                               .Include("Sistema")
                                              .Where(o => o.EstadoPedido.VisibleBusquedaPedidos == true
                                                    && o.FechaCargaPedido >= d
                                                    && o.FechaCargaPedido <= h
                                                    && o.PedidoTipo.Nombre == PedidoTipo.Delivery
                                                    && o.Movil.Id == idMovil
                                                    && o.Planilla != null
                                                    && o.Planilla.FechaCierre.HasValue == !planillaAbierta
                                                    && (o.Cliente.Domicilio.Calle.Nombre.Contains(calle)
                                                    && o.Cliente.Domicilio.Numero.Contains(numero)
                                                        || txtDomicilioCalle.Text == "")
                                                    && (o.Cliente.Telefono.Numero.StartsWith(txtTelefono.Text)
                                                        || txtTelefono.Text == "")
                                                    && (o.Cliente.Apellido.Contains(txtApellido.Text) || txtApellido.Text == "")
                                                    && sistems.Contains(o.Sistema.Id)).ToList()
                                               select new
                                               {
                                                   P = r.Sistema.Nombre == "PEDIDO YA" ? "P" : string.Empty,
                                                   Numero_Pedido = r.Id,
                                                   Cliente = r.Cliente != null ? r.Cliente.ToString() : "",
                                                   Telefono = r.Cliente != null ? r.Cliente.Telefono.Numero : "",
                                                   Domicilio = r.Cliente != null && r.Cliente.Domicilio != null ? r.Cliente.Domicilio.ToString() : "",
                                                   Movil = r.Movil != null ? r.Movil.Numero.ToString() : "",
                                                   Precio = r.PrecioTotal.ToString("C2"),
                                                   Importe_Final = pedidoBiz.GetImporteFinal(r.Id).ToString("C2"),
                                                   Voucher = pedidoBiz.getVoucher(r.Id),
                                                   Pago_Onlie = pedidoBiz.getPagoOnline(r.Id),
                                                   Fecha_Pedido = r.FechaCargaPedido.ToString("dd/MM/yyyy HH:mm"),
                                                   Estado = r.EstadoPedido.Descripcion,
                                                   Forma_de_Pago = r.FormaDePago != null ? r.FormaDePago.Nombre : "",
                                                   Rechazo = r.Rechazo != null ? r.Rechazo.Nombre : "",
                                                   Demora = r.FechaEntrega != null ? ((DateTime)r.FechaEntrega - r.FechaCargaPedido).ToString(@"hh\:mm") : "",
                                                   Tkt = r.F9 ? "***" : string.Empty,
                                                   Sistema = r.Sistema.Nombre
                                               }
                                                   into selection
                                               orderby selection.Numero_Pedido
                                               select selection;

                            dtgListado.DataSource = pedidosTodos.ToList();
                
                            break;

                        default:

                            string estado = ((EstadoPedido)cmbEstados.SelectedItem).Nombre;
                            var pedidos = from r in context.Pedido
                                          .Include("Cliente")
                                          .Include("Cliente.Telefono")
                                          .Include("Cliente.Domicilio")
                                          .Include("Cliente.Domicilio.Calle")
                                          .Include("EstadoPedido")
                                          .Include("FormaDePago")
                                          .Include("Movil")
                                          .Include("Rechazo")
                                          .Include("Sistema")
                                          .Where(o => o.EstadoPedido.Nombre.Equals(estado)
                                                    && o.FechaCargaPedido >= d
                                                    && o.FechaCargaPedido <= h
                                                    && o.PedidoTipo.Nombre == PedidoTipo.Delivery
                                                    && o.Movil.Id == idMovil
                                                    && o.Planilla != null
                                                    && o.Planilla.FechaCierre.HasValue == !planillaAbierta
                                                    && (o.Cliente.Domicilio.Calle.Nombre.Contains(calle)
                                                    && o.Cliente.Domicilio.Numero.Contains(numero)
                                                        || txtDomicilioCalle.Text == "")
                                                    && (o.Cliente.Telefono.Numero.StartsWith(txtTelefono.Text)
                                                        || txtTelefono.Text == "")
                                                    && (o.Cliente.Apellido.Contains(txtApellido.Text) || txtApellido.Text == "")
                                                    && sistems.Contains(o.Sistema.Id)).ToList()

                                          select new
                                          {
                                              P = r.Sistema.Nombre == "PEDIDO YA" ? "P" : string.Empty,
                                              Numero_Pedido = r.Id,
                                              Cliente = r.Cliente != null ? r.Cliente.ToString() : "",
                                              Telefono = r.Cliente != null ? r.Cliente.Telefono.Numero : "",
                                              Domicilio = r.Cliente != null && r.Cliente.Domicilio != null ? r.Cliente.Domicilio.ToString() : "",
                                              Movil = r.Movil != null ? r.Movil.Numero.ToString() : "",
                                              Precio = r.PrecioTotal.ToString("C2"),
                                              Importe_Final = pedidoBiz.GetImporteFinal(r.Id).ToString("C2"),
                                              Voucher = pedidoBiz.getVoucher(r.Id),
                                              Pago_Onlie = pedidoBiz.getPagoOnline(r.Id),
                                              Fecha_Pedido = r.FechaCargaPedido.ToString("dd/MM/yyyy HH:mm"),
                                              Estado = r.EstadoPedido.Descripcion,
                                              Forma_de_Pago = r.FormaDePago != null ? r.FormaDePago.Nombre : "",
                                              Rechazo = r.Rechazo != null ? r.Rechazo.Nombre : "",
                                              Demora = r.FechaEntrega != null ? ((DateTime)r.FechaEntrega - r.FechaCargaPedido).ToString(@"hh\:mm") : "",
                                              Tkt = r.F9 ? "***" : string.Empty,
                                              Sistema = r.Sistema.Nombre
                                          }
                                              into selection
                                          orderby selection.Numero_Pedido
                                          select selection;

                            dtgListado.DataSource = pedidos.ToList();
        
                            break;
                    }
                }

                context.Dispose();
            }

            dtgListado.Columns[1].Visible = false;
            lblContador.Text = dtgListado.RowCount + " Pedidos";
            Cursor.Current = Cursors.Default;
        }

        private void MostrarAdvertencias()
        {
            if (dtgListado.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dtgListado.Rows)
                {
                    if (row.Cells["Sistema"].Value != null && row.Cells["P"].Value.ToString() == "P")
                    {
                        row.Cells["P"].Style.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
                        row.Cells["P"].Style.BackColor = Color.OrangeRed;
                    }

                    //if (row.Cells["Forma_de_Pago"].Value != null &&
                    //(row.Cells["Forma_de_Pago"].Value.ToString() == "MercadoPago"))
                    //{
                    //    string aa = row.Cells["Forma_de_Pago"].Value.ToString();
                    //    row.DefaultCellStyle.ForeColor = Color.Blue;
                    //}
                }
            }
        }

        private void frmPedidosaCobrar_Load(object sender, EventArgs e)
        {
            dtpFechaDesde.Value = DateTime.Now.AddHours(-4);

            ((ToolStrip)this.Controls.Find("menu", false).FirstOrDefault()).Items.Find("btnDesmarcar", true).FirstOrDefault().Visible = controlDeshabilidadoBiz.IsEnabled(Global.Perfil, "btnDesmarcar", this.Name);


            cbPlanillasActivas.Enabled = controlDeshabilidadoBiz.IsEnabled(Global.Perfil, cbPlanillasActivas.Name, this.Name);


            CargarComboEstados();
            CargarComboMoviles();
            CargarSistemas();
            ListarPedidos();
        }

        private void CargarComboEstados()
        {
            entidadesVenetoDigital context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.EstadoPedido.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;

            EstadoPedido estadotodos = new EstadoPedido(0, "TODOS", "TODOS");
            cmbEstados.Items.Add(estadotodos);

            List<EstadoPedido> estados = context.EstadoPedido
                              .Where(o => o.VisibleBusquedaPedidos == true).ToList();
            cmbEstados.Items.AddRange(estados.ToArray());
            context.Dispose();

            cmbEstados.SelectedItem = estadotodos;
        }

        private void CargarComboMoviles()
        {
            using (entidadesVenetoDigital context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.EstadoPedido.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;

                Movil movilTodos = new Movil(-1, "TODOS", "", "", "", false);
                cmbMoviles.Items.Add(movilTodos);

                List<Movil> moviles = context.Persona.OfType<Movil>()
                                  .Where(o => o.FechaBaja == null).ToList();
                cmbMoviles.Items.AddRange(moviles.ToArray());
                context.Dispose();

                cmbMoviles.SelectedItem = movilTodos;
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            ListarPedidos();
            ListarItem();
        }

        private void btnCobrar_Click(object sender, EventArgs e)
        {
            if (dtgListado.SelectedRows.Count != 0)
            {
                Int32 idpedido = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Numero_Pedido"].Value);
                frmCobroParcial frmCobroP = new frmCobroParcial(idpedido, true);
                frmCobroP.Controls.Find("btnFechaHoraCobro", false).FirstOrDefault().Visible = false;
                frmCobroP.ShowDialog();
                ListarPedidos();
            }
        }

        private void ListarItem()
        {
            if (dtgListado.SelectedRows.Count != 0)
            {

                Int32 idPedidoSeleccionado = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Numero_Pedido"].Value);
                Pedido pedido = pedidoBiz.GetFullPedido(idPedidoSeleccionado);
                StringBuilder texto = new StringBuilder();


                decimal final = pedidoBiz.GetImporteFinal(pedido.Id);

                decimal voucher = pedidoBiz.getVoucher(pedido.Id);
                decimal pagoOnlie = pedidoBiz.getPagoOnline(pedido.Id);
                decimal pagoMercadoPago = pedidoBiz.getPagoMercadoPago(pedido.Id);                

                texto.AppendLine("Total pedido: $" + pedido.PrecioTotal.ToString());
                texto.AppendLine("");
                if (voucher != 0) { texto.AppendLine("Voucher: $" + voucher); };
                if (pagoOnlie != 0) { texto.AppendLine("Pago Online: $ " + pagoOnlie); };
                if (pagoMercadoPago != 0) { texto.AppendLine("MercadoPago: $ " + pagoMercadoPago); };
                texto.AppendLine("");
                texto.AppendLine("Importe Final $" + final.ToString());
                texto.AppendLine("");
                texto.AppendLine("Cantidad de Productos: " + (pedido.PedidoItem.Count() + pedido.PedidoPromocion.Count()).ToString());
                texto.AppendLine("");

                if (!string.IsNullOrEmpty(pedido.Obsevaciones))
                {
                    texto.AppendLine(pedido.Obsevaciones);
                    texto.AppendLine();
                }
                texto.AppendLine(pedido.GetInformacionItems().ToString());
                txtItemsPedido.Text = texto.ToString();
            }
        }

        private void dtgListado_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ListarItem();
        }

        private void dtgListado_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dtgListado.SelectedRows.Count > 0)
            {
                if (dtgListado.SelectedRows[0].Cells[7].Value.Equals("CUENTACORRIENTE"))
                    btnCobrar.Enabled = true;
                else
                    btnCobrar.Enabled = false;
            }
            else
                btnCobrar.Enabled = false;
        }

        private void dtgListado_SelectionChanged(object sender, EventArgs e)
        {
            if (dtgListado.SelectedRows.Count > 0)
            {
                if (dtgListado.SelectedRows[0].Cells[7].Value.Equals("CUENTACORRIENTE"))
                    btnCobrar.Enabled = true;
                else
                    btnCobrar.Enabled = false;
            }
            else
                btnCobrar.Enabled = false;

            MostrarAdvertencias();
        }

        private void btnDesmarcar_Click(object sender, EventArgs e)
        {
            if (dtgListado.RowCount > 0 && dtgListado.SelectedRows.Count > 0)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());

                int idPedido = Convert.ToInt32(dtgListado.SelectedRows[0].Cells[1].Value);

                if (pedidoBiz.TienePlanillaEnUso(idPedido))
                {
                    if (MessageBox.Show("Desea desmarcar el pedido número: " + idPedido.ToString(), "Delivery", MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.Yes)
                    {
                        pedidoBiz.Desmarcar(EstadoPedido.AsignarMovil, idPedido, Global.Usuario);
                        ListarPedidos();
                    }

                    else
                        MessageBox.Show("La planilla a la que pertenece este pedido esta cerrada", "Delivery");
                }
                else
                    MessageBox.Show("La planilla a la que pertenece este pedido esta cerrada", "Delivery");
            }
        }

        private void CargarSistemas()
        {
            cbListSistema.DisplayMember = "Nombre";
            cbListSistema.ValueMember = "Id";
            cbListSistema.Items.AddRange(new List<PedidoSistema>(sistemasReceptoresBiz.GetAll()).ToArray());
            for (int i = 0; i < cbListSistema.Items.Count; i++)
            {
                cbListSistema.SetItemChecked(i, true);
            }

        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            DataTable tablaImpresion = new DataTable();
            tablaImpresion.Columns.Add(new DataColumn("P", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Cliente", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Telefono", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Domicilio", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Movil", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Precio", Type.GetType("System.Decimal")));
            tablaImpresion.Columns.Add(new DataColumn("Importe_Final", Type.GetType("System.Decimal")));
            tablaImpresion.Columns.Add(new DataColumn("Fecha_Pedido", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Estado", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Forma_de_Pago", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Rechazo", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Demora", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Sistema", Type.GetType("System.String")));

            decimal total = 0;
            foreach (DataGridViewRow rw in dtgListado.Rows)
            {
                decimal precioDecimal;
                decimal importeFinalDecimal;

                DataRow dr = tablaImpresion.NewRow();
                decimal.TryParse(rw.Cells["Precio"].Value.ToString().Remove(0, 1), out precioDecimal); // remuevo el signo de pesos
                decimal.TryParse(rw.Cells["Importe_Final"].Value.ToString().Remove(0, 1), out importeFinalDecimal); // remuevo el signo de pesos

                dr["P"] = rw.Cells["P"].Value.ToString();
                dr["Cliente"] = rw.Cells["Cliente"].Value.ToString();
                dr["Telefono"] = rw.Cells["Telefono"].Value.ToString();
                dr["Domicilio"] = rw.Cells["Domicilio"].Value.ToString();
                dr["Movil"] = rw.Cells["Movil"].Value.ToString();
                dr["Precio"] = precioDecimal.ToString("#0.######", System.Globalization.CultureInfo.InvariantCulture);  
                dr["Importe_Final"] = importeFinalDecimal.ToString("#0.######", System.Globalization.CultureInfo.InvariantCulture);
                dr["Fecha_Pedido"] = rw.Cells["Fecha_Pedido"].Value.ToString();
                dr["Estado"] = rw.Cells["Estado"].Value.ToString();
                dr["Forma_de_Pago"] = rw.Cells["Forma_de_Pago"].Value.ToString();
                dr["Rechazo"] = rw.Cells["Rechazo"].Value.ToString();
                dr["Demora"] = rw.Cells["Demora"].Value.ToString();
                dr["Sistema"] = rw.Cells["Sistema"].Value.ToString();

                total = total + precioDecimal;

                tablaImpresion.Rows.Add(dr);
            }


            Reportes.Reportes.ExportarDatatable(tablaImpresion, "Pedidos Entregados", true, total);

            Cursor.Current = Cursors.Default;
        }
    }
}
