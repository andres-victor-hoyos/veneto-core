using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;
using VenetoDigital.EF.Partial_Clasess;
using VenetoDigital.UI.ImpresionComandas;

namespace VenetoDigital.UI.Pedidos
{
    public partial class frmPedidosProgramados : Form
    {
        PedidoBiz pedidoBiz;
        private bool IsLoad = false;

        PersonaBiz personaBiz;
        ErrorBiz errorBiz;

        public frmPedidosProgramados()
        {
            InitializeComponent();
            personaBiz = new PersonaBiz();
            pedidoBiz = new PedidoBiz();
            errorBiz = new ErrorBiz();

            dtgPedidos.AutoGenerateColumns = false;
        }

        private void frmPedidosProgramados_Load(object sender, EventArgs e)
        {
            ListarPedidos();
        }

        private void ListarPedidos()
        {

            var pedidos = from r in pedidoBiz.GetPedidosProgramados()
                          select new
                          {
                              Id = r.Id,
                              IdCliente = r.Cliente != null ? r.Cliente.Id : 0,
                              ClienteCol = r.Cliente != null ? r.Cliente.ToString() : "A CONFIRMAR",
                              Domicilio = r.Cliente != null && r.Cliente.Domicilio != null ? r.Cliente.Domicilio.ToString() : "",
                              Precio = "$ " + r.PrecioTotal,
                              FechaCargaPedido = r.FechaCargaPedido.ToString("dd/MM/yyyy HH:mm"),
                              FechaAvisoPedido = r.FechaHoraAviso != null ? ((DateTime)r.FechaHoraAviso).ToString("dd/MM/yyyy HH:mm") : "",
                              FechaProgramada = r.FechaEntregaProgramada != null ? ((DateTime)r.FechaEntregaProgramada).ToString("dd/MM/yyyy HH:mm") : "",
                              FormadePago = r.FormaDePago != null ? r.FormaDePago.Nombre : "A CONFIRMAR",//TODO: CAMBIAR EL MENSAJE   
                              TelefonoCol = r.Cliente != null && r.Cliente.Telefono != null ? r.Cliente.Telefono.ToString() : string.Empty,
                              FechaArmado = (r.FechaArmado == null) ? "NO" : "SI",
                              FechaImpresionProgramada = (r.FechaImpresionProgramada == null) ? "NO" : "SI"
                          };
            dtgPedidos.DataSource = pedidos.ToList();

            bool hayPedidos = pedidos.ToList().Count > 0;
            toolBtnPreparar.Enabled = hayPedidos;
            btnDesmarcar.Enabled = hayPedidos;
            btnImprimirComanda.Enabled = hayPedidos;
        }

