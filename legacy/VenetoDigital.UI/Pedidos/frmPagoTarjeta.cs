using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.EF;
using VenetoDigital.EF.Partial_Clasess;
using VenetoDigital.CrossCutting.Security;

namespace VenetoDigital.UI.Pedidos
{
    public partial class frmPagoTarjeta : Form
    {
        Int32 idCliente;
        DatosPedido pedido;
        Crypto crypto;

        public frmPagoTarjeta(DatosPedido pPedido)
        {
            crypto = new Crypto();
            pedido = pPedido;
            InitializeComponent();
        }

        private void frmPagoTarjeta_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    pedido.PedidoTarjetaDeCredito = null;
                    pedido.FormaDePago = FormaDePago.Efectivo;
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    this.Close();
                    break;

                case Keys.F1:
                    if (pedido.ClienteId > 0)
                        AgregarTarjeta();
                    break;

                case Keys.F3:
                    if (Global.UsuarioConPermisosTarjeta)
                        ModificarTarjeta();
                    break;

                case Keys.F4:
                    BuscarTarjetas();
                    break;
            }
        }

        private void BuscarTarjetas()
        {
            Int32 idClienteBuscar;
            Clientes.frmBuscarCliente frmbuscarclient = new Clientes.frmBuscarCliente();
            DialogResult result = frmbuscarclient.ShowDialog(out idClienteBuscar);

            if (result == System.Windows.Forms.DialogResult.OK)
            {
                idCliente = idClienteBuscar;
                Listar();
            }
        }

        private void ModificarTarjeta()
        {
            if (dtgListado.Rows.Count > 0 && dtgListado.SelectedRows.Count > 0)
            {
                entidadesVenetoDigital context = new entidadesVenetoDigital(Conexion.GetConexion());
                Int32 idTarjeta = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                context.TarjetaDeCredito.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                TarjetaDeCredito tc = context.TarjetaDeCredito.Include("Banco")
                    .Include("EntidadFinanciera").Where(o => o.Id == idTarjeta).FirstOrDefault();


                Clientes.frmNewTarjetas frmNewTarjeta = new Clientes.frmNewTarjetas(tc);
                if (frmNewTarjeta.ShowDialog(out tc) == System.Windows.Forms.DialogResult.OK)
                {
                    context = new entidadesVenetoDigital(Conexion.GetConexion());
                    TarjetaDeCredito tarjetaModificada = context.TarjetaDeCredito.Where(o => o.Id == idTarjeta).FirstOrDefault();
                    tarjetaModificada.Banco = context.Banco.Where(o => o.Id == tc.Banco.Id).FirstOrDefault();
                    tarjetaModificada.EntidadFinanciera = context.EntidadFinanciera.Where(o => o.Id == tc.EntidadFinanciera.Id).FirstOrDefault();
                    tarjetaModificada.CodigoSeguridad = tc.CodigoSeguridad;
                    tarjetaModificada.RegistracionAutorizada = tc.RegistracionAutorizada;
                    tarjetaModificada.Numero = tc.Numero;
                    tarjetaModificada.UltimaActualizacion = DateTime.Now;
                    tarjetaModificada.VencimientoDesde = tc.VencimientoDesde;
                    tarjetaModificada.VencimientoHasta = tc.VencimientoHasta;
                    tarjetaModificada.Nota = tc.Nota;
                    context.SaveChanges();
                    Listar();
                }

                context.Dispose();

            }
        }

        private void GuardarTarjetaPedido()
        {
            int count = 0;
            foreach (DataGridViewRow rw in dtgListado.Rows)
            {
                if (Convert.ToBoolean(rw.Cells["Seleccionar"].Value))
                    count++;
            }

            if (count == 1) //TODO: VALIDACION DEBE SELECCIONAR 1 AL MENOS
            {
                pedido.FormaDePago = FormaDePago.Tarjeta;
                if (pedido.PedidoTarjetaDeCredito == null)
                {
                    int id = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                    using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                    {
                        context.TarjetaDeCredito.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                        TarjetaDeCredito t = context.TarjetaDeCredito.Include("Banco")
                                                                     .Include("EntidadFinanciera")
                                                                     .Where(o => o.Id == id)
                                                                     .Single();

                        PedidoTarjetaDeCredito tarjeta = new PedidoTarjetaDeCredito();
                        tarjeta.Numero = t.Numero;
                        tarjeta.Banco = t.Banco.Nombre;
                        tarjeta.Pagos = Convert.ToInt16(nuPagos.Value);
                        tarjeta.Vencimiento = t.VencimientoHasta;
                        tarjeta.EntidadFinanciera = t.EntidadFinanciera.Nombre;
                        tarjeta.CodigoSeguridad = t.CodigoSeguridad;
                        pedido.PedidoTarjetaDeCredito = tarjeta;
                    }
                }

                if (Convert.ToDateTime(dtgListado.SelectedRows[0].Cells["FechaVencimiento"].Value) <= DateTime.Now)
                {
                    MessageBox.Show("Revisar fecha vencimiento", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                    this.Close();
                }
            }
            else if (count > 1)
                MessageBox.Show("Debe seleccionar solo 1 Tarjeta", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Debe seleccionar al menos 1 Tarjeta", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void frmPagoTarjeta_Load(object sender, EventArgs e)
        {
           
            idCliente = pedido.ClienteId;

            Listar();

            //USUARIOS DE BAJO PERFIL NO PUEDEN VER/EDITAR TARJETAS DE CREDITO
            lblMostarF3.Visible = Global.UsuarioConPermisosTarjeta;

            if (pedido.PedidoTarjetaDeCredito != null)
            {
                MessageBox.Show("Debe seleccionar la tarjeta nuevamente");
                pedido.PedidoTarjetaDeCredito = null;
                //SeleccionarTarjeta(pedido.PedidoTarjetaDeCredito);
            }

            nuPagos.Minimum = 1;
            nuPagos.Maximum = 12;
        }

        private void Listar()
        {
            using (entidadesVenetoDigital context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.TarjetaDeCredito.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                context.ContextOptions.LazyLoadingEnabled = true;

                var tarjetas = from t in context.TarjetaDeCredito.Where(o => o.Cliente.Id == idCliente).ToList()
                               select new
                               {
                                   Id = t.Id,
                                   Tarjeta = t.Banco != null ? t.Banco.Nombre + " - " + t.EntidadFinanciera : "",
                                   Numero = Global.UsuarioConPermisosTarjeta ? crypto.Decrypt(t.Numero) : t.NumeroOfuscado,
                                   Codigo = Global.UsuarioConPermisosTarjeta ? crypto.Decrypt(t.CodigoSeguridad) : t.CodigoSeguridadOfuscado,
                                   FechaVencimiento = t.VencimientoHasta.ToShortDateString(),
                                   Nota = t.Nota
                               };
                dtgListado.DataSource = tarjetas.ToList();
                context.Dispose();
            }
        }

        public DialogResult ShowDialog(out DatosPedido result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = pedido;
            return dialogResult;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            GuardarTarjetaPedido();
        }

        private void AgregarTarjeta()
        {
            TarjetaDeCredito t = new TarjetaDeCredito();
            Clientes.frmNewTarjetas frmNewTarj = new Clientes.frmNewTarjetas();
            DialogResult result = frmNewTarj.ShowDialog(out t);
            if (result == System.Windows.Forms.DialogResult.OK)
            {

                if (MessageBox.Show("Registracion Autorizada", "Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == System.Windows.Forms.DialogResult.Yes)
                {
                    t.RegistracionAutorizada = true;
                }
                else
                {
                    t.RegistracionAutorizada = false;
                }

                entidadesVenetoDigital context = new entidadesVenetoDigital(Conexion.GetConexion());

                //TODO AGREGAR LA TARJETA
                TarjetaDeCredito adtarj = new TarjetaDeCredito();
                adtarj.Banco = context.Banco.Where(o => o.Id == t.Banco.Id).SingleOrDefault();
                adtarj.CodigoSeguridad = t.CodigoSeguridad;
                adtarj.EntidadFinanciera = context.EntidadFinanciera.Where(o => o.Id == t.EntidadFinanciera.Id).SingleOrDefault();
                adtarj.Nota = t.Nota;
                adtarj.Numero = t.Numero;
                adtarj.RegistracionAutorizada = t.RegistracionAutorizada;
                adtarj.UltimaActualizacion = DateTime.Now;
                adtarj.VencimientoDesde = t.VencimientoDesde;
                adtarj.VencimientoHasta = t.VencimientoHasta;

                Cliente Cliente = context.Persona.OfType<Cliente>().Where(o => o.Id == idCliente && o.FechaBaja == null).FirstOrDefault();
                Cliente.TarjetaDeCredito.Add(adtarj);
                context.SaveChanges();
                context.Dispose();
            }

            Listar();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            pedido.PedidoTarjetaDeCredito = null;
            pedido.FormaDePago = FormaDePago.Efectivo;
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private void dtgListado_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Delete:
                    if (dtgListado.Rows.Count > 0 && dtgListado.SelectedRows.Count > 0)
                    {
                        if (MessageBox.Show("Borrar la Tarjeta de Crédito?", "Delivery", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == System.Windows.Forms.DialogResult.OK)
                        {
                            entidadesVenetoDigital DelContext = new entidadesVenetoDigital(Conexion.GetConexion());
                            Int32 idTarjetaSeleccionada = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                            DelContext.TarjetaDeCredito.DeleteObject(DelContext.TarjetaDeCredito.Where(o => o.Id == idTarjetaSeleccionada).FirstOrDefault());
                            DelContext.SaveChanges();
                            DelContext.Dispose();
                        }
                    }
                    Listar();
                    break;
            }
        }
    }
}
