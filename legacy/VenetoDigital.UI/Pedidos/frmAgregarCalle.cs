using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Pedidos
{
    public partial class frmAgregarCalle : Form
    {
        Calle Calle;
        public frmAgregarCalle()
        {
            InitializeComponent();
        }

        private void frmAgregarCalle_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    this.Close();
                    break;
            }
        }

        private void txtNombre_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:

                    if (MessageBox.Show("Desea guardar la calle: " + txtNombre.Text, "Delivery", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.OK)
                    {
                        entidadesVenetoDigital context = new entidadesVenetoDigital(Conexion.GetConexion());
                        Int32 idLocalidad = Convert.ToInt32(context.Configuracion.Where(o => o.Nombre == "Localidad").FirstOrDefault().Valor);
                        Calle calle = new Calle(txtNombre.Text, null, context.Localidad.Where(o => o.Id == idLocalidad && o.FechaBaja == null).FirstOrDefault());
                        context.Calle.AddObject(calle);
                        context.SaveChanges();
                        Calle = calle;
                        this.DialogResult = System.Windows.Forms.DialogResult.OK;
                        this.Close();
                    }
                    break;
            }
        }

        public DialogResult ShowDialog(out Calle result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = Calle;
            return dialogResult;
        }
    }
}
