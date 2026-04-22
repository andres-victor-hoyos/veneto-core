using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.CrossCutting.Security;
using VenetoDigital.EF;
using System.Data.Entity;


namespace VenetoDigital.UI
{

    public partial class frmLogin : Form
    {
        Crypto crypto;

        public frmLogin()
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
            if (!backgroundWorker1.IsBusy)
            {
                btnIngresar.Enabled = false;
                btnCancelar.Enabled = false;
                txtPassword.Enabled = false;
                txtUsuario.Enabled = false;
                pbProgreso.Visible = true;
                string[] credenciales = new[] { txtPassword.Text, txtUsuario.Text };
                backgroundWorker1.RunWorkerAsync(credenciales);
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            lblServidor.Text = Conexion.GetDefaultServer();
            label3.Text = GetCurrentPublishVersion();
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
                    btnIngresar_Click(null, null);
                    break;
            }
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                {
                    string encryptedPassword = crypto.Encrypt(((string[])e.Argument)[0]);
                    string username = ((string[])e.Argument)[1];
                    Usuario user = context.Persona.OfType<Usuario>()
                        .Include("Perfil")
                        .Where(o => o.UserName.Equals(username) && o.Password == encryptedPassword && o.FechaBaja == null).AsNoTracking().FirstOrDefault();
                    if (user != null)
                    {
                        ViewModelLogin vml = new ViewModelLogin() { UsuarioPerfilId = user.Perfil.Id, UsuarioID = user.Id, UsuarioNombre = user.Nombre };
                        backgroundWorker1.ReportProgress(1, vml);
                    }
                    else
                    {
                        backgroundWorker1.ReportProgress(2);
                    }

                    try
                    {
                        Global.PromedioBalde = Convert.ToDecimal(context.Configuracion.Where(o => o.Nombre == "PromedioBalde").SingleOrDefault().Valor);                       
                    }
                    catch
                    {
                        Global.PromedioBalde = 1; //para que no explote por la  divicion en zero
                    }

                    if (context.Configuracion.Where(o => o.Nombre == "HabilitarVentaGranel").FirstOrDefault() != null)
                    {
                        string ventaGranel = context.Configuracion.Where(o => o.Nombre == "HabilitarVentaGranel").FirstOrDefault().Valor;
                        Global.VentaGranelHabilitada = Convert.ToBoolean(ventaGranel);
                    }

                    context.Dispose();
                }
            }
            catch
            {

                backgroundWorker1.ReportProgress(10);
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Error != null)
            {
                lblMensajes.Text = e.Error.Message;
            }

            pbProgreso.Visible = false;
            btnIngresar.Enabled = true;
            btnCancelar.Enabled = true;
            txtPassword.Enabled = true;
            txtUsuario.Enabled = true;
            txtPassword.SelectAll();
            txtPassword.Focus();
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            if (e.ProgressPercentage == 1)
            {
                ViewModelLogin l = (ViewModelLogin)e.UserState;
                Global.Perfil = l.UsuarioPerfilId;
                Global.Usuario = l.UsuarioID;
                Global.UsuarioNombre = l.UsuarioNombre;
                this.DialogResult = DialogResult.OK;
                this.Close();

            }
            else if (e.ProgressPercentage == 10)
            {
                lblMensajes.Text = "Error de conexión a la base de datos";
            }
            else
            {
                btnIngresar.Enabled = true;
                btnCancelar.Enabled = true;
                txtPassword.Enabled = true;
                txtUsuario.Enabled = true;
                pbProgreso.Visible = false;
                txtPassword.SelectAll();
                lblMensajes.Text = "Verificar datos ingresados";
            }
        }

        public string GetCurrentPublishVersion()
        {
            string ver = "";
            if (System.Deployment.Application.ApplicationDeployment.IsNetworkDeployed)
            {
                System.Deployment.Application.ApplicationDeployment ad =
                System.Deployment.Application.ApplicationDeployment.CurrentDeployment;
                ver = ad.CurrentVersion.ToString();
            }
            return ver;
        }

        private void toolStripConexion_Click(object sender, EventArgs e)
        {
            frmCambiarConexion frm = new frmCambiarConexion();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                lblServidor.Text = Conexion.GetDefaultServer();
                txtUsuario.Focus();
            }
        }
    }

    internal class ViewModelLogin
    {
        public int UsuarioID { get; set; }
        public int UsuarioPerfilId { get; set; }
        public string UsuarioNombre { get; set; }
    }
}
