using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using VenetoDigital.EF;
using System.Linq;
using VenetoDigital.Busines;
using System.Drawing;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System.IO;

namespace VenetoDigital.UI
{
    public partial class ABMProductos : Form
    {
        ProductoBiz productoBiz;
        private enum CookiesBusqueda { Buscador, Combo, }
        private CookiesBusqueda CookiesBusquedaActual;
        frmWaitImport wait;

        public ABMProductos()
        {
            InitializeComponent();
            productoGrillaStandard.AutoGenerateColumns = false;
            productoBiz = new ProductoBiz();
        }

        private void ABMProductos_Load(object sender, EventArgs e)
        {
            CargarCombo();
            txtTextoBusqueda.Focus();
        }

        private void CargarCombo()
        {
            var contextCombos = new entidadesVenetoDigital(Conexion.GetConexion());
            List<Familia> lstFamilia = new List<Familia>();
            lstFamilia.Add(new Familia("··········", null));
            lstFamilia.Add(new Familia("TODAS", null));
            lstFamilia.AddRange(contextCombos.Familia.ToList());
            cmbFamilia.DataSource = lstFamilia.ToList();
            Int32 idFamilia = Convert.ToInt32(cmbFamilia.SelectedValue);
            List<SubFamilia> lstSubFamilia = new List<SubFamilia>();
            lstSubFamilia.Add(new SubFamilia("··········"));
            lstSubFamilia.AddRange(contextCombos.SubFamilia.Where(o => o.Familia.Id == idFamilia).ToList());
            cmbSubFamilia.DataSource = lstSubFamilia;
        }

        private void ListarAllProductos()
        {
            Cursor.Current = Cursors.WaitCursor;

            var ProductosFiltrados = from r in productoBiz.GetProductos("", 0)
                                     select new
                                     {
                                         Id = r.Id,
                                         Nombre = r.Nombre,
                                         Codigo = r.Codigo,
                                         CodigoFabrica = r.CodigoFabrica,
                                         CodigoBarras = r.Codigo_de_Barras,
                                         rowSubFamilia = r.SubFamilia,
                                         Familia = r.SubFamilia.Familia.Nombre,
                                         PrecioDelivery = r.PrecioDelivery,
                                         PrecioMostrador = r.PrecioMostrador,
                                         StockActual = r.Stock.ToString(),
                                         StockMinimo = r.StockMinimo.ToString(),
                                         StockMaximo = r.StockMaximo.ToString(),
                                         Peso = r.Peso.ToString()
                                     };

            productoGrillaStandard.DataSource = ProductosFiltrados.ToList();
            Cursor.Current = Cursors.Default;
        }

        private void ListarProductos()
        {
            if (CookiesBusquedaActual == CookiesBusqueda.Combo)
            {
                if (cmbFamilia.SelectedItem.ToString() == "TODAS")//SI ESTA SELECCIONADO TODAS, MUESTRO TODAS
                {
                    ListarAllProductos();
                }
                else
                {
                    Int32 idSubFamilia = (Int32)cmbSubFamilia.SelectedValue;

                    var ProductosFiltrados = from r in productoBiz.GetBySubFamilia(idSubFamilia)
                                             select new
                                             {
                                                 Id = r.Id,
                                                 Nombre = r.Nombre,
                                                 Codigo = r.Codigo,
                                                 CodigoBarras = r.Codigo_de_Barras,
                                                 rowSubFamilia = r.SubFamilia,
                                                 Familia = r.SubFamilia.Familia.Nombre,
                                                 PrecioDelivery = r.PrecioDelivery,
                                                 PrecioMostrador = r.PrecioMostrador,
                                                 StockActual = r.Stock.ToString(),
                                                 StockMinimo = r.StockMinimo.ToString(),
                                                 StockMaximo = r.StockMaximo.ToString(),
                                                 Peso = r.Peso.ToString(),
                                                 CodigoFabrica = r.CodigoFabrica,
                                             };

                    productoGrillaStandard.DataSource = ProductosFiltrados.ToList();
                }

                CookiesBusquedaActual = CookiesBusqueda.Combo;
            }
            else if(CookiesBusquedaActual == CookiesBusqueda.Buscador)
            {
                Accion_Buscar();
            }
        }

