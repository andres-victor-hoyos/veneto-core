using System.Collections.Generic;
using VenetoDigital.EF.Partial_Clasess;
using VenetoDigital.UI.ImpresionComandas;


namespace VenetoDigital.UI.Fiscal
{
    public class Context
    {


        // The Context maintains a reference to one of the Strategy objects. The
        // Context does not know the concrete class of a strategy. It should
        // work with all strategies via the Strategy interface.
        private IFiscalStrategy _strategy;
        private IPrint _print;

        public Context(IPrint print)
        {
            _print = print;
        }

        // Usually, the Context allows replacing a Strategy object at runtime.

        public void SetStrategy(TipoFacturacion tipoFacturacion)
        {
            _strategy = GetStrategy(tipoFacturacion);
        }

        private IFiscalStrategy GetStrategy(TipoFacturacion tipoFacturacion)
        {
            switch (tipoFacturacion)
            {
                case TipoFacturacion.Papel:
                    return new Papel();
                case TipoFacturacion.Electronica:
                    return new Electronica(_print);
                case TipoFacturacion.ElectronicaHomologacion:
                    return new Electronica(_print);

            }

            return null;
        }


        // The Context delegates some work to the Strategy object instead of
        // implementing multiple versions of the algorithm on its own.
        public ReturnEntity ImprimirFiscal(DatosPedido pedido)
        {
            return _strategy.ImprimirFiscal(pedido);
        }

        public ReturnEntity StatusConRespuestas()
        {
            return _strategy.StatusConRespuestas();
        }

        public ReturnEntity SetearUsuarioenTiquetFiscal(string nombre)
        {
            return _strategy.SetearUsuarioenTiquetFiscal(nombre);
        }

        public ReturnEntity CierreX()
        {
            return _strategy.CierreX();
        }

        public ReturnEntity CierreZ(string total)
        {
            return _strategy.CierreZ(total);
        }

        public ReturnEntity SetOrGetEncabezadoyColaTiquetFiscal(ref System.Collections.Generic.Dictionary<int, string> dic, string action)
        {
            return _strategy.SetOrGetEncabezadoyColaTiquetFiscal(ref dic, action);
        }


        public ReturnEntity ImpresionNoFiscal(string texto)
        {
            return _strategy.ImpresionNoFiscal(texto);
        }

        public ReturnEntity ImpresionNoFiscalResumenZ(List<VentaFiscal> lista)
        {
            return _strategy.ImpresionNoFiscalResumenZ(lista);
        }

        public ReturnEntity ImpresionNoFiscalTotalZ(decimal _total)
        {
            return _strategy.ImpresionNoFiscalTotalZ(_total);
        }

        public ReturnEntity ImpresionNoFiscalTotales(decimal total, decimal apertura, decimal efectivo, decimal tarjeta, decimal egresos, decimal ingresos, decimal mercadoPago)
        {
            return _strategy.ImpresionNoFiscalTotales(total, apertura, efectivo, tarjeta, egresos, ingresos, mercadoPago);
        }

    }
}
