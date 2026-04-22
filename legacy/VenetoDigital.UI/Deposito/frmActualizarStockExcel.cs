using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ExcelDataReader;
using VenetoDigital.Busines;
using VenetoDigital.EF;
using VenetoDigital.EF.Partial_Clasess;

namespace VenetoDigital.UI.Deposito
{
    public partial class frmActualizarStockExcel : Form
    {
        private string _filePath = "";

        private readonly DataTable dtNuevoStockEnExcel = new DataTable();
        private readonly DataTable dtStockActual = new DataTable();
        private readonly DataTable dtStockNoEncontrado = new DataTable();
        private readonly DataTable dtTotales = new DataTable();

        List<ProductoDuplicado> codigosDuplicados;

        private List<ProductoStockDeFabrica> productosDeFabrica;
        private List<ProductoStockDeFabrica> productosEnStock = new List<ProductoStockDeFabrica>();

        public frmActualizarStockExcel()
        {
            InitializeComponent();

            dtNuevoStockEnExcel.Columns.Add("Cod", typeof(string));
            dtNuevoStockEnExcel.Columns.Add("Nombre", typeof(string));
            dtNuevoStockEnExcel.Columns.Add("Cant", typeof(decimal));

            dtStockActual.Columns.Add("Cod", typeof(string));
            dtStockActual.Columns.Add("Nombre", typeof(string));
            dtStockActual.Columns.Add("Cant", typeof(decimal));

            dtStockNoEncontrado.Columns.Add("Código", typeof(string));
            dtStockNoEncontrado.Columns.Add("Nombre", typeof(string));
            
            dtTotales.Columns.Add("Total", typeof(string));
            dtTotales.Columns.Add("Cantidad", typeof(string));

            lblCantProdExcel.Visible = false; 
            lblCantProdSistema.Visible = false;
            lblCantActualizados.Visible = false;

            lblCantNoEncontrada.Visible = false;
            lblCantActualizados.Visible = false;

            lblCantEliminada.Visible = false;

            lblRepetidos.Visible = false;

            btnSumarAStock.Enabled = false;
            btnQuitarDeStock.Enabled = false;

            btnVerNoEncontradosYDuplicados.Visible = false;
            btnTotales.Visible = false;
        }

