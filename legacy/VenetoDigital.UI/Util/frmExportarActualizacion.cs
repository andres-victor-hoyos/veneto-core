using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;

namespace VenetoDigital.UI
{
    public partial class frmExportarActualizacion : Form
    {
        string path;
        ProductoBiz productoBiz;
        public frmExportarActualizacion()
        {
            InitializeComponent();
            productoBiz = new ProductoBiz();
        }

        private void btnUbicacion_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folder = new FolderBrowserDialog();
            if (folder.ShowDialog() == DialogResult.OK)
            {
                path = folder.SelectedPath;
                btnExportar.Enabled = true;
                lblUbicacion.Text = folder.SelectedPath; ;
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {

            if (!(path.EndsWith("\\")))
            {
                path = path + "\\";
            }

            if (rbProductos.Checked)
            {
                path = path + "Productos_" + DateTime.Now.ToString("dd_MM_yy") + ".venetoBack";
                DataTable Productos = productoBiz.GetAllProductosDatatable();
                Productos.WriteXml(path);
            }

            MessageBox.Show("Archivo Guardado", "Exportacion");
            this.Close();
        }
    }
}
