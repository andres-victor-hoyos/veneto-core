using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Text;
using VenetoDigital.Busines;
using VenetoDigital.EF;
using VenetoDigital.EF.Partial_Clasess;
using VenetoDigital.Fiscal.Entities;
using VenetoDigital.UI.Fiscal;

namespace VenetoDigital.UI.ImpresionComandas
{
    public class Print : IPrint
    {

        private const int MAX_CHARACTERS_PER_LINE = 44;

        private static readonly string escESC = Convert.ToChar(27).ToString();  // ESC char
        private static readonly string escNewLine = Convert.ToChar(10).ToString();  // New line (LF line feed)

        private static readonly string escFontSmall = escESC + Convert.ToChar(33).ToString() + Convert.ToChar(1).ToString(); // Font B - Small Font
        private static readonly string escFontNormal = escESC + Convert.ToChar(33).ToString() + Convert.ToChar(0).ToString(); // Font A  -  Normal Font
        private static readonly string escFontEmpOn = escESC + Convert.ToChar(33).ToString() + Convert.ToChar(8).ToString(); // Font Emphasized On
        private static readonly string escFontEmpOff = escESC + Convert.ToChar(33).ToString() + Convert.ToChar(0).ToString(); // Font Emphasized Off
        private static readonly string escFontHeightX2On = escESC + Convert.ToChar(33).ToString() + Convert.ToChar(16).ToString(); // Font Size Height x2 On
        private static readonly string escFontHeightX2Off = escESC + Convert.ToChar(33).ToString() + Convert.ToChar(0).ToString();  // Font Size Height x2 Off
        private static readonly string escFontWidthX2On = escESC + Convert.ToChar(33).ToString() + Convert.ToChar(32).ToString(); // Font Size Width x2 On
        private static readonly string escFontWidthX2Off = escESC + Convert.ToChar(33).ToString() + Convert.ToChar(0).ToString();  // Font Size Width x2 Off
        private static readonly string escFontUnderlineOn = escESC + Convert.ToChar(33).ToString() + Convert.ToChar(128).ToString(); // Font Underline x2 On
        private static readonly string escFontUnderlineOff = escESC + Convert.ToChar(33).ToString() + Convert.ToChar(0).ToString();  // Font Underline x2 Off

        private static readonly string escFontBoldOn = Convert.ToChar(0x1B).ToString() + Convert.ToChar(0x45).ToString() + Convert.ToChar(0x01).ToString();

        private static readonly string escUnderlineOn = escESC + Convert.ToChar(45).ToString() + Convert.ToChar(1).ToString();  // Unerline On
        private static readonly string escUnderlineOnx2 = escESC + Convert.ToChar(45).ToString() + Convert.ToChar(2).ToString();  // Unerline On 2-dots
        private static readonly string escUnderlineOff = escESC + Convert.ToChar(45).ToString() + Convert.ToChar(0).ToString();  // Unerline Off

        private static readonly string escReset = escESC + Convert.ToChar(64).ToString(); // Reset Printer or Initialize printer
        private static readonly string escEmphasizedOn = escESC + Convert.ToChar(69).ToString() + Convert.ToChar(1).ToString(); // 1, emphasized mode is turned on
        private static readonly string escEmphasizedOff = escESC + Convert.ToChar(69).ToString() + Convert.ToChar(0).ToString(); // 0, emphasized mode is turned off

        private static readonly string escDoubleStrikeOn = escESC + Convert.ToChar(71).ToString() + Convert.ToChar(1).ToString(); // 1, double-strike is turned on
        private static readonly string escDoubleStrikeOff = escESC + Convert.ToChar(71).ToString() + Convert.ToChar(0).ToString(); // 0, double-strike is turned off

        private static readonly string escFontA = escESC + Convert.ToChar(77).ToString() + Convert.ToChar(0).ToString(); // Font A
        private static readonly string escFontB = escESC + Convert.ToChar(77).ToString() + Convert.ToChar(1).ToString(); // Font B
        private static readonly string escFontC = escESC + Convert.ToChar(77).ToString() + Convert.ToChar(2).ToString(); // Font C

        private static readonly string escAlignDef = escESC + Convert.ToChar(97).ToString() + Convert.ToChar(0).ToString(); // Align Text to the Left
        private static readonly string escAlignLeft = escESC + Convert.ToChar(97).ToString() + Convert.ToChar(0).ToString(); // Align Text to the Left
        private static readonly string escAlignCenter = escESC + Convert.ToChar(97).ToString() + Convert.ToChar(1).ToString(); // Align Text to the Center
        private static readonly string escAlignRight = escESC + Convert.ToChar(97).ToString() + Convert.ToChar(2).ToString(); // Align Text to the Right

        private static readonly string escCutFull = Convert.ToChar(29).ToString() + Convert.ToChar(86).ToString() + Convert.ToChar(48).ToString(); // Full cut
        private static readonly string escCutPartial = Convert.ToChar(29).ToString() + Convert.ToChar(86).ToString() + Convert.ToChar(49).ToString(); // Partial cut
        private static readonly string escCutAndFeed = Convert.ToChar(29).ToString() + Convert.ToChar(86).ToString() + Convert.ToChar(65).ToString(); // Full Cut and feed
        private static readonly string escCutPartialAndFeed = Convert.ToChar(29).ToString() + Convert.ToChar(86).ToString() + Convert.ToChar(66).ToString(); // Partial Cut and feed

        private readonly PrintDocument printDocument1;
        private string stringToPrint;
        private PrintResult resultado;

        public Print()
        {
            printDocument1 = new PrintDocument();
            // Associate the PrintPage event handler with the PrintPage event.
            printDocument1.PrintPage +=
                new PrintPageEventHandler(PrintDocument1_PrintPage);

            printDocument1.DefaultPageSettings.Margins.Left = 1;
            printDocument1.DefaultPageSettings.Margins.Right = 1;
            printDocument1.DefaultPageSettings.Margins.Bottom = 2;
            printDocument1.DefaultPageSettings.Margins.Top = 2;
            printDocument1.PrintController = new StandardPrintController();

        }

        private void PrintDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Font font = new Font("Times New Roman", 10.0f);
            Font font = new Font("Arial", 10);


            // Sets the value of charactersOnPage to the number of characters 
            // of stringToPrint that will fit within the bounds of the page.
            _ = e.Graphics.MeasureString(stringToPrint, font,
                e.MarginBounds.Size, StringFormat.GenericDefault,
                out int charactersOnPage, out _);

            // Draws the string within the bounds of the page
            e.Graphics.DrawString(stringToPrint, font, Brushes.Black,
                e.MarginBounds, StringFormat.GenericDefault);

            // Remove the portion of the string that has been printed.
            stringToPrint = stringToPrint.Substring(charactersOnPage);

            // Check to see if more pages are to be printed.
            e.HasMorePages = stringToPrint.Length > 0;
        }

