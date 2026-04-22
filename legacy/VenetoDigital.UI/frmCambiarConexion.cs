using System;
using System.ComponentModel;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;

namespace VenetoDigital.UI
{
    public partial class frmCambiarConexion : Form
    {
        public frmCambiarConexion()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            Conexion.SetServer(txtServer.Text);
            Conexion.SetDatabaseName(txtDbName.Text);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmCambiarConexion_Load(object sender, EventArgs e)
        {
            txtServer.Text = Conexion.GetDefaultServer();
            txtDbName.Text = Conexion.GetDataBaseName();
            //si esta compilado en modo debug se muestra el campo para cambiar la base de datos
#if DEBUG
            txtDbName.Visible = true;
            lblDbName.Visible = true;
#endif


           

        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            pnlWait.Visible = true;
            backgroundWorkerPago.RunWorkerAsync(txtServer.Text);
        }

        private void backgroundWorkerPago_DoWork(object sender, DoWorkEventArgs e)
        {
            StringBuilder mensajes = new StringBuilder();
            try
            {

                string[] serverArr = e.Argument.ToString().Split('\\');
                string server = serverArr.FirstOrDefault();

                Ping pingSender = new Ping();
                PingOptions options = new PingOptions();

                // Use the default Ttl value which is 128,
                // but change the fragmentation behavior.
                options.DontFragment = true;

                // Create a buffer of 32 bytes of data to be transmitted.
                string data = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                byte[] buffer = Encoding.ASCII.GetBytes(data);
                int timeout = 120;
                PingReply reply = pingSender.Send(server, timeout, buffer, options);

                if (reply.Status == IPStatus.Success)
                {
                    mensajes.AppendLine("Ping Exitoso");
                    if (!Conexion.TestDataBase(e.Argument.ToString()))
                        mensajes.AppendLine("Error: Base de datos no existe");

                    if (!Conexion.TestConection(e.Argument.ToString()))
                        mensajes.AppendLine("Error: No hay conexion a la base de datos");
                }

                else if (reply.Status == IPStatus.TimedOut)
                    mensajes.AppendLine("No hay Ping hacia el servidor");
                else
                    mensajes.AppendLine("Error: " + reply.Status);
            }
            catch (Exception ex)
            {
                mensajes.AppendLine("Error: " + ex.Message);
            }

            backgroundWorkerPago.ReportProgress(1, mensajes.ToString());

        }

        private void backgroundWorkerPago_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            Cursor.Current = Cursors.Default;
            pnlWait.Visible = false;
        }

        private void backgroundWorkerPago_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            lblMensajes.Text = e.UserState.ToString();
        }
    }
}
