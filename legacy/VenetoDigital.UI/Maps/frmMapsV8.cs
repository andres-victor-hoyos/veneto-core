using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using VenetoDigital.EF;
using System.Linq;
using VenetoDigital.Busines;

namespace VenetoDigital.UI.Maps
{
    [ComVisible(true)]
    public partial class frmMapsV8 : Form
    {
        bool conDir = false;
        ConfiguracionBiz configBiz;
        LocalidadBiz localidadBiz;
        string direccion;

        public frmMapsV8(string _direccion)
        {
            InitializeComponent();
            configBiz = new ConfiguracionBiz();
            localidadBiz = new LocalidadBiz();
            direccion = _direccion;

            if (string.IsNullOrEmpty(direccion))
            {
                direccion = configBiz.GetByNombre("DireccionBingMaps");
                conDir = false;
            }
            else
            {
                SearchTbx.Text = direccion;
                conDir = true;
            }

            //Allow the Webpage to call methods in this form.
            MyWebBrowser.ObjectForScripting = this;

            //Get the file path to the HTML file that has the map.
            string htmlPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().GetModules()[0].FullyQualifiedName) + "\\Maps\\Map.html";

            //Navigate to the local HTML file.
            MyWebBrowser.Navigate(new Uri(htmlPath));

            

            SearchTbx.Focus();
        }

        /// <summary>
        /// Updates the map center/zoom labels. This is exposed publically so that the HTML page can call it.
        /// </summary>
        /// <param name="latitude">Latitude value of the center of the map.</param>
        /// <param name="longitude">Longitude value of the center of the map.</param>
        /// <param name="zoom">Zoom level of the map.</param>
        public void UpdateMapViewInfo(double latitude, double longitude, double zoom)
        {
            //Update the Map center/zoom label text.
            MapCenterLabel.Text = string.Format("{0:0.#####},{1:0.#####}", latitude, longitude);
            MapZoomLabel.Text = zoom.ToString();
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            direccion = SearchTbx.Text;
            Buscar();
        }

        private void Buscar()
        {
            if (conDir)
                //Invoke the search function in the HTML page and pass in the search query value.
                MyWebBrowser.Document.InvokeScript("search", new object[] { direccion });
            else
            {
                string localidad = string.Empty;

                int idloc = int.Parse(configBiz.GetByNombre("Localidad"));
                localidad = localidadBiz.GetById(idloc).Nombre;

                string texto = direccion + ", " + localidad + ", ARGENTINA";
                MyWebBrowser.Document.InvokeScript("search", new object[] { texto.ToUpper() });
            }
        }

        private void SearchTbx_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    Buscar();
                    break;
            }
        }

        public void Showmensaje()
        {
            MessageBox.Show("No se encuentran resultados");
        }

        public void BuscarDireccion()
        {
            MyWebBrowser.Document.InvokeScript("search", new object[] { direccion });
        }
    }
}
