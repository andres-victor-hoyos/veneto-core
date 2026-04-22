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
using VenetoDigital.EF.Partial_Clasess;

namespace VenetoDigital.UI.Mostrador
{
    public partial class frmDevoluciones : Form
    {
        PedidoBiz pedidoBiz = new PedidoBiz();

        public frmDevoluciones()
        {
            InitializeComponent();

            CargarUltimasVentas();
        }

        private void CargarUltimasVentas()
        {
            List<Venta> ultimasVentas = CajaBiz.GetUltimasVentas(40);

            var ultimasVentasList = from r in ultimasVentas
                                    select new
                                    {
                                        IdPedido = r.Pedido.Id,
                                        Fecha = r.Fecha,
                                        Monto = r.Importe,
                                        Productos = GetProductosStringFromPedido(r.Pedido)                                       
                                    };

            dtgUltimasVentas.DataSource = ultimasVentasList.ToList();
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

        private void sbtnRefresh_Click(object sender, EventArgs e)
        {
            CargarUltimasVentas();
        }

        private void sbtnDevolverProductos_Click(object sender, EventArgs e)
        {            
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.ContextOptions.LazyLoadingEnabled = true;

            Int32 idpedido = Convert.ToInt32(dtgUltimasVentas.SelectedRows[0].Cells["IdPedido"].Value);


            Pedidos.frmPedidoDevuelto frmPedidoDev = new Pedidos.frmPedidoDevuelto(idpedido, true);
            if (frmPedidoDev.ProductosCount > 0)
            {
                if (frmPedidoDev.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    Pedido pedido = context.Pedido
                    .Where(o => o.Id == idpedido).FirstOrDefault();
                    
                    EstadoPedido estadoNuevo = context.EstadoPedido.Where(o => o.Nombre == EstadoPedido.Devuelto).FirstOrDefault();
                    pedido.PedidoCambiosEstados.Add(new PedidoCambioEstado()
                    {
                        Fecha = DateTime.Now,
                        Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).SingleOrDefault(),
                        EstadoActual = pedido.EstadoPedido,
                        EstadoNuevo = estadoNuevo
                    });
                    pedido.EstadoPedido = estadoNuevo;
                    context.SaveChanges();

                    if (frmPedidoDev.CancelarPedido)
                    {
                        Venta v = context.MovimientoCaja.OfType<Venta>().Where(o => o.Pedido.Id == idpedido).SingleOrDefault();
                        context.MovimientoCaja.DeleteObject(v);
                    }

                    CargarUltimasVentas();
                }
            }
            else
                MessageBox.Show("El pedido no tiene ningun producto disponible para Devolver/Cancelar");            
        }
    }
}
