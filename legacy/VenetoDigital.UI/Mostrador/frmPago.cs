using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;
using VenetoDigital.EF.Partial_Clasess;
using VenetoDigital.UI.Fiscal;
using VenetoDigital.UI.ImpresionComandas;

namespace VenetoDigital.UI.Mostrador
{
    public partial class frmPago : Form
    {
        private readonly DatosPedido pedido;
        private const string specifier = ".00";
        private decimal vuelto;
        private readonly IPrint Print;

        public frmPago(DatosPedido xpedido)
        {
            pedido = xpedido;
            InitializeComponent();
            Print = new Print();
        }

        private void frmPago_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    CerrarPago();
                    break;

                case Keys.F1:
                    if (pedido.Tipo != PedidoTipo.Delivery)
                    {
                        FormaPagoEfectivo();
                    }

                    break;

                case Keys.F2:
                    if (pedido.Tipo != PedidoTipo.Delivery)
                    {
                        FormaPagoTarjeta();
                    }

                    break;

                case Keys.F3:
                    if (pedido.Tipo != PedidoTipo.Delivery)
                    {
                        FormaPagoBono();
                    }

                    break;

                case Keys.F4:
                    if (pedido.Tipo != PedidoTipo.Delivery)
                    {
                        FormaPagoMercadoPago();
                    }

                    break;


                case Keys.Space:
                    if (btnImprimir.Enabled)
                    {
                        ImprimirPago();
                    }

                    break;

            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            CerrarPago();
        }

