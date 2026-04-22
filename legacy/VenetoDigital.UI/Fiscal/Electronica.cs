using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using VenetoDigital.EF.Partial_Clasess;
using VenetoDigital.Fiscal.Entities;
using VenetoDigital.UI.Fiscal.Services;
using VenetoDigital.UI.ImpresionComandas;

namespace VenetoDigital.UI.Fiscal
{
    public class Electronica : IFiscalStrategy
    {
        private readonly IPrint Print;
        private readonly IInvoiceService InvoiceService;

        public Electronica(IPrint print)
        {
            Print = print;
            InvoiceService = new InvoiceService();
        }

        public ReturnEntity CierreX()
        {
            return new ReturnEntity() { Estado = true, Cierrre_X = true };
        }

        public ReturnEntity CierreZ(string total)
        {
            if (string.IsNullOrEmpty(total) || total == "0")
                return new ReturnEntity() { Estado = false, Cierrre_Z = false, MensajeError = "No hay ventas para el cierre de caja", TotalCierre = total };


            return new ReturnEntity() { Estado = true, Cierrre_Z = true, TotalCierre = total };
        }

        public ReturnEntity GuardarConfiguraciones(IDictionary<string, string> keyValuePairs)
        {
            List<Config> configs = new List<Config>();

            foreach (var item in keyValuePairs)
            {
                configs.Add(new Config()
                {
                    Id = item.Key,
                    Value = item.Value
                });
            }

            var response = InvoiceService.UpdateConfig(configs);

            if (response)
                return new ReturnEntity()
                {
                    Estado = true,
                    MensajeError = "",
                };
            else
                return new ReturnEntity()
                {
                    Estado = false,
                    MensajeError = "Error al guardar configuraciones",
                };
        }

        public ReturnEntity ImpresionNoFiscal(string texto)
        {
            throw new NotImplementedException();
        }

        public ReturnEntity ImpresionNoFiscalResumenZ(List<VentaFiscal> lista)
        {

            /*
             * EL OPEN NO  FISCAL ACEPTA REGISTRO DE 40 CHAR POR RENGLON
             */

            ArrayList c = new ArrayList
            {
                "Informe PLU Z",
                "PRODUCTO:                         CANT.",
                "=======================================",
            };

            foreach (VentaFiscal v in lista)
            {
                string linea = (v.Producto + v.Cantidad.ToString().PadLeft(6, ' ')).Substring(0, 40);
                c.Add(linea);
            }


            PrintResult p = Print.PrintGeneric(c);


            return new ReturnEntity() { Imprimio_OK = p.Estado };
        }

        public ReturnEntity ImpresionNoFiscalTotales(decimal _total, decimal _apertura, decimal _efectivo, decimal _tarjeta, decimal _egresos, decimal _ingresos, decimal mercadoPago)
        {

            ArrayList c = new ArrayList
            {
                "*** CIERRE X ***",
                "fecha: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                ("APERTURA:".PadRight(30, ' ') + _apertura.ToString("C2").PadLeft(10, ' ')).Substring(0, 40),             
                ("EGRESOS:".PadRight(30, ' ') + _egresos.ToString("C2").PadLeft(10, ' ')).Substring(0, 40),
                ("INGRESOS:".PadRight(30, ' ') + _ingresos.ToString("C2").PadLeft(10, ' ')).Substring(0, 40),              
                ("TARJETAS:".PadRight(30, ' ') + _tarjeta.ToString("C2").PadLeft(10, ' ')).Substring(0, 40),
                ("EFECTIVO:".PadRight(30, ' ') + _efectivo.ToString("C2").PadLeft(10, ' ')).Substring(0, 40),
                ("MERCADO PAGO:".PadRight(30, ' ') + mercadoPago.ToString("C2").PadLeft(10, ' ')).Substring(0, 40),
                "=======================================",
                ("TOTAL:".PadRight(30, ' ') + _total.ToString("C2").PadLeft(10, ' ')).Substring(0, 40)
            };
            ;

            PrintResult p = Print.PrintGeneric(c);

            return new ReturnEntity()
            {
                Estado = p.Estado,
                MensajeError = p.MensajeError,
                Imprimio_OK = p.Estado
            };
        }

