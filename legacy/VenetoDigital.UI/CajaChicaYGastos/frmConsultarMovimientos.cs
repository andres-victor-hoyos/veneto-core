using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;

namespace VenetoDigital.UI.CajaChicaYGastos
{
    public partial class frmConsultarMovimientosCaja : Form
    {
        List<Caja> cajasList;
        DataTable tablaImpresion;

        public frmConsultarMovimientosCaja()
        {
            InitializeComponent();
            cajasList = new List<Caja>();

            tablaImpresion = new DataTable();

            tablaImpresion.Columns.Add(new DataColumn("FechaApertura", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("FechaCierre", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("MontoInicial", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("MontoFinal", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Ventas", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Gastos", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Ingresos", Type.GetType("System.String")));

            //Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            //Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime fechaDesde = dtpFechaDesde.Value;
            DateTime fechaHasta = dtpFechaHasta.Value;

            cajasList = CajaBiz.GetCajasXFechas(fechaDesde, fechaHasta);

            var cajas = from v in cajasList
                        select new
                        {
                            _Idcaja = v.Id,
                            _FechaApertura = v.FechaApertura,
                            _FechaCierre = v.FechaCierre,
                            _MontonInicial = v.MontoInicial,
                            _Ingresos = CajaBiz.GetIngresosXCaja(v.Id).Sum(i => (decimal?)i.Importe) ?? 0,
                            _Gastos = CajaBiz.GetEgresosXCaja(v.Id).Sum(i => (decimal?)i.Importe) ?? 0,                            
                            _Ventas = CajaBiz.GetTotalVentas(v.Id),
                            _MontoFinal = CajaBiz.GetMontoFinalCaja(v.Id)
                        };

            dgCajas.DataSource = cajas.ToList();
        }

        private void dgCajas_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int cajaSelId = Int32.Parse(dgCajas.SelectedRows[0].Cells["IdCaja"].Value.ToString());

            frmMovimientosXCaja frmMovimientosXCaja = new frmMovimientosXCaja(cajaSelId);
            DialogResult result = frmMovimientosXCaja.ShowDialog();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            DateTime fechaDesde = dtpFechaDesde.Value;
            DateTime fechaHasta = dtpFechaHasta.Value;

            tablaImpresion.Clear();

            Cursor.Current = Cursors.WaitCursor;
            foreach (Caja item in cajasList)
            {
                DataRow dr = tablaImpresion.NewRow();
                dr["FechaApertura"] = item.FechaApertura;
                dr["FechaCierre"] = item.FechaCierre;
                dr["MontoInicial"] = String.Format("$ {0}", item.MontoInicial);
                dr["MontoFinal"] = String.Format("$ {0}", CajaBiz.GetMontoFinalCaja(item.Id));
                dr["Ventas"] = String.Format("$ {0}", CajaBiz.GetTotalVentas(item.Id));
                dr["Gastos"] = String.Format("$ {0}", CajaBiz.GetEgresosXCaja(item.Id).Sum(i => (decimal?)i.Importe) ?? 0);
                dr["Ingresos"] = String.Format("$ {0}", CajaBiz.GetIngresosXCaja(item.Id).Sum(i => (decimal?)i.Importe) ?? 0);

                tablaImpresion.Rows.Add(dr);
            }
            Reportes.Reportes.ConsultaMovimientos(tablaImpresion, fechaDesde, fechaHasta);
            Cursor.Current = Cursors.Default;
        }

        private void frmConsultarMovimientosCaja_Load(object sender, EventArgs e)
        {
            dtpFechaDesde.Value = DateTime.Now.AddDays(-3);
        }
    }
}
