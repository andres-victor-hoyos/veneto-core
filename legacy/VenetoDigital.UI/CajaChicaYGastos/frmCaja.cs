using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;
using VenetoDigital.UI.Fiscal;
using VenetoDigital.UI.ImpresionComandas;



namespace VenetoDigital.UI.CajaChicaYGastos
{
    public partial class frmCaja : Form
    {
        private Caja currentCaja;
        private readonly CultureInfo us = CultureInfo.GetCultureInfo("en-US");
        private readonly PedidoBiz pedidoBiz;
        private readonly IPrint print;

        public frmCaja()
        {
            pedidoBiz = new PedidoBiz();
            InitializeComponent();
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");
            currentCaja = CajaBiz.GetCurrentCaja();
            ActualizarDatos();
            print = new Print();
        }

        private void ActualizarDatos()
        {
            currentCaja = CajaBiz.GetCurrentCaja();
            lblMontoInicial.Text = string.Format(us, "{0:C}", currentCaja.MontoInicial);
            lblFechaApertura.Text = currentCaja.FechaApertura.ToString();

            var Egres = from v in CajaBiz.GetEgresos()
                        select new
                        {
                            _IdEgreso = v.Id,
                            _FechaEgreso = v.Fecha,
                            _NotaEgreso = v.Nota,
                            _ImporteEgreso = v.Importe,
                            _TipoEgreso = v.TipoEgreso.Nombre
                        };

            dgGastos.DataSource = Egres.ToList();

            var Ingres = from v in CajaBiz.GetIngresos()
                         select new
                         {
                             _IdIngreso = v.Id,
                             _FechaIngreso = v.Fecha,
                             _ImporteIngreso = v.Importe,
                             _NotaIngreso = v.Nota,
                             _TipoIngreso = v.TipoIngreso.Nombre
                         };

            dgIngresos.DataSource = Ingres.ToList();
        }

        private void btnNuevoGasto_Click(object sender, EventArgs e)
        {
            frmNuevoEgreso nuevoGastoPopup = new frmNuevoEgreso();
            if (nuevoGastoPopup.ShowDialog() == DialogResult.OK)
            {
                ActualizarDatos();
            }
        }

