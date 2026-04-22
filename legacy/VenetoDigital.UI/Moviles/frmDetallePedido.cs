using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Moviles
{
    public partial class frmDetallePedido : Form
    {
        Int32 IdPedido;
        public frmDetallePedido(Int32 _idpedido)
        {
            IdPedido = _idpedido;
            InitializeComponent();
        }

        private void frmDetallePedido_Load(object sender, EventArgs e)
        {
            ListarItem();
        }

        private void ListarItem()
        {
            var contextItems = new entidadesVenetoDigital(Conexion.GetConexion());
            contextItems.ContextOptions.LazyLoadingEnabled = true;
            Pedido pedido = contextItems.Pedido.Where(o => o.Id == IdPedido).FirstOrDefault();
            StringBuilder texto = new StringBuilder();
            if (pedido.Cliente != null)
                texto.AppendLine(pedido.Cliente.GetInformacionGral().ToString());
            else
                texto.AppendLine(pedido.GetInformacionRetiro());

            decimal precioTotal = pedido.PrecioTotal;
            texto.AppendLine("Total pedido: $" + precioTotal.ToString());

            //Pago MercadoPAgo
            decimal nombreFormaPagoMercadoPago = pedido.PagoPedido.Any(o => o.FormaDePago.Nombre == FormaDePago.MercadoPago)
                ? pedido.PagoPedido.Where(o => o.FormaDePago.Nombre == FormaDePago.MercadoPago).SingleOrDefault().Monto
                : 0;
            
            if (nombreFormaPagoMercadoPago != 0) {
                decimal efectivoMP = precioTotal - nombreFormaPagoMercadoPago;

                texto.AppendLine("Efectivo: $ " + efectivoMP);
                texto.AppendLine("MercadoPago: $ " + nombreFormaPagoMercadoPago); 
            };

            string datosfinancieros = pedido.FormaDePago.Nombre + " - " + pedido.EstadoPedido.Descripcion;
            if(pedido.Rechazo != null)
                datosfinancieros = datosfinancieros + " - " + pedido.Rechazo.Nombre;
            texto.AppendLine(datosfinancieros);
            texto.AppendLine();            
            texto.AppendLine("Cantidad de Productos: " + (pedido.PedidoItem.Count() + pedido.PedidoPromocion.Count()).ToString());
            texto.AppendLine();
            if(pedido.F9)
            {
                texto.AppendLine("Imprimir Ticket");
                texto.AppendLine();
            }


            if (!string.IsNullOrEmpty(pedido.Obsevaciones))
            {
                texto.AppendLine(pedido.Obsevaciones);
                texto.AppendLine();
            }

            texto.AppendLine(pedido.GetInformacionItems().ToString());
            txtItemsPedido.Text = texto.ToString();
            contextItems.Dispose();

        }

        private void frmDetallePedido_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    break;
            }
        }
    }
}
