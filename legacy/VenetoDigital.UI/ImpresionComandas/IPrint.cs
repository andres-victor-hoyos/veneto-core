using System;
using System.Collections;
using System.Collections.Generic;
using VenetoDigital.EF;
using VenetoDigital.EF.Partial_Clasess;
using VenetoDigital.UI.Fiscal;

namespace VenetoDigital.UI.ImpresionComandas
{
    public interface IPrint
    {
        PrintResult PrintComanda(int idPedido, TipoComanda.Tipo tipo);
        PrintResult PrintComandaESCPOS(int idPedido, TipoComanda.Tipo tipo);
        PrintResult PrintComandaNormal(int idPedido, TipoComanda.Tipo tipo);
        PrintResult PrintComprobantedeMovimiento(Movil movil, string importeMovimiento);
        PrintResult PrintCierreMovil(int idMovil, List<MovimientoCajaMovil> movimientos, string saldo, string entregaMovil);
        PrintResult ImprimirNoFiscal(DatosPedido Pedido);
        PrintResult PrintFacturaElectronica(DatosPedido pedido, long cae, long numeroComprobante, PrintInfo info, DateTime vencimientoCae, int tipoComprobante = 6);
        PrintResult PrintGeneric(ArrayList cuerpo);
    }
}
