using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VenetoDigital.UI.ControlesVD
{
    public class TextBoxStandard : System.Windows.Forms.TextBox
    {
        public TextBoxStandard()
        {
            this.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
        }

        protected override void OnKeyPress(System.Windows.Forms.KeyPressEventArgs e)
        {
            base.OnKeyPress(e);
            if (e.KeyChar == (char)(Keys.Enter))
            {
                e.Handled = true; SendKeys.Send("{TAB}");
            }

            //if (this.Text.Length == 0)

            //    e.KeyChar = e.KeyChar.ToString().ToUpper().ToCharArray()[0];

            //else if (this.Text.Length > 0)

            //    e.KeyChar = e.KeyChar.ToString().ToLower().ToCharArray()[0];

        }

    }

}

