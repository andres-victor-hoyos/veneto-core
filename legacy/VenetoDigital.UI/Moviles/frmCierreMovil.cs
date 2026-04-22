using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;
using VenetoDigital.UI.ImpresionComandas;

namespace VenetoDigital.UI.Moviles
{
    public partial class frmCierreMovil : Form
    {
        int idMovil;
        decimal total;
        decimal diferencia;
        PedidoBiz pedidoBiz;
        MovilBiz Biz;
        ConfiguracionBiz configuracionBiz;
        ControlDeshabilitadoBiz controlDeshabilidadoBiz;

        public frmCierreMovil(int intIdMovil)
        {
            idMovil = intIdMovil;
            InitializeComponent();
            dtgListado.AutoGenerateColumns = false;
            pedidoBiz = new PedidoBiz();
            Biz = new MovilBiz();
            controlDeshabilidadoBiz = new ControlDeshabilitadoBiz();
            configuracionBiz = new ConfiguracionBiz();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmCierreMovil_Load(object sender, EventArgs e)
        {
            btnCierre.Visible = controlDeshabilidadoBiz.IsEnabled(Global.Perfil, btnCierre.Name, this.Name);
            CargarDatos();
        }

        private void CargarDatos()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.ContextOptions.LazyLoadingEnabled = true;

            List<MovimientoCajaMovil> movimientoCajaMovil = context.MovimientoCaja.OfType<MovimientoCajaMovil>()
                .Where(o => o.Movil.Id == idMovil && o.FechaCierre == null).ToList();

            Movil movil = context.Persona.OfType<Movil>().Where(o => o.Id == idMovil).FirstOrDefault();

            lblMovil.Text = "Móvil: " + movil.Numero + " - " + movil.Nombre;

            total = movimientoCajaMovil.Where(o => o.Concepto.Nombre != Concepto.RETIRO).Sum(x => x.Importe);

            lblCantidadEntregas.Text = movimientoCajaMovil
                .Where(o => o.Concepto.Nombre == Concepto.VENTA
                || o.Concepto.Nombre == Concepto.VENTA_CON_TARJETA
                || o.Concepto.Nombre == Concepto.DEVUELTO
                || o.Concepto.Nombre == Concepto.DIRECCIONNOENCONTRADA
                || o.Concepto.Nombre == Concepto.RETIRO
                || o.Concepto.Nombre == Concepto.PAGADO_EN_CAJA
                || o.Concepto.Nombre == Concepto.VENTA_CON_MERCADOPAGO
                || o.Concepto.Nombre == Concepto.VENTA_ONLINE  //TODO: BORRARLO
                || o.Concepto.Nombre == Concepto.CUENTA_CORRIENTE                
                || o.Concepto.Nombre == Concepto.CANJE).Count().ToString();
            lblDiferencia.Text = total.ToString("C2");
            lblEntregasyMovimientos.Text = total.ToString("C2");


            var movimientos = from m in movimientoCajaMovil.ToList()
                              select new
                              {
                                  Pedido = m.Pedido != null ? m.Pedido.Id.ToString() : "",
                                  FechaPedido = m.Pedido != null ? m.Pedido.FechaCargaPedido.ToString("dd/MM/yyyy HH:mm") : " --- ",
                                  FechaEntrega = m.Pedido != null ? m.Pedido.FechaEntrega.ToString() : " --- ",
                                  Sistema = m.Pedido != null ? m.Pedido.Sistema.Nombre == "PEDIDO YA" ? "P" : string.Empty : string.Empty,
                                  _Cliente = m.Pedido != null && m.Pedido.Cliente != null ? m.Pedido.Cliente.ToString() : " --- ",
                                  Domicilio = m.Pedido != null && m.Pedido.Cliente != null ? m.Pedido.Cliente.Domicilio.Calle.Nombre + " " + m.Pedido.Cliente.Domicilio.Numero : " --- ",
                                  //AGREGAR VARIABLE--CAMBIO EN EL PRECIO
                                  PrecioModificado = m.Pedido != null && (m.Pedido.PrecioModificado == true || m.Pedido.EstadoPedido.Nombre == EstadoPedido.CuentaCorriente) ? "SI" : " --- ",
                                  Concepto = m.Concepto.ToString(),
                                  HoraMovimiento = m.Fecha.ToString("dd/MM/yyyy HH:mm"),
                                  _usuario = m.Usuario.UserName,    
                                  Precio = m.Pedido != null ? pedidoBiz.GetPrecioTotal(m.Pedido.Id).ToString("C2") : "0",
                                  Importe_Final = m.Importe.ToString("C2"),
                                  Voucher = m.Pedido != null ? pedidoBiz.getVoucher(m.Pedido.Id) : 0,
                                  Pago_Online = m.Pedido != null ? pedidoBiz.getPagoOnline(m.Pedido.Id) : 0,
                                  EstPedido = m.Pedido != null ? m.Pedido.EstadoPedido.Descripcion : "",
                                  Telefono = m.Pedido != null && m.Pedido.Cliente != null ? m.Pedido.Cliente.Telefono.Numero : " --- ",
                                  FormaDePago = m.FormaDePago.Nombre,
                                  tkt = m.Pedido != null && m.Pedido.F9 ? "***" : string.Empty,
                                  Vehiculo = m.Pedido != null && m.Pedido.VehiculoVeneto ? "VENETO" : "",
                                  IdSistema = m.Pedido != null ? m.Pedido.Sistema.Nombre : ""
                              };


            var movimientosList = movimientos.ToList();
            dtgListado.DataSource = movimientosList;

            // si esta deshabilitado oculto la columna correspondiente
            if (configuracionBiz.GetByNombre("MovilesPropios") == "False")
            {
                Vehiculo.Visible = false;
            }



            MostrarAdvertencias();
            context.Dispose();

            if (Global.Perfil != Perfil.Auditor)
                lblCantidadEntregas.Text = "***";

        }

