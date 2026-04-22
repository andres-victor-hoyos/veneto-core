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
using VenetoDigital.UI.ImpresionComandas;
using VenetoDigital.UI.Pedidos;

namespace VenetoDigital.UI.Deposito
{
    public partial class frmRetiros : Form
    {
        Int32 idPersona;
        Int32 idUsuario;
        PersonaBiz personaBiz;
        DatosPedido PedidoRemito;

        public frmRetiros()
        {
            InitializeComponent();
            personaBiz = new PersonaBiz();
        }

        private void frmRetiros_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    Cancelar();
                    break;

                case Keys.F8:
                    TipoPersona.Tipo tipo = TipoPersona.Tipo.Movil;
                    if (rbCliente.Checked)
                        tipo = TipoPersona.Tipo.Cliente;
                    else if (rbUsuario.Checked)
                        tipo = TipoPersona.Tipo.Usuario;

                    frmRetiroBusqueda frm = new frmRetiroBusqueda(tipo);
                    if (frm.ShowDialog(out idPersona) == System.Windows.Forms.DialogResult.OK)
                        CargarDatosBusqueda(idPersona);

                    break;
            }
        }

        private void btnArmar_Click(object sender, EventArgs e)
        {
            if (btnArmar.Text == "Armar Pedido...")
                PedidoRemito = new DatosPedido();

            PedidoRemito.FormaDePago = FormaDePago.Retiro;
            PedidoRemito.EstadoPedido = EstadoPedido.EnPreparacion;
            PedidoRemito.EstadoPedidoDescripcion = "EN PREPARACION";

            frmNuevoPedido frmnuevoPedido = new frmNuevoPedido(ref PedidoRemito);

            frmnuevoPedido._setPrecioMostrador = true;
            frmnuevoPedido.Controls.Find("btnPagoTarjeta", false).FirstOrDefault().Visible = false;

            try
            {
                ((ToolStripStatusLabel)((StatusStrip)frmnuevoPedido.Controls.Find("status", true).FirstOrDefault()).Items.Find("lblRetiro", false).FirstOrDefault()).Visible = false;
                ((ToolStripStatusLabel)((StatusStrip)frmnuevoPedido.Controls.Find("status", true).FirstOrDefault()).Items.Find("lblCC", false).FirstOrDefault()).Visible = false;
                ((ToolStripStatusLabel)((StatusStrip)frmnuevoPedido.Controls.Find("status", true).FirstOrDefault()).Items.Find("lblPentrega", false).FirstOrDefault()).Visible = false;
                ((ToolStripStatusLabel)((StatusStrip)frmnuevoPedido.Controls.Find("status", true).FirstOrDefault()).Items.Find("lblCliente", false).FirstOrDefault()).Visible = false;
            }
            catch { }



            if (frmnuevoPedido.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                txtItemsPedido.Text = PedidoRemito.GetInformacionItems().ToString();
                gbAutorizo.Enabled = true;
                btnUsuario.Focus();
            }
            else
            {
                gbAutorizo.Enabled = false;
            }

            if (PedidoRemito.DatosItem.Count > 0)
                btnArmar.Text = "Editar Pedido...";
        }

        #region Eventos
        private void rbCliente_CheckedChanged(object sender, EventArgs e)
        {
            lblCodigo.Text = "Telefono";
            txtDatosBusqueda.Text = string.Empty;
        }

        private void rbUsuario_CheckedChanged(object sender, EventArgs e)
        {
            lblCodigo.Text = "Nombre:";
            txtDatosBusqueda.Text = string.Empty;
        }

        private void rbMovil_CheckedChanged(object sender, EventArgs e)
        {
            lblCodigo.Text = "Número:";
            txtDatosBusqueda.Text = string.Empty;
        }
        #endregion

        private void txtbuscar_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Return:
                    CargarDatosBusqueda();
                    break;

                case Keys.Escape:
                    txtDatosBusqueda.Text = string.Empty;
                    break;
            }
        }

        private void CargarDatosBusqueda()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.ContextOptions.LazyLoadingEnabled = true;
            List<Cliente> listClientes;

            //BUSCO POR CLIENTE
            if (rbCliente.Checked)
            {
                listClientes = context.Persona.OfType<Cliente>()
                .Where(o => o.Telefono.Numero.Equals(txtbuscar.Text)
                    && o.FechaBaja == null).ToList();

                if (listClientes.Count > 1)
                {
                    frmListaClientes frmListadoClientes = new frmListaClientes(listClientes, false);
                    DialogResult result = frmListadoClientes.ShowDialog(out idPersona);
                    if (result == System.Windows.Forms.DialogResult.OK)
                    {
                        txtDatosBusqueda.Text = context.Persona.OfType<Cliente>().Where(o => o.Id == idPersona).FirstOrDefault().GetInformacionGral().ToString();
                    }
                    else
                        idPersona = 0;
                }
                else if ((listClientes.Count == 1))
                {
                    idPersona = listClientes.First().Id;
                    txtDatosBusqueda.Text = listClientes.First().GetInformacionGral().ToString();
                }
                else
                {
                    txtDatosBusqueda.Text = string.Empty;
                    MessageBox.Show("No se encuentra el cliente", "Delivery");
                }
            }
            //BUSCO POR USUARIO
            else if (rbUsuario.Checked)
            {
                if (context.Persona.OfType<Usuario>()
                 .Any(o => o.UserName.Equals(txtbuscar.Text)
                     && o.FechaBaja == null))
                {
                    idPersona = context.Persona.OfType<Usuario>()
                     .Where(o => o.UserName.Equals(txtbuscar.Text)
                         && o.FechaBaja == null).FirstOrDefault().Id;

                    txtDatosBusqueda.Text = context.Persona.OfType<Usuario>()
                     .Where(o => o.UserName.Equals(txtbuscar.Text)
                         && o.FechaBaja == null).FirstOrDefault().GetInformacionGral().ToString();
                }
            }
            //BUSCO POR MOVIL
            else if (rbMovil.Checked)
            {
                Int32 numero = -1;
                if (Int32.TryParse(txtbuscar.Text, out numero) && context.Persona.OfType<Movil>()
                    .Any(o => o.Numero == numero
                        && o.FechaBaja == null))
                {
                    idPersona = context.Persona.OfType<Movil>()
                    .Where(o => o.Numero == numero
                        && o.FechaBaja == null).FirstOrDefault().Id;

                    txtDatosBusqueda.Text = context.Persona.OfType<Movil>()
                    .Where(o => o.Numero == numero
                        && o.FechaBaja == null).FirstOrDefault().GetInformacionGral().ToString();
                }
            }

            context.Dispose();

            if (idPersona != 0)
            {
                gbPedido.Enabled = true;
                txtConcepto.Focus();
            }
        }

        private void CargarDatosBusqueda(Int32 _idPersona)
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.ContextOptions.LazyLoadingEnabled = true;

            //BUSCO POR CLIENTE
            if (rbCliente.Checked)
            {
                txtDatosBusqueda.Text = context.Persona.OfType<Cliente>()
                 .Where(o => o.Id == _idPersona
                     && o.FechaBaja == null).FirstOrDefault().GetInformacionGral().ToString();

            }
            //BUSCO POR USUARIO
            else if (rbUsuario.Checked)
            {

                txtDatosBusqueda.Text = context.Persona.OfType<Usuario>()
                 .Where(o => o.Id == _idPersona
                     && o.FechaBaja == null).FirstOrDefault().GetInformacionGral().ToString();

            }
            //BUSCO POR MOVIL
            else if (rbMovil.Checked)
            {
                txtDatosBusqueda.Text = context.Persona.OfType<Movil>()
                    .Where(o => o.Id == _idPersona
                        && o.FechaBaja == null).FirstOrDefault().GetInformacionGral().ToString();
            }

            context.Dispose();

            if (idPersona != 0)
            {
                gbPedido.Enabled = true;
                txtConcepto.Focus();

            }
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!bgwImprimirComanda.IsBusy)
                {
                    using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                    {
                        context.ContextOptions.LazyLoadingEnabled = true;
                        Retiro retiro = new Retiro();
                        retiro.Pedido = GetPedidoRetiro(context);
                        retiro.Concepto = txtConcepto.Text;
                        retiro.Fecha = DateTime.Now;
                        retiro.Retira = context.Persona.Where(o => o.Id == idPersona).FirstOrDefault();
                        retiro.Autoriza = context.Persona.OfType<Usuario>().Where(o => o.Id == idUsuario).FirstOrDefault();
                        context.Retiro.AddObject(retiro);
                        context.SaveChanges();
                        context.Dispose();
                        RestardeStock(retiro.Pedido.Id);
                        if (MessageBox.Show("Desea imprimir el comprobante de retiro?", "Retiro", MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == System.Windows.Forms.DialogResult.Yes)
                        {
                            ImprimirComanda(retiro.Pedido.Id);
                        }

                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorBiz.SaveError(ex, this.Name, Global.Usuario);
            }
        }

        private Pedido GetPedidoRetiro(entidadesVenetoDigital context)
        {
            context.ContextOptions.LazyLoadingEnabled = true;
            DateTime ahora = DateTime.Now;
            Pedido p = new Pedido();
            p.Adelanto = PedidoRemito.Adelanto;
            p.DeshabilitarAdvertencia = PedidoRemito.DeshabilitarAdvertencia;
            p.FechaCargaPedido = ahora;
            p.FechaHoraAviso = PedidoRemito.FechaHoraAviso;
            p.FechaMantenerPrecio = PedidoRemito.FechaMantenerPrecio;
            p.FormaDePago = context.FormaDePago.Where(o => o.Nombre == FormaDePago.Retiro).SingleOrDefault();
            p.Imprimir = PedidoRemito.Imprimir;
            p.Obsevaciones = PedidoRemito.Observacion;
            p.Pagado = PedidoRemito.Pagado;
            p.PedidoTipo = context.PedidoTipo.Where(o => o.Nombre == PedidoTipo.Retiro).SingleOrDefault();
            p.PrecioModificado = PedidoRemito.PrecioModificado;
            p.PrecioTotal = PedidoRemito.PrecioTotal;
            p.Usuario = context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).SingleOrDefault();
            p.Cliente = context.Persona.OfType<Cliente>().Where(o => o.Id == PedidoRemito.ClienteId).SingleOrDefault();
            p.EstadoPedido = context.EstadoPedido.Where(o => o.Nombre == EstadoPedido.EntregadoyPagado).SingleOrDefault();
            p.FechaEntrega = ahora;
            p.Rechazo = context.Rechazos.Where(o => o.Nombre == Rechazo.Entregado).SingleOrDefault();
            p.Sistema = context.PedidoSistema.Where(o => o.Id == PedidoSistema.Local).FirstOrDefault();


            foreach (DatosItem item in PedidoRemito.DatosItem)
            {
                if (item.IsPromo)
                {
                    PedidoPromocion pedidoPromo = new PedidoPromocion();
                    pedidoPromo.Promocion = context.Promocion.Where(o => o.Id == item.IdPromo).SingleOrDefault();
                    pedidoPromo.Precio = item.PrecioPromo;
                    foreach (PedidoPromoProducto prodPromo in item.PromoProducto)
                    {
                        PedidoPromocionProducto promoprod = new PedidoPromocionProducto();
                        promoprod.Producto = context.Producto.Where(o => o.Id == prodPromo.IdProducto).SingleOrDefault();
                        foreach (PedidoPromoGustoTemp itemGusto in prodPromo.PromoGusto)
                        {
                            PedidoPromoGusto gustoPromo = new PedidoPromoGusto();
                            gustoPromo.Producto = context.Producto.Where(o => o.Id == itemGusto.IdProducto).SingleOrDefault();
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
                    newpedidoitem.Producto = context.Producto.Where(o => o.Id == item.IdProducto).SingleOrDefault();


                    if (item.DatosItemGusto != null)
                    {
                        foreach (DatosItemGusto gusto in item.DatosItemGusto)
                        {
                            PedidoItemGusto gustosave = new PedidoItemGusto();
                            gustosave.Observacion = "";
                            gustosave.Producto = context.Producto.Where(o => o.Id == gusto.IdProducto).SingleOrDefault();
                            newpedidoitem.PedidoItemGusto.Add(gustosave);
                        }
                    }
                    p.PedidoItem.Add(newpedidoitem);
                }
            }
            return p;
        }



        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Cancelar();
        }

        private void Cancelar()
        {
            this.Close();
        }

        private void bgwImprimirComanda_DoWork(object sender, DoWorkEventArgs e)
        {
            Print print = new Print();
            int idPedido = Convert.ToInt32(e.Argument);
            if (!print.PrintComanda(idPedido, TipoComanda.Tipo.Pedido).Estado)
                MessageBox.Show("Error al imprimir comanda", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ImprimirComanda(int idComanda)
        {
            bgwImprimirComanda.RunWorkerAsync(idComanda);
        }

        private void btnUsuario_Click(object sender, EventArgs e)
        {
            frmAutorizar frmlogin = new UI.frmAutorizar();
            frmlogin.Text = "Ingregar usuario y contraseña";
            Int32 idusuario;

            if (frmlogin.ShowDialog(out idusuario) != System.Windows.Forms.DialogResult.Cancel)
            {
                idUsuario = idusuario;
                Usuario usuario = personaBiz.GetUsuarioById(idusuario);
                txtAutorizaNombre.Text = usuario.GetInformacionGral().ToString();
            }


            if (idUsuario != 0)
            {
                btnGrabar.Enabled = true;
                btnGrabar.Focus();
            }

        }

        private void backgroundWorkerPedidos_DoWork(object sender, DoWorkEventArgs e)
        {
            StockBiz.RestarDelStockporProducto(Convert.ToInt32(e.Argument));
        }

        private void RestardeStock(int idPedidoGuardado)
        {
            backgroundWorkerPedidos.RunWorkerAsync(idPedidoGuardado);
        }

    }
}
