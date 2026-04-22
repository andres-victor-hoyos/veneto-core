using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace VenetoDigital.UI.ControlesVD.ControlesWPF
{
    /// <summary>
    /// Interaction logic for PadNumerico.xaml
    /// </summary>
    public partial class PadNumericoSoloNumeros : UserControl
    {
        public delegate void BotonPresionadoHandler(object modelo, BotonPresionadoSoloNumerosEventArgs e);     
        public event BotonPresionadoHandler botonPresionado;

        public PadNumericoSoloNumeros()
        {
            InitializeComponent();
        }

        protected void OnBotonPresionado(object modelo, BotonPresionadoSoloNumerosEventArgs e)
        {
            //Si hay observadores, notificarles lanzando el evento
            if (botonPresionado != null)
            {
                botonPresionado(this, e);
            }
        }

        private void btn1_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoSoloNumerosEventArgs("1")); }
        private void btn2_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoSoloNumerosEventArgs("2")); }
        private void btn3_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoSoloNumerosEventArgs("3")); }
        private void btn4_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoSoloNumerosEventArgs("4")); }
        private void btn5_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoSoloNumerosEventArgs("5")); }
        private void btn6_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoSoloNumerosEventArgs("6")); }
        private void btn7_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoSoloNumerosEventArgs("7")); }
        private void btn8_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoSoloNumerosEventArgs("8")); }
        private void btn9_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoSoloNumerosEventArgs("9")); }
        private void btn0_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoSoloNumerosEventArgs("0")); }        
        private void btnEnter_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoSoloNumerosEventArgs("Enter")); }
    }

    public class BotonPresionadoSoloNumerosEventArgs : EventArgs
    {
        public string BotonPresionado {get; set;}

        public BotonPresionadoSoloNumerosEventArgs(string botonPresionado)
        {
            BotonPresionado = botonPresionado;
        }
    }
}
