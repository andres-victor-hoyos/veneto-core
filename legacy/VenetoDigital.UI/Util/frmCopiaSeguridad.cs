using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.EF;

namespace VenetoDigital.UI
{
    public partial class frmCopiaSeguridad : Form
    {
        string path = string.Empty;
        public frmCopiaSeguridad()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("El backup se guardará en la carpeta: " + path + " del Servidor.\rDesea continuar? "
                , "Backup", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                == System.Windows.Forms.DialogResult.Yes)
            {
                try
                {
                    using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                    {
                        string query = "EXEC sp_BackupDatabases @backupLocation='" + path + "', @databaseName= 'venetodigital', @backupType='F'";

                        int reoafected = context.ExecuteStoreCommand(System.Data.Entity.TransactionalBehavior.DoNotEnsureTransaction, query, null);
                    }


                    MessageBox.Show("Backup creado exitosamente");
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        private void frmCopiaSeguridad_Load(object sender, EventArgs e)
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                path = context.Configuracion.Where(o => o.Nombre == "PATH_BACKUP_SQL").SingleOrDefault().Valor;
            }
            lblUbicacion.Text = "Ubicación: " + path;

            dtpClean.Value = DateTime.Now.AddMonths(-6);
        }

        private void btnCambiarUbicacion_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.RootFolder = Environment.SpecialFolder.MyComputer;
            folderBrowserDialog1.ShowNewFolderButton = true;
            DialogResult result = this.folderBrowserDialog1.ShowDialog();
            if (result == DialogResult.OK)
            {
                path = folderBrowserDialog1.SelectedPath;
                lblUbicacion.Text = "Ubicación: " + path;
            }
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Se limpiará la base de datos hasta la fecha seleccionada. Desea continuar? "
                               , "Limpieza", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                               == DialogResult.Yes)
            {
                if (MessageBox.Show("Esta seguro de limpiar la base de datos hasta la fecha seleccionada? \n Fecha seleccionada:  " + dtpClean.Value.ToShortDateString()
                                       , "Limpieza", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                                       == DialogResult.No)
                {
                    return;
                }


                try
                {

                    using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                    {
                        //enviar un formato 2025-10-2
                        string fecha = string.Format("{0}-{1}-{2} 00:00:00", dtpClean.Value.Year, dtpClean.Value.Month, dtpClean.Value.Day);

                        var sqlQuery = "EXEC Clean @desde='" + fecha + "'";

                        var result = context.ExecuteStoreQuery<CleanResult>(sqlQuery);

                        MessageBox.Show(string.Format("Operación exitosa, se limpiaron {0} registros", result.First().Count));

                    }



                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }
    }
}
