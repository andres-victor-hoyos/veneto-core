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
    public partial class PadNumerico : UserControl
    {
        public delegate void BotonPresionadoHandler(object modelo, BotonPresionadoEventArgs e);     
        public event BotonPresionadoHandler botonPresionado;

        public PadNumerico()
        {
            InitializeComponent();
        }

        protected void OnBotonPresionado(object modelo, BotonPresionadoEventArgs e)
        {
            //Si hay observadores, notificarles lanzando el evento
            if (botonPresionado != null)
            {
                botonPresionado(this, e);
            }
        }

        private void btn1_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoEventArgs("1")); }
        private void btn2_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoEventArgs("2")); }
        private void btn3_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoEventArgs("3")); }
        private void btn4_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoEventArgs("4")); }
        private void btn5_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoEventArgs("5")); }
        private void btn6_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoEventArgs("6")); }
        private void btn7_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoEventArgs("7")); }
        private void btn8_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoEventArgs("8")); }
        private void btn9_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoEventArgs("9")); }
        private void btn0_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoEventArgs("0")); }
        private void btnEsc_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoEventArgs("Esc")); }
        private void btnRestar_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoEventArgs("-")); }
        private void btnSumar_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoEventArgs("+")); }
        private void btnMultiplicar_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoEventArgs("*")); }
        private void btnDividir_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoEventArgs("/")); }
        private void btnPunto_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoEventArgs(".")); }
        private void btnEnter_Click(object sender, RoutedEventArgs e) { OnBotonPresionado(this, new BotonPresionadoEventArgs("Enter")); }
    }

    public class BotonPresionadoEventArgs : EventArgs
    {
        public string BotonPresionado {get; set;}

        public BotonPresionadoEventArgs(string botonPresionado)
        {
            BotonPresionado = botonPresionado;
        }
    }
}
