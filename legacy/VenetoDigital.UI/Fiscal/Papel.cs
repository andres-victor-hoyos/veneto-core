using EPSON_Impresora_Fiscal;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using VenetoDigital.EF.Partial_Clasess;
using VenetoDigital.Fiscal.Entities;

namespace VenetoDigital.UI.Fiscal
{
    public class Papel : IFiscalStrategy
    {
        private readonly PrinterFiscal fiscal;
        public Papel()
        {
            fiscal = new PrinterFiscal
            {
                PortNumber = Convert.ToInt16(Seteos.Default.FiscalPuerto.Substring(3, 1)),
                MessagesOn = Seteos.Default.messagesOn
            };
        }

        public ReturnEntity StatusConRespuestas()
        {
            string statusType = "N";
            bool estado = fiscal.Status(statusType);
            string answer = GetAnswer();
            ReturnEntity retur = new ReturnEntity(answer, estado, estado);
            return retur;
        }

        private string GetAnswer()
        {
            StringBuilder sb = new StringBuilder();
            if (!string.IsNullOrEmpty(fiscal.AnswerField_3))
            {
                _ = sb.AppendLine(fiscal.AnswerField_3);
            }

            if (!string.IsNullOrEmpty(fiscal.AnswerField_4))
            {
                _ = sb.AppendLine(fiscal.AnswerField_4);
            }

            if (!string.IsNullOrEmpty(fiscal.AnswerField_5))
            {
                _ = sb.AppendLine(fiscal.AnswerField_5);
            }

            if (!string.IsNullOrEmpty(fiscal.AnswerField_6))
            {
                _ = sb.AppendLine(fiscal.AnswerField_6);
            }

            if (!string.IsNullOrEmpty(fiscal.AnswerField_7))
            {
                _ = sb.AppendLine(fiscal.AnswerField_7);
            }

            if (!string.IsNullOrEmpty(fiscal.AnswerField_8))
            {
                _ = sb.AppendLine(fiscal.AnswerField_8);
            }

            if (!string.IsNullOrEmpty(fiscal.AnswerField_9))
            {
                _ = sb.AppendLine(fiscal.AnswerField_9);
            }

            if (!string.IsNullOrEmpty(fiscal.AnswerField_10))
            {
                _ = sb.AppendLine(fiscal.AnswerField_10);
            }

            if (!string.IsNullOrEmpty(fiscal.AnswerField_11))
            {
                _ = sb.AppendLine(fiscal.AnswerField_11);
            }

            if (!string.IsNullOrEmpty(fiscal.AnswerField_12))
            {
                _ = sb.AppendLine(fiscal.AnswerField_12);
            }

            if (!string.IsNullOrEmpty(fiscal.AnswerField_13))
            {
                _ = sb.AppendLine(fiscal.AnswerField_13);
            }

            if (!string.IsNullOrEmpty(fiscal.AnswerField_14))
            {
                _ = sb.AppendLine(fiscal.AnswerField_14);
            }

            if (!string.IsNullOrEmpty(fiscal.AnswerField_15))
            {
                _ = sb.AppendLine(fiscal.AnswerField_15);
            }

            if (!string.IsNullOrEmpty(fiscal.AnswerField_16))
            {
                _ = sb.AppendLine(fiscal.AnswerField_16);
            }

            if (!string.IsNullOrEmpty(fiscal.AnswerField_17))
            {
                _ = sb.AppendLine(fiscal.AnswerField_17);
            }

            if (!string.IsNullOrEmpty(fiscal.AnswerField_18))
            {
                _ = sb.AppendLine(fiscal.AnswerField_18);
            }

            if (!string.IsNullOrEmpty(fiscal.AnswerField_19))
            {
                _ = sb.AppendLine(fiscal.AnswerField_19);
            }

            return sb.ToString();
        }