        private void ModificarPedido()
        {
            try
            {
                if (dtgPedidos.SelectedRows.Count > 0)
                {
                    Cursor.Current = Cursors.WaitCursor;
                    Int32 idPedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
                    Int32 idCliente = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["IdCliente"].Value);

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

                    List<ProductoStock> productosDevueltos = new List<ProductoStock>();
                    Pedido pedido = pedidoBiz.GetFullPedido(idPedido);

                    //if (pedido.Usuario.Id == Global.Usuario || Global.Perfil == Perfil.Administrador || Global.Perfil == Perfil.Auditor)
                    //{
                    foreach (PedidoItem item in pedido.PedidoItem)
                    {
                        if (item.Producto.SubFamilia.Nombre == SubFamilia.AGranel)
                        {
                            Int32 cantidad = item.PedidoItemGusto.Count();
                            foreach (PedidoItemGusto gusto in item.PedidoItemGusto)
                            {
                                ProductoStock dat = new ProductoStock();
                                dat.Nombre = gusto.Producto.Nombre;
                                dat.Cantidad = Convert.ToDecimal(item.Producto.Peso) / cantidad;
                                dat.IdProducto = gusto.Producto.Id;
                                productosDevueltos.Add(dat);
                            }
                        }
                        else
                        {
                            ProductoStock dat = new ProductoStock();
                            dat.Nombre = item.Producto.Nombre;
                            dat.Cantidad = item.Cantidad;
                            dat.IdProducto = item.Producto.Id;
                            productosDevueltos.Add(dat);
                        }
                    }

                    foreach (PedidoPromocion item in pedido.PedidoPromocion)
                    {
                        foreach (PedidoPromocionProducto produ in item.PedidoPromocionProducto)
                        {
                            foreach (PedidoPromoGusto gustoPromo in produ.PedidoPromoGusto)
                            {
                                ProductoStock dat = new ProductoStock();
                                dat.Nombre = gustoPromo.Producto.Nombre;
                                dat.Cantidad = 1;
                                dat.IdProducto = gustoPromo.Producto.Id;
                                productosDevueltos.Add(dat);
                            }
                        }
                    }

                    frmNuevoPedido frmnuevoPedido = new frmNuevoPedido(idPedido, idCliente, estado, Pedido.Modo.Editar, true);

                    if (frmnuevoPedido.ShowDialog(out idPedido) == System.Windows.Forms.DialogResult.OK)
                    {
                        SumarStock(productosDevueltos);
                        RestardeStock(idPedido);
                    }
                    ListarPedidos();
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

        private void PrepararPedido()
        {
            Int32 idPedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
            pedidoBiz.PrepararPedido(idPedido);
        }

        private void DesPrepararPedido()
        {
            Int32 idPedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
            pedidoBiz.DesPrepararPedido(idPedido);
        }

        private void SumarStock(List<VenetoDigital.EF.Partial_Clasess.ProductoStock> lista)
        {
            bWorkerActualizarStock.RunWorkerAsync(lista);
        }

        private void RestardeStock(int idPedidoGuardado)
        {
            backgroundWorkerPedidos.RunWorkerAsync(idPedidoGuardado);
        }

        private void dtgPedidos_RowEnter(object sender, DataGridViewCellEventArgs e)
        {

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

        private void frmPedidosProgramados_Shown(object sender, EventArgs e)
        {
            IsLoad = true;
        }

        private void dtgPedidos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            ModificarPedido();
        }

        private void toolBtnReprogramar_Click(object sender, EventArgs e)
        {

        }

        private void toolBtnPreparar_Click(object sender, EventArgs e)
        {
            string mensajeConfirmacion = "";
            Int32 idPedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
            bool pedidoPreparado = pedidoBiz.IsPreparado(idPedido);

            if (pedidoPreparado)
                mensajeConfirmacion = "Desmarcar preparacion de pedido?";
            else
                mensajeConfirmacion = "Marcar el pedido como preparado?";

            if (MessageBox.Show(mensajeConfirmacion, "Atencion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (pedidoPreparado)
                    DesPrepararPedido();
                else
                    PrepararPedido();

                ListarPedidos();
                UpdateButtons();
            }
        }

        private void dtgPedidos_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F3:
                    ModificarPedido();
                    break;

                case Keys.F5:
                    ImprimirComanda();
                    break;

                case Keys.Delete:
                    CancelarPedido();
                    break;
            }
        }

        private void CancelarPedido()
        {
            if (dtgPedidos.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Desea cancelar el pedido?", "Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                {
                    Int32 idPedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
                    using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                    {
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
                        context.SaveChanges();
                        context.Dispose();
                    }

                    using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                    {
                        context.ContextOptions.LazyLoadingEnabled = true;
                        Pedido pedido = context.Pedido.Where(o => o.Id == idPedido).FirstOrDefault();
                        List<VenetoDigital.EF.Partial_Clasess.ProductoStock> productosDevueltos = new List<VenetoDigital.EF.Partial_Clasess.ProductoStock>();

                        foreach (PedidoItem item in pedido.PedidoItem)
                        {
                            if (item.Producto.SubFamilia.Nombre == SubFamilia.AGranel)
                            {
                                Int32 cantidad = item.PedidoItemGusto.Count();
                                foreach (PedidoItemGusto gusto in item.PedidoItemGusto)
                                {
                                    VenetoDigital.EF.Partial_Clasess.ProductoStock dat = new VenetoDigital.EF.Partial_Clasess.ProductoStock();
                                    dat.Nombre = gusto.Producto.Nombre;
                                    dat.Cantidad = Convert.ToDecimal(item.Producto.Peso) / cantidad;
                                    dat.IdProducto = gusto.Producto.Id;
                                    productosDevueltos.Add(dat);
                                }
                            }
                            else
                            {
                                VenetoDigital.EF.Partial_Clasess.ProductoStock dat = new VenetoDigital.EF.Partial_Clasess.ProductoStock();
                                dat.Nombre = item.Producto.Nombre;
                                dat.Cantidad = item.Cantidad;
                                dat.IdProducto = item.Producto.Id;
                                productosDevueltos.Add(dat);
                            }
                        }

                        foreach (PedidoPromocion item in pedido.PedidoPromocion)
                        {
                            foreach (PedidoPromocionProducto produ in item.PedidoPromocionProducto)
                            {
                                foreach (PedidoPromoGusto gustoPromo in produ.PedidoPromoGusto)
                                {
                                    VenetoDigital.EF.Partial_Clasess.ProductoStock dat = new VenetoDigital.EF.Partial_Clasess.ProductoStock();
                                    dat.Nombre = gustoPromo.Producto.Nombre;
                                    dat.Cantidad = 1;
                                    dat.IdProducto = gustoPromo.Producto.Id;
                                    productosDevueltos.Add(dat);
                                }
                            }
                        }

                        SumarStock(productosDevueltos);
                    }
                }

                ListarPedidos();
            }
        }

        private void frmPedidosProgramados_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    break;
            }
        }

        private void dtgPedidos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            Int32 idPedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
            if (pedidoBiz.IsPreparado(idPedido))
            {
                toolBtnPreparar.Text = "DesPreparar";
                toolBtnPreparar.Image = IconosSmall.desPreparar;
            }
            else
            {
                toolBtnPreparar.Text = "Preparar";
                toolBtnPreparar.Image = IconosSmall.preparar;
            }
        }

        private void ImprimirComanda()
        {
            Int32 idPedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
            bool pedidoImpresoProgramado = pedidoBiz.IsImpresoProgramado(idPedido);
            string mensaje = string.Empty;
            if (pedidoImpresoProgramado)
                mensaje = "Desea imprimir la comanda programada?\rEsta comanda no tendrá los items del pedido porque ya fue impresa.";
            else
                mensaje = "Desea imprimir la comanda programada?";

            if (MessageBox.Show(mensaje, "Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
            {
                Print print = new Print();
                TipoComanda.Tipo tipo = TipoComanda.Tipo.Pedido;

                if (pedidoImpresoProgramado)
                    tipo = TipoComanda.Tipo.ReservaPreparada;

                if (!print.PrintComanda(idPedido, tipo).Estado)
                    MessageBox.Show("Error al imprimir comanda", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                {
                    pedidoBiz.MarcarImpresionPedidoProgramado(idPedido);
                    ListarPedidos();
                }
            }
        }


        private void btnImprimirComanda_Click(object sender, EventArgs e)
        {
            ImprimirComanda();
        }

        private void btnDesmarcar_Click(object sender, EventArgs e)
        {
            Int32 idPedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
            pedidoBiz.Desmarcar(EstadoPedido.EnPreparacion, idPedido, Global.Usuario);
            ListarPedidos();
        }
    }
}
