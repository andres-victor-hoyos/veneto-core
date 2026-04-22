using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VenetoDigital.UI
{
    public partial class frmNuevoTexto : Form
    {
        string texto; 


        public frmNuevoTexto()
        {
            InitializeComponent();
        }

        private void frmNuevoTexto_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    this.Close();
                    break;
                case Keys.Enter:
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                    texto = txtTexto.Text;
                    break;
            }
        }

        public DialogResult ShowDialog(out string result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = texto;
            return dialogResult;
        }



    }
}
