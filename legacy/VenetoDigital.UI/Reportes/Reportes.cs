using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using VenetoDigital.Busines;

namespace VenetoDigital.UI.Reportes
{
    public static class Reportes
    {
        public static void ReporteCierreZ(decimal egresos, decimal ingresos, decimal movimientosmovil, decimal ventasMostrador, decimal tarjetas, decimal bonos, decimal total, decimal ventasdeliVery)
        {
            try
            {

                SaveFileDialog sfdNotaPedido = new SaveFileDialog();
                sfdNotaPedido.Title = "Exportar";
                sfdNotaPedido.DefaultExt = "xlsx";
                sfdNotaPedido.Filter = "Archivo de Excel (*.xlsx)|*.xlsx";
                sfdNotaPedido.FileName = "reporte de ventas";
                //sfdNotaPedido.CheckFileExists = true

                if (sfdNotaPedido.ShowDialog() == DialogResult.OK)
                {

                    //borro si es que existe
                    File.Delete(sfdNotaPedido.FileName);

                    // Create the file using the FileInfo object
                    var file = new FileInfo(sfdNotaPedido.FileName);

                    // Create the package and make sure you wrap it in a using statement
                    using (var package = new ExcelPackage(file))
                    {

                        // add a new worksheet to the empty workbook
                        ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Veneto - " + DateTime.Now.ToShortDateString());


                        worksheet.Cells[1, 1].Value = "EGRESOS";
                        worksheet.Cells[1, 2].Value = "INGRESOS";
                        worksheet.Cells[1, 3].Value = "MOVIMIENTOS MOVILSOS";
                        worksheet.Cells[1, 4].Value = "VENTA MOSTRADOR";
                        worksheet.Cells[1, 5].Value = "TARJETAS";
                        worksheet.Cells[1, 6].Value = "BONOS";
                        worksheet.Cells[1, 7].Value = "VENTAS DELIVERY";
                        worksheet.Cells[1, 8].Value = "TOTAL";





                        worksheet.Cells[2, 1].Value = egresos.ToString();
                        worksheet.Cells[2, 2].Value = ingresos.ToString();
                        worksheet.Cells[2, 3].Value = movimientosmovil.ToString();
                        worksheet.Cells[2, 4].Value = ventasMostrador.ToString();
                        worksheet.Cells[2, 5].Value = tarjetas.ToString();
                        worksheet.Cells[2, 6].Value = bonos.ToString();
                        worksheet.Cells[2, 7].Value = ventasdeliVery.ToString();
                        worksheet.Cells[2, 8].Value = total.ToString();



                        //Ok now format the first row of the heade, but only the first two columns;
                        using (var range = worksheet.Cells[1, 1, 1, 8])
                        {
                            range.Style.Font.Bold = true;
                            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            range.Style.Fill.BackgroundColor.SetColor(Color.Gray);
                            range.Style.Font.Color.SetColor(Color.WhiteSmoke);
                            range.Style.ShrinkToFit = false;
                        }

                        // Fit the columns according to its content
                        for (int i = 1; i < 9; i++)
                        {
                            worksheet.Column(i).AutoFit();
                        }


                        //worksheet.Column(3).Style.Numberformat.Format = "########";

                        // --------- Data and styling goes here -------------- //

                        package.Save();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorBiz.SaveError(ex, "exportacion reporte de caja chica", Global.Usuario);
            }

        }

        internal static void ExportarInformeBonos(DataTable tablaImpresion)
        {
            SaveFileDialog sfdNotaPedido = new SaveFileDialog();
            sfdNotaPedido.Title = "Exportar";
            sfdNotaPedido.DefaultExt = "xlsx";
            sfdNotaPedido.Filter = "Archivo de Excel (*.xlsx)|*.xlsx";
            sfdNotaPedido.FileName = "Informe bonos";
            //sfdNotaPedido.CheckFileExists = true

            try
            {

                if (sfdNotaPedido.ShowDialog() == DialogResult.OK)
                {

                    //borro si es que existe
                    File.Delete(sfdNotaPedido.FileName);

                    // Create the file using the FileInfo object
                    var file = new FileInfo(sfdNotaPedido.FileName);

                    // Create the package and make sure you wrap it in a using statement
                    using (var package = new ExcelPackage(file))
                    {

                        // add a new worksheet to the empty workbook
                        ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Veneto - " + DateTime.Now.ToShortDateString());

                        worksheet.Cells[1, 1].Value = "Importe";
                        worksheet.Cells[1, 2].Value = "NombreApellido";
                        worksheet.Cells[1, 3].Value = "Fecha";
                        worksheet.Cells[1, 4].Value = "Legajo";
                        worksheet.Cells[1, 5].Value = "Email";

                        int rowNumber = 2;
                        foreach (DataRow rw in tablaImpresion.Rows)
                        {
                            worksheet.Cells[rowNumber, 1].Value = rw[0].ToString();
                            worksheet.Cells[rowNumber, 2].Value = rw[1].ToString();
                            worksheet.Cells[rowNumber, 3].Value = rw[2].ToString();
                            worksheet.Cells[rowNumber, 4].Value = rw[3].ToString();
                            worksheet.Cells[rowNumber, 5].Value = rw[4].ToString();


                            rowNumber++;
                        }


                        using (var range = worksheet.Cells[1, 1, 1, 5])
                        {
                            range.Style.Font.Bold = true;
                            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            range.Style.Fill.BackgroundColor.SetColor(Color.Gray);
                            range.Style.Font.Color.SetColor(Color.WhiteSmoke);
                            range.Style.ShrinkToFit = false;
                        }


                        // Fit the columns according to its content
                        for (int i = 1; i < 6; i++)
                        {
                            worksheet.Column(i).AutoFit();
                        }



                        package.Save();

                    }


                }
            }


            catch (Exception ex)
            {

                ErrorBiz.SaveError(ex, "exportacion consultamovimeintos ", Global.Usuario);
            }

        }

        internal static void ConsultaMovimientos(DataTable tablaImpresion, DateTime fechaDesde, DateTime fechaHasta)
        {
            SaveFileDialog sfdNotaPedido = new SaveFileDialog();
            sfdNotaPedido.Title = "Exportar";
            sfdNotaPedido.DefaultExt = "xlsx";
            sfdNotaPedido.Filter = "Archivo de Excel (*.xlsx)|*.xlsx";
            sfdNotaPedido.FileName = "reporte de ventas";
            //sfdNotaPedido.CheckFileExists = true

            try
            {

                if (sfdNotaPedido.ShowDialog() == DialogResult.OK)
                {

                    //borro si es que existe
                    File.Delete(sfdNotaPedido.FileName);

                    // Create the file using the FileInfo object
                    var file = new FileInfo(sfdNotaPedido.FileName);

                    // Create the package and make sure you wrap it in a using statement
                    using (var package = new ExcelPackage(file))
                    {

                        // add a new worksheet to the empty workbook
                        ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Veneto - " + DateTime.Now.ToShortDateString());


                        worksheet.Cells[1, 1].Value = "FechaDesde";
                        worksheet.Cells[1, 2].Value = "FechaHasta";
                        worksheet.Cells[2, 1].Value = fechaDesde.ToShortDateString();
                        worksheet.Cells[2, 2].Value = fechaHasta.ToShortDateString();



                        worksheet.Cells[4, 1].Value = "FechaApertura";
                        worksheet.Cells[4, 2].Value = "FechaCierre";
                        worksheet.Cells[4, 3].Value = "MontoInicial";
                        worksheet.Cells[4, 4].Value = "MontoFinal";
                        worksheet.Cells[4, 5].Value = "Ventas";
                        worksheet.Cells[4, 6].Value = "Gastos";
                        worksheet.Cells[4, 7].Value = "Ingresos";
                        worksheet.Cells[4, 8].Value = "Moviles";


                        int rowNumber = 5;
                        foreach (DataRow rw in tablaImpresion.Rows)
                        {
                            worksheet.Cells[rowNumber, 1].Value = rw[0].ToString();
                            worksheet.Cells[rowNumber, 2].Value = rw[1].ToString();
                            worksheet.Cells[rowNumber, 3].Value = rw[2].ToString();
                            worksheet.Cells[rowNumber, 4].Value = rw[3].ToString();
                            worksheet.Cells[rowNumber, 5].Value = rw[4].ToString();
                            worksheet.Cells[rowNumber, 6].Value = rw[5].ToString();
                            worksheet.Cells[rowNumber, 7].Value = rw[6].ToString();
                            worksheet.Cells[rowNumber, 8].Value = rw[7].ToString();

                            rowNumber++;
                        }


                        //Ok now format the first row of the heade, but only the first two columns;
                        using (var range = worksheet.Cells[1, 1, 1, 2])
                        {
                            range.Style.Font.Bold = true;
                            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            range.Style.Fill.BackgroundColor.SetColor(Color.Gray);
                            range.Style.Font.Color.SetColor(Color.WhiteSmoke);
                            range.Style.ShrinkToFit = false;
                        }




                        using (var range = worksheet.Cells[4, 1, 4, 8])
                        {
                            range.Style.Font.Bold = true;
                            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            range.Style.Fill.BackgroundColor.SetColor(Color.Gray);
                            range.Style.Font.Color.SetColor(Color.WhiteSmoke);
                            range.Style.ShrinkToFit = false;
                        }


                        // Fit the columns according to its content
                        for (int i = 1; i < 10; i++)
                        {
                            worksheet.Column(i).AutoFit();
                        }

                        //worksheet.Column(1).Hidden = true;



                        //worksheet.Column(3).Style.Numberformat.Format = "dd/mm/YYYY";

                        // --------- Data and styling goes here -------------- //

                        package.Save();

                    }


                }
            }


            catch (Exception ex)
            {

                ErrorBiz.SaveError(ex, "exportacion consultamovimeintos ", Global.Usuario);
            }




        }

        internal static void ExportarDatatable(DataTable tablaImpresion, string nombre, bool mostrarCountyTotalPrecio = false, decimal TotalPrecio = 0)
        {
            SaveFileDialog sfdNotaPedido = new SaveFileDialog();
            sfdNotaPedido.Title = "Exportar";
            sfdNotaPedido.DefaultExt = "xlsx";
            sfdNotaPedido.Filter = "Archivo de Excel (*.xlsx)|*.xlsx";
            sfdNotaPedido.FileName = nombre;
            //sfdNotaPedido.CheckFileExists = true

            try
            {

                if (sfdNotaPedido.ShowDialog() == DialogResult.OK)
                {

                    //borro si es que existe
                    File.Delete(sfdNotaPedido.FileName);

                    // Create the file using the FileInfo object
                    var file = new FileInfo(sfdNotaPedido.FileName);

                    // Create the package and make sure you wrap it in a using statement
                    using (var package = new ExcelPackage(file))
                    {

                        // add a new worksheet to the empty workbook
                        ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Veneto - " + DateTime.Now.ToShortDateString());

                        int col = 1;
                        foreach (DataColumn dc in tablaImpresion.Columns)
                        {
                            worksheet.Cells[1, col].Value = dc.ColumnName;
                            col++;
                        }


                        int excellrow = 2;
                        int colum = 0;



                        foreach (DataRow rw in tablaImpresion.Rows)
                        {
                            colum = 0;

                            for (int i = 1; i <= col - 1; i++)
                            {
                                worksheet.Cells[excellrow, i].Value = rw[colum].ToString();
                                colum++;
                            }

                            excellrow++;
                        }

                        if (mostrarCountyTotalPrecio)
                        {
                            excellrow++;

                            int start = worksheet.Dimension.Start.Row;
                            int end = worksheet.Dimension.End.Row;

                            worksheet.Cells[excellrow, 1].Value = " Total de registros: " + (end - start);
                            
                            excellrow++;

                            worksheet.Cells[excellrow, 1].Value = " Importe Total: " + TotalPrecio.ToString("C2");


                            using (var range = worksheet.Cells[excellrow -1, 1, excellrow, 1])
                            {
                                range.Style.Font.Bold = true;
                                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                range.Style.Fill.BackgroundColor.SetColor(Color.Gray);
                                range.Style.Font.Color.SetColor(Color.WhiteSmoke);
                                range.Style.ShrinkToFit = false;
                            }
                        }

                        using (var range = worksheet.Cells[1, 1, 1, tablaImpresion.Columns.Count])
                        {
                            range.Style.Font.Bold = true;
                            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            range.Style.Fill.BackgroundColor.SetColor(Color.Gray);
                            range.Style.Font.Color.SetColor(Color.WhiteSmoke);
                            range.Style.ShrinkToFit = false;
                        }


                        // Fit the columns according to its content
                        for (int i = 1; i < (tablaImpresion.Columns.Count + 1); i++)
                        {
                            worksheet.Column(i).AutoFit();
                        }

                        package.Save();

                    }


                }
            }


            catch (Exception ex)
            {

                ErrorBiz.SaveError(ex, "exportacion consultamovimeintos ", Global.Usuario);
            }

        }

        public static void InformesRetiros(DataTable tablaImpresion)
        {
            SaveFileDialog sfdNotaPedido = new SaveFileDialog();
            sfdNotaPedido.Title = "Exportar";
            sfdNotaPedido.DefaultExt = "xlsx";
            sfdNotaPedido.Filter = "Archivo de Excel (*.xlsx)|*.xlsx";
            sfdNotaPedido.FileName = "Informe de retiros";
            //sfdNotaPedido.CheckFileExists = true

            try
            {

                if (sfdNotaPedido.ShowDialog() == DialogResult.OK)
                {

                    //borro si es que existe
                    File.Delete(sfdNotaPedido.FileName);

                    // Create the file using the FileInfo object
                    var file = new FileInfo(sfdNotaPedido.FileName);

                    // Create the package and make sure you wrap it in a using statement
                    using (var package = new ExcelPackage(file))
                    {

                        // add a new worksheet to the empty workbook
                        ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Veneto - " + DateTime.Now.ToShortDateString());

                        worksheet.Cells[1, 1].Value = "Concepto";
                        worksheet.Cells[1, 2].Value = "Fecha";
                        worksheet.Cells[1, 3].Value = "Autoriza";
                        worksheet.Cells[1, 4].Value = "Retira";
                        worksheet.Cells[1, 5].Value = "Item";
                        worksheet.Cells[1, 6].Value = "Cantidad";
                        worksheet.Cells[1, 7].Value = "Importe";

                        int rowNumber = 2;
                        foreach (DataRow rw in tablaImpresion.Rows)
                        {
                            worksheet.Cells[rowNumber, 1].Value = rw[0].ToString();
                            worksheet.Cells[rowNumber, 2].Value = rw[1].ToString();
                            worksheet.Cells[rowNumber, 3].Value = rw[2].ToString();
                            worksheet.Cells[rowNumber, 4].Value = rw[3].ToString();
                            worksheet.Cells[rowNumber, 5].Value = rw[4].ToString();
                            worksheet.Cells[rowNumber, 6].Value = rw[5].ToString();
                            worksheet.Cells[rowNumber, 7].Value = rw[6].ToString();

                            rowNumber++;
                        }




                        using (var range = worksheet.Cells[1, 1, 1, 7])
                        {
                            range.Style.Font.Bold = true;
                            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            range.Style.Fill.BackgroundColor.SetColor(Color.Gray);
                            range.Style.Font.Color.SetColor(Color.WhiteSmoke);
                            range.Style.ShrinkToFit = false;
                        }


                        // Fit the columns according to its content
                        for (int i = 1; i < 7; i++)
                        {
                            worksheet.Column(i).AutoFit();
                        }



                        package.Save();

                    }


                }
            }


            catch (Exception ex)
            {

                ErrorBiz.SaveError(ex, "exportacion consultamovimeintos ", Global.Usuario);
            }

        }

        public static void ReportePlanilla(DataTable dataTable)
        {
            SaveFileDialog sfdNotaPedido = new SaveFileDialog();
            sfdNotaPedido.Title = "Exportar";
            sfdNotaPedido.DefaultExt = "xlsx";
            sfdNotaPedido.Filter = "Archivo de Excel (*.xlsx)|*.xlsx";
            sfdNotaPedido.FileName = "Reporte de Planilla";
            //sfdNotaPedido.CheckFileExists = true

            try
            {

                if (sfdNotaPedido.ShowDialog() == DialogResult.OK)
                {

                    //borro si es que existe
                    File.Delete(sfdNotaPedido.FileName);

                    // Create the file using the FileInfo object
                    var file = new FileInfo(sfdNotaPedido.FileName);

                    // Create the package and make sure you wrap it in a using statement
                    using (var package = new ExcelPackage(file))
                    {

                        // add a new worksheet to the empty workbook
                        ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Veneto - " + DateTime.Now.ToShortDateString());

                        worksheet.Cells[1, 1].Value = "FormaPago";
                        worksheet.Cells[1, 2].Value = "Estado";
                        worksheet.Cells[1, 3].Value = "IdPlanilla";
                        worksheet.Cells[1, 4].Value = "Total";
                        worksheet.Cells[1, 5].Value = "Cliente";
                        worksheet.Cells[1, 6].Value = "Movil";
                        worksheet.Cells[1, 7].Value = "HoraEntrega";
                        worksheet.Cells[1, 8].Value = "HoraPedido";
                        worksheet.Cells[1, 8].Value = "Domicilio";
                        worksheet.Cells[1, 8].Value = "TotalPlanilla";


                        int rowNumber = 2;
                        foreach (DataRow rw in dataTable.Rows)
                        {
                            worksheet.Cells[rowNumber, 1].Value = rw[1].ToString();
                            worksheet.Cells[rowNumber, 2].Value = rw[2].ToString();
                            worksheet.Cells[rowNumber, 3].Value = rw[3].ToString();
                            worksheet.Cells[rowNumber, 4].Value = rw[4].ToString();
                            worksheet.Cells[rowNumber, 5].Value = rw[5].ToString();
                            worksheet.Cells[rowNumber, 6].Value = rw[6].ToString();
                            worksheet.Cells[rowNumber, 7].Value = rw[7].ToString();
                            worksheet.Cells[rowNumber, 8].Value = rw[8].ToString();
                            worksheet.Cells[rowNumber, 9].Value = rw[8].ToString();
                            worksheet.Cells[rowNumber, 10].Value = rw[8].ToString();

                            rowNumber++;
                        }


                        using (var range = worksheet.Cells[1, 1, 1, 12])
                        {
                            range.Style.Font.Bold = true;
                            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            range.Style.Fill.BackgroundColor.SetColor(Color.Gray);
                            range.Style.Font.Color.SetColor(Color.WhiteSmoke);
                            range.Style.ShrinkToFit = false;
                        }


                        // Fit the columns according to its content
                        for (int i = 1; i < 12; i++)
                        {
                            worksheet.Column(i).AutoFit();
                        }

                        package.Save();
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorBiz.SaveError(ex, "exportacion consultamovimeintos ", Global.Usuario);
            }

        }
    }
}