        public PrintResult PrintComanda(int idPedido, TipoComanda.Tipo tipo)
        {
            return Seteos.Default.IsESCPOS ? PrintComandaESCPOS(idPedido, tipo) : PrintComandaNormal(idPedido, tipo);
        }

        public PrintResult PrintComandaESCPOS(int idPedido, TipoComanda.Tipo tipo)
        {
            resultado = new PrintResult();
            try
            {
                PedidoBiz biz = new PedidoBiz();
                Pedido pedido = biz.GetPedidoParaComanda(idPedido);
                if (pedido?.FechaArmado != null)
                {
                    tipo = TipoComanda.Tipo.ReservaPreparada;
                }

                string datosCliente = "";
                datosCliente += escFontHeightX2On;
                datosCliente += escAlignCenter;
                switch (tipo)
                {
                    case TipoComanda.Tipo.Reserva:
                        GetComandaReserva(pedido, ref datosCliente);
                        break;
                    case TipoComanda.Tipo.Pedido:
                        GetComandaPedido(pedido, ref datosCliente);
                        break;
                    case TipoComanda.Tipo.ReservaPreparada:
                        GetComandaReservaPreparada(pedido, ref datosCliente);
                        break;
                }

                resultado.Estado = RawPrinterHelper.SendStringToPrinter(Seteos.Default.ImpresoraComandas, datosCliente.ToString(), 2);//TODO: HARCODED FOR NOW, remome this in afip feature and use util windows

                return resultado;
            }
            catch (Exception ex)
            {
                resultado.Estado = false;
                resultado.MensajeError = ex.Message;
                ErrorBiz.SaveError(ex, "printer", Global.Usuario);
                return resultado;
            }
        }

        private void GetComandaReservaPreparada(Pedido pedido, ref string datosCliente)
        {
            datosCliente += escUnderlineOn;
            datosCliente += "***PEDIDO RESERVADO***";
            datosCliente += escUnderlineOff;
            datosCliente += escNewLine;
            datosCliente += "    ";
            datosCliente += escNewLine;

            datosCliente += escFontNormal;
            datosCliente += "Fecha Entrega: " + ((DateTime)pedido.FechaEntregaProgramada).ToShortDateString();
            datosCliente += escNewLine;

            datosCliente += "Hora Entrega: " + ((DateTime)pedido.FechaEntregaProgramada).ToString("HH:mm:ss");
            datosCliente += escNewLine;
            datosCliente += escFontSmall;

            datosCliente += "--------------------------------------";
            datosCliente += escNewLine;
            datosCliente += escFontHeightX2On;
            datosCliente += escNewLine;
            datosCliente += escAlignLeft;

            if (pedido.FormaDePago.Nombre == FormaDePago.Retiro)
            {
                datosCliente += escAlignCenter;
                datosCliente += "RETIRO";
                datosCliente += escNewLine;
                datosCliente += escAlignLeft;
                datosCliente += escFontSmall;
                datosCliente += "--------------------------------------";
                datosCliente += escFontHeightX2On;
                datosCliente += escNewLine;
                datosCliente += escAlignLeft;
            }
            else if (pedido.FormaDePago.Nombre == FormaDePago.Tarjeta)
            {
                datosCliente += escAlignCenter;
                datosCliente += "TARJETA";
                datosCliente += escNewLine;
                datosCliente += escFontSmall;
                datosCliente += "--------------------------------------";
                datosCliente += escFontHeightX2On;
                datosCliente += escNewLine;
                datosCliente += escAlignLeft;
            }
            else if (pedido.FormaDePago.Nombre == FormaDePago.MercadoPago)
            {
                datosCliente += escAlignCenter;
                datosCliente += "MERCADOPAGO";
                datosCliente += escNewLine;
                datosCliente += escFontSmall;
                datosCliente += "--------------------------------------";
                datosCliente += escFontHeightX2On;
                datosCliente += escNewLine;
                datosCliente += escAlignLeft;
            }


            datosCliente += pedido.Cliente.Telefono.ToString();
            datosCliente += escNewLine;

            datosCliente += pedido.Cliente.ToString();
            datosCliente += escNewLine;

            datosCliente += pedido.Cliente.Domicilio.ToString();
            datosCliente += escNewLine;

            if (!string.IsNullOrEmpty(pedido.Cliente.Nota))
            {
                datosCliente += pedido.Cliente.Nota;
                datosCliente += escNewLine;
            }

            datosCliente += escAlignCenter;
            datosCliente += escFontSmall;
            datosCliente += "-----------------------------------------";

            datosCliente += escFontHeightX2On;
            datosCliente += escAlignCenter;
            datosCliente += escUnderlineOn;
            datosCliente += "*** PEDIDO RESERVADO ***";
            datosCliente += escNewLine;
            datosCliente += "*** ARMADO ***";
            datosCliente += escUnderlineOff;
            datosCliente += escNewLine;
            datosCliente += "    ";
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escFontSmall;
            datosCliente += "* NO VALIDO COMO FACTURA *";
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escCutFull;
        }

