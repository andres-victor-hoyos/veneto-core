namespace VenetoDigital.UI.Fiscal
{
    public partial class ReturnEntity
    {
        private string _MensajeError;
        private bool _Estado;
        private bool _OK;
        private bool _X;
        private bool _Z;



        public string MensajeError
        {
            get { return _MensajeError; }
            set { _MensajeError = value; }
        }

        public bool Estado
        {
            get { return _Estado; }
            set { _Estado = value; }
        }

        public bool Imprimio_OK
        {
            get { return _OK; }
            set { _OK = value; }
        }

        public bool Cierrre_X
        {
            get { return _X; }
            set { _X = value; }
        }

        public bool Cierrre_Z
        {
            get { return _Z; }
            set { _Z = value; }
        }

        private string totalCierre;

        public string TotalCierre
        {
            get
            {
                decimal t = 0;
                string ts = totalCierre.Remove(totalCierre.Length - 2, 2) + "." + totalCierre.Substring(totalCierre.Length - 2, 2);
                if (decimal.TryParse(ts, out t))
                    return t.ToString();
                else
                    return totalCierre;
            }
            set { totalCierre = value; }
        }


        //public string TotalCierre { get; set; }

        public long CAE { get; set; }
        public long NumeroComprobante { get; internal set; }

        public ReturnEntity(string mensajeError, bool estadoImpresora, bool imprimioOk)
            : base()
        {
            MensajeError = mensajeError;
            Estado = estadoImpresora;
            Imprimio_OK = imprimioOk;
        }

        public ReturnEntity()
        {
            // TODO: Complete member initialization
        }
    }
}
