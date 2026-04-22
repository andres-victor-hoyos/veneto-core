using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;

namespace VenetoDigital.UI.CajaChicaYGastos
{
    public partial class frmCierreCaja : Form
    {
        private decimal apertura;
        private decimal efectivo;
        private decimal tarjeta;
        private decimal egreso;
        private decimal ingresos;
        private decimal totalCierre;
        private decimal mercadopago;

        public frmCierreCaja()
        {
            InitializeComponent();
        }

        private void frmCierreCaja_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            //APERTURA
            apertura = CajaBiz.GetCurrentCaja().MontoInicial;
            lblApertura.Text = apertura.ToString("C2");


            List<Venta> ventasFiscales = CajaBiz.GetVentasFiscales();
            var ventas = from v in ventasFiscales
                         select new
                         {
                             _Id = v.Id,
                             _Importe = v.Importe,
                             _Fecha = v.Fecha,

                         };

            efectivo = ventasFiscales.Where(o => o.FormaDePago.Nombre == FormaDePago.Efectivo).Sum(x => x.Importe);
            lblEfectivo.Text = efectivo.ToString("C2");


            tarjeta = ventasFiscales.Where(o => o.FormaDePago.Nombre == FormaDePago.Tarjeta).Sum(x => x.Importe);
            lblTarjetas.Text = tarjeta.ToString("C2");


            mercadopago = ventasFiscales.Where(o => o.FormaDePago.Nombre == FormaDePago.MercadoPago).Sum(x => x.Importe);
            lblMercadoPago.Text = mercadopago.ToString("C2");

            //UNION EN GRILLA
            dgVentas.DataSource = ventas.ToList();


            //EGRESOS
            egreso = CajaBiz.GetEgresos().Sum(x => x.Importe);
            lblEgresos.Text = egreso.ToString("C2");

            //INGRESO            
            ingresos = CajaBiz.GetIngresos().Sum(x => x.Importe);
            lblIngresos.Text = ingresos.ToString("C2");

            //TOTAL
            totalCierre = ventasFiscales.Sum(x => x.Importe) + apertura + ingresos + egreso;
            lblTotal.Text = totalCierre.ToString("C2");


        }

        private void btnCerrarCaja_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Desea realizar el cierre X ?", "Cierres", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DialogResult = DialogResult.OK;
            }
        }

        private void frmCierreCaja_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    Close();
                    DialogResult = DialogResult.Cancel;
                    break;
            }
        }

        public DialogResult ShowDialog(out decimal _total, out decimal _apertura,
            out decimal _efectivo, out decimal _egresos, out decimal _ingresos, out decimal _tarjetas, out decimal _mercadoPago)
        {
            DialogResult dialogResult = ShowDialog();
            _total = totalCierre;
            _efectivo = efectivo;
            _apertura = apertura;
            _egresos = egreso;
            _ingresos = ingresos;
            _tarjetas = tarjeta;
            _mercadoPago = mercadopago;
            return dialogResult;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
            DialogResult = DialogResult.Cancel;
        }
    }
}
