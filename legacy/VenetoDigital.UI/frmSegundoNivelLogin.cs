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

    public partial class frmSegundoNivelLogin : Form
    {
        Crypto crypto;
        public frmSegundoNivelLogin()
        {
            InitializeComponent();
            crypto = new Crypto();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                string pass = txtPassword.Text.Remove(0, 1);
                string primeraLetra = txtPassword.Text.Substring(0, 1).ToUpper();
                string encryptedPassword = crypto.Encrypt(pass);

                if (context.Persona.OfType<Usuario>()
                    .Any(o => o.UserName.Equals(txtUsuario.Text)
                        && o.Password == encryptedPassword && o.FechaBaja == null && o.Perfil.Id == Perfil.Auditor) && primeraLetra == "V")
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                else
                {
                    MessageBox.Show("Falló la doble autorización", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                }
                this.Close();
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            txtUsuario.Focus();
        }

        private void frmLogin_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    this.Close();
                    break;
                case Keys.Enter:
                    btnIngresar_Click(null, null);
                    break;
            }
        }
    }
}
