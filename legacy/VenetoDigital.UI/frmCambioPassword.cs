using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.CrossCutting.Security;
using VenetoDigital.EF;


namespace VenetoDigital.UI
{

    public partial class frmCambioPassword : Form
    {
        Crypto crypto;
        public frmCambioPassword()
        {
            InitializeComponent();
            crypto = new Crypto();
        }



        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIngresar_Click_1(object sender, EventArgs e)
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                Usuario user = context.Persona.OfType<Usuario>()
                    .Where(o => o.Id == Global.Usuario && o.FechaBaja == null).FirstOrDefault();

                if (txtActual.Text != crypto.Decrypt(user.Password))
                {
                    lblMensajes.Text = "Password actual incorrecta.";
                    return;
                }
                else if (txtNueva.Text != txtReingreso.Text)
                {
                    lblMensajes.Text = "La nueva no concuerda con la reingresada.";
                    return;
                }
                else if (string.IsNullOrEmpty(txtActual.Text) || string.IsNullOrEmpty(txtNueva.Text)
                    || string.IsNullOrEmpty(txtReingreso.Text))
                {
                    lblMensajes.Text = "Complete los campos.";
                    return;
                }
                else if (txtActual.Text == txtNueva.Text)
                {
                    lblMensajes.Text = "La nueva password es identica a la anterior.";
                    return;
                }
                else
                {
                    user.Password = crypto.Encrypt(txtNueva.Text);
                    context.SaveChanges();
                    this.Close();
                }
                context.Dispose();
            }

        }

        private void frmCambioPassword_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    break;
                case Keys.Enter:
                    btnIngresar_Click_1(null, null);
                    break;
            }
        }

        private void frmCambioPassword_Load(object sender, EventArgs e)
        {
            txtActual.Focus();
        }
    }
}
