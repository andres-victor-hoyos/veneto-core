using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;


namespace VenetoDigital.UI.ControlesVD
{
    public class ComboBoxListaPrecios : System.Windows.Forms.ComboBox
    {
        public ComboBoxListaPrecios()
        {
            var items = new[] { 
    new { Text = "Delivery", Value = "1" }, 
    new { Text = "Mostrador", Value = "2" }
    
};
            this.DisplayMember = "Text";
            this.ValueMember = "Value";
            this.DropDownStyle = ComboBoxStyle.DropDownList;


            this.DataSource = items;
            this.SelectedValue = 1;

        }




    }

}