        public ReturnEntity ImprimirFiscal(DatosPedido pedido)
        {
            try
            {
                string statusType = "N";
                if (fiscal.Status(statusType))
                {
                    /*Realiza la apertura de los cajones de dinero. Recibe:
                        Número de cajón de dinero                     */
                    string cajon = "1";
                    bool openCaja = fiscal.OpenCashDrawer(cajon);

                    //ABRO EL TIQUET
                    /*Realiza la apertura de un ticket fiscal.
                        Recibe:
                        Tipo de almacenamiento de los datos en la memoria: G=Completo; C=Normal  */
                    string storageDataType = "C";
                    bool openTiquet = fiscal.OpenTicket(storageDataType);

                    //MANDO ITEMS
                    foreach (DatosItem item in pedido.DatosItem)
                    {
                        if (item.IsPromo)
                        {
                            string descripcionPromo = item.PromoNombre.ToLower();
                            if (descripcionPromo.Length > 20)
                            {
                                descripcionPromo = descripcionPromo.Substring(0, 20);
                            }

                            string quantityPromo = "00001000";//TIENE QUE SER LA CANTIDAD + 3 CEROS
                            string unitPricePromo = DecimalToFiscal(item.PrecioPromo);
                            string ivaPromo = "2100"; //IVA
                            /*  PARAMETRO CUALIFIER
                                'M'= 0x4d, Monto agregado de mercaderia o item de venta, SUMA.
                                'm'= 0x6d, anula item vendido, RESTA.
                                'R'= 0x52, Bonificacion, RESTA.
                                'r'= 0x72, anula una bonificacion, SUMA.
                          
                                En caso de bonificacion, se antepone automaticamente la leyenda "BONIF" 
                                a la descripcion del articulo.*/
                            string cualifierPromo = "M";
                            string bundlePromo = "00001"; //TODO: verificar
                            string porcentualinternaltaxesPromo = "00000000";
                            bool sendTiquet = fiscal.SendTicketItem(descripcionPromo, quantityPromo,
                                unitPricePromo, ivaPromo, cualifierPromo, bundlePromo, porcentualinternaltaxesPromo, null);
                        }
                        else
                        {
                            string descripcion = string.Empty;
                            if (string.IsNullOrEmpty(item.DescripcionAbreviada))
                            {
                                descripcion = item.ProductoNombre.ToLower();
                                if (descripcion.Length > 20)
                                {
                                    descripcion = descripcion.Substring(0, 20);
                                }
                            }
                            else
                            {
                                descripcion = item.DescripcionAbreviada.ToLower();
                                if (descripcion.Length > 20)
                                {
                                    descripcion = descripcion.Substring(0, 20);
                                }
                            }

                            string quantity = (item.Cantidad.ToString() + "000").PadLeft(8, '0');//TIENE QUE SER LA CANTIDAD + 3 CEROS  ==> 00002000 = 2 unidades
                            string unitPrice = DecimalToFiscal(item.PrecioUnitario);
                            string iva = "2100"; //IVA
                            /* Envía un Item en un ticket fiscal Recibe:
                                    Descripción del artículo.
                                    Cantidad.
                                    Precio unitario.
                                    Tasa de IVA.
                                    Calificador de item: M,m,R,r
                                    Cantidad de cultos
                                    Impuestos internos porcentuales
                                    Impuestos Internos Fijos (opcional)
                             
                              PARAMETRO CUALIFIER
                                'M'= 0x4d, Monto agregado de mercaderia o item de venta, SUMA.
                                'm'= 0x6d, anula item vendido, RESTA.
                                'R'= 0x52, Bonificacion, RESTA.
                                'r'= 0x72, anula una bonificacion, SUMA.
                          
                                En caso de bonificacion, se antepone automaticamente la leyenda "BONIF" 
                                a la descripcion del articulo.*/
                            string cualifier = "M";
                            string bundle = "00001";
                            string porcentualinternaltaxes = "00000000";
                            bool sendTiquet = fiscal.SendTicketItem(descripcion, quantity, unitPrice, iva, cualifier, bundle, porcentualinternaltaxes, null);
                        }
                    }

                    //MANDO PAGO
                    /*
                     * Envía un pago en un ticket fiscal Recibe:
                        Texto descriptivo del pago.
                        Monto a pagar.
                        Descripción del pago: T=Pago; t=Reversión del pago; D=Descuento; R=Recargo.
                     */
                    string pago = pedido.FormaDePago.ToUpper();
                    string amount = pedido.SumadePagos.Replace(".", "").Replace(",", "").PadLeft(9, '0');
                    string type = "T";
                    bool sendPago = fiscal.SendTicketPayment(pago, amount, type);

                    //MANDO DESCRIPCION EXTRA
                    //string extraDescrition = "VENETO.COM.AR";
                    //fiscal.SendExtraDescription(extraDescrition);

                    //CIERRO TICKET
                    bool closeTiquet = fiscal.CloseTicket();

                    //CORTO PAPEL
                    _ = fiscal.CutPaper();

                    //DEVUELVO RESULTADO
                    ReturnEntity ret = new ReturnEntity("", true, true);
                    return ret;
                }
                else
                {
                    ReturnEntity ret = new ReturnEntity("", false, false);
                    return ret;
                }
            }
            catch (Exception ex)
            {
                ReturnEntity ret = new ReturnEntity(ex.Message, false, false);
                return ret;
            }
        }

