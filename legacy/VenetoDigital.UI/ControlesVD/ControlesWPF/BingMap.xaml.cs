using Microsoft.Maps.MapControl.WPF;
using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Xml;
using VenetoDigital.Busines;

namespace VenetoDigital.UI.ControlesVD.ControlesWPF
{
    /// <summary>
    /// Lógica de interacción para BingMap.xaml
    /// </summary>
    public partial class BingMap : UserControl
    {
        string BingMapsKey = "Avciw-40JKPQrd-G1LtYJ7DxaM1p6srURBj8dBIHSys75RfXo0FSODaupydUTVK1";

        public double LatitudSucursal { get; internal set; }
        public double LongitudSucursal { get; internal set; }       
        public string PostFijo { get; internal set; }

        public BingMap()
        {
            InitializeComponent();
            Mymap.Focus();
        }

        public void BuscarDireccion(string direccion)
        {


            if (!string.IsNullOrEmpty(direccion))
            {
                try
                {
                    SearchNearby.Text = direccion.Split(',')[0].ToString().ToUpper();
                }
                catch (Exception ex)
                {
                    ErrorBiz.SaveError(ex, this.Name, Global.Usuario);
                }

                Mymap.Children.Clear();

                //Get latitude and longitude coordinates for specified location
                XmlDocument searchResponse = Geocode(direccion);

                //Find and display points of interest near the specified location
                FindandDisplayNearbyPOI(searchResponse);

            }
            else
                SearchNearby.Focus();

            Mymap.Center = new Location(LatitudSucursal, LongitudSucursal);
            Mymap.ZoomLevel = 14;
            SetPushpingVeneto();


        }


        // Geocode an address and return a latitude and longitude
        public XmlDocument Geocode(string addressQuery)
        {

            //Create REST Services geocode request using Locations API
            string geocodeRequest = "http://dev.virtualearth.net/REST/v1/Locations/" + addressQuery + "?o=xml&key=" + BingMapsKey;

            //Make the request and get the response
            XmlDocument geocodeResponse = GetXmlResponse(geocodeRequest);

            return (geocodeResponse);
        }


        // Submit a REST Services or Spatial Data Services request and return the response
        private XmlDocument GetXmlResponse(string requestUrl)
        {
            System.Diagnostics.Trace.WriteLine("Request URL (XML): " + requestUrl);
            HttpWebRequest request = WebRequest.Create(requestUrl) as HttpWebRequest;
            using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
            {
                if (response.StatusCode != HttpStatusCode.OK)
                    throw new Exception(String.Format("Server error (HTTP {0}: {1}).",
                    response.StatusCode,
                    response.StatusDescription));
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(response.GetResponseStream());
                return xmlDoc;
            }
        }

        //Search for POI near a point
        private void FindandDisplayNearbyPOI(XmlDocument xmlDoc)
        {
            //Create namespace manager
            XmlNamespaceManager nsmgr = new XmlNamespaceManager(xmlDoc.NameTable);
            nsmgr.AddNamespace("rest", "http://schemas.microsoft.com/search/local/ws/rest/v1");

            //Get all geocode locations in the response 
            XmlNodeList locationElements = xmlDoc.SelectNodes("//rest:Location", nsmgr);
            if (locationElements.Count != 1)
            {
                MessageBox.Show("La dirección ingresada no puede ser geocodificada");
                 SetPushpingVeneto();
                return;
                //  ErrorMessage.Visibility = System.Windows.Visibility.Visible;
                //  ErrorMessage.Content = "The location you entered could not be geocoded.";
            }
            else
            {
                //Get the geocode location points that are used for display (UsageType=Display)
                XmlNodeList displayGeocodePoints =
                        locationElements[0].SelectNodes(".//rest:GeocodePoint/rest:UsageType[.='Display']/parent::node()", nsmgr);
                string latitude = displayGeocodePoints[0].SelectSingleNode(".//rest:Latitude", nsmgr).InnerText;
                string longitude = displayGeocodePoints[0].SelectSingleNode(".//rest:Longitude", nsmgr).InnerText;

                //Center the map at the geocoded location and display the results
                DisplayResults(Convert.ToDouble(longitude), Convert.ToDouble(latitude));

            }
        }


        //Show the POI address information and insert pushpins on the map
        private void DisplayResults(Double latitud, Double longitud)//(XmlDocument nearbyPOI)
        {
            SetPushpingVeneto();

            ////cliente
            Location clienteLoc = new Location(longitud, latitud);
            Pushpin ppcliente = new Pushpin();
            MapLayer.SetPosition(ppcliente, clienteLoc);
            Mymap.Children.Add(ppcliente);
            Label labelcliente = new Label();
            labelcliente.Content = "Cliente";
            labelcliente.Foreground = new SolidColorBrush(Colors.White);
            labelcliente.Background = new SolidColorBrush(Colors.Cyan);
            labelcliente.FontSize = 12;
            MapLayer.SetPosition(labelcliente, clienteLoc);
            Mymap.Children.Add(labelcliente);


            Mymap.Center = new Location(longitud, latitud);
            Mymap.ZoomLevel = 14;

        }

        private void SetPushpingVeneto()
        {
            Location myLoc = new Location(LatitudSucursal, LongitudSucursal);
            Pushpin myPin = new Pushpin();

            MapLayer.SetPosition(myPin, myLoc);
            Mymap.Children.Add(myPin);
            Label label = new Label();
            label.Content = "Veneto";
            label.Foreground = new SolidColorBrush(Colors.White);
            label.Background = new SolidColorBrush(Colors.Cyan);
            label.FontSize = 12;
            MapLayer.SetPosition(label, myLoc);
            Mymap.Children.Add(label);
        }

        //Search for POI elements when the Search button is clicked
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            Search();
        }

        private void SearchNearby_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
                Search();
        }

        void Search()
        {
            Mymap.Children.Clear();

            //Get latitude and longitude coordinates for specified location
            XmlDocument searchResponse = Geocode(SearchNearby.Text + PostFijo);

            //Find and display points of interest near the specified location
            FindandDisplayNearbyPOI(searchResponse);
        }

    }
}
