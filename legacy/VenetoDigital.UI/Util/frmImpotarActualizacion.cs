using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;
using System.Net;
using VenetoDigital.Busines;

namespace VenetoDigital.UI
{
    public partial class frmImpotarActualizacion : Form
    {
        ProductoBiz productoBiz;
        string path;
        public frmImpotarActualizacion()
        {
            InitializeComponent();
            productoBiz = new ProductoBiz();
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(path) && !bwImportar.IsBusy)
            {
                try
                {
                    btnSel.Enabled = false;
                    pbWait.Visible = true;
                    btnImportar.Enabled = false;
                    btnCerrar.Enabled = false;
                    bwImportar.RunWorkerAsync(path);
                }

                catch (System.Data.DataException ex)
                {
                    MessageBox.Show(ex.InnerException.Message, "Delivery");
                }
            }
        }

        private void bwImportar_DoWork(object sender, DoWorkEventArgs e)
        {
            string path = e.Argument.ToString();
            DataTable dt = new DataTable("Productos");
            dt.Columns.Add(new DataColumn("IdIntersucursal", Type.GetType("System.String")));
            dt.Columns.Add(new DataColumn("PrecioDelivery", Type.GetType("System.Decimal")));
            dt.Columns.Add(new DataColumn("PrecioMostrador", Type.GetType("System.Decimal")));
            dt.Columns.Add(new DataColumn("Nombre", Type.GetType("System.String")));
            dt.Columns.Add(new DataColumn("Codigo", Type.GetType("System.String")));
            dt.Columns.Add(new DataColumn("Codigo_de_Barras", Type.GetType("System.String")));
            dt.Columns.Add(new DataColumn("SubFamilia", Type.GetType("System.Int32")));
            dt.Columns.Add(new DataColumn("CodigoFabrica", Type.GetType("System.String")));

            dt.ReadXml(path);
            string resultado = productoBiz.UpdateProductosFromFile(dt, Global.Usuario);
            e.Result = resultado;


        }

        private void bwImportar_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            pbWait.Visible = false;
            btnImportar.Enabled = true;
            btnCerrar.Enabled = true;
            btnSel.Enabled = true;

            string result = e.Result.ToString();
            if (string.IsNullOrEmpty(result))
                MessageBox.Show("Actualizado correctamente", "Delivery");
            else
                MessageBox.Show(result, "Delivery");
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSel_Click(object sender, EventArgs e)
        {
            OpenFileDialog folder = new OpenFileDialog();
            folder.Filter = "Text files (*.venetoBack)|*.venetoBack|All files (*.*)|*.*";
            if (folder.ShowDialog() == DialogResult.OK && !bwImportar.IsBusy)
            {
                path = folder.FileName;
                lblPath.Text = path;
            }

            else
            {
                lblPath.Text = string.Empty;
                path = string.Empty;
            }


        }

    }
}