        private void btnEliminarGasto_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Esta seguro que desea eliminar el gasto seleccionado?", "Atención", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                CajaBiz.ElminarEgreso(int.Parse(dgGastos.SelectedRows[0].Cells["_IdEgreso"].Value.ToString()));
                ActualizarDatos();
            }
        }

        private void btnEliminarIngreso_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Esta seguro que desea eliminar el ingreso seleccionado?", "Atención", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                CajaBiz.ElminarIngreso(int.Parse(dgIngresos.SelectedRows[0].Cells["_IdIngreso"].Value.ToString()));
                ActualizarDatos();
            }
        }

        private void btnNuevoIngreso_Click(object sender, EventArgs e)
        {
            frmNuevoIngreso nuevoIngresoPopup = new frmNuevoIngreso();
            if (nuevoIngresoPopup.ShowDialog() == DialogResult.OK)
            {
                ActualizarDatos();
            }
        }

        private void cierreXToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            frmCierreCaja cierre = new frmCierreCaja();
            if (cierre.ShowDialog(out decimal total, out decimal apertura, out decimal efectivo, out decimal egresos, out decimal ingresos, out decimal tarjetas, out decimal mercadoPago) == DialogResult.OK)
            {
                frmAutorizar autorizar = new frmAutorizar();
                if (autorizar.ShowDialog(out _) == DialogResult.OK)
                {

                    try
                    {
                        Context fiscalContext = null;
                        ReturnEntity rt = null;


                        fiscalContext = new Context(print);
                        fiscalContext.SetStrategy((TipoFacturacion)FiscalInfo.Default.TipoFacturacion);
                        rt = fiscalContext.CierreX();


                        if (rt.Cierrre_X)
                        {
                            if (!fiscalContext.ImpresionNoFiscalTotales(total, apertura, efectivo, tarjetas, egresos, ingresos, mercadoPago).Imprimio_OK)
                            {
                                _ = MessageBox.Show("Error al imprimir reporte de cierre X: " + rt.MensajeError, "Delivery");
                                ErrorBiz.SaveError(new Exception(rt.MensajeError), Name + " linea 131", Global.Usuario);
                            }

                            ActualizarDatos();
                        }
                        else
                        {
                            ErrorBiz.SaveError(new Exception(rt.MensajeError), Name + " - linea 140 cierre x", Global.Usuario);
                            _ = MessageBox.Show("Error al imprimir: " + rt.MensajeError, "Delivery");
                        }


                    }
                    catch (Exception ex)
                    {
                        ErrorBiz.SaveError(ex, Name + " - linea 146 cierre x", Global.Usuario);
                        _ = MessageBox.Show("Error al imprimir: " + ex.Message, "Veneto");
                        return;
                    }

                }
            }

            Cursor.Current = Cursors.Default;
        }

        private void cierreZJornadaFiscalToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Desea realizar el cierre Z ?", "Cierres", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Cursor.Current = Cursors.WaitCursor;

                decimal egresos = 0; decimal ingresos = 0; decimal efectivo = 0; decimal tarjetas = 0; decimal total = 0; decimal apertura = 0; decimal mercadopago = 0;

                try
                {

                    Context fiscalContext = new Context(print);
                    fiscalContext.SetStrategy((TipoFacturacion)FiscalInfo.Default.TipoFacturacion);
                    List<Venta> ventasfiscales = CajaBiz.GetVentasFiscales();
                    decimal totalVentasFiscales = ventasfiscales.Sum(i => (decimal?)i.Importe) ?? 0;

                    ReturnEntity rt = fiscalContext.CierreZ(totalVentasFiscales.ToString());

                    if (rt.Cierrre_Z)
                    {
                        int cierreNro = CajaBiz.CierreZ(Global.Usuario, totalVentasFiscales, rt.TotalCierre);
                        _ = fiscalContext.ImpresionNoFiscalTotalZ(totalVentasFiscales);


                        apertura = CajaBiz.GetMontoInicial();

                        //EFECTIVO
                        efectivo = ventasfiscales.Where(i => i.FormaDePago.Nombre == FormaDePago.Efectivo).Sum(i => (decimal?)i.Importe) ?? 0;


                        //TC
                        tarjetas = ventasfiscales.Where(o => o.FormaDePago.Nombre == FormaDePago.Tarjeta).Sum(x => x.Importe);

                        // MERCADOPAGO
                        mercadopago = ventasfiscales.Where(o => o.FormaDePago.Nombre == FormaDePago.MercadoPago).Sum(x => x.Importe);


                        //GET DE LOS DATOS ANTES DE CERRAR LA CAJA
                        egresos = CajaBiz.GetEgresos().Sum(i => (decimal?)i.Importe) ?? 0;
                        ingresos = CajaBiz.GetIngresos().Sum(i => (decimal?)i.Importe) ?? 0;


                        total = ventasfiscales.Sum(i => i.Importe) + apertura + ingresos + egresos;


                        //mostrar un dialog con el detalle de las ventas
                        string[] sb = new string[10];
                        int leftColumnWidth = 15;
                        sb[0] = "Apertura:          " + apertura.ToString("C0", CultureInfo.GetCultureInfo("es-AR")).PadLeft(leftColumnWidth);
                        sb[1] = "Ingresos:          " + ingresos.ToString("C0", CultureInfo.GetCultureInfo("es-AR")).PadLeft(leftColumnWidth);
                        sb[2] = "Egresos:           " + egresos.ToString("C0", CultureInfo.GetCultureInfo("es-AR")).PadLeft(leftColumnWidth);
                        sb[3] = new string('-', sb[2].Length);
                        sb[4] = "Efectivo:          " + efectivo.ToString("C0", CultureInfo.GetCultureInfo("es-AR")).PadLeft(leftColumnWidth);
                        sb[5] = "Tarjeta:           " + tarjetas.ToString("C0", CultureInfo.GetCultureInfo("es-AR")).PadLeft(leftColumnWidth);
                        sb[6] = "Mercado Pago:      " + mercadopago.ToString("C0", CultureInfo.GetCultureInfo("es-AR")).PadLeft(leftColumnWidth);

                        sb[7] = "";
                        sb[8] = new string('-', sb[2].Length);
                        sb[9] = "Total:             " + total.ToString("C0", CultureInfo.GetCultureInfo("es-AR")).PadLeft(leftColumnWidth);

                        frmMsgForm frmMsgForm = new frmMsgForm(sb);
                        _ = frmMsgForm.ShowDialog();


                        CajaBiz.CloseAddCaja();
                        currentCaja = CajaBiz.GetCurrentCaja();
                        ActualizarDatos();

                    }
                    else
                    {
                        ErrorBiz.SaveError(new Exception(rt.MensajeError), Name + " - linea 210 cierre z", Global.Usuario);
                        _ = MessageBox.Show("Error al imprimir: " + rt.MensajeError, "Delivery");
                        return;
                    }




                }
                catch (Exception ex)
                {
                    ErrorBiz.SaveError(ex, Name + " - linea 218 cierre z", Global.Usuario);
                    _ = MessageBox.Show("Error al imprimir: " + ex.Message, "Veneto");
                    return;
                }

            }

            Cursor.Current = Cursors.Default;
        }

        private void cambiarMontoInicialToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Desea Modificar el importe Inicial?\rRecuerde que esto afecta el balance general.", "Caja",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                frmCambiarMontoInicial nuevaCaja = new frmCambiarMontoInicial
                {
                    Text = "Monto Inicial"
                };
                _ = nuevaCaja.ShowDialog(out decimal ImporteInicial);
                CajaBiz.ModificarImporteInicial(ImporteInicial);
                currentCaja = CajaBiz.GetCurrentCaja();
                ActualizarDatos();
            }
        }
    }
}

