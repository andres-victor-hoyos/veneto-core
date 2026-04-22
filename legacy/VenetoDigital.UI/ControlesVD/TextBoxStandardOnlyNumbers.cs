using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VenetoDigital.UI.ControlesVD
{
    public class TextBoxStandardOnlyNumbers : System.Windows.Forms.TextBox
    {
        public TextBoxStandardOnlyNumbers()
        {
            //agregar cambios           

        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);
            //PERMITIR SOLO NUMEROS
            if (Char.IsDigit(e.KeyChar))
            {
                e.Handled = false;
            }
            else if (Char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else if (Char.IsSeparator(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }

        }


    }

}