        public ReturnEntity ImpresionNoFiscalTotalZ(decimal _total)
        {
            ArrayList c = new ArrayList
            {
                "*** CAJA DIARIA - Cierre Z ***",
                "=======================================",
                "FECHA: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                "SUCURSAL: " +  FiscalInfo.Default.DomicilioComercial,
                "=======================================",
                "TOTAL FISCAL: " + _total.ToString("C2", new CultureInfo("es-AR")),
                "PUNTO DE VENTA: " + FiscalInfo.Default.PuntoVentaShort,
            };



            PrintResult p = Print.PrintGeneric(c);

            return new ReturnEntity()
            {
                Estado = p.Estado,
                MensajeError = p.MensajeError,
                Imprimio_OK = p.Estado
            };
        }

        public ReturnEntity ImprimirFiscal(DatosPedido pedido)
        {

            Invoice invoice = new Invoice
            {
                Importe = pedido.PrecioTotal,
                Observaciones = pedido.Observacion,
                Items = new List<Item>()
            };

            try
            {
                //ITEMS
                foreach (DatosItem item in pedido.DatosItem)
                {
                    string descripcion = string.Empty;
                    if (string.IsNullOrEmpty(item.DescripcionAbreviada))
                    {
                        descripcion = item.ProductoNombre.ToLower();
                        if (descripcion.Length > 20)
                            descripcion = descripcion.Substring(0, 20);
                    }
                    else
                    {
                        descripcion = item.DescripcionAbreviada.ToLower();
                        if (descripcion.Length > 20)
                            descripcion = descripcion.Substring(0, 20);
                    }

                    invoice.Items.Add(new Item()
                    {
                        UnidadesMtx = 1,
                        CodigoMtx = Invoice.CodigoMtx,
                        Codigo = item.ProductoCodigo,
                        Descripcion = descripcion,
                        CodigoUnidadMedida = 1, // Valor Fijo, pueden ser diferentes valores
                        Cantidad = (short)item.Cantidad,
                        PrecioUnitario = item.PrecioUnitario
                    });

                }
            }
            catch (Exception ex)
            {
                return new ReturnEntity()
                {
                    Imprimio_OK = false,
                    Estado = false,
                    MensajeError = "Error al imprimir el ticket fiscal, revisar los datos de los productos. Error: " + ex.Message,
                };
            }



            if (invoice.Importe == 0 || invoice.Items.Count == 0)
            {
                return new ReturnEntity()
                {
                    Imprimio_OK = false,
                    Estado = false,
                    MensajeError = "Error al imprimir el ticket fiscal: El importe o los items no pueden ser 0",
                };
            }


            var response = InvoiceService.CreateInvoice(invoice);

            if (response.Result?.Invoice?.CAE > 0)
            {

                //IMPRIMIR TICKET
                Print fiscalPrintService = new Print();

                fiscalPrintService.PrintFacturaElectronica(pedido, response.Result.Invoice.CAE, response.Result.Invoice.NumeroComprobante, PrintInfo.GetInfo(), response.Result.Invoice.CAEFechaVencimiento);


                return new ReturnEntity()
                {
                    Imprimio_OK = true,
                    CAE = response.Result.Invoice.CAE,
                    NumeroComprobante = response.Result.Invoice.NumeroComprobante,
                    Estado = true,
                    MensajeError = "",
                };
            }
            else
            {
                string mensaje = string.Empty;
                if (response.Result?.Errors?.Count > 0)
                {
                    foreach (var error in response.Result.Errors)
                    {
                        mensaje += error.Message + " " + error.Code;
                    }
                }
                else
                    mensaje = "error inesperado";

                return new ReturnEntity()
                {
                    Imprimio_OK = false,
                    Estado = false,
                    MensajeError = mensaje,
                };
            }

        }
        public ReturnEntity SetearUsuarioenTiquetFiscal(string nombre)
        {
            return new ReturnEntity() { Estado = true };
        }

        public ReturnEntity SetOrGetEncabezadoyColaTiquetFiscal(ref Dictionary<int, string> dic, string action)
        {
            throw new NotImplementedException();
        }

        public ReturnEntity StatusConRespuestas()
        {
            throw new NotImplementedException();
        }

    }
}
