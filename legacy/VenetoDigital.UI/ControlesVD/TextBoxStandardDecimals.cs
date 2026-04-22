using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VenetoDigital.UI.ControlesVD
{
    public class TextBoxStandardDecimals : System.Windows.Forms.TextBox
    {
        public TextBoxStandardDecimals()
        {
            //agregar cambios           

        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);
            String Aceptados = "0123456789.-" + Convert.ToChar(8);
            if (Aceptados.Contains("" + e.KeyChar))
            {
                if (e.KeyChar == '.' && this.Text.Contains("" + '.'))
                    e.Handled = true;
                else
                    e.Handled = false;
            }
            else
                e.Handled = true;

        }

    }

}

