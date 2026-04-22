namespace VenetoDigital.UI.Fiscal
{
    public class PrintInfo
    {
        public string IngresosBrutos { get; set; }
        public string DomicilioComercial { get; set; }
        public string Title { get; internal set; }
        public string BusinesName { get; internal set; }
        public string Cuit { get; internal set; }
        public long CuitLong { get; internal set; }
        public string Telefono { get; internal set; }
        public string InicioActividades { get; internal set; }
        public string RegimenImpositivo { get; internal set; }
        public string TipoFactura { get; internal set; }     
        public string PuntoVenta { get; set; }
        public short PuntoVentaShort { get; set; }

        public static PrintInfo GetInfo()
        {
            PrintInfo info = new PrintInfo
            {
                Title = FiscalInfo.Default.Title,
                BusinesName = FiscalInfo.Default.BusinessName,
                Cuit = FiscalInfo.Default.CuitLong.ToString(),
                Telefono = FiscalInfo.Default.Telefono,
                InicioActividades = FiscalInfo.Default.InicioActividades,
                RegimenImpositivo = FiscalInfo.Default.RegimenImpositivo,
                IngresosBrutos = FiscalInfo.Default.IngresosBrutos,
                DomicilioComercial = FiscalInfo.Default.DomicilioComercial,
                TipoFactura = FiscalInfo.Default.TipoFactura,               
                PuntoVenta = FiscalInfo.Default.PuntoVentaShort.ToString(),
                CuitLong = FiscalInfo.Default.CuitLong,
                PuntoVentaShort = FiscalInfo.Default.PuntoVentaShort

            };


            return info;
        }
    }

}
