using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VenetoDigital.UI.Deposito
{
    public partial class frmActualizacionStockTotales: Form
    {
        public frmActualizacionStockTotales(DataTable dtTotales)
        {
            InitializeComponent();

            dtgTotales.DataSource = dtTotales;
            dtgTotales.Columns[0].Width = 315;
            dtgTotales.Columns[1].Width = 70;            

            this.WindowState = FormWindowState.Normal;
        }
    }
}