        private string DecimalToFiscal(decimal p)
        {
            NumberFormatInfo nfi = new NumberFormatInfo
            {
                CurrencyDecimalDigits = 2,
                NumberDecimalDigits = 2
            };
            return p.ToString("N", nfi).Replace(".", "").Replace(",", "").PadLeft(9, '0');//DOS DECIMALES EJ: $0.10 => "000000010"|| $25 => 000002500
        }

        public ReturnEntity SetearUsuarioenTiquetFiscal(string nombre)
        {
            ReturnEntity resultado = new ReturnEntity();
            try
            {
                string action = "S";
                string number = "11";
                string extraDescrition = "Cajero: " + nombre;
                _ = fiscal.SetGetHeaderTrailer(action, number, extraDescrition);
                resultado.Imprimio_OK = true;
                return resultado;
            }
            catch (Exception ex)
            {
                resultado.Imprimio_OK = false;
                resultado.MensajeError = ex.Message;
                return resultado;
            }
        }

        public ReturnEntity CierreX()
        {
            try
            {

                string type = "X";
                string Impresion = "P";
                bool ok = fiscal.CloseJournal(type, Impresion);

                ReturnEntity ret = new ReturnEntity
                {
                    Cierrre_X = ok
                };

                if (ok)
                {
                    ret.TotalCierre = fiscal.AnswerField_10;
                }

                return ret;

            }
            catch (Exception ex)
            {
                string mensaje = ex.Message + "  " + ex.InnerException?.Message + "  " + ex.InnerException?.Source + "  " + ex.InnerException?.StackTrace;
                ReturnEntity ret = new ReturnEntity(mensaje, false, false)
                {
                    Cierrre_X = false
                };
                return ret;
            }
        }

        /// <summary>
        /// Cierre z para impresoraas fiscales
        /// </summary>
        /// <param name="total">No es usado en esta implementacion del strategy</param>
        /// <returns></returns>
        public ReturnEntity CierreZ(string total)
        {
            try
            {
                string type = "Z";
                //string Impresion = "P";imprime el cierre X
                string Impresion = "N";//NO imprime el cierre X
                bool ok = fiscal.CloseJournal(type, Impresion);


                ReturnEntity ret = new ReturnEntity
                {
                    Cierrre_Z = ok
                };
                if (ok)
                {
                    ret.TotalCierre = fiscal.AnswerField_10;
                }

                return ret;

            }
            catch (Exception ex)
            {
                string mensaje = ex.Message + "  " + ex.InnerException?.Message + "  " + ex.InnerException?.Source + "  " + ex.InnerException?.StackTrace;
                ReturnEntity ret = new ReturnEntity(mensaje, false, false)
                {
                    Cierrre_Z = false
                };
                return ret;
            }
        }

