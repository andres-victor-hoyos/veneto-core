using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Informes
{
    public partial class frmPagosOnline : Form
    {
        PedidoBiz pedidoBiz;
        public frmPagosOnline()
        {
            InitializeComponent();
            pedidoBiz = new PedidoBiz();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Listar();
        }

        private void Listar()
        {
            var pedidos = from b in pedidoBiz.GetAllPagosOnline(dtpFechaDesde.Value, dtpFechaHasta.Value)
                          select new
                          {                              
                              Cliente = b.Cliente.GetInformacionGral(),
                              Total = b.PrecioTotal.ToString("C2"),
                              Fecha = b.FechaCargaPedido.ToShortDateString(),
                              Sistema = b.Sistema.Nombre,
                              Vaucher = b.PagoPedido.Any(o => o.FormaDePago.Nombre == FormaDePago.Vaucher) ? b.PagoPedido.Where(o => o.FormaDePago.Nombre == FormaDePago.Vaucher).SingleOrDefault().Monto.ToString("C2") : "",
                              Pago_Online = b.PagoPedido.Any(o => o.FormaDePago.Nombre == FormaDePago.PagoOnline) ? b.PagoPedido.Where(o => o.FormaDePago.Nombre == FormaDePago.PagoOnline).SingleOrDefault().Monto.ToString("C2") : "",
                              Efectivo = b.PagoPedido.Any(o => o.FormaDePago.Nombre == FormaDePago.Efectivo) ? b.PagoPedido.Where(o => o.FormaDePago.Nombre == FormaDePago.Efectivo).SingleOrDefault().Monto.ToString("C2") : ""
                          }
                          ;

            

            dtgPedidos.DataSource = pedidos.ToList();
        }

        private void botonBarraImprimir_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            DataTable tablaImpresion = new DataTable();
            tablaImpresion.Columns.Add(new DataColumn("Cliente", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Total", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Fecha", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Sistema", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Vaucher", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Pago_Online", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Efectivo", Type.GetType("System.String")));


            foreach (DataGridViewRow rw in dtgPedidos.Rows)
            {
                DataRow dr = tablaImpresion.NewRow();
                dr["Cliente"] = rw.Cells["Cliente"].Value.ToString();
                dr["Total"] = rw.Cells["Total"].Value.ToString();
                dr["Fecha"] = rw.Cells["Fecha"].Value.ToString();              
                dr["Sistema"] = rw.Cells["Sistema"].Value.ToString();
                dr["Vaucher"] = rw.Cells["Vaucher"].Value.ToString();
                dr["Pago_Online"] = rw.Cells["Pago_Online"].Value.ToString();
                dr["Efectivo"] = rw.Cells["Efectivo"].Value.ToString();

                tablaImpresion.Rows.Add(dr);
            }


            Reportes.Reportes.ExportarDatatable(tablaImpresion, "Pedidos Online");

            Cursor.Current = Cursors.Default;
        }

        private void frmInformeBonos_Load(object sender, EventArgs e)
        {
            dtgPedidos.AutoGenerateColumns = true;
            dtpFechaDesde.Value = DateTime.Now.AddMonths(-1);
        }
    }
}
