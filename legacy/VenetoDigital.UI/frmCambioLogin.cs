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
     
    public partial class frmCambioLogin : Form
    {
        Crypto crypto;
        public frmCambioLogin()
        {            
            InitializeComponent();
            crypto = new Crypto();
        }
        
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            string encryptedPassword = crypto.Encrypt(txtPassword.Text);
            Usuario user = context.Persona.OfType<Usuario>()
                .Include("Perfil")
                .Where(o => o.UserName.Equals(txtUsuario.Text) 
                    && o.Password == encryptedPassword && o.FechaBaja == null).FirstOrDefault();
            if (user != null)
            {
                Global.Perfil = user.Perfil.Id;
                Global.Usuario = user.Id;
                Global.UsuarioNombre = user.Nombre;
                this.DialogResult = System.Windows.Forms.DialogResult.OK;

                List<Form> openForms = new List<Form>();

                foreach (Form f in Application.OpenForms)
                    openForms.Add(f);

                foreach (Form f in openForms)
                {
                    if (f.Name != "Main" && f.Name != "frmLogin" && f.Name != "frmCambioLogin")
                        f.Close();
                }
                
               this.Close();
            }
            else
            {
                MessageBox.Show("Usuario y/o contraseña erroneos", "Vuelva a intentar");
            }
            context.Dispose();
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
                    this.Close();
                    break;
                case Keys.Enter:
                    btnIngresar_Click(null,null);
                    break;
            }
        }
    }
}