        public ReturnEntity SetOrGetEncabezadoyColaTiquetFiscal(ref Dictionary<int, string> dic, string action)
        {
            //ACTION G => GET
            //ACTION S => SET
            ReturnEntity resultado = new ReturnEntity
            {
                Imprimio_OK = true
            };

            for (int contador = 1; contador <= 20; contador++)
            {
                try
                {
                    string number = contador.ToString();
                    bool b = fiscal.SetGetHeaderTrailer(action.ToUpper(), number, dic[contador].ToString());
                }
                catch (Exception ex)
                {
                    resultado.Imprimio_OK = false;
                    resultado.MensajeError = ex.Message;
                    return resultado;
                }
            }
            return resultado;
        }

        public ReturnEntity ImpresionNoFiscal(string texto)
        {
            try
            {
                string statusType = "N";
                if (fiscal.Status(statusType))
                {
                    _ = fiscal.OpenNoFiscal();
                    _ = fiscal.SendNoFiscalText(texto);


                    ReturnEntity ret = new ReturnEntity
                    {
                        Imprimio_OK = true
                    };
                    return ret;
                }
                else
                {
                    ReturnEntity ret = new ReturnEntity
                    {
                        Cierrre_X = false
                    };
                    return ret;
                }
            }
            catch (Exception ex)
            {
                string mensaje = ex.Message + "  " + ex.InnerException?.Message + "  " + ex.InnerException?.Source + "  " + ex.InnerException?.StackTrace;
                ReturnEntity ret = new ReturnEntity(mensaje, false, false)
                {
                    Cierrre_X = false,
                    MensajeError = ex.Message
                };
                return ret;
            }
            finally
            {
                _ = fiscal.CloseNoFiscal();
            }
        }

        public ReturnEntity ImpresionNoFiscalResumenZ(List<VentaFiscal> lista)
        {
            /*
             * EL OPEN NO  FISCAL ACEPTA REGISTRO DE 40 CHAR POR RENGLON
             */

            try
            {
                string statusType = "N";
                if (fiscal.Status(statusType))
                {
                    _ = fiscal.OpenNoFiscal();

                    string titulo = "Informe PLU Z";
                    _ = fiscal.SendNoFiscalText(titulo);

                    string espacio = " ";
                    _ = fiscal.SendNoFiscalText(espacio);

                    string detalle = "PRODUCTO:                         CANT.";
                    _ = fiscal.SendNoFiscalText(detalle);

                    string renglon = "=======================================";
                    _ = fiscal.SendNoFiscalText(renglon);

                    foreach (VentaFiscal v in lista)
                    {
                        string linea = (v.Producto + v.Cantidad.ToString().PadLeft(6, ' ')).Substring(0, 40);
                        _ = fiscal.SendNoFiscalText(linea);
                    }

                    ReturnEntity ret = new ReturnEntity
                    {
                        Imprimio_OK = true
                    };
                    return ret;
                }
                else
                {
                    ReturnEntity ret = new ReturnEntity
                    {
                        Cierrre_X = false
                    };
                    return ret;
                }
            }
            catch (Exception ex)
            {
                string mensaje = ex.Message + "  " + ex.InnerException?.Message + "  " + ex.InnerException?.Source + "  " + ex.InnerException?.StackTrace;
                ReturnEntity ret = new ReturnEntity(mensaje, false, false)
                {
                    Cierrre_X = false,
                    MensajeError = ex.Message
                };
                return ret;
            }
            finally
            {
                _ = fiscal.CloseNoFiscal();
            }
        }

