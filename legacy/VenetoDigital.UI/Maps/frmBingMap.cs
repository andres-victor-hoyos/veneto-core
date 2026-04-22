using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Maps
{
    public partial class frmBingMap : Form
    {
        public frmBingMap()
        {
            InitializeComponent();
        }

        public frmBingMap(string direccion)
        {
            InitializeComponent();

            bingMap1.LatitudSucursal = -31.666552;
            bingMap1.LongitudSucursal = -60.763521;

            string postfijo = string.Empty;

            try
            {
                using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                {
                    string[] config = context.Configuracion.Where(o => o.Nombre == "LongitudLatitudBingMaps").SingleOrDefault()?.Valor?.Split(';');
                    if (config.Count() > 0)
                    {
                        bingMap1.LatitudSucursal = Convert.ToDouble(config[0]);
                        bingMap1.LongitudSucursal = Convert.ToDouble(config[1]);
                    }

                    postfijo = context.Configuracion.Where(o => o.Nombre == "CiudadBingMaps").SingleOrDefault()?.Valor;

                }
            }
            catch (Exception ex)
            {
                ErrorBiz.SaveError(ex, this.Name, Global.Usuario);
            }

            bingMap1.PostFijo = postfijo;           
            bingMap1.BuscarDireccion(direccion);
        }
    }
}
