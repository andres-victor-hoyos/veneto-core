using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Informes
{
    public partial class frmEstadisticas : Form
    {
        PedidoBiz pedidoBiz;
        List<string> diasDesemana;
        SistemasReceptoresBiz sistemasReceptoresBiz;
        public frmEstadisticas()
        {
            InitializeComponent();
            pedidoBiz = new PedidoBiz();
            diasDesemana = new List<string>();
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            DataTable tablaReporte = new DataTable();
            tablaReporte.Columns.Add(new DataColumn("Periodo", Type.GetType("System.String")));
            tablaReporte.Columns.Add(new DataColumn("CantidadDelivery", Type.GetType("System.Int32")));
            tablaReporte.Columns.Add(new DataColumn("CantidadMostrador", Type.GetType("System.Int32")));
            tablaReporte.Columns.Add(new DataColumn("CantidadRetiro", Type.GetType("System.Int32")));
            tablaReporte.Columns.Add(new DataColumn("CantidadTotal", Type.GetType("System.Int32")));

            if (rbMensual.Checked)
            {
                foreach (PedidoInforme p in pedidoBiz.GetInformePedidosByMoth(dtpFechaDesde.Value, dtpFechaHasta.Value))
                {
                    DataRow dr = tablaReporte.NewRow();
                    dr["Periodo"] = p.MonthName + " - " + p.Year;
                    dr["CantidadDelivery"] = p.CantidadDelivery;
                    dr["CantidadMostrador"] = p.CantidadMostrador;
                    dr["CantidadRetiro"] = p.CantidadRetiro;
                    dr["CantidadTotal"] = p.CantidadTotal;
                    tablaReporte.Rows.Add(dr);
                }
            }
            else if (rbDiario.Checked)
            {
                foreach (PedidoInforme p in pedidoBiz.GetInformePedidosByDay(dtpFechaDesde.Value, dtpFechaHasta.Value))
                {
                    DataRow dr = tablaReporte.NewRow();
                    dr["Periodo"] = p.Fecha;
                    dr["CantidadDelivery"] = p.CantidadDelivery;
                    dr["CantidadMostrador"] = p.CantidadMostrador;
                    dr["CantidadRetiro"] = p.CantidadRetiro;
                    dr["CantidadTotal"] = p.CantidadTotal;

                    tablaReporte.Rows.Add(dr);
                }

            }
            else if (rbAnual.Checked)
            {
                foreach (PedidoInforme p in pedidoBiz.GetInformePedidosByYear(dtpFechaDesde.Value, dtpFechaHasta.Value))
                {
                    DataRow dr = tablaReporte.NewRow();
                    dr["Periodo"] = p.MonthName + " - " + p.Year;
                    dr["CantidadDelivery"] = p.CantidadDelivery;
                    dr["CantidadMostrador"] = p.CantidadMostrador;
                    dr["CantidadRetiro"] = p.CantidadRetiro;
                    dr["CantidadTotal"] = p.CantidadTotal;

                    tablaReporte.Rows.Add(dr);
                }

            }

            if (tablaReporte.Rows.Count > 0)
            {
                frmPrevisualizacion frmPrevisualizacion = new frmPrevisualizacion("Estadistica", tablaReporte);
                frmPrevisualizacion.ShowDialog();
            }
            else
            {
                MessageBox.Show("No se encontraron datos", "Informe", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            Cursor.Current = Cursors.Default;
        }

        private void frmEstadisticas_Load(object sender, EventArgs e)
        {
            DateTime date = DateTime.Now;
            DateTime firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
            dtpFechaDesde.Value = firstDayOfMonth;
            dtpFechaDesde.ShowUpDown = true;
            dtpFechaHasta.ShowUpDown = true;
            dtpDesdeRango.Value = firstDayOfMonth;
            dtpDesdeHoraRango.Value = new DateTime(date.Year, date.Month, date.Day, 8, 0, 0);
            CargarNodos();
            CargarSistemas();
        }




        private void CargarSistemas()
        {
            sistemasReceptoresBiz = new SistemasReceptoresBiz();
            cbListSistema.DisplayMember = "Nombre";
            cbListSistema.ValueMember = "Id";
            cbListSistema.Items.AddRange(new List<PedidoSistema>(sistemasReceptoresBiz.GetAll()).ToArray());

            cbListSistema.SelectedIndex = 0;
        }

        private void CargarNodos()
        {
            try
            {

                TreeNode mainNode = new TreeNode();
                mainNode.Name = "TODOS";
                mainNode.Text = "TODOS";
                mainNode.Tag = 0;
                tvSubfamilias.Nodes.Add(mainNode);

                FamiliaBiz fBiz = new FamiliaBiz();
                SubFamiliaBiz subfamiliaBiz = new SubFamiliaBiz();

                foreach (Familia f in fBiz.GetFamilias())
                {
                    TreeNode familiaNode = new TreeNode();
                    familiaNode.Name = f.Nombre;
                    familiaNode.Text = f.Nombre;
                    familiaNode.Tag = f.Id;


                    foreach (SubFamilia sf in subfamiliaBiz.GetSubFamiliaByFamilia(f.Id))
                    {

                        TreeNode subfamiliaNode = new TreeNode();
                        subfamiliaNode.Name = sf.Nombre;
                        subfamiliaNode.Text = sf.Nombre;
                        subfamiliaNode.Tag = sf.Id;
                        familiaNode.Nodes.Add(subfamiliaNode);
                    }

                    tvSubfamilias.Nodes["TODOS"].Nodes.Add(familiaNode);

                }

                tvSubfamilias.Nodes["TODOS"].Expand();

            }
            catch (Exception ex)
            {
                ErrorBiz.SaveError(ex, this.Name, Global.Usuario);
                MessageBox.Show("Error cargando árbol", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            DataTable tablaReporte = new DataTable();
            tablaReporte.Columns.Add(new DataColumn("Producto", Type.GetType("System.String")));
            tablaReporte.Columns.Add(new DataColumn("Cantidad", Type.GetType("System.Int32")));

            foreach (ProductoInforme p in pedidoBiz.GetInformeProductos(dtpFechaDesde.Value, dtpFechaHasta.Value))
            {
                DataRow dr = tablaReporte.NewRow();
                dr["Producto"] = p.Producto;
                dr["Cantidad"] = p.CantidadDelivery;
                tablaReporte.Rows.Add(dr);
            }

            if (tablaReporte.Rows.Count > 0)
            {
                frmPrevisualizacion frmPrevisualizacion = new frmPrevisualizacion("Estadistica Producto Cantidad", tablaReporte);
                frmPrevisualizacion.ShowDialog();
            }
            else
            {
                MessageBox.Show("No se encontraron datos", "Informe", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

           
        }

        private void rbDiario_CheckedChanged(object sender, EventArgs e)
        {
            dtpFechaDesde.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFechaHasta.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFechaDesde.ShowUpDown = false;
            dtpFechaHasta.ShowUpDown = false;
        }

        private void rbMensual_CheckedChanged(object sender, EventArgs e)
        {
            dtpFechaDesde.CustomFormat = "MM/yyyy";
            dtpFechaHasta.CustomFormat = "MM/yyyy";
            dtpFechaDesde.ShowUpDown = true;
            dtpFechaHasta.ShowUpDown = true;

        }

        private void rbAnual_CheckedChanged(object sender, EventArgs e)
        {
            dtpFechaDesde.CustomFormat = "yyyy";
            dtpFechaHasta.CustomFormat = "yyyy";
            dtpFechaDesde.ShowUpDown = true;
            dtpFechaHasta.ShowUpDown = true;
        }

        private void btnProductosPorRango_Click(object sender, EventArgs e)
        {
           
            DataTable tablaReporte = new DataTable();
            tablaReporte.Columns.Add(new DataColumn("Producto", Type.GetType("System.String")));
            tablaReporte.Columns.Add(new DataColumn("CantidadDelivery", Type.GetType("System.Int32")));
            tablaReporte.Columns.Add(new DataColumn("CantidadMostrador", Type.GetType("System.Int32")));
            tablaReporte.Columns.Add(new DataColumn("CantidadTotal", Type.GetType("System.Int32")));
            tablaReporte.Columns.Add(new DataColumn("Importe", Type.GetType("System.Decimal")));
            tablaReporte.Columns.Add(new DataColumn("Sistema", Type.GetType("System.String")));



            List<int> productos = CheckedNames(tvSubfamilias.Nodes["TODOS"].Nodes);
            if (productos.Count == 0)
            {
                MessageBox.Show("Seleccione Subfamilia y productos", "Informe", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (cbListSistema.CheckedItems.Count == 0)
            {
                MessageBox.Show("Seleccione al menos un sistema receptivo", "Informe", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (diasDesemana.Count == 0)
            {
                MessageBox.Show("Seleccione Dias de la semana", "Informe", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            List<DayOfWeek> dias = new List<DayOfWeek>();



            foreach (string st in diasDesemana)
            {
                switch (st)
                {
                    case "Lunes":
                        dias.Add(DayOfWeek.Monday);
                        break;
                    case "Martes":
                        dias.Add(DayOfWeek.Tuesday);
                        break;
                    case "Miércoles":
                        dias.Add(DayOfWeek.Wednesday);
                        break;
                    case "Jueves":
                        dias.Add(DayOfWeek.Thursday);
                        break;
                    case "Viernes":
                        dias.Add(DayOfWeek.Friday);
                        break;
                    case "Sabado":
                        dias.Add(DayOfWeek.Saturday);
                        break;
                    case "Domingo":
                        dias.Add(DayOfWeek.Sunday);
                        break;
                }
            }

            List<int> sistems = new List<int>();
            foreach (PedidoSistema item in cbListSistema.CheckedItems)
            {
                sistems.Add(item.Id);
            }


            foreach (ProductoInforme p in pedidoBiz.GetInformeProductosXRangoxProducto(dtpDesdeRango.Value, dtpHastaRango.Value,
                                                                                    dtpDesdeHoraRango.Value, dtphastaHoraRango.Value, productos, dias, sistems))
            {
                DataRow dr = tablaReporte.NewRow();
                dr["Producto"] = p.Producto;
                dr["CantidadDelivery"] = p.CantidadDelivery;
                dr["Importe"] = p.Importe;
                dr["CantidadMostrador"] = p.CantidadMostrador;
                dr["CantidadTotal"] = p.CantidadTotal;
                dr["Sistema"] = p.Sistema;
                tablaReporte.Rows.Add(dr);
            }
           

            if (tablaReporte.Rows.Count > 0)
            {
                frmPrevisualizacion frmPrevisualizacion = new frmPrevisualizacion("Estadistica Productos por Rango", tablaReporte);
                frmPrevisualizacion.ShowDialog();
            }
            else
            {
                MessageBox.Show("No se encontraron datos", "Informe", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        List<int> CheckedNames(TreeNodeCollection theNodes)
        {
            List<int> aResult = new List<int>();

            if (theNodes != null)
            {
                foreach (TreeNode aNode in theNodes)
                {
                    if (aNode.Checked)
                    {
                        aResult.Add(Convert.ToInt32(aNode.Tag));
                    }

                    aResult.AddRange(CheckedNames(aNode.Nodes));
                }
            }

            return aResult;
        }

        private void tvSubfamilias_AfterCheck(object sender, TreeViewEventArgs e)
        {
            // The code only executes if the user caused the checked state to change.
            if (e.Action != TreeViewAction.Unknown)
            {
                if (e.Node.Nodes.Count > 0)
                {
                    /* Calls the CheckAllChildNodes method, passing in the current 
                    Checked value of the TreeNode whose checked state changed. */
                    this.CheckAllChildNodes(e.Node, e.Node.Checked);
                }
            }

        }

        private void CheckAllChildNodes(TreeNode treeNode, bool nodeChecked)
        {

            foreach (TreeNode node in treeNode.Nodes)
            {
                node.Checked = nodeChecked;
                if (node.Nodes.Count > 0)
                {
                    // If the current node has child nodes, call the CheckAllChildsNodes method recursively.
                    this.CheckAllChildNodes(node, nodeChecked);
                }
            }

        }

        private void chblist_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.NewValue == CheckState.Checked)
                diasDesemana.Add(chblist.Items[e.Index].ToString());
            else
                diasDesemana.Remove(chblist.Items[e.Index].ToString());
        }

        string GetSubfamiliasSeleccionadas(TreeNodeCollection theNodes)
        {
            string result = string.Empty;

            if (theNodes != null)
            {
                foreach (TreeNode aNode in theNodes)
                {
                    if (aNode.Checked)
                    {
                        result = result + "," + aNode.Text;
                    }
                }
            }

            return result;
        }

    }
}