        private void txtRendicionMovil_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    CalcularDiferencia();
                    btnCierre.Enabled = true;
                    break;
            }
        }

        private void CalcularDiferencia()
        {
            diferencia = total;
            diferencia += Convert.ToDecimal(txtRendicionMovil.Text);
            lblDiferencia.Text = diferencia.ToString("C2");

        }

        private void btnCierre_Click(object sender, EventArgs e)
        {

            if (Biz.VerificarPendientes(idMovil))
            {
                MessageBox.Show("El movil tiene pedidos Pendiente de entrega", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                List<MovimientoCajaMovil> movimientos = Biz.GetMovimientos(idMovil);

                if (diferencia != 0)
                {
                    if (MessageBox.Show("Desea cerrar la caja con la diferencia actual?", "Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                        Biz.CerrarMovil(idMovil, diferencia, Global.Usuario);
                    else
                        return;
                }
                else
                    Biz.CerrarMovil(idMovil, diferencia, Global.Usuario);


                if (MessageBox.Show("Desea Imprimir el Comprobante de Cierre?", "Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    Print print = new Print();                    
                    PrintResult result = print.PrintCierreMovil(idMovil, movimientos, lblDiferencia.Text, txtRendicionMovil.Text);

                    if (!result.Estado)
                        MessageBox.Show("Error al Imprimir", "Delivery");
                }

                this.Close();
            }
        }

        private void MostrarAdvertencias()
        {
            if (dtgListado.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dtgListado.Rows)
                {
                    if (row.Cells["ConceptoMov"].Value != null &&
                        (row.Cells["ConceptoMov"].Value.ToString() == "VENTA CON TARJETA"
                        || row.Cells["ConceptoMov"].Value.ToString() == "PAGADO EN CAJA"
                        || row.Cells["ConceptoMov"].Value.ToString() == "DEVUELTO"
                        || row.Cells["ConceptoMov"].Value.ToString() == "CUENTA CORRIENTE"
                        || row.Cells["ConceptoMov"].Value.ToString() == "DIRECCION NO ENCONTRADA"
                        || row.Cells["ConceptoMov"].Value.ToString() == "CANJE"))
                    {
                        row.DefaultCellStyle.ForeColor = Color.Red;
                        //row.Cells["Precio_Modificado"].Style.Font = new Font("Tahoma", 9, FontStyle.Bold);
                    }

                    if (row.Cells["ConceptoMov"].Value != null &&
                       (row.Cells["ConceptoMov"].Value.ToString() == "VENTA CON MERCADOPAGO"))
                    {
                        row.DefaultCellStyle.ForeColor = Color.Blue;
                    }

                    if (row.Cells["IdSistema"].Value != null && row.Cells["IdSistema"].Value.ToString() == "PEDIDO YA")
                    {

                        row.Cells["Sistema"].Style.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
                        row.Cells["Sistema"].Style.BackColor = Color.OrangeRed;
                    }

                }
            }
        }

        private void btnVerDetallePedido_Click(object sender, EventArgs e)
        {
            MostrarDetalle();
        }

        private void MostrarDetalle()
        {
            if (dtgListado.RowCount > 0)
            {
                if (dtgListado.SelectedRows[0].Cells["Pedido"].Value.ToString() != "")
                {
                    int idPedido = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Pedido"].Value);
                    frmDetallePedido detalle = new frmDetallePedido(idPedido);
                    detalle.ShowDialog();
                }
            }
        }

        private void frmCierreMovil_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    break;
                case Keys.F3:
                    MostrarDetalle();
                    break;
            }
        }

        private void dtgListado_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Tab:
                    btnVerDetallePedido.Focus();
                    break;
            }
        }

    }
}