        private void botonBarraAgregar_Click(object sender, EventArgs e) { Accion_Agregar(); }

        private void Accion_Agregar()
        {
            lblAdvertencias.Visible = true;
            MostrarDetalle(0);
        }

        private void botonBarraEliminar_Click(object sender, EventArgs e) { Accion_Eliminar(); }

        private void Accion_Eliminar()
        {
            if (productoGrillaStandard.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Esta seguro que desea eliminar el producto " + productoGrillaStandard.SelectedRows[0].Cells["Nombre"].Value.ToString().Trim() + " ", "Atencion", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                   
                    int ID = Convert.ToInt32(productoGrillaStandard.SelectedRows[0].Cells["Id"].Value);
                    productoBiz.DeleteProducto(ID);
                }

                ListarProductos();
                txtTextoBusqueda.Focus();
            }
        }

        private void botonBarraEditar_Click(object sender, EventArgs e) { Accion_Editar(); }

        private void Accion_Editar()
        {
            if (productoGrillaStandard.SelectedRows.Count > 0)
                MostrarDetalle((Int32)productoGrillaStandard.SelectedRows[0].Cells["Id"].Value);
        }

        public virtual void Accion_Buscar()
        {
            var ProductosFiltrados = from r in productoBiz.GetProductosByCodigoOrNombre(txtTextoBusqueda.Text)
                                     select new
                                     {
                                         Id = r.Id,
                                         Nombre = r.Nombre,
                                         Codigo = r.Codigo,
                                         CodigoBarras = r.Codigo_de_Barras,
                                         rowSubFamilia = r.SubFamilia,
                                         Familia = r.SubFamilia.Familia.Nombre,
                                         PrecioDelivery = r.PrecioDelivery,
                                         PrecioMostrador = r.PrecioMostrador,
                                         StockActual = r.Stock.ToString(),
                                         StockMinimo = r.StockMinimo.ToString(),
                                         StockMaximo = r.StockMaximo.ToString(),
                                         CodigoFabrica = r.CodigoFabrica
                                     };

            productoGrillaStandard.DataSource = ProductosFiltrados.ToList();
            CookiesBusquedaActual = CookiesBusqueda.Buscador;
        }



