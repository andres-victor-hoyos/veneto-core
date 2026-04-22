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
     
    public partial class frmAutorizar : Form
    {
        Int32 idUsuario;
        Crypto crypto;

        public frmAutorizar()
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
            if (context.Persona.OfType<Usuario>().Any(o => o.UserName.Equals(txtUsuario.Text) && o.Password == encryptedPassword))
            {
                idUsuario = idUsuario = context.Persona.OfType<Usuario>().Where(o => o.UserName.Equals(txtUsuario.Text) && o.Password == encryptedPassword).FirstOrDefault().Id;
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Usuario y/o contraseña erroneos", "Vuelva a intentar");
            }

            context.Dispose();
        }

        private void frmLogin_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    break;
                case Keys.Enter:
                    btnIngresar_Click(null, null);
                    break;
            }
        }

        public DialogResult ShowDialog(out Int32 result)
        {  
            DialogResult dialogResult = base.ShowDialog();
            result = idUsuario;
            return dialogResult;
        }

        private void frmAutorizar_Load(object sender, EventArgs e)
        {
            txtUsuario.Focus();
        }
    }
}