        public ReturnEntity ImpresionNoFiscalTotalZ(decimal _total)
        {
            try
            {
                string statusType = "N";
                if (fiscal.Status(statusType))
                {
                    //TOTAL NO FISCAL
                    _ = fiscal.OpenNoFiscal();
                    string primeraLinea = "CAJA DIARIA";
                    string total = "TOTAL: " + _total.ToString("C2");

                    _ = fiscal.SendNoFiscalText(primeraLinea);
                    _ = fiscal.SendNoFiscalText(total);

                    ReturnEntity ret = new ReturnEntity
                    {
                        Imprimio_OK = true
                    };
                    return ret;
                }
                else
                {
                    ReturnEntity ret = new ReturnEntity
                    {
                        Cierrre_X = false
                    };
                    return ret;
                }

            }
            catch (Exception ex)
            {
                string mensaje = ex.Message + "  " + ex.InnerException?.Message + "  " + ex.InnerException?.Source + "  " + ex.InnerException?.StackTrace;
                ReturnEntity ret = new ReturnEntity(mensaje, false, false)
                {
                    Cierrre_X = false,
                    MensajeError = ex.Message
                };
                return ret;
            }
            finally
            {
                _ = fiscal.CloseNoFiscal();
            }
        }

        public ReturnEntity ImpresionNoFiscalTotales(decimal _total, decimal _apertura, decimal _efectivo, decimal _tarjeta, decimal _egresos, decimal _ingresos, decimal _mercadoPago)
        {

            /*
             * EL OPEN NO  FISCAL ACEPTA REGISTRO DE 40 CHAR POR RENGLON
             */

            try
            {
                string statusType = "N";
                if (fiscal.Status(statusType))
                {
                    //TOTAL NO FISCAL
                    _ = fiscal.OpenNoFiscal();
                    //  string linea = (v.Producto + v.Cantidad.ToString().PadLeft(6, ' ')).Substring(0, 40);

                    string primeraLinea = "*** CIERRE X ***";
                    string apertura = ("APERTURA:".PadRight(30, ' ') + _apertura.ToString("C2").PadLeft(10, ' ')).Substring(0, 40);
                    string egresos = ("EGRESOS:".PadRight(30, ' ') + _egresos.ToString("C2").PadLeft(10, ' ')).Substring(0, 40);
                    string ingresos = ("INGRESOS:".PadRight(30, ' ') + _ingresos.ToString("C2").PadLeft(10, ' ')).Substring(0, 40);
                    string total = ("TOTAL:".PadRight(30, ' ') + _total.ToString("C2").PadLeft(10, ' ')).Substring(0, 40);
                    string tarjetas = ("TARJETAS:".PadRight(30, ' ') + _tarjeta.ToString("C2").PadLeft(10, ' ')).Substring(0, 40);
                    string mercadoPago = ("MERCADO PAGO:".PadRight(30, ' ') + _mercadoPago.ToString("C2").PadLeft(10, ' ')).Substring(0, 40);
                    string renglon = "=======================================";



                    _ = fiscal.SendNoFiscalText(primeraLinea);
                    _ = fiscal.SendNoFiscalText(renglon);
                    _ = fiscal.SendNoFiscalText(apertura);

                    _ = fiscal.SendNoFiscalText(egresos);
                    _ = fiscal.SendNoFiscalText(ingresos);
                    _ = fiscal.SendNoFiscalText(renglon);
                    _ = fiscal.SendNoFiscalText(total);
                    _ = fiscal.SendNoFiscalText(renglon);
                    _ = fiscal.SendNoFiscalText(renglon);
                    _ = fiscal.SendNoFiscalText(tarjetas);



                    ReturnEntity ret = new ReturnEntity
                    {
                        Imprimio_OK = true
                    };
                    return ret;
                }
                else
                {
                    ReturnEntity ret = new ReturnEntity
                    {
                        Imprimio_OK = false
                    };
                    return ret;
                }

            }
            catch (Exception ex)
            {
                string mensaje = ex.Message + "  " + ex.InnerException?.Message + "  " + ex.InnerException?.Source + "  " + ex.InnerException?.StackTrace;
                ReturnEntity ret = new ReturnEntity(mensaje, false, false)
                {
                    Cierrre_X = false,
                    MensajeError = ex.Message
                };
                return ret;
            }
            finally
            {
                _ = fiscal.CloseNoFiscal();
            }

        }

        public ReturnEntity GuardarConfiguraciones(IDictionary<string, string> keyValuePairs)
        {
            throw new NotImplementedException();
        }

        public List<Config> RecuperarConfiguraciones()
        {
            throw new NotImplementedException();
        }
    }
}