        private void txtTextoBusqueda_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Return) Accion_Buscar(); }

        private void cmbSubFamilia_SelectionChangeCommitted(object sender, EventArgs e)
        {
            CookiesBusquedaActual = CookiesBusqueda.Combo;
            ListarProductos();
        }

        private void cmbFamilia_SelectionChangeCommitted(object sender, EventArgs e)
        {
            CookiesBusquedaActual = CookiesBusqueda.Combo;
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            if (cmbFamilia.SelectedItem.ToString() != "··········")
            {
                if (cmbFamilia.SelectedItem.ToString() != "TODAS")
                {
                    cmbSubFamilia.DataSource = context.SubFamilia.Where(o => o.Familia.Id == (Int32)(cmbFamilia.SelectedValue)).ToList();
                    ListarProductos();
                }
                else
                {
                    ListarAllProductos();
                }
            }
            context.Dispose();
            CookiesBusquedaActual = CookiesBusqueda.Combo;
        }



        private void botonBarraImprimir_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            if (productoGrillaStandard.Rows.Count > 0)
            {

                SaveFileDialog sfdNotaPedido = new SaveFileDialog();
                sfdNotaPedido.Title = "Exportar";
                sfdNotaPedido.DefaultExt = "xlsx";
                sfdNotaPedido.Filter = "Archivo de Excel (*.xlsx)|*.xlsx";
                sfdNotaPedido.FileName = "Productos";
                //sfdNotaPedido.CheckFileExists = true;


                if (sfdNotaPedido.ShowDialog() == DialogResult.OK)
                {
                    bgExportar.RunWorkerAsync(sfdNotaPedido.FileName);
                    wait = new frmWaitImport();
                    wait.Maximo(productoGrillaStandard.Rows.Count);
                    wait.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Realise una busqueda", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
            Cursor.Current = Cursors.Default;
        }        

        private void productoGrillaStandard_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            MostrarDetalle((Int32)productoGrillaStandard.SelectedRows[0].Cells["Id"].Value);
        }

        private void botonBarraBuscar_Click(object sender, EventArgs e)
        {
            Accion_Buscar();
        }

        private void ABMProductos_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F2:
                    Accion_Agregar();
                    break;
                case Keys.F4:
                    Accion_Editar();
                    break;
                case Keys.F6:
                    Accion_Eliminar();
                    break;
            }
        }

        void MostrarDetalle(Int32 idProducto)
        {
            VenetoDigital.UI.Productos.frmDetalleProductos frmdetalleproductos = new Productos.frmDetalleProductos(idProducto);
            frmdetalleproductos.ShowDialog();
            ListarProductos();

        }

        private void bgExportar_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            ResultadoEntity resulta = new ResultadoEntity();
            try
            {

                string path = e.Argument.ToString();
               
                //borro si es que existe
                File.Delete(path);

                // Create the file using the FileInfo object
                var file = new FileInfo(path);

                // Create the package and make sure you wrap it in a using statement
                using (var package = new ExcelPackage(file))
                {

                    // add a new worksheet to the empty workbook
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Veneto - " + DateTime.Now.ToShortDateString());
                    int rowNumber = 2;
                    int column = 1;

                    //string[] filtrar = { "Id" };

                    ////agrego los headers
                    foreach (DataGridViewColumn cl in productoGrillaStandard.Columns)
                    {
                        //if (!filtrar.Contains(cl.HeaderText))
                        //{
                        worksheet.Cells[1, column].Value = cl.HeaderText;
                        column++;
                        //}
                    }




                    foreach (DataGridViewRow rw in productoGrillaStandard.Rows)
                    {
                        int colGrid = 0;
                        for (int i = 1; i < (column - 2); i++)
                        {
                            worksheet.Cells[rowNumber, i].Value = rw.Cells[colGrid].Value.ToString();
                            colGrid++;
                        }

                        bgExportar.ReportProgress(rowNumber, false);
                        rowNumber++;
                    }


                    //Ok now format the first row of the heade, but only the first two columns;
                    using (var range = worksheet.Cells[1, 1, 1, (column - 1)])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(Color.Gray);
                        range.Style.Font.Color.SetColor(Color.WhiteSmoke);
                        range.Style.ShrinkToFit = false;
                    }

                    // Fit the columns according to its content
                    for (int i = 1; i < (column - 2); i++)
                    {
                        worksheet.Column(i).AutoFit();
                    }

                    worksheet.Column(1).Hidden = true;



                    //worksheet.Column(3).Style.Numberformat.Format = "dd/mm/YYYY";

                    // --------- Data and styling goes here -------------- //
                    bgExportar.ReportProgress(0, true);
                    package.Save();

                }

                resulta.Ok = true;
                resulta.Mensaje = "Excell Exportado correctamente";
            }
            catch (Exception ex)
            {
                resulta.Ok = false;
                resulta.Mensaje = ex.Message;
                ErrorBiz.SaveError(ex, "exportacion " + this.Name, Global.Usuario);
            }


            e.Result = resulta;
        }

        private void bgExportar_ProgressChanged(object sender, System.ComponentModel.ProgressChangedEventArgs e)
        {
            if (Convert.ToBoolean(e.UserState))
                wait.Mesaje();
            else
                wait.PerformStep();
        }

        private void bgExportar_RunWorkerCompleted(object sender, System.ComponentModel.RunWorkerCompletedEventArgs e)
        {
            wait.Close();

            ResultadoEntity res = (ResultadoEntity)e.Result;
            if (res.Ok)
                MessageBox.Show(res.Mensaje, "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(res.Mensaje, "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
