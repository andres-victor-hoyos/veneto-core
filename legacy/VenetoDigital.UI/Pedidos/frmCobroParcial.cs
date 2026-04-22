using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Pedidos
{
    public partial class frmCobroParcial : Form
    {
        Int32 Idpedido;
        bool bStatus;
        bool cobro;
        MovilBiz movilBiz;
        int movil;


        public frmCobroParcial(Int32 intidPedido, bool isCobro)
        {
            Idpedido = intidPedido;
            cobro = isCobro;
            InitializeComponent();
            movilBiz = new MovilBiz();
        }

        public frmCobroParcial(Int32 intidPedido, bool isCobro, int _idMovil)
        {
            Idpedido = intidPedido;
            cobro = isCobro;
            InitializeComponent();
            movilBiz = new MovilBiz();
            movil = _idMovil;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            GuardarDatos();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmCobroParcial_Load(object sender, EventArgs e)
        {
            CargarDatosPedido();
            txtEntregaCliente.Focus();
        }

        private void CargarDatosPedido()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.ContextOptions.LazyLoadingEnabled = true;

            Pedido pedido = context.Pedido.Where(o => o.Id == Idpedido).FirstOrDefault();
            StringBuilder pagos = new StringBuilder();
            foreach (PedidoPago pago in pedido.PagoPedido)
            {
                pagos.AppendLine("Pago Monto: " + pago.Monto.ToString());//AGREGAR FECHA
            }

            pagos.AppendLine("-------------");
            pagos.AppendLine("Saldo " + (pedido.PrecioTotal - pedido.PagoPedido.Sum(o => o.Monto)).ToString("C2"));
            txtPagos.Text = pagos.ToString();


            lblImportePedido.Text = pedido.PrecioTotal.ToString("C2");
            context.Dispose();
        }

        private void GuardarDatos()
        {
            bool CobradoEnCaja = false;

            if (!bStatus)
            {
                MessageBox.Show("Verificar Importe", "Delivery");
                return;
            }

            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            Pedido pedido = context.Pedido.Include("PagoPedido").Include("EstadoPedido").Where(o => o.Id == Idpedido).FirstOrDefault();
            decimal monto = Convert.ToDecimal(txtEntregaCliente.Text);

            if (monto > (pedido.PrecioTotal - pedido.PagoPedido.Sum(o => o.Monto)))
            {
                MessageBox.Show("Importe mayor a la deuda del pedido", "Delivery");
                return;
            }


            if (cobro)
            {
                if (MessageBox.Show("Cobrado en caja?", "Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.No)
                {
                    if (movilBiz.ExistenMovilesAbiertos())
                    {
                        Int32 idMovil;
                        Moviles.frmBuscarMovil frmMovil = new Moviles.frmBuscarMovil();
                        DialogResult result = frmMovil.ShowDialog(out idMovil);
                        if (result == System.Windows.Forms.DialogResult.OK)
                        {
                            MovimientoCajaMovil mov = new MovimientoCajaMovil();
                            mov.Fecha = DateTime.Now;
                            mov.Concepto = context.Concepto.Where(o => o.Nombre == Concepto.VENTA).FirstOrDefault();
                            mov.Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).FirstOrDefault();
                            mov.Movil = context.Persona.OfType<Movil>().Where(o => o.Id == idMovil).FirstOrDefault();
                            mov.Caja = context.Caja.Where(o => o.FechaCierre == null).FirstOrDefault();
                            mov.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.Efectivo).FirstOrDefault();
                            mov.Pedido = context.Pedido.Where(o => o.Id == Idpedido).FirstOrDefault();
                            mov.Importe = -Convert.ToDecimal(txtEntregaCliente.Text);
                            context.MovimientoCaja.AddObject(mov);                           
                        }
                    }
                    else
                    {
                        MessageBox.Show("No hay moviles abiertos");
                        return;
                    }
                }
                else
                {
                    CobradoEnCaja = true;
                    Venta v = new Venta();
                    v.Fecha = DateTime.Now;
                    v.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.Efectivo).FirstOrDefault();
                    v.Importe = monto;
                    v.Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).FirstOrDefault();
                    //v.Entrenamiento = false;
                    v.Caja = context.Caja.Where(o => o.FechaCierre == null).Select(x => x).SingleOrDefault();
                    v.Pedido = context.Pedido.Where(o => o.Id == Idpedido).SingleOrDefault();
                    context.MovimientoCaja.AddObject(v);
                }

            }
            else
            {
                MovimientoCajaMovil mov = new MovimientoCajaMovil();
                mov.Fecha = DateTime.Now;
                mov.Concepto = context.Concepto.Where(o => o.Nombre == Concepto.VENTA).FirstOrDefault();
                mov.Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).FirstOrDefault();
                mov.Caja = context.Caja.Where(o => o.FechaCierre == null).FirstOrDefault();
                mov.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.Efectivo).FirstOrDefault();
                mov.Pedido = context.Pedido.Where(o => o.Id == Idpedido).FirstOrDefault();
                mov.Movil = context.Persona.OfType<Movil>().Where(o => o.Id == movil).FirstOrDefault();
                mov.Importe = -monto;
                context.MovimientoCaja.AddObject(mov);

                pedido.FechaEntrega = DateTime.Now;
            }

            PedidoPago pago = new PedidoPago();
            pago.Monto = monto;
            pago.CobradoEnCaja = CobradoEnCaja;
            pedido.PagoPedido.Add(pago);

            Decimal deuda = pedido.PrecioTotal - pedido.PagoPedido.Sum(o => o.Monto);
            MessageBox.Show("El Cliente Debe: " + deuda.ToString("C2"), "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (pedido.PagoPedido.Sum(o => o.Monto) == pedido.PrecioTotal)//SI SE COMPLETA, LE CAMBIO EL ESTADO
            {                
                EstadoPedido estadoNuevo = context.EstadoPedido.Where(o => o.Nombre == EstadoPedido.EntregadoyPagado).FirstOrDefault();
                pedido.PedidoCambiosEstados.Add(new PedidoCambioEstado()
                {
                    Fecha = DateTime.Now,
                    Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).SingleOrDefault(),
                    EstadoActual = pedido.EstadoPedido,
                    EstadoNuevo = estadoNuevo
                });
                pedido.EstadoPedido = estadoNuevo;

                pedido.Pagado = true;
            }
            else
            {
                pedido.Rechazo = context.Rechazos.Where(o => o.Nombre == Rechazo.PagoParcial).SingleOrDefault();

                EstadoPedido estadoNuevo = context.EstadoPedido.Where(o => o.Nombre == EstadoPedido.CuentaCorriente).FirstOrDefault();
                pedido.PedidoCambiosEstados.Add(new PedidoCambioEstado()
                {
                    Fecha = DateTime.Now,
                    Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).SingleOrDefault(),
                    EstadoActual = pedido.EstadoPedido,
                    EstadoNuevo = estadoNuevo
                });
                pedido.EstadoPedido = estadoNuevo;
            }           

            context.SaveChanges();
            context.Dispose();
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void txtEntregaCliente_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    ValidarCampos(txtEntregaCliente);
                    GuardarDatos();
                    break;
            }
        }

        private bool ValidarCampos(TextBox texbox)
        {
            bStatus = true;
            decimal monto;
            if (texbox.Text == "" && !decimal.TryParse(texbox.Text, out monto))
            {
                errorProvider.SetError(texbox, "Ingresar Monto");
                bStatus = false;
            }
            else
            {
                errorProvider.Clear();
                bStatus = true;
            }
            return bStatus;
        }

        private void txtEntregaCliente_Validating(object sender, CancelEventArgs e)
        {
            ValidarCampos(txtEntregaCliente);
        }

        private void btnFechaHoraCobro_Click(object sender, EventArgs e)
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.ContextOptions.LazyLoadingEnabled = true;
                Pedido pedido = context.Pedido.Where(o => o.Id == Idpedido).FirstOrDefault();
                Pedidos.frmCobroParcialFecha frmCobroFecha = new frmCobroParcialFecha();
                DateTime? fechaCobro;
                frmCobroFecha.ShowDialog(out fechaCobro);
                pedido.FechaCobro = fechaCobro;
                context.SaveChanges();
                context.Dispose();
            }
        }

        private void frmCobroParcial_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    AccionCancelar();
                    break;
            }
        }

        private void AccionCancelar()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            AccionCancelar();
        }
    }
}
