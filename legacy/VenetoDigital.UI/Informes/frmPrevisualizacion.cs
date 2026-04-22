using System;
using System.Data;
using System.Windows.Forms;

namespace VenetoDigital.UI.Informes
{
    public partial class frmPrevisualizacion : Form
    {
        DataTable DataTable;

        public frmPrevisualizacion(string name, DataTable dt)
        {
            InitializeComponent();
            Name = name;
            DataTable = dt;
        }

        private void frmPrevisualizacion_Load(object sender, EventArgs e)
        {
            gvDatos.DataSource = DataTable;
        }

        private void exportarAExcellToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Reportes.Reportes.ExportarDatatable(DataTable, Name);
        }
    }
}
