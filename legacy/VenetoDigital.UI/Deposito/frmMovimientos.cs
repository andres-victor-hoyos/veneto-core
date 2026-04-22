using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.EF;
using VenetoDigital.Busines;
using VenetoDigital.EF.Partial_Clasess;
using Excel = Microsoft.Office.Interop.Excel;

namespace VenetoDigital.UI
{
    public partial class frmMovimientos : Form
    {
        public frmMovimientos()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            if (rbDesdeNota.Checked)
            {
                abrirArchivoDialogo.Filter = "Archivos de Excel (*.xls)|*.xls";
                if (abrirArchivoDialogo.ShowDialog() == DialogResult.OK)
                {
                    dtpFecha.Enabled = false;
                    txtNumero.Enabled = false;
                    Cursor.Current = Cursors.WaitCursor;
                    pnlWait.Visible = true;
                    backgroundWorker1.RunWorkerAsync(abrirArchivoDialogo.FileName);
                    btnImportar.Enabled = false;
                    btnCancelar.Enabled = false;
                }
            }
            else
            {
               CargarRemito();
            }
        }

        private void CargarRemito()
        {
            OpenFileDialog openFile1 = new OpenFileDialog();
            openFile1.DefaultExt = "*.rtf";
            openFile1.Filter = "RTF Files|*.rtf";

            if (openFile1.ShowDialog() == System.Windows.Forms.DialogResult.OK &&
               openFile1.FileName.Length > 0)
            {
                string numero = txtNumero.MaskFull ? txtNumero.Text : string.Empty;
                frmMovimientosRTF rtf = new frmMovimientosRTF(openFile1.FileName, numero);
                if (rtf.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    Completado();
                }
            }
        }

        private void frmMovimientos_Load(object sender, EventArgs e)
        {
            txtNumero.Mask = "####-########";
            txtNumero.ValidatingType = typeof(System.Int32);
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            Completado();
        }

        private void Completado()
        {
            txtNumero.Text = string.Empty;
            Cursor.Current = Cursors.Default;
            btnCancelar.Enabled = true;
            btnImportar.Enabled = true;
            pnlWait.Visible = false;
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                RemitoTipo tipo = rbRemito.Checked ? RemitoTipo.Remito : RemitoTipo.NotaPedido;


                string path = e.Argument.ToString();
                Excel.Application xlApp = new Excel.Application();
                Excel.Workbook xlWorkbook = xlApp.Workbooks.Open(path, 0, true, 5, "", "", true, Excel.XlPlatform.xlWindows, "\t", false, false, 0, true, 1, 0);
                Excel._Worksheet xlWorksheet = (Excel._Worksheet)xlWorkbook.Sheets[1];
                Excel.Range xlRange = xlWorksheet.UsedRange;

                int rowCount = xlRange.Rows.Count;
                int colCount = xlRange.Columns.Count;
                Microsoft.Office.Interop.Excel.Range range = null;


                //     range = xlWorksheet.get_Range("A7", "C26");

                List<Rango> lista = new List<Rango>();
                Rango r = new Rango("A7", "C147");
                Rango r1 = new Rango("F7", "H138");
                Rango r2 = new Rango("K7", "M147");
                lista.Add(r);
                lista.Add(r1);
                lista.Add(r2);


                List<LecturaNotaPedido> lecturas = new List<LecturaNotaPedido>();
                int cant = 0;
                foreach (Rango rango in lista)
                {
                    range = xlWorksheet.get_Range(rango.desde, rango.hasta);
                    object[,] arreglo = (object[,])range.Value;

                    for (int i = 1; i <= arreglo.GetLength(0); i++)
                    {
                        if (arreglo[i, 1] != null && arreglo[i, 3] != null)
                        {
                            decimal cantidad = 0;

                            if (decimal.TryParse(arreglo[i, 3].ToString(), out cantidad) && !string.IsNullOrEmpty(arreglo[i, 1].ToString()))
                            {
                                LecturaNotaPedido l = new LecturaNotaPedido();
                                l.codigo = arreglo[i, 1].ToString();
                                l.cantidad = cantidad;
                                lecturas.Add(l);
                            }
                        }
                    }

                }

                if (tipo == RemitoTipo.NotaPedido)
                    cant = StockBiz.ActualizarStock(lecturas, Global.Usuario, txtNumero.Text, dtpFecha.Value, tipo, Global.PromedioBalde);

                backgroundWorker1.ReportProgress(0, "Nota de pedido ingresada correctamente.\rSe actualizó el stock de " + cant + " productos.");


            }
            catch (Exception er)
            {
                backgroundWorker1.ReportProgress(0, "Error en la Importacion" + " - " + er.Message);
            }
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            MessageBox.Show(e.UserState.ToString());
        }

        private void rbDesdeNota_CheckedChanged(object sender, EventArgs e)
        {
            txtNumero.Enabled = false;
            txtNumero.Text = string.Empty;
        }

        private void rbRemito_CheckedChanged(object sender, EventArgs e)
        {
            txtNumero.Enabled = true;
            txtNumero.Text = string.Empty;
        }
    }

    class Rango
    {
        public string desde { get; set; }
        public string hasta { get; set; }


        public Rango(string d, string h)
        {
            this.desde = d;
            this.hasta = h;

        }
    }
}
