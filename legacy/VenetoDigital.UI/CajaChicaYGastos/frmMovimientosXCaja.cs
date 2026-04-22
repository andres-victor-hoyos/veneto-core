using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;

namespace VenetoDigital.UI.CajaChicaYGastos
{
    public partial class frmMovimientosXCaja : Form
    {

        Caja caja;
        List<Egreso> egresosList;
        List<Ingreso> ingresosList;
        List<MovimientoCajaMovil> movilesList;
        List<Venta> ventasList;
        string montoFinal;

        DataTable tablaImpresion;

        public frmMovimientosXCaja(int cajaId)
        {
            InitializeComponent();

            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");

            tablaImpresion = new DataTable();
            tablaImpresion.Columns.Add(new DataColumn("Fecha", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Importe", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Concepto", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("TipoIngreso", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("TipoEgreso", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Nota", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("FormaDePago", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Apellido", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("FechaApertura", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("FechaCierre", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("MontoInicial", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("MontoFinal", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("TotalIngresos", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("TotalEgresos", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("TotalMoviles", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("TotalVentasCaja", Type.GetType("System.String")));


            caja = CajaBiz.GetCaja(cajaId);

            montoFinal = CajaBiz.GetMontoFinalCaja(cajaId).ToString();

            ingresosList = new List<Ingreso>();
            egresosList = new List<Egreso>();
            movilesList = new List<MovimientoCajaMovil>();
            ventasList = new List<Venta>();

            CargarDatosCaja(cajaId);
        }

        private void CargarDatosCaja(int cajaId)
        {
            lblFechaApertura.Text = caja.FechaApertura.ToString();
            lblFechaCierre.Text = caja.FechaCierre.ToString();

            lblMontoInicial.Text = caja.MontoInicial.ToString();
            lblMontoFinal.Text = montoFinal;

            egresosList = CajaBiz.GetEgresosXCaja(cajaId);
            var egresos = from v in egresosList
                          select new
                          {
                              _IdEgreso = v.Id,
                              _FechaEgreso = v.Fecha,
                              _NotaEgreso = v.Nota,
                              _ImporteEgreso = v.Importe,
                              _TipoEgreso = v.TipoEgreso.Nombre
                          };

            ingresosList = CajaBiz.GetIngresosXCaja(cajaId);
            var ingresos = from v in ingresosList
                           select new
                           {
                               _IdIngreso = v.Id,
                               _FechaIngreso = v.Fecha,
                               _ImporteIngreso = v.Importe,
                               _NotaIngreso = v.Nota,
                               _TipoIngreso = v.TipoIngreso.Nombre
                           };

            movilesList = CajaBiz.GetTotalMovimientosMoviles(cajaId);
            var moviles = from v in movilesList
                          select new
                          {
                              _IdMovil = v.Id,
                              _FechaMovil = v.Fecha,
                              _ImporteMovil = v.Importe,
                              _ConceptoMovil = v.Concepto,
                              _FormaDePagoMovil = (v.FormaDePago != null) ? v.FormaDePago.Nombre : "",
                              _ApellidoMovil = v.Movil.Apellido
                          };

            ventasList = CajaBiz.GetVentas(cajaId);
            var ventas = from v in ventasList
                         select new
                         {
                             _IdVenta = v.Id,
                             _FechaVenta = v.Fecha,
                             _ImporteVenta = v.Importe,
                             _FormaDePagoVenta = (v.FormaDePago != null) ? v.FormaDePago.Nombre : ""
                         };

            dtgGastos.DataSource = egresos.ToList();
            dtgIngresos.DataSource = ingresos.ToList();
            dtgMoviles.DataSource = moviles.ToList();
            dtgVentas.DataSource = ventas.ToList();
        }

        private void btnImprimirIngresos_Click(object sender, EventArgs e)
        {
            DateTime fechaApertura = caja.FechaApertura;
            DateTime? fechaCierre = caja.FechaCierre;

            string montoInicial = caja.MontoInicial.ToString();

            tablaImpresion.Clear();

            decimal totalIngresos = 0;
            Cursor.Current = Cursors.WaitCursor;
            foreach (Ingreso item in ingresosList)
            {
                totalIngresos += item.Importe;

                DataRow dr = tablaImpresion.NewRow();
                dr["Fecha"] = item.Fecha;
                dr["Importe"] = String.Format("$ {0}", item.Importe);
                dr["Nota"] = item.Nota;
                dr["TipoIngreso"] = item.TipoIngreso.Nombre;
                dr["FechaApertura"] = fechaApertura;
                dr["FechaCierre"] = fechaCierre;
                dr["MontoInicial"] = String.Format("$ {0}", montoInicial);
                dr["MontoFinal"] = String.Format("$ {0}", montoFinal);
                dr["TotalIngresos"] = String.Format("$ {0}", totalIngresos);
                tablaImpresion.Rows.Add(dr);
            }
            Reportes.Reportes.ExportarDatatable(tablaImpresion, "Ingresos");
            Cursor.Current = Cursors.Default;
        }

        private void btnImprimirMoviles_Click(object sender, EventArgs e)
        {
            DateTime fechaApertura = caja.FechaApertura;
            DateTime? fechaCierre = caja.FechaCierre;

            string montoInicial = caja.MontoInicial.ToString();

            tablaImpresion.Clear();

            decimal totalMoviles = 0;
            Cursor.Current = Cursors.WaitCursor;
            foreach (MovimientoCajaMovil item in movilesList)
            {
                totalMoviles += item.Importe;

                DataRow dr = tablaImpresion.NewRow();
                dr["Fecha"] = item.Fecha;
                dr["Importe"] = String.Format("$ {0}", item.Importe);
                dr["Concepto"] = item.Concepto;
                dr["FormaDePago"] = (item.FormaDePago != null) ? item.FormaDePago.Nombre : "";
                dr["Apellido"] = (item.Movil != null) ? item.Movil.Apellido : "";
                dr["FechaApertura"] = fechaApertura;
                dr["FechaCierre"] = fechaCierre;
                dr["MontoInicial"] = String.Format("$ {0}", montoInicial);
                dr["MontoFinal"] = String.Format("$ {0}", montoFinal);
                dr["TotalMoviles"] = String.Format("$ {0}", totalMoviles);
                tablaImpresion.Rows.Add(dr);
            }

            Reportes.Reportes.ExportarDatatable(tablaImpresion, "Moviles");

            Cursor.Current = Cursors.Default;
        }

        private void btnImprimirVentas_Click(object sender, EventArgs e)
        {
            DateTime fechaApertura = caja.FechaApertura;
            DateTime? fechaCierre = caja.FechaCierre;

            string montoInicial = caja.MontoInicial.ToString();

            tablaImpresion.Clear();

            decimal totalVentas = 0;
            Cursor.Current = Cursors.WaitCursor;
            foreach (Venta item in ventasList)
            {
                totalVentas += item.Importe;

                DataRow dr = tablaImpresion.NewRow();
                dr["Fecha"] = item.Fecha;
                dr["Importe"] = String.Format("$ {0}", item.Importe);
                dr["FormaDePago"] = (item.FormaDePago != null) ? item.FormaDePago.Nombre : "";
                dr["FechaApertura"] = fechaApertura;
                dr["FechaCierre"] = fechaCierre;
                dr["MontoInicial"] = String.Format("$ {0}", montoInicial);
                dr["MontoFinal"] = String.Format("$ {0}", montoFinal);
                dr["TotalVentasCaja"] = String.Format("$ {0}", totalVentas);
                tablaImpresion.Rows.Add(dr);
            }
            Reportes.Reportes.ExportarDatatable(tablaImpresion, "Ventas");
            Cursor.Current = Cursors.Default;
        }

        private void btnImprimirGastos_Click(object sender, EventArgs e)
        {
            DateTime fechaApertura = caja.FechaApertura;
            DateTime? fechaCierre = caja.FechaCierre;

            string montoInicial = caja.MontoInicial.ToString();

            tablaImpresion.Clear();

            decimal totalGastos = 0;
            Cursor.Current = Cursors.WaitCursor;
            foreach (Egreso item in egresosList)
            {
                totalGastos += item.Importe;

                DataRow dr = tablaImpresion.NewRow();
                dr["Fecha"] = item.Fecha;
                dr["Importe"] = String.Format("$ {0}", item.Importe);
                dr["Nota"] = item.Nota;
                dr["TipoEgreso"] = item.TipoEgreso.Nombre;
                dr["FechaApertura"] = fechaApertura;
                dr["FechaCierre"] = fechaCierre;
                dr["MontoInicial"] = String.Format("$ {0}", montoInicial);
                dr["MontoFinal"] = String.Format("$ {0}", montoFinal);
                dr["TotalEgresos"] = String.Format("$ {0}", totalGastos);
                tablaImpresion.Rows.Add(dr);
            }
            Reportes.Reportes.ExportarDatatable(tablaImpresion, "Gastos");
            Cursor.Current = Cursors.Default;
        }
    }
}