        private void GetComandaPedido(Pedido pedido, ref string datosCliente)
        {
            datosCliente += "VENETO PRONTO 2.0";
            datosCliente += escNewLine;
            datosCliente += escFontNormal;
            datosCliente += DateTime.Now.ToShortDateString();
            datosCliente += escNewLine;
            datosCliente += DateTime.Now.ToString("HH:mm:ss");
            datosCliente += escNewLine;
            datosCliente += escFontSmall;
            datosCliente += "--------------------------------------";
            datosCliente += escNewLine;
            datosCliente += escFontHeightX2On;
            datosCliente += escNewLine;
            datosCliente += escAlignLeft;

            if (pedido.FormaDePago.Nombre == FormaDePago.Retiro)
            {
                datosCliente += escAlignCenter;
                datosCliente += "RETIRO";
                datosCliente += escNewLine;
                datosCliente += escAlignLeft;
                datosCliente += escFontSmall;
                datosCliente += "--------------------------------------";
                datosCliente += escFontHeightX2On;
                datosCliente += escNewLine;
                datosCliente += escAlignLeft;
            }
            else if (pedido.FormaDePago.Nombre == FormaDePago.Tarjeta)
            {
                datosCliente += escAlignCenter;
                datosCliente += "TARJETA";
                datosCliente += escNewLine;
                datosCliente += escFontSmall;
                datosCliente += "--------------------------------------";
                datosCliente += escFontHeightX2On;
                datosCliente += escNewLine;
                datosCliente += escAlignLeft;
            }
            else if (pedido.FormaDePago.Nombre == FormaDePago.PagoOnline || pedido.FormaDePago.Nombre == FormaDePago.Mixto || pedido.FormaDePago.Nombre == FormaDePago.Vaucher)
            {
                datosCliente += escAlignCenter;
                datosCliente += "VENTA ONLINE";
                datosCliente += escNewLine;
                datosCliente += escFontSmall;
                datosCliente += "--------------------------------------";
                datosCliente += escFontHeightX2On;
                datosCliente += escNewLine;
                datosCliente += escAlignLeft;
            }
            else if (pedido.FormaDePago.Nombre == FormaDePago.MercadoPago)
            {
                datosCliente += escAlignCenter;
                datosCliente += "VENTA CON MERCADOPAGO";
                datosCliente += escNewLine;
                datosCliente += escFontSmall;
                datosCliente += "--------------------------------------";
                datosCliente += escFontHeightX2On;
                datosCliente += escNewLine;
                datosCliente += escAlignLeft;
            }


            if (pedido.FormaDePago.Nombre == FormaDePago.Retiro && pedido.Cliente == null)
            {
                datosCliente += escNewLine;
                datosCliente += escFontSmall;
                datosCliente += pedido.Retiro.Retira.GetType().Name + ":";
                datosCliente += escNewLine;
                datosCliente += pedido.Retiro.Retira.Nombre + " " + pedido.Retiro.Retira.Apellido;
                datosCliente += escNewLine;
            }
            else
            {
                datosCliente += pedido.Cliente.Telefono.ToString();
                datosCliente += escNewLine;

                datosCliente += pedido.Cliente.ToString();
                datosCliente += escNewLine;

                datosCliente += pedido.Cliente.Domicilio.ToString();
                datosCliente += escNewLine;

                if (!string.IsNullOrEmpty(pedido.Cliente.Nota))
                {
                    datosCliente += pedido.Cliente.Nota;
                    datosCliente += escNewLine;
                }
            }

            datosCliente += escAlignCenter;
            datosCliente += escNewLine;
            datosCliente += escFontSmall;
            datosCliente += "--------------------------------------";
            datosCliente += escNewLine;
            datosCliente += escAlignLeft;

            foreach (PedidoItem item in pedido.PedidoItem)
            {
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escFontHeightX2On;
                datosCliente += item.Cantidad + " " + item.Producto.Nombre;
                if (!string.IsNullOrEmpty(item.Observacion) && item.Observacion != "\r\n")
                {
                    datosCliente += escNewLine;
                    datosCliente += "Observación: " + item.Observacion;
                }

                foreach (PedidoItemGusto gusto in item.PedidoItemGusto)
                {
                    datosCliente += escNewLine;
                    datosCliente += escFontNormal;
                    datosCliente += "- " + gusto.Producto.Nombre;
                }
            }


            if (pedido.PedidoPromocion != null && pedido.PedidoPromocion.Count > 0)
            {
                foreach (PedidoPromocion promo in pedido.PedidoPromocion)
                {
                    datosCliente += escNewLine;

                    foreach (PedidoPromocionProducto prodProm in promo.PedidoPromocionProducto)
                    {
                        datosCliente += escNewLine;
                        datosCliente += escFontHeightX2On;
                        datosCliente += prodProm.Producto.Nombre;

                        foreach (PedidoPromoGusto gusto in prodProm.PedidoPromoGusto)
                        {
                            datosCliente += escNewLine;
                            datosCliente += escFontNormal;
                            datosCliente += "- " + gusto.Producto.Nombre;
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(pedido.Obsevaciones) && pedido.Obsevaciones != "\r\n")
            {
                datosCliente += escNewLine;
                datosCliente += escFontHeightX2On;
                datosCliente += escNewLine;
                datosCliente += "Observación Pedido: " + pedido.Obsevaciones;
                datosCliente += escNewLine;
            }

            datosCliente += escNewLine;
            datosCliente += escFontHeightX2On;
            datosCliente += escNewLine;
            datosCliente += escAlignCenter;

            List<string> Noimprimir = new List<string>
            {
                FormaDePago.Retiro,
                FormaDePago.PagoOnline,
                FormaDePago.Vaucher
            };


            if (!Noimprimir.Contains(pedido.FormaDePago.Nombre))
            {
                if (pedido.FormaDePago.Nombre == FormaDePago.Mixto)
                {
                    // solo muestro el importe en efectivo si es que lo tiene
                    decimal montoEfectivo = 0;
                    foreach (PedidoPago pago in pedido.PagoPedido)
                    {
                        switch (pago.FormaDePago.Nombre)
                        {
                            case FormaDePago.Efectivo:
                                montoEfectivo = pago.Monto;
                                break;
                        }
                    }

                    datosCliente += "TOTAL: $ ";
                    datosCliente += escFontBoldOn;
                    datosCliente += montoEfectivo.ToString();
                    datosCliente += escNewLine;
                }
                else if (pedido.FormaDePago.Nombre == FormaDePago.MercadoPago)
                {
                    //solo muestro el importe en efectivo si es que lo tiene

                    decimal montoMercadoPago = pedido.PagoPedido.Any(o => o.FormaDePago.Nombre == FormaDePago.MercadoPago)
                    ? pedido.PagoPedido.Where(o => o.FormaDePago.Nombre == FormaDePago.MercadoPago).SingleOrDefault().Monto
                    : 0;

                    decimal montoEfectivo = pedido.PrecioTotal - montoMercadoPago;

                    datosCliente += "TOTAL: $ ";
                    datosCliente += escFontBoldOn;
                    datosCliente += montoEfectivo.ToString();
                    datosCliente += escNewLine;
                }
                else
                {
                    datosCliente += "TOTAL: $ ";
                    datosCliente += escFontBoldOn;
                    datosCliente += pedido.PrecioTotal.ToString();
                    datosCliente += escNewLine;
                }
            }

            datosCliente += escFontSmall;
            datosCliente += "-----------------------------------------";
            if (pedido.FormaDePago.Nombre == FormaDePago.Retiro)
            {
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escAlignLeft;
                datosCliente += "FIRMA:..............................";
                datosCliente += escAlignCenter;

            }
            datosCliente += escNewLine;
            datosCliente += escFontSmall;
            datosCliente += "* NO VALIDO COMO FACTURA *";
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escCutFull;
        }

        private void GetComandaReserva(Pedido pedido, ref string datosCliente)
        {
            datosCliente += escUnderlineOn;
            datosCliente += "PEDIDO RESERVADO";
            datosCliente += escUnderlineOff;
            datosCliente += escNewLine;
            datosCliente += "    ";
            datosCliente += escNewLine;

            datosCliente += escFontNormal;
            datosCliente += "Fecha Entrega: " + ((DateTime)pedido.FechaEntregaProgramada).ToShortDateString();
            datosCliente += escNewLine;

            datosCliente += "Hora Entrega: " + ((DateTime)pedido.FechaEntregaProgramada).ToString("HH:mm:ss");
            datosCliente += escNewLine;
            datosCliente += escFontSmall;

            datosCliente += "--------------------------------------";
            datosCliente += escNewLine;
            datosCliente += escFontHeightX2On;
            datosCliente += escNewLine;
            datosCliente += escAlignLeft;

            if (pedido.FormaDePago.Nombre == FormaDePago.Retiro)
            {
                datosCliente += escAlignCenter;
                datosCliente += "RETIRO";
                datosCliente += escNewLine;
                datosCliente += escAlignLeft;
                datosCliente += escFontSmall;
                datosCliente += "--------------------------------------";
                datosCliente += escFontHeightX2On;
                datosCliente += escNewLine;
                datosCliente += escAlignLeft;
            }
            else if (pedido.FormaDePago.Nombre == FormaDePago.Tarjeta)
            {
                datosCliente += escAlignCenter;
                datosCliente += "TARJETA";
                datosCliente += escNewLine;
                datosCliente += escFontSmall;
                datosCliente += "--------------------------------------";
                datosCliente += escFontHeightX2On;
                datosCliente += escNewLine;
                datosCliente += escAlignLeft;
            }
            else if (pedido.FormaDePago.Nombre == FormaDePago.MercadoPago)
            {
                datosCliente += escAlignCenter;
                datosCliente += "MERCADOPAGO";
                datosCliente += escNewLine;
                datosCliente += escFontSmall;
                datosCliente += "--------------------------------------";
                datosCliente += escFontHeightX2On;
                datosCliente += escNewLine;
                datosCliente += escAlignLeft;
            }

            if (pedido.FormaDePago.Nombre == FormaDePago.Retiro && pedido.Cliente == null)
            {
                datosCliente += escNewLine;
                datosCliente += escFontSmall;
                datosCliente += pedido.Retiro.Retira.GetType().Name + ":";
                datosCliente += escNewLine;
                datosCliente += pedido.Retiro.Retira.Nombre + " " + pedido.Retiro.Retira.Apellido;
                datosCliente += escNewLine;
            }
            else
            {
                datosCliente += pedido.Cliente.Telefono.ToString();
                datosCliente += escNewLine;

                datosCliente += pedido.Cliente.ToString();
                datosCliente += escNewLine;

                datosCliente += pedido.Cliente.Domicilio.ToString();
                datosCliente += escNewLine;

                if (!string.IsNullOrEmpty(pedido.Cliente.Nota))
                {
                    datosCliente += pedido.Cliente.Nota;
                    datosCliente += escNewLine;
                }
            }

            datosCliente += escAlignCenter;
            datosCliente += escNewLine;
            datosCliente += escFontSmall;

            datosCliente += "--------------------------------------";
            datosCliente += escNewLine;
            datosCliente += escAlignLeft;

            foreach (PedidoItem item in pedido.PedidoItem)
            {
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escFontHeightX2On;
                datosCliente += item.Cantidad + " " + item.Producto.Nombre;

                if (!string.IsNullOrEmpty(item.Observacion) && item.Observacion != "\r\n")
                {
                    datosCliente += escNewLine;
                    datosCliente += "Observación: " + item.Observacion;
                }

                foreach (PedidoItemGusto gusto in item.PedidoItemGusto)
                {
                    datosCliente += escNewLine;
                    datosCliente += escFontNormal;
                    datosCliente += "- " + gusto.Producto.Nombre;
                }
            }

            if (pedido.PedidoPromocion != null && pedido.PedidoPromocion.Count > 0)
            {
                foreach (PedidoPromocion promo in pedido.PedidoPromocion)
                {
                    datosCliente += escNewLine;

                    foreach (PedidoPromocionProducto prodProm in promo.PedidoPromocionProducto)
                    {
                        datosCliente += escNewLine;
                        datosCliente += escFontHeightX2On;
                        datosCliente += prodProm.Producto.Nombre;

                        foreach (PedidoPromoGusto gusto in prodProm.PedidoPromoGusto)
                        {
                            datosCliente += escNewLine;
                            datosCliente += escFontNormal;
                            datosCliente += "- " + gusto.Producto.Nombre;
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(pedido.Obsevaciones) && pedido.Obsevaciones != "\r\n")
            {
                datosCliente += escNewLine;
                datosCliente += escFontHeightX2On;
                datosCliente += escNewLine;
                datosCliente += "Observación Pedido: " + pedido.Obsevaciones;
                datosCliente += escNewLine;
            }

            datosCliente += escNewLine;
            datosCliente += escFontHeightX2On;
            datosCliente += escNewLine;
            datosCliente += escAlignCenter;

            if (pedido.FormaDePago.Nombre != FormaDePago.Retiro)
            {
                datosCliente += "TOTAL: $ ";
                datosCliente += escFontBoldOn;
                datosCliente += pedido.PrecioTotal.ToString();
                datosCliente += escNewLine;
            }
            datosCliente += escFontSmall;
            datosCliente += "-----------------------------------------";
            if (pedido.FormaDePago.Nombre == FormaDePago.Retiro)
            {
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escAlignLeft;
                datosCliente += "FIRMA:..............................";
                datosCliente += escAlignCenter;
            }
            datosCliente += escFontHeightX2On;
            datosCliente += escAlignCenter;
            datosCliente += escUnderlineOn;
            datosCliente += "PEDIDO RESERVADO";
            datosCliente += escUnderlineOff;
            datosCliente += escNewLine;
            datosCliente += "    ";
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escFontSmall;
            datosCliente += "* NO VALIDO COMO FACTURA *";
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escNewLine;
            datosCliente += escCutFull;
        }

        public PrintResult PrintComandaNormal(int idPedido, TipoComanda.Tipo tipo)
        {
            resultado = new PrintResult();
            try
            {
                PedidoBiz biz = new PedidoBiz();
                Pedido pedido = biz.GetPedidoParaComanda(idPedido);
                if (pedido?.FechaArmado != null)
                {
                    tipo = TipoComanda.Tipo.ReservaPreparada;
                }

                StringBuilder datosCliente = new StringBuilder();

                switch (tipo)
                {
                    //case TipoComanda.Tipo.Reserva:
                    //    GetComandaReserva(pedido, ref datosCliente);
                    //    break;
                    case TipoComanda.Tipo.Pedido:
                        _ = datosCliente.AppendLine("VENETO PRONTO 2.0");


                        _ = datosCliente.AppendLine(DateTime.Now.ToShortDateString());
                        _ = datosCliente.AppendLine("");
                        _ = datosCliente.AppendLine(DateTime.Now.ToString("HH:mm:ss"));
                        _ = datosCliente.AppendLine(escNewLine);
                        _ = datosCliente.AppendLine("--------------------------------------");
                        _ = datosCliente.AppendLine("");
                        _ = datosCliente.AppendLine("");

                        if (pedido.FormaDePago.Nombre == FormaDePago.Retiro)
                        {
                            _ = datosCliente.AppendLine("RETIRO");
                            _ = datosCliente.AppendLine("");
                            _ = datosCliente.AppendLine("--------------------------------------");
                            _ = datosCliente.AppendLine("");
                        }
                        else if (pedido.FormaDePago.Nombre == FormaDePago.Tarjeta)
                        {
                            _ = datosCliente.AppendLine("TARJETA");
                            _ = datosCliente.AppendLine("");
                            _ = datosCliente.AppendLine("--------------------------------------");
                            _ = datosCliente.AppendLine("");
                        }
                        else if (pedido.FormaDePago.Nombre == FormaDePago.PagoOnline || pedido.FormaDePago.Nombre == FormaDePago.Mixto || pedido.FormaDePago.Nombre == FormaDePago.Vaucher)
                        {
                            _ = datosCliente.AppendLine("VENTA ONLINE");
                            _ = datosCliente.AppendLine("");
                            _ = datosCliente.AppendLine("--------------------------------------");
                            _ = datosCliente.AppendLine("");
                        }
                        else if (pedido.FormaDePago.Nombre == FormaDePago.MercadoPago)
                        {
                            _ = datosCliente.AppendLine("VENTA CON MERCADOPAGO");
                            _ = datosCliente.AppendLine("");
                            _ = datosCliente.AppendLine("--------------------------------------");
                            _ = datosCliente.AppendLine("");
                        }

                        if (pedido.FormaDePago.Nombre == FormaDePago.Retiro && pedido.Cliente == null)
                        {
                            _ = datosCliente.AppendLine("");
                            _ = datosCliente.AppendLine(pedido.Retiro.Retira.GetType().Name + ":");
                            _ = datosCliente.AppendLine("");
                            _ = datosCliente.AppendLine(pedido.Retiro.Retira.Nombre + " " + pedido.Retiro.Retira.Apellido);
                            _ = datosCliente.AppendLine("");
                        }
                        else
                        {
                            _ = datosCliente.AppendLine(pedido.Cliente.Telefono.ToString());
                            _ = datosCliente.AppendLine("");

                            _ = datosCliente.AppendLine(pedido.Cliente.ToString());
                            _ = datosCliente.AppendLine("");
                            _ = datosCliente.AppendLine(pedido.Cliente.Domicilio.ToString());
                            _ = datosCliente.AppendLine("");

                            if (!string.IsNullOrEmpty(pedido.Cliente.Nota))
                            {
                                _ = datosCliente.AppendLine(pedido.Cliente.Nota);
                                _ = datosCliente.AppendLine("");
                            }
                        }

                        _ = datosCliente.AppendLine("");
                        _ = datosCliente.AppendLine("--------------------------------------");
                        _ = datosCliente.AppendLine("");

                        foreach (PedidoItem item in pedido.PedidoItem)
                        {
                            _ = datosCliente.AppendLine(""); _ = datosCliente.AppendLine("");
                            _ = datosCliente.AppendLine(item.Cantidad + " " + item.Producto.Nombre);
                            if (!string.IsNullOrEmpty(item.Observacion) && item.Observacion != "\r\n")
                            {
                                _ = datosCliente.AppendLine("");
                                _ = datosCliente.AppendLine("Observación: " + item.Observacion);
                            }

                            foreach (PedidoItemGusto gusto in item.PedidoItemGusto)
                            {
                                _ = datosCliente.AppendLine("");
                                _ = datosCliente.AppendLine("- " + gusto.Producto.Nombre);
                            }
                        }


                        if (pedido.PedidoPromocion != null && pedido.PedidoPromocion.Count > 0)
                        {
                            foreach (PedidoPromocion promo in pedido.PedidoPromocion)
                            {
                                _ = datosCliente.AppendLine("");

                                foreach (PedidoPromocionProducto prodProm in promo.PedidoPromocionProducto)
                                {
                                    _ = datosCliente.AppendLine("");
                                    _ = datosCliente.AppendLine(prodProm.Producto.Nombre);

                                    foreach (PedidoPromoGusto gusto in prodProm.PedidoPromoGusto)
                                    {
                                        _ = datosCliente.AppendLine("");
                                        _ = datosCliente.AppendLine("- " + gusto.Producto.Nombre);
                                    }
                                }
                            }
                        }

                        if (!string.IsNullOrEmpty(pedido.Obsevaciones) && pedido.Obsevaciones != "\r\n")
                        {
                            _ = datosCliente.AppendLine("");
                            _ = datosCliente.AppendLine("");
                            _ = datosCliente.AppendLine("Observación Pedido: " + pedido.Obsevaciones);
                            _ = datosCliente.AppendLine("");
                        }

                        _ = datosCliente.AppendLine(""); _ = datosCliente.AppendLine("");

                        List<string> Noimprimir = new List<string>
                        {
                            FormaDePago.Retiro,
                            FormaDePago.PagoOnline,
                            FormaDePago.Vaucher
                        };

                        if (!Noimprimir.Contains(pedido.FormaDePago.Nombre))
                        {
                            if (pedido.FormaDePago.Nombre == FormaDePago.Mixto)
                            {
                                // solo muestro el importe en efectivo si es que lo tiene
                                decimal montoEfectivo = 0;
                                foreach (PedidoPago pago in pedido.PagoPedido)
                                {
                                    switch (pago.FormaDePago.Nombre)
                                    {
                                        case FormaDePago.Efectivo:
                                            montoEfectivo = pago.Monto;
                                            break;
                                    }
                                }

                                _ = datosCliente.AppendLine("TOTAL: $ ");
                                //datosCliente.Append(escFontWidthX2On);
                                _ = datosCliente.Append(montoEfectivo.ToString());
                                _ = datosCliente.AppendLine("");

                            }
                            else if (pedido.FormaDePago.Nombre == FormaDePago.MercadoPago)
                            {
                                //solo muestro el importe en efectivo si es que lo tiene

                                decimal montoMercadoPago = pedido.PagoPedido.Any(o => o.FormaDePago.Nombre == FormaDePago.MercadoPago)
                                ? pedido.PagoPedido.Where(o => o.FormaDePago.Nombre == FormaDePago.MercadoPago).SingleOrDefault().Monto
                                : 0;

                                decimal montoEfectivo = pedido.PrecioTotal - montoMercadoPago;

                                _ = datosCliente.AppendLine("TOTAL: $ ");
                                //datosCliente.Append(escFontWidthX2On);
                                _ = datosCliente.Append(montoEfectivo.ToString());
                                _ = datosCliente.AppendLine("");
                            }
                            else
                            {
                                _ = datosCliente.AppendLine("TOTAL: $ ");
                                //datosCliente.Append(escFontWidthX2On);
                                _ = datosCliente.Append(pedido.PrecioTotal.ToString());
                                _ = datosCliente.AppendLine("");
                            }
                        }
                        _ = datosCliente.AppendLine("-----------------------------------------");
                        if (pedido.FormaDePago.Nombre == FormaDePago.Retiro)
                        {
                            _ = datosCliente.AppendLine(""); _ = datosCliente.AppendLine("");

                            _ = datosCliente.AppendLine("FIRMA:..............................");

                        }
                        _ = datosCliente.AppendLine("");
                        _ = datosCliente.AppendLine("* NO VALIDO COMO FACTURA *");
                        _ = datosCliente.AppendLine(""); _ = datosCliente.AppendLine(""); _ = datosCliente.AppendLine(""); _ = datosCliente.AppendLine(""); _ = datosCliente.AppendLine(""); _ = datosCliente.AppendLine("");
                        _ = datosCliente.AppendLine(""); _ = datosCliente.AppendLine(""); _ = datosCliente.AppendLine("");
                        break;
                        //case TipoComanda.Tipo.ReservaPreparada:
                        //    GetComandaReservaPreparada(pedido, ref datosCliente);
                        //    break;
                }



                stringToPrint = datosCliente.ToString();

                printDocument1.Print();
                resultado.Estado = true;
                return resultado;
            }
            catch (Exception ex)
            {
                resultado.Estado = false;
                resultado.MensajeError = ex.Message;
                ErrorBiz.SaveError(ex, "printer", Global.Usuario);
                return resultado;
            }
        }

        public PrintResult PrintComprobantedeMovimiento(Movil movil, string importeMovimiento)//COMPLETAR
        {
            return Seteos.Default.IsESCPOS
                ? PrintComprobantedeMovimientoESCPOS(movil, importeMovimiento)
                : PrintComprobantedeMovimientoNormal(movil, importeMovimiento);
        }

        private PrintResult PrintComprobantedeMovimientoESCPOS(Movil movil, string importeMovimiento)
        {
            resultado = new PrintResult();
            try
            {
                string datosCliente = "";
                datosCliente += escFontHeightX2On;
                datosCliente += escNewLine;
                datosCliente += escAlignCenter;

                datosCliente += "VENETO PRONTO 2.0";
                datosCliente += escNewLine;

                datosCliente += escFontNormal;
                datosCliente += DateTime.Now.ToShortDateString();
                datosCliente += escNewLine;

                datosCliente += DateTime.Now.ToString("HH:mm:ss");
                datosCliente += escNewLine;
                datosCliente += escFontSmall;

                datosCliente += "--------------------------------------";
                datosCliente += escNewLine;
                datosCliente += escFontHeightX2On;
                datosCliente += escNewLine;
                datosCliente += escAlignCenter;
                datosCliente += "--- MOVIMIENTO CAJA ---";
                datosCliente += escNewLine;
                datosCliente += "Movil numero: " + movil.Numero;
                datosCliente += escNewLine;
                datosCliente += "Movil Nombre: " + movil.Nombre + " " + movil.Apellido;
                datosCliente += escNewLine;
                datosCliente += escFontSmall;
                datosCliente += "-----------------------------------------";
                datosCliente += escNewLine;
                datosCliente += escFontHeightX2On;
                datosCliente += importeMovimiento;
                datosCliente += escNewLine;
                datosCliente += escFontSmall;
                datosCliente += "-----------------------------------------";
                datosCliente += escNewLine;
                datosCliente += escAlignLeft;
                datosCliente += "FIRMA:";
                datosCliente += escNewLine;
                datosCliente += escAlignCenter;
                datosCliente += escNewLine;
                datosCliente += "* NO VALIDO COMO FACTURA *";
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escCutFull;

                _ = RawPrinterHelper.SendStringToPrinter(Seteos.Default.ImpresoraComandas, datosCliente.ToString());


                resultado.Estado = true;
                return resultado;
            }
            catch (Exception ex)
            {
                resultado.Estado = false;
                resultado.MensajeError = ex.Message;
                ErrorBiz.SaveError(ex, "printer", Global.Usuario);
                return resultado;
            }
        }

        private PrintResult PrintComprobantedeMovimientoNormal(Movil movil, string importeMovimiento)
        {
            resultado = new PrintResult();
            try
            {
                printDocument1.DocumentName = "ComprobantedeApertura";
                StringBuilder datosMovimiento = new StringBuilder();
                _ = datosMovimiento.AppendLine("VENETO PRONTO");
                _ = datosMovimiento.AppendLine(DateTime.Now.ToShortDateString());
                _ = datosMovimiento.AppendLine(DateTime.Now.ToShortTimeString());
                _ = datosMovimiento.AppendLine();
                _ = datosMovimiento.AppendLine("-----------------------------------------");

                _ = datosMovimiento.AppendLine("Movil : " + movil.Numero.ToString());
                _ = datosMovimiento.AppendLine(movil.Nombre);
                _ = datosMovimiento.AppendLine("Movimiento Caja");
                _ = datosMovimiento.AppendLine("-----------------------------------------");
                _ = datosMovimiento.AppendLine();
                _ = datosMovimiento.AppendLine(importeMovimiento);
                _ = datosMovimiento.AppendLine();
                _ = datosMovimiento.AppendLine("-----------------------------------------");
                _ = datosMovimiento.AppendLine("*Firma:");
                _ = datosMovimiento.AppendLine();
                _ = datosMovimiento.AppendLine("*NO VALIDO COMO FACTURA");
                stringToPrint = datosMovimiento.ToString();
                printDocument1.Print();
                resultado.Estado = true;
                return resultado;
            }
            catch (Exception ex)
            {
                resultado.Estado = false;
                resultado.MensajeError = ex.Message;
                return resultado;
            }
        }

        public PrintResult PrintCierreMovil(int idMovil, List<MovimientoCajaMovil> movimientos, string saldo, string entregaMovil)
        {
            resultado = new PrintResult();
            entidadesVenetoDigital context = new entidadesVenetoDigital(Conexion.GetConexion());
            Movil movil = context.Persona.OfType<Movil>().Where(o => o.Id == idMovil).Single();

            try
            {
                printDocument1.DocumentName = "ComprobantedeCierreMoviles";
                StringBuilder datosMovimiento = new StringBuilder();
                _ = datosMovimiento.AppendLine("VENETO PRONTO");
                _ = datosMovimiento.AppendLine(DateTime.Now.ToShortDateString());
                _ = datosMovimiento.AppendLine(DateTime.Now.ToShortTimeString());
                _ = datosMovimiento.AppendLine();
                _ = datosMovimiento.AppendLine("-----------------------------------------");

                _ = datosMovimiento.AppendLine("Movil : " + movil.Numero.ToString());
                _ = datosMovimiento.AppendLine(movil.Nombre);
                _ = datosMovimiento.AppendLine("Cierre");
                _ = datosMovimiento.AppendLine("-----------------------------------------");
                _ = datosMovimiento.AppendLine("Cantidad de movimientos: " + movimientos.Count);
                _ = datosMovimiento.AppendLine("-----------------------------------------");
                _ = datosMovimiento.AppendLine();

                foreach (MovimientoCajaMovil mov in movimientos)
                {
                    _ = datosMovimiento.AppendLine(mov.Concepto.Descripcion + " " + mov.Importe.ToString("C2", new CultureInfo("es-AR")));
                }

                _ = datosMovimiento.AppendLine("Entrega movil: " + entregaMovil);
                _ = datosMovimiento.AppendLine("Saldo--------> " + saldo);
                _ = datosMovimiento.AppendLine();
                _ = datosMovimiento.AppendLine("-----------------------------------------");
                _ = datosMovimiento.AppendLine("*Firma:");
                _ = datosMovimiento.AppendLine();
                _ = datosMovimiento.AppendLine("*NO VALIDO COMO FACTURA");
                stringToPrint = datosMovimiento.ToString();
                printDocument1.Print();
                resultado.Estado = true;
                return resultado;
            }
            catch (Exception ex)
            {
                resultado.Estado = false;
                resultado.MensajeError = ex.Message;
                return resultado;
            }
            finally
            {
                context.Dispose();
            }
        }

        public PrintResult ImprimirNoFiscal(DatosPedido Pedido)
        {
            return Seteos.Default.IsESCPOS ? PrintNoFiscalESCPOS(Pedido) : PrintNoFiscalComandaNormal(Pedido);
        }

        private PrintResult PrintNoFiscalComandaNormal(DatosPedido Pedido)
        {
            return new PrintResult("", true);
        }

        private PrintResult PrintNoFiscalESCPOS(DatosPedido pedido)
        {
            resultado = new PrintResult();
            try
            {
                string datosCliente = "";
                datosCliente += escFontHeightX2On;
                datosCliente += escNewLine;
                datosCliente += escAlignCenter;
                datosCliente += "TIQUET NO FISCAL";
                datosCliente += escNewLine;
                datosCliente += escFontSmall;
                datosCliente += DateTime.Now.ToShortDateString();
                datosCliente += escNewLine;

                datosCliente += escAlignLeft;
                //MANDO ITEMS
                foreach (DatosItem item in pedido.DatosItem)
                {
                    if (item.IsPromo)
                    {
                        datosCliente += 1 + " x " + item.PrecioPromo.ToString("C2", new CultureInfo("es-AR"));
                        datosCliente += escNewLine;
                        string descripcionPromo = item.PromoNombre.ToLower();
                        if (descripcionPromo.Length > 15)
                        {
                            descripcionPromo = descripcionPromo.Substring(0, 15);
                        }

                        datosCliente += descripcionPromo + " " + item.PrecioPromo.ToString("C2", new CultureInfo("es-AR"));
                    }
                    else
                    {
                        string descripcion = item.ProductoNombre.ToLower();
                        if (descripcion.Length > 15)
                        {
                            descripcion = descripcion.Substring(0, 15);
                        }

                        datosCliente += item.Cantidad + " x " + item.PrecioUnitario.ToString("C2", new CultureInfo("es-AR"));
                        datosCliente += escNewLine;
                        datosCliente += descripcion + " " + (item.PrecioUnitario * item.Cantidad).ToString("C2", new CultureInfo("es-AR"));
                    }
                    datosCliente += escNewLine;
                }

                datosCliente += escFontHeightX2On;
                datosCliente += escNewLine;
                datosCliente += escAlignCenter;
                datosCliente += "TOTAL: " + pedido.PrecioTotal.ToString("C2", new CultureInfo("es-AR"));
                datosCliente += escFontHeightX2On;
                datosCliente += escNewLine;
                datosCliente += "SUMA DE PAGOS: " + pedido.SumadePagos;
                datosCliente += escNewLine;
                datosCliente += escFontSmall;
                datosCliente += "* NO VALIDO COMO FACTURA *";
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escCutFull;

                _ = RawPrinterHelper.SendStringToPrinter(Seteos.Default.ImpresoraComandas, datosCliente.ToString());
            }
            catch (Exception ex)
            {
                resultado.Estado = false;
                resultado.MensajeError = ex.Message;
                ErrorBiz.SaveError(ex, "printer", Global.Usuario);
            }

            return resultado;
        }

        private string DecimalToFiscal(decimal p)
        {
            return p.ToString().Replace(".", "").Replace(",", "");//DOS DECIMALES EJ: $0.10 => "0000010"|| $25 => 2500
        }

        /// <summary>
        /// Impresion de tiket fiscal para impresoras termicas de 80 mm
        /// 
        public PrintResult PrintFacturaElectronica(DatosPedido pedido, long cae, long numeroComprobante, PrintInfo info, DateTime vencimientoCae, int tipoComprobante = 6)
        {

            resultado = new PrintResult();
            try
            {

                int separador = 0;
                string spaces = "";
                // datos generales

                string datosCliente = "";
                datosCliente += escFontHeightX2On;
                datosCliente += escAlignCenter;
                datosCliente += info.Title;
                datosCliente += escNewLine;

                datosCliente += info.TipoFactura;
                datosCliente += escNewLine;

                datosCliente += escFontNormal;
                datosCliente += escAlignLeft;

                datosCliente += info.BusinesName;
                datosCliente += escNewLine;

                datosCliente += "CUIT: " + info.Cuit;
                datosCliente += escNewLine;

                datosCliente += info.IngresosBrutos;
                datosCliente += escNewLine;

                datosCliente += info.DomicilioComercial;
                datosCliente += escNewLine;

                datosCliente += info.Telefono;
                datosCliente += escNewLine;

                datosCliente += info.InicioActividades;
                datosCliente += escNewLine;

                datosCliente += info.RegimenImpositivo;
                datosCliente += escNewLine;

                datosCliente += "--------------------------------------------";
                datosCliente += escNewLine;
                datosCliente += "Fecha: " + DateTime.Now;
                datosCliente += escNewLine;
                datosCliente += "Nro. Comprobante: " + numeroComprobante;
                datosCliente += escNewLine;
                datosCliente += "Pto.venta: " + info.PuntoVenta;
                datosCliente += escNewLine;

                datosCliente += "--------------------------------------------";
                datosCliente += escNewLine;
                datosCliente += "Cliente: Consumidor Final"; //TODO: revisar cuando no sea CF
                datosCliente += escNewLine;

                datosCliente += "Condicion ante al IVA: Consumidor Final";
                datosCliente += escNewLine;
                datosCliente += "--------------------------------------------";
                datosCliente += escNewLine;

                datosCliente += "Cantidad / Prec. Unit.";
                datosCliente += escNewLine;

                datosCliente += "Descripcion                          IMPORTE";
                datosCliente += escNewLine;
                datosCliente += "--------------------------------------------";
                datosCliente += escNewLine;

                foreach (DatosItem item in pedido.DatosItem)
                {
                    string descripcion = item.ProductoNombre.ToLower();
                    if (descripcion.Length > 30)
                    {
                        descripcion = descripcion.Substring(0, 30);
                    }

                    datosCliente += item.Cantidad + " x " + item.PrecioUnitario.ToString("C2", new CultureInfo("es-AR"));
                    datosCliente += escNewLine;

                    separador = MAX_CHARACTERS_PER_LINE - (descripcion.Length + (item.PrecioUnitario * item.Cantidad).ToString("C2", new CultureInfo("es-AR")).Length);

                    spaces = new string(' ', separador);

                    datosCliente += descripcion + spaces + (item.PrecioUnitario * item.Cantidad).ToString("C2", new CultureInfo("es-AR"));
                    datosCliente += escNewLine;
                }

                datosCliente += "--------------------------------------------";
                datosCliente += escNewLine;
                datosCliente += "Descuentos:                           $ 0.00"; //TODO: fix alight and discounts
                datosCliente += escNewLine;

                //TODO: agregar vuelto

                datosCliente += "--------------------------------------------";
                datosCliente += escNewLine;


                string strTotal = "TOTAL: ";

                separador = MAX_CHARACTERS_PER_LINE - (strTotal.Length + pedido.PrecioTotal.ToString("C2", new CultureInfo("es-AR")).Length);
                spaces = new string(' ', separador);

                datosCliente += strTotal + spaces + pedido.PrecioTotal.ToString("C2", new CultureInfo("es-AR"));
                datosCliente += escNewLine;
                datosCliente += "--------------------------------------------";
                datosCliente += escNewLine;


                string strCae = "CAE: " + cae;
                string strVento = "VTO.CAE: " + vencimientoCae.ToShortDateString();

                separador = MAX_CHARACTERS_PER_LINE - (strCae.Length + strVento.Length);
                spaces = new string(' ', separador);



                datosCliente += strCae + spaces + strVento;
                datosCliente += escNewLine;


                //QR json antes de encode base 64
                //"{"ver":1,"fecha":"2020-10-13","cuit":30000000007,"ptoVta":10,"tipoCmp":1,"nroCmp":94,"importe":12100,"moneda":"DOL","ctz":65,"tipoDocRec":80,"nroDocRec":20000000001,"tipoCodAut":"E","codAut":70417054367476}";


                string str = JsonConvert.SerializeObject(
                                                          new //TODO: revisar
                                                          {
                                                              ver = 1,
                                                              fecha = DateTime.Now.ToString("yyyy-MM-dd"),
                                                              cuit = info.CuitLong,
                                                              ptoVta = info.PuntoVentaShort,
                                                              tipoCmp = tipoComprobante,
                                                              nroCmp = numeroComprobante,
                                                              importe = pedido.PrecioTotal,
                                                              moneda = "PES",
                                                              ctz = 1,
                                                              tipoDocRec = 99,
                                                              nroDocRec = 0,
                                                              tipoCodAut = "E",
                                                              codAut = cae

                                                          }
                                                        );
                datosCliente += escAlignCenter;
                datosCliente += escNewLine;

                //Mas info en https://download4.epson.biz/sec_pubs/pos/reference_en/escpos/gs_lparen_lk_fn165.html

                string base64String = Convert.ToBase64String(Encoding.UTF8.GetBytes(str));
                string QrData = "http://www.afip.gob.ar/fe/qr/?p=" + base64String;

                Encoding m_encoding = Encoding.GetEncoding("iso-8859-1"); //set encoding for QRCode
                int store_len = QrData.Length + 3;
                byte store_pL = (byte)(store_len % 256);
                byte store_pH = (byte)(store_len / 256);
                // buffer += initp; //initialize printer
                datosCliente += m_encoding.GetString(new byte[] { 29, 40, 107, 4, 0, 49, 65, 50, 0 });//Selects QR Code model
                datosCliente += m_encoding.GetString(new byte[] { 29, 40, 107, 3, 0, 49, 67, 4 });//Sets the module size of QR Code (el ultimo establece el tamaño)
                datosCliente += m_encoding.GetString(new byte[] { 29, 40, 107, 3, 0, 49, 69, 48 });//Selects the error correction level for QR Code
                datosCliente += m_encoding.GetString(new byte[] { 29, 40, 107, store_pL, store_pH, 49, 80, 48 });//Stores symbol data in the symbol storage area
                datosCliente += QrData;
                datosCliente += m_encoding.GetString(new byte[] { 29, 40, 107, 3, 0, 49, 81, 48 });//Prints QR Code symbol data stored in the system saving region


                double importeIva = CalculadoraImpuestos.IVA(pedido.PrecioTotal);
                datosCliente += GetRG5614Data(importeIva);


                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escCutFull;


                _ = RawPrinterHelper.SendStringToPrinter(Seteos.Default.ImpresoraComandas, datosCliente.ToString());

                resultado.Estado = true;
                return resultado;
            }
            catch (Exception ex)
            {
                resultado.Estado = false;
                resultado.MensajeError = ex.Message;
                ErrorBiz.SaveError(ex, "printer", Global.Usuario);
                return resultado;
            }
        }

        /// <summary>
        /// Gets the RG5614 data
        /// Régimen de Transparencia Fiscal al Consumidor (Ley 27.743)"
        /// "IVA Contenido": $1234  (total iva)
        /// "Otros Impuestos Nacionales Indirectos": 0.00. (acá no voy a poner nada)
        /// </summary>
        /// <param name="precioIVA"></param>
        private string GetRG5614Data(double precioIVA)
        {
            string rg = "";
            rg += escFontSmall;
            rg += escAlignLeft;
            rg += escNewLine;
            rg += "Regimen de Transparencia Fiscal al Consumidor (Ley 27.743)";
            rg += escNewLine;
            rg += "IVA Contenido: " + precioIVA.ToString("C2", new CultureInfo("es-AR"));
            rg += escNewLine;
            rg += "Otros Impuestos Nacionales Indirectos: 0.00";
            rg += escNewLine;
            rg += escFontNormal;
            return rg;

        }



        /// <summary>
        /// Imprime un array de string el primero en mayusculas
        /// </summary>
        /// <returns></returns>
        public PrintResult PrintGeneric(ArrayList arrayList)
        {
            resultado = new PrintResult();
            try
            {
                string datosCliente = "";
                int contador = 0;
                foreach (string item in arrayList)
                {
                    if (contador == 0)
                    {
                        datosCliente += escFontHeightX2On;
                    }
                    else
                    {
                        datosCliente += escFontNormal;
                    }

                    datosCliente += escNewLine;
                    datosCliente += escAlignCenter;
                    datosCliente += item;
                    datosCliente += escNewLine;

                    contador++;
                }

                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escNewLine;
                datosCliente += escCutFull;


                _ = RawPrinterHelper.SendStringToPrinter(Seteos.Default.ImpresoraComandas, datosCliente.ToString());

                resultado.Estado = true;
                return resultado;


            }
            catch (Exception ex)
            {
                resultado.Estado = false;
                resultado.MensajeError = ex.Message;
                ErrorBiz.SaveError(ex, "printer", Global.Usuario);
                return resultado;
            }

        }
    }




    /// <summary>
    /// CLASE PARA MANEJAR RESULTADO DE LA IMPRECION EN LA IMPRESORA DEL SISTEMA
    /// </summary>
    public class PrintResult
    {
        public string MensajeError { get; set; }

        public bool Estado { get; set; }

        public PrintResult(string mensajeError, bool estadoImpresora)
            : base()
        {
            MensajeError = mensajeError;
            Estado = estadoImpresora;
        }

        public PrintResult()
        {
            // TODO: Complete member initialization
        }
    }
}