        private void CerrarPago()
        {
            if (!backgroundWorkerPago.IsBusy)
            {
                pedido.FormaDePago = null;
                pedido.Bono = null;
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            ImprimirPago();
        }

        private void ImprimirPago()
        {
            if (!backgroundWorkerPago.IsBusy)
            {
                Cursor.Current = Cursors.WaitCursor;

                if (pedido.FormaDePago == null)
                {
                    _ = MessageBox.Show("Ingresar Forma de Pago", "Mostrador", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (pedido.FormaDePago == FormaDePago.Bono && pedido.Bono == null)
                {
                    _ = MessageBox.Show("Completar los datos del bono", "Mostrador", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                decimal pago = 0;
                if (pedido.FormaDePago == FormaDePago.Efectivo && !decimal.TryParse(txtPago.Text, out pago))
                {
                    _ = MessageBox.Show("Ingrese un monto Válido", "Mostrador", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                decimal sumaPagos = pago;

                if (pedido.FormaDePago == FormaDePago.Bono)
                {
                    _ = decimal.TryParse(txtPago.Text, out decimal cash);
                    //BONO:
                    _ = decimal.TryParse(txtOtrosPagos.Text, out decimal otroPago);
                    if (otroPago + cash < pedido.PrecioTotal)
                    {
                        if (MessageBox.Show("El importe total de los pagos es menor al total de la venta.", "Mostrador",
                            MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.Cancel)
                        {
                            return;
                        }
                    }

                    sumaPagos = otroPago + cash;
                }

                if (pedido.FormaDePago == FormaDePago.Tarjeta || pedido.FormaDePago == FormaDePago.MercadoPago)
                {
                    _ = decimal.TryParse(txtOtrosPagos.Text, out decimal otroPago);

                    _ = decimal.TryParse(txtPago.Text, out decimal cash);

                    if (cash + otroPago < pedido.PrecioTotal)
                    {
                        if (MessageBox.Show("El importe total de los pagos es menor al total de la venta.", "Mostrador",
                            MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.Cancel)
                        {
                            return;
                        }
                    }

                    if (otroPago < pedido.PrecioTotal)
                    {
                        pedido.DiferenciaEfectivoConOtrosPagos = pedido.PrecioTotal - otroPago;
                    }

                    sumaPagos = cash + otroPago;
                }

                string mensaje = FiscalInfo.Default.TipoFacturacion == (short)TipoFacturacion.Papel ? "Imprime el tique fiscal?" : "Genera el CAE fiscal?";
                if (MessageBox.Show(mensaje, "TIQUE", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Cursor.Current = Cursors.WaitCursor;
                    pedido.SumadePagos = sumaPagos.ToString(specifier);
                    pnlWait.Visible = true;
                    backgroundWorkerPago.RunWorkerAsync();

                }
            }
            else
            {
                _ = MessageBox.Show("Imprimiendo Ticket, espere...", "Veneto Pronto", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public DialogResult ShowDialog(out DatosPedido result)
        {
            DialogResult dialogResult = ShowDialog();
            result = pedido;
            return dialogResult;
        }

        private void frmPago_Load(object sender, EventArgs e)
        {
            MostrarTotal();
            lblFormadePago.Text = pedido.FormaDePago;
            if (pedido.Tipo == PedidoTipo.Delivery)
            {
                CargarFormasPagoDelivery();
            }
        }

        private void CargarFormasPagoDelivery()
        {
            if (!backgroundWorkerPago.IsBusy)
            {

                gbFormasPago.Enabled = false;

                switch (pedido.FormaDePago)
                {
                    case FormaDePago.Tarjeta:
                        lblFormadePago.Text = FormaDePago.Tarjeta;
                        pedido.Bono = null;
                        txtPago.Text = string.Empty;
                        vuelto = 0;
                        lblOtrosPagos.Text = "Tarjeta:";
                        pnlOtrosPagos.Enabled = true;
                        pnlOtrosPagos.Visible = true;
                        MostrarVuelto();
                        txtOtrosPagos.Enabled = true;
                        _ = txtOtrosPagos.Focus();
                        txtOtrosPagos.Select();
                        break;

                    case FormaDePago.Efectivo:
                        lblFormadePago.Text = FormaDePago.Efectivo;
                        pedido.Bono = null;
                        txtPago.Text = string.Empty;
                        txtOtrosPagos.Text = string.Empty;
                        _ = txtPago.Focus();
                        pnlOtrosPagos.Visible = false;
                        txtOtrosPagos.Enabled = true;
                        vuelto = 0;
                        MostrarVuelto();
                        break;
                }

            }
        }

        private void MostrarTotal()
        {
            btnImprimir.Enabled = false;
            lblTotal.Text = pedido.PrecioTotal.ToString();
            lblVuelto.Text = "0.00";
        }

        private void txtPago_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:

                    switch (pedido.FormaDePago)
                    {
                        case FormaDePago.Efectivo:
                            if (!string.IsNullOrEmpty(txtPago.Text))
                            {
                                if (Convert.ToDecimal(txtPago.Text) >= pedido.PrecioTotal)
                                {
                                    decimal dec = Convert.ToDecimal(txtPago.Text);
                                    txtPago.Text = dec.ToString(specifier);
                                    vuelto = Convert.ToDecimal(txtPago.Text) - pedido.PrecioTotal;
                                    MostrarVuelto();
                                    HabilitarImpresion(true);
                                }
                                else
                                {
                                    MostrarTotal();
                                }
                            }
                            break;

                        case FormaDePago.Bono:

                            decimal otrosPagos;
                            _ = decimal.TryParse(txtPago.Text, out otrosPagos);
                            if ((pedido.Bono.Importe + otrosPagos) < pedido.PrecioTotal)
                            {
                                vuelto = 0;
                                _ = txtPago.Focus();
                                HabilitarImpresion(false);
                            }
                            else
                            {
                                _ = decimal.TryParse(txtPago.Text, out decimal dec);
                                txtPago.Text = dec.ToString(specifier);
                                vuelto = Convert.ToDecimal(txtPago.Text) + Convert.ToDecimal(txtOtrosPagos.Text) - pedido.PrecioTotal;
                                HabilitarImpresion(true);

                            }

                            MostrarVuelto();
                            break;

                        case FormaDePago.Tarjeta:

                            EnterEnPagosDigitalesConEfectivo();
                            break;

                        case FormaDePago.MercadoPago:

                            EnterEnPagosDigitalesConEfectivo();
                            break;
                    }
                    break;
            }
        }

        private void EnterEnPagosDigitalesConEfectivo()
        {
            _ = decimal.TryParse(txtOtrosPagos.Text, out decimal otrosPagos);

            _ = decimal.TryParse(txtPago.Text, out decimal cash);

            if ((cash + otrosPagos) < pedido.PrecioTotal)
            {
                vuelto = 0;
                _ = txtPago.Focus();
                HabilitarImpresion(false);
            }
            else
            {
                vuelto = cash + otrosPagos - pedido.PrecioTotal;
                HabilitarImpresion(true);
            }

            MostrarVuelto();
        }

        private void MostrarVuelto()
        {
            lblVuelto.Text = vuelto >= 0 ? vuelto.ToString(specifier) : "0.00";

        }

        private void HabilitarImpresion(bool enable)
        {
            btnImprimir.Enabled = enable;
            btnImprimir.BackColor = enable ? Color.Green : Color.White;
        }

        private void btnEfectivo_Click(object sender, EventArgs e)
        {
            FormaPagoEfectivo();
        }

        private void btnTarjeta_Click(object sender, EventArgs e)
        {
            FormaPagoTarjeta();
        }

        private void FormaPagoTarjeta()
        {
            if (!backgroundWorkerPago.IsBusy)
            {
                pedido.FormaDePago = FormaDePago.Tarjeta;
                lblFormadePago.Text = FormaDePago.Tarjeta;
                pedido.Bono = null;
                txtPago.Text = string.Empty;
                txtOtrosPagos.Text = string.Empty;
                vuelto = 0;
                pnlOtrosPagos.Enabled = true;
                pnlOtrosPagos.Visible = true;
                MostrarVuelto();
                lblOtrosPagos.Text = "Tarjeta:";
                txtOtrosPagos.Enabled = true;
                _ = txtOtrosPagos.Focus();
            }
        }

        private void FormaPagoMercadoPago()
        {
            if (!backgroundWorkerPago.IsBusy)
            {
                pedido.FormaDePago = FormaDePago.MercadoPago;
                lblFormadePago.Text = FormaDePago.MercadoPago;
                pedido.Bono = null;
                txtPago.Text = string.Empty;
                txtOtrosPagos.Text = string.Empty;
                vuelto = 0;
                pnlOtrosPagos.Enabled = true;
                pnlOtrosPagos.Visible = true;
                MostrarVuelto();
                lblOtrosPagos.Text = "MercadoPago:";
                txtOtrosPagos.Enabled = true;
                _ = txtOtrosPagos.Focus();
            }
        }

        private void FormaPagoEfectivo()
        {
            if (!backgroundWorkerPago.IsBusy)
            {
                pedido.FormaDePago = FormaDePago.Efectivo;
                lblFormadePago.Text = FormaDePago.Efectivo;
                pedido.Bono = null;
                txtPago.Text = string.Empty;
                _ = txtPago.Focus();
                pnlOtrosPagos.Visible = false;
                txtOtrosPagos.Enabled = true;
                vuelto = 0;
                MostrarVuelto();
            }
        }

        private void btnBonos_Click(object sender, EventArgs e)
        {
            FormaPagoBono();
        }

        private void FormaPagoBono()
        {
            if (!backgroundWorkerPago.IsBusy)
            {
                vuelto = 0;
                MostrarVuelto();
                txtPago.Text = string.Empty;
                frmBono frm = new frmBono(pedido.Bono, pedido.PrecioTotal);
                if (frm.ShowDialog(out Bono bono) == DialogResult.OK)
                {

                    if (bono.TotalModificado != pedido.PrecioTotal)
                    {
                        lblTotal.Text = bono.TotalModificado.ToString();
                        pedido.PrecioTotal = bono.TotalModificado;
                        pedido.PrecioModificado = true;
                    }

                    pedido.FormaDePago = FormaDePago.Bono;
                    lblFormadePago.Text = FormaDePago.Bono;
                    pedido.Bono = bono;
                    txtOtrosPagos.Text = bono.Importe.ToString(specifier);
                    pnlOtrosPagos.Visible = true;
                    txtOtrosPagos.Enabled = false;
                    lblOtrosPagos.Text = "Bono:";
                }
                else
                {
                    pedido.FormaDePago = FormaDePago.Efectivo;
                    lblFormadePago.Text = FormaDePago.Efectivo;
                    pedido.Bono = null;
                    pnlOtrosPagos.Visible = false;
                    txtOtrosPagos.Enabled = true;
                }

                _ = txtPago.Focus();
            }
        }

        private void txtOtrosPagos_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:

                    switch (pedido.FormaDePago)
                    {
                        case FormaDePago.Tarjeta:
                            EnterEnPagosDigitalesConEfectivo();
                            break;

                        case FormaDePago.MercadoPago:
                            EnterEnPagosDigitalesConEfectivo();
                            break;
                    }
                    break;
            }
        }

        private void backgroundWorkerPago_DoWork(object sender, DoWorkEventArgs e)
        {
            _ = new ReturnEntity();

            Context fiscalcontext = new Context(Print);
            fiscalcontext.SetStrategy((TipoFacturacion)FiscalInfo.Default.TipoFacturacion);


            ReturnEntity resultado = fiscalcontext.ImprimirFiscal(pedido);

            if (!resultado.Imprimio_OK)
            {
                ErrorBiz.SaveError(new Exception("Fiscal: Error al imprimir tkt." + resultado.MensajeError), Name, Global.Usuario);
                _ = MessageBox.Show("Error al imprimir el tiquet: " + resultado.MensajeError, "Punto de venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
            }
            else
            {
                DialogResult = DialogResult.OK;
            }

            pedido.CAE = resultado.CAE;
            pedido.NumeroComprobante = resultado.NumeroComprobante;

            e.Result = resultado;

        }

        private void backgroundWorkerPago_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            ReturnEntity r = (ReturnEntity)e.Result;

            if (pedido.FormaDePago == FormaDePago.Tarjeta)
            {
                _ = MessageBox.Show("CAE: " + r.CAE + "\n" + "Nro. Comprobante: " + r.NumeroComprobante);
            }

            Cursor.Current = Cursors.Default;
            Close();
            pnlWait.Visible = false;
        }

        private void btnMercadoPago_Click(object sender, EventArgs e)
        {
            FormaPagoMercadoPago();
        }
    }
}
