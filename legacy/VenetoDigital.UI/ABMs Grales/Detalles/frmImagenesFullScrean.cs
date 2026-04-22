using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VenetoDigital.UI.ABMs_Grales.Detalles
{
    public partial class frmImagenesFullScrean : Form
    {
        private string path;

        public frmImagenesFullScrean(string pathImagen)
        {
            path = pathImagen;
            InitializeComponent();
            
        }

        private void ImagenesFullScrean_Load(object sender, EventArgs e)
        {
            ptbImagen.ImageLocation = path;
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(ImagenesFullScrean_KeyDown);
        }

        private void ImagenesFullScrean_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    break;
            }
        }        
    }
}
