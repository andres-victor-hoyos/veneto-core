using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VenetoDigital.EF.Partial_Clasess;

namespace VenetoDigital.UI.Deposito
{
    public partial class frmActualizacionStockNoEncontradosYDuplicados: Form
    {   
        public frmActualizacionStockNoEncontradosYDuplicados(List<ProductoDuplicado> codigosDuplicados, 
                                                             DataTable dtStockNoEncontrado)
        {
            InitializeComponent();

            dtgCodigosRepetidos.DataSource = codigosDuplicados;
            dtgCodigosRepetidos.Columns[0].Width = 70;
            dtgCodigosRepetidos.Columns[1].Width = 315;

            lblRepetidos.Text = "Codigos Repetidos: " + codigosDuplicados.Count / 2;
            lblRepetidos.Visible = true;

            dtgStockNoEncontrado.DataSource = dtStockNoEncontrado;
            dtgStockNoEncontrado.Columns[0].Width = 70;
            dtgStockNoEncontrado.Columns[1].Width = 315;

            lblCantNoEncontrada.Visible = true;
            lblCantNoEncontrada.Text = String.Format("No encontrados: {0}", dtStockNoEncontrado.Rows.Count.ToString());

            this.WindowState = FormWindowState.Normal;
        }
    }
}
