using System.Collections.Generic;
using VenetoDigital.EF.Partial_Clasess;

namespace VenetoDigital.UI.Fiscal
{
    public interface IFiscalStrategy
    {
        ReturnEntity StatusConRespuestas();
        ReturnEntity ImprimirFiscal(DatosPedido pedido);
        ReturnEntity SetearUsuarioenTiquetFiscal(string nombre);
        ReturnEntity CierreX();
        ReturnEntity CierreZ(string total);
        ReturnEntity SetOrGetEncabezadoyColaTiquetFiscal(ref Dictionary<int, string> dic, string action);
        ReturnEntity ImpresionNoFiscal(string texto);
        ReturnEntity ImpresionNoFiscalResumenZ(List<VentaFiscal> lista);
        ReturnEntity ImpresionNoFiscalTotalZ(decimal _total);
        ReturnEntity ImpresionNoFiscalTotales(decimal total, decimal apertura, decimal efectivo, decimal tarjeta, decimal egresos, decimal ingresos, decimal mercadoPago);


    }
}
