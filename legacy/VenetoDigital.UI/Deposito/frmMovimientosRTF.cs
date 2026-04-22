using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;
using VenetoDigital.Busines;
using System.IO;
using VenetoDigital.EF.Partial_Clasess;
using Excel = Microsoft.Office.Interop.Excel;

namespace VenetoDigital.UI
{
    public partial class frmMovimientosRTF : Form
    {
        string path;
        string _remitoNumero;
        ProductoBiz productoBiz;

        public frmMovimientosRTF(string _path, string remitoNumero)
        {
            InitializeComponent();
            path = _path;
            _remitoNumero = remitoNumero;
            productoBiz = new ProductoBiz();
            dtgListado.AutoGenerateColumns = false;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmMovimientosRTF_Load(object sender, EventArgs e)
        {
            try
            {
                System.Windows.Forms.RichTextBox rtBox = new System.Windows.Forms.RichTextBox();
                string rtfText = System.IO.File.ReadAllText(path);
                rtBox.Rtf = rtfText;
                string plainText = rtBox.Text;

                List<LecturaNotaPedido> lecturas = new List<LecturaNotaPedido>();
                int comienzo = 0;
                int intLinea = 0;
                foreach (string linea in rtBox.Lines)
                {
                    intLinea++;

                    if (linea.StartsWith("PEDIDO"))
                        comienzo++;

                    if (comienzo == 1 && intLinea >= 8 && linea.Split('\t').Count() > 4)
                    {
                        string strCodigo = linea.Split('\t')[1];
                        string strCantidad = linea.Split('\t')[3].Replace(",", ".");
                        int codigo = 0;
                        decimal cantidad = 0;
                        if (int.TryParse(strCodigo, out codigo) && decimal.TryParse(strCantidad, out cantidad))
                        {
                            LecturaNotaPedido l = new LecturaNotaPedido();
                            l.codigo = codigo.ToString();
                            l.cantidad = cantidad;
                            l.Nombre = productoBiz.GetProductoByCodigoFabrica(codigo.ToString());
                            lecturas.Add(l);
                        }
                    }
                }

                dtgListado.DataSource = lecturas.ToList();

                foreach (DataGridViewRow rw in dtgListado.Rows)
                {
                    if (!productoBiz.ExisteByCodigoFabrica(rw.Cells["Codigo"].Value.ToString()))
                    {
                        rw.DefaultCellStyle.BackColor = Color.Red;
                    }
                }


            }
            catch (Exception ex)
            {
                ErrorBiz.SaveError(ex, this.Name, Global.Usuario);
                MessageBox.Show("Error al Importar archivo");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            List<LecturaNotaPedido> lecturas = new List<LecturaNotaPedido>();
            foreach (DataGridViewRow rw in dtgListado.Rows)
            {
                DataGridViewCheckBoxCell chk = (DataGridViewCheckBoxCell)rw.Cells["Ingresar"];
                if (chk.Value == chk.TrueValue)
                {
                    LecturaNotaPedido l = new LecturaNotaPedido();
                    l.codigo = rw.Cells["Codigo"].Value.ToString();
                    l.cantidad = Convert.ToDecimal(rw.Cells["Cantidad"].Value.ToString());
                    lecturas.Add(l);
                }
            }

            int cant = StockBiz.ActualizarStock(lecturas, Global.Usuario, _remitoNumero, DateTime.Now, RemitoTipo.Remito, Global.PromedioBalde);

            MessageBox.Show("Se actualizó el stock de "  + cant + " productos" , "Stock", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
