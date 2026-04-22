using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Informes
{
    public partial class frmInformeBonos : Form
    {
        BonoBiz bonoBiz;
        public frmInformeBonos()
        {
            InitializeComponent();
            bonoBiz = new BonoBiz();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Listar();
        }

        private void Listar()
        {
            bool estado = cmbEstados.SelectedIndex == 1;
            int idEmisor = Convert.ToInt32(cbbEmisor.SelectedValue);
            var bonos = from b in bonoBiz.GetAllBonosByFilter(dtpFechaDesde.Value, dtpFechaHasta.Value, estado, idEmisor)
                        select new
                        {
                            Id = b.Id,
                            Apellido = b.Apellido,
                            Nombre = b.Nombre,
                            Legajo = b.Legajo,
                            Email = b.Email,
                            Cobrado = b.Cobrado ? "SI" : "NO",
                            Importe = b.Importe.ToString("C2"),
                            Fecha = b.Fecha.ToShortDateString(),
                            Emisor = b.BonoEmisor.Nombre,
                            Descuento = b.BonoEmisor.Descuento + "%"
                        };

            dtgPedidos.DataSource = bonos.OrderByDescending(o => o.Id).ToList();
        }

        private void botonBarraImprimir_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            DataTable tablaImpresion = new DataTable();
            tablaImpresion.Columns.Add(new DataColumn("Importe", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("NombreApellido", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Fecha", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Legajo", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Email", Type.GetType("System.String")));

            foreach (DataGridViewRow rw in dtgPedidos.Rows)
            {
                DataRow dr = tablaImpresion.NewRow();
                dr["Importe"] = rw.Cells["Importe"].Value.ToString();
                dr["NombreApellido"] = rw.Cells["Nombre"].Value.ToString() + " " + rw.Cells["Apellido"].Value.ToString(); ;
                dr["Fecha"] = rw.Cells["Fecha"].Value.ToString();
                dr["Legajo"] = rw.Cells["Legajo"].Value.ToString();
                dr["Email"] = rw.Cells["Email"].Value.ToString();
                tablaImpresion.Rows.Add(dr);
            }


            Reportes.Reportes.ExportarInformeBonos(tablaImpresion);

            Cursor.Current = Cursors.Default;
        }

        private void frmInformeBonos_Load(object sender, EventArgs e)
        {
            List<BonoEmisor> lista = new List<BonoEmisor>();
            BonoEmisor b = new BonoEmisor();
            b.Id = -1;
            b.Nombre = "TODOS";
            lista.Add(b);
            lista.AddRange(bonoBiz.GetEmisores());
            cbbEmisor.DataSource = lista;
            cmbEstados.SelectedIndex = 0;
            dtpFechaDesde.Value = DateTime.Now.AddMonths(-1);
        }

        private void botonBarraAceptar_Click(object sender, EventArgs e)
        {
            if (dtgPedidos.SelectedRows.Count != 0)
            {
                Int32 idpedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
                bonoBiz.CambiarEstado(true, idpedido);
                Listar();
            }
        }

        private void botonBarraCancelar_Click(object sender, EventArgs e)
        {
            if (dtgPedidos.SelectedRows.Count != 0)
            {
                Int32 idpedido = Convert.ToInt32(dtgPedidos.SelectedRows[0].Cells["Id"].Value);
                bonoBiz.CambiarEstado(false, idpedido);
                Listar();
            }

        }
    }
}