        private void LoadExcelData()
        {
            btnVerNoEncontradosYDuplicados.Visible = false;
            btnTotales.Visible = false;
            try
            {
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
                string filePath = _filePath;

                using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
                {
                    using (var reader = ExcelReaderFactory.CreateReader(stream))
                    {
                        var originalDataSet = reader.AsDataSet();
                        var originalTable = originalDataSet.Tables[0];                        

                        dtNuevoStockEnExcel.Clear();

                        for (int row = 1; row < originalTable.Rows.Count; row++)
                        {
                            AddRowIfValid(dtNuevoStockEnExcel, originalTable, row, 0, 1, 5);
                        }

                        for (int row = 1; row < originalTable.Rows.Count; row++)
                        {
                            AddRowIfValid(dtNuevoStockEnExcel, originalTable, row, 9, 10, 14);
                        }

                        for (int row = 1; row < originalTable.Rows.Count; row++)
                        {
                            AddRowIfValid(dtNuevoStockEnExcel, originalTable, row, 18, 19, 23);
                        }

                        dtgNuevoStockEnExcel.DataSource = dtNuevoStockEnExcel;
                        dtgNuevoStockEnExcel.Columns[0].Width = 60;
                        dtgNuevoStockEnExcel.Columns[1].Width = 300;
                        dtgNuevoStockEnExcel.Columns[2].Width = 40;

                        lblCantActualizados.Visible = false;
                        lblCantEliminada.Visible = false;

                        lblCantProdExcel.Visible = true;
                        lblCantProdExcel.Text = String.Format("Productos en Excel: {0}",dtNuevoStockEnExcel.Rows.Count.ToString());  
                              
                        dtgNuevoStockEnExcel.Refresh();

                        CargarStockActual();                        
                        CargarStockNoEncontrado();
                        CargarCodigosRepetidos();

                        btnSumarAStock.Enabled = true;
                        btnQuitarDeStock.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                dtNuevoStockEnExcel.Clear();

                dtgNuevoStockEnExcel.DataSource = null;
                dtgNuevoStockEnExcel.Rows.Clear();
                dtgNuevoStockEnExcel.Refresh();

                MessageBox.Show("El archivo seleccionado no es un archivo Excel válido o la estructura no es correcta."
                        + Environment.NewLine
                        + "Error: "
                        + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarStockActual()
        {            
            List<string> codigos = dtgNuevoStockEnExcel.Rows
                .Cast<DataGridViewRow>()
                .Where(row => row.Cells["Cod"].Value != null) 
                .Select(row => row.Cells["Cod"].Value.ToString())
                .ToList();

            productosDeFabrica = dtNuevoStockEnExcel.AsEnumerable()
                            .Where(row => row["Cod"] != DBNull.Value)
                            .Select(row => new ProductoStockDeFabrica
                            {
                                CodigoFabrica = row["Cod"].ToString(),
                                Nombre = row["Nombre"]?.ToString() ?? "",
                                Cantidad = row["Cant"] != DBNull.Value ? Convert.ToDecimal(row["Cant"]) : 0
                            })
                            .ToList();

            if (productosDeFabrica.Count > 0)
            {
                using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                {
                    productosEnStock = context.Producto
                        .AsEnumerable()
                        .Where(p => p.CodigoFabrica != null && codigos.Contains(p.CodigoFabrica.TrimStart('0')))
                        .ToList()
                        .Select(p => new ProductoStockDeFabrica
                        {
                            CodigoFabrica = p.CodigoFabrica,
                            Nombre = p.Nombre,
                            Cantidad = p.Stock
                        })                       
                        .OrderBy(p => Array.IndexOf(codigos.ToArray(), p.CodigoFabrica))
                        .ToList();

                    dtStockActual.Clear();
                    foreach (var p in productosEnStock)
                    {
                        dtStockActual.Rows.Add(p.CodigoFabrica, p.Nombre, p.Cantidad);
                    }

                    dtgStockActual.Refresh();
                    dtgStockActual.DataSource = dtStockActual;

                    dtgStockActual.Columns[0].Width = 60;
                    dtgStockActual.Columns[1].Width = 300;
                    dtgStockActual.Columns[2].Width = 40;                    

                    lblCantProdSistema.Visible = true;                    
                    lblCantProdSistema.Text = String.Format("Stock existente: {0}", productosEnStock.Count.ToString());                    
                }
            }
        }

        private void CargarCodigosRepetidos()
        {
            int codigosDuplicadosCount = productosEnStock
                             .GroupBy(p => p.CodigoFabrica)
                             .Count(g => g.Count() > 1);

            codigosDuplicados = productosEnStock
                .GroupBy(p => p.CodigoFabrica)
                .Where(g => g.Count() > 1)
                .SelectMany(g => g)
                .Select(p => new ProductoDuplicado
                {
                    Codigo = p.CodigoFabrica,
                    Nombre = p.Nombre
                })
                .ToList();

            if (codigosDuplicados.Any())
            {
                btnVerNoEncontradosYDuplicados.Visible = true;                

                lblRepetidos.Text = "Codigos Repetidos: " + codigosDuplicadosCount;
                lblRepetidos.Visible = true;
            }
        }

        private void CargarStockNoEncontrado()
        {  
            var codigosEncontrados = productosEnStock.Select(p => p.CodigoFabrica.TrimStart('0')).ToHashSet();
                     
            var productosNoEncontrados = productosDeFabrica
                .Where(p => !codigosEncontrados.Contains(p.CodigoFabrica.TrimStart('0')))
                .ToList();
            
            dtStockNoEncontrado.Clear();
            foreach (var p in productosNoEncontrados)
            {
                dtStockNoEncontrado.Rows.Add(p.CodigoFabrica, p.Nombre);
            }
                       
            if (dtStockNoEncontrado.Rows.Count > 0)
                btnVerNoEncontradosYDuplicados.Visible = true;

            lblCantNoEncontrada.Visible = true;
            lblCantNoEncontrada.Text = String.Format("No encontrados: {0}", dtStockNoEncontrado.Rows.Count.ToString());          
        }

        private void AddRowIfValid(DataTable table, DataTable sourceTable, int rowIndex, int codeIndex, int nameIndex, int quantityIndex)
        {
            string codigoStr = sourceTable.Rows[rowIndex][codeIndex]?.ToString() ?? "";
            string nombre = sourceTable.Rows[rowIndex][nameIndex]?.ToString() ?? "";
            string cantidadStr = sourceTable.Rows[rowIndex][quantityIndex]?.ToString() ?? "";
                        
            if (nombre.ToLower().Contains("total"))
            {
                btnTotales.Visible = true;
                dtTotales.Rows.Add(nombre, cantidadStr);
            }
            else
            {             
                if (decimal.TryParse(cantidadStr, out decimal cantidad)
                    && cantidad > 0
                    && codigoStr.Length > 0
                    && nombre.Length > 0)
                {
                    table.Rows.Add(codigoStr, nombre, cantidad);
                }
            }
        }

        private void btnCargarExcel_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Seleccionar archivo";
                openFileDialog.Filter = "Archivos de Excel (*.xlsx, *.xls)|*.xlsx;*.xls|Todos los archivos (*.*)|*.*";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    _filePath = openFileDialog.FileName;                    
                    LoadExcelData();                    
                }
            }
        }

        private void btnSumarAStock_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Esta seguro que quiere sumar al stock?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                ActualizacionStockResponse response = StockBiz.ActualizarStock(productosDeFabrica, StockBiz.TipoActualizacionStock.Agregar, Global.Usuario);
                if (response.Exitoso)
                {
                    CargarStockActual();

                    int cantActualizados = response.CantidadProductosActualizados;

                    lblCantEliminada.Visible = false;

                    lblCantActualizados.Visible = true;
                    lblCantActualizados.Text = cantActualizados + " agregados";

                    string respuesta = String.Format("Se actualizaron con exito {0} productos del stock", cantActualizados);
                    MessageBox.Show(respuesta , "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                    MessageBox.Show("Error en la actualizacion de stock.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                btnSumarAStock.Enabled = false;
                btnQuitarDeStock.Enabled = true;
            }            
        }

        private void btnQuitarDeStock_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Esta seguro que quiere quitar el stock?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                ActualizacionStockResponse response = StockBiz.ActualizarStock(productosDeFabrica, StockBiz.TipoActualizacionStock.Quitar, Global.Usuario);
                if (response.Exitoso)
                {
                    CargarStockActual();

                    int cantActualizados = response.CantidadProductosActualizados;

                    lblCantActualizados.Visible = false;

                    lblCantEliminada.Visible = true;
                    lblCantEliminada.Text = cantActualizados + " eliminados";

                    string respuesta = String.Format("Se eliminaron con exito {0} productos del stock", cantActualizados);
                    MessageBox.Show(respuesta, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                    MessageBox.Show("Error en la actualizacion de stock.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                btnSumarAStock.Enabled = true;
                btnQuitarDeStock.Enabled = false;
            }
        }

        private void btnVerNoEncontradosYDuplicados_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmActualizacionStockNoEncontradosYDuplicados");
            try
            {
                if (frm == null)
                {
                    frm = new frmActualizacionStockNoEncontradosYDuplicados(codigosDuplicados, dtStockNoEncontrado);
                    frm.WindowState = FormWindowState.Normal;
                    frm.MdiParent = this.ParentForm;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }
        }

        private Form MdiChildExist(string name)
        {
            foreach (Form frmExiste in this.MdiChildren)
                if (frmExiste.Name == name)
                    return frmExiste;
            return null;
        }

        private void btnTotales_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmActualizacionStockTotales");
            try
            {
                if (frm == null)
                {
                    frm = new frmActualizacionStockTotales(dtTotales);
                    frm.WindowState = FormWindowState.Normal;
                    frm.MdiParent = this.ParentForm;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }
        }
    }   
}
