using System;
using System.Data;
using System.Deployment.Application;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;
using VenetoDigital.UI.ABMs_Grales;
using VenetoDigital.UI.Deposito;
using VenetoDigital.UI.Mostrador;
using VenetoDigital.UI.Moviles;
using VenetoDigital.UI.Pedidos;

namespace VenetoDigital.UI
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();

#if (!DEBUG)

            timerPedidosProgramados.Interval = 60000;

#endif

        }



        private void familiasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("ABMFamilias");

            try
            {
                if (frm == null)
                {
                    frm = new ABMFamilias();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose();
                frm.Close();
            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Esta Seguro de Abandonar la Aplicacion", "Cerrar Aplicacion", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
                this.Close();
        }

        private void subFamiliasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("ABMSubFamilias");
            try
            {
                if (frm == null)
                {
                    frm = new ABMSubFamilias();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }

        }

        private void recepciónDePedidosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmPedidos");
            try
            {
                if (frm == null)
                {
                    frmPlanillas frmPlanilla = new frmPlanillas();
                    frmPlanilla.ShowDialog();
                }
                else
                {
                    frm.BringToFront();
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose();
                frm.Close();
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void mediosDePagoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("ABMMediosdePago");
            try
            {
                if (frm == null)
                {
                    frm = new ABMMediosdePago();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }
        }

        private void movilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("ABMMoviles");
            try
            {
                if (frm == null)
                {
                    frm = new ABMMoviles();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }

        }

        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("ABMProductos");

            try
            {

                if (frm == null)
                {
                    frm = new ABMProductos();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }

        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("ABMUsuarios");
            try
            {
                if (frm == null)
                {
                    frm = new ABMUsuarios();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }

        }

        private void asignarPedidosAMóvilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Form frm = MdiChildExist("frmAsignarPedidosMovil");
            try
            {
                if (frm == null)
                {
                    frm = new frmAsignarPedidosMovil();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void buscarDireccionInternetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Maps.frmBingMap map = new Maps.frmBingMap(string.Empty);
            map.ShowDialog();
        }

        private void barriosToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("ABMBarrios");
            try
            {
                if (frm == null)
                {
                    frm = new ABMBarrios();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }
        }

        private void zonasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("ABMZonas");
            try
            {
                if (frm == null)
                {
                    frm = new ABMZonas();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }

        }

        private void segmentosCallesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("ABMSegmentosCalles");
            try
            {


                if (frm == null)
                {
                    frm = new ABMSegmentosCalles();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }

        }

        private void subZonasEntreCallesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("ABMSubZonasEntreCalles");
            try
            {
                if (frm == null)
                {
                    frm = new ABMSubZonasEntreCalles();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }

        }

        private void callesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("ABMCalles");
            try
            {
                if (frm == null)
                {
                    frm = new ABMCalles();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }
        }

        private void bancosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("ABMBancos");
            try
            {


                if (frm == null)
                {
                    frm = new ABMBancos();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }

        }

        private void entidadesFinancierasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("ABMEntidadesFinancieras");
            try
            {
                if (frm == null)
                {
                    frm = new ABMEntidadesFinancieras();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }

        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("ABMClientes");
            try
            {
                if (frm == null)
                {
                    frm = new ABMClientes();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose();
                frm.Close();
            }

        }

        private Form MdiChildExist(string name)
        {
            foreach (Form frmExiste in this.MdiChildren)
                if (frmExiste.Name == name)
                    return frmExiste;
            return null;
        }

        private void Main_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        public string GetCurrentPublishVersion()
        {
            string ver = "";
            if (ApplicationDeployment.IsNetworkDeployed)
            {
                ApplicationDeployment ad = ApplicationDeployment.CurrentDeployment;
                ver = ad.CurrentVersion.ToString();
            }
            else
            {

                ver = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();
            }
            return ver;
        }

        private void Main_Load(object sender, EventArgs e)
        {
#if DEBUG
            this.Text = "Veneto Digital - Modo testing";

            //mostrar advertencia del modo testing
            MessageBox.Show("Modo Testing habilitado", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);

#endif

            lblVersion.Text = "Version: " + GetCurrentPublishVersion();
            tmCheckUpdate.Interval = 1000 * 60 * 360;
            using (entidadesVenetoDigital context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.Persona.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                context.Configuracion.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                txtUsuario.Text = "Nombre de Usuario: " + context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).FirstOrDefault().UserName.ToUpper();
                HabilitarMenuXPerfil();
                context.Dispose();
            }
        }

        private void HabilitarMenuXPerfil()
        {
            //HABILITO TODOS
            using (entidadesVenetoDigital context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.ControlDeshabilitado.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;

                foreach (ControlDeshabilitado menu in context.ControlDeshabilitado)
                {
                    try
                    {
                        if (((MenuStrip)this.Controls.Find(menu.NombreControl, false).FirstOrDefault()) != null && ((MenuStrip)this.Controls.Find(menu.NombreControl, false).FirstOrDefault()).Items.Find(menu.Nombre, true).FirstOrDefault() != null)
                            ((MenuStrip)this.Controls.Find(menu.NombreControl, false).FirstOrDefault()).Items.Find(menu.Nombre, true).FirstOrDefault().Enabled = true;//SI NO FIGURA EN LA TABLA LO CARGA IGUALMENTE
                    }
                    catch (Exception ex)
                    {
                        ErrorBiz.SaveError(ex, this.Name, Global.Usuario);
                    }
                }

                Usuario usuario = context.Persona.OfType<Usuario>().Include("Perfil.ControlDeshabilitado").Where(o => o.Id == Global.Usuario).FirstOrDefault();
                cambiarPasswordDeToolStripMenuItem.Text = "Cambiar Password de " + usuario.UserName;
                foreach (ControlDeshabilitado menu in usuario.Perfil.ControlDeshabilitado)
                {
                    try
                    {
                        if (((MenuStrip)this.Controls.Find(menu.NombreControl, false).FirstOrDefault()) != null)
                            ((MenuStrip)this.Controls.Find(menu.NombreControl, false).FirstOrDefault()).Items.Find(menu.Nombre, true).FirstOrDefault().Enabled = false;//SI NO FIGURA EN LA TABLA LO CARGA IGUALMENTE
                    }
                    catch (Exception ex)
                    {
                        ErrorBiz.SaveError(ex, this.Name, Global.Usuario);
                    }
                }

            }
        }

        private void aperturaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmAperturaMoviles");
            try
            {
                if (frm == null)
                {
                    frm = new frmAperturaMoviles();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }
        }

        private void parámetrosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Panel_de_Configuracion frm = new Panel_de_Configuracion();
            frm.ShowDialog();
        }

        private void promocionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("ABMPromociones");
            try
            {
                if (frm == null)
                {
                    frm = new ABMPromociones();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }
            }
            catch (Exception ex)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error); frm.Close();
            }
        }

        private void pedidosEntregadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmBusquedadePedidos");
            try
            {


                if (frm == null)
                {
                    frm = new frmBusquedadePedidos();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error); frm.Close();
            }

        }

        private void toolStripMenuItem2_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Desea salir de la Aplicación", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                this.Close();

        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCambioLogin login = new frmCambioLogin();
            DialogResult diag = login.ShowDialog();
            entidadesVenetoDigital context = new entidadesVenetoDigital(Conexion.GetConexion());

            if (diag == System.Windows.Forms.DialogResult.OK)
            {
                HabilitarMenuXPerfil();
                this.Visible = true;
                txtUsuario.Text = "Nombre de Usuario: " + context.Persona.OfType<Usuario>().Where(o => o.Id == Global.Usuario).FirstOrDefault().UserName.ToUpper();
            }
            context.Dispose();
        }

        private void movimientosCierreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmMovimientosCierrreMovil");
            try
            {
                if (frm == null)
                {
                    frm = new frmMovimientosCierrreMovil();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error); var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }
        }

        private void registrosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmPuntoDeVenta");
            try
            {
                if (frm == null)
                {
                    frm = new frmPuntoDeVenta();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error); var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }
        }

        private void estadisticasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmEstadisticas");
            try
            {
                if (frm == null)
                {
                    frmSegundoNivelLogin login = new frmSegundoNivelLogin();

                    if (login.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        frm = new Informes.frmEstadisticas();
                        frm.MdiParent = this;
                        frm.WindowState = FormWindowState.Maximized;
                        frm.Show();
                    }
                }
                else
                {
                    frm.BringToFront();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error); var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }
        }

        private void administradorDePerfilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmAdministradorPerfiles");
            try
            {
                if (frm == null)
                {
                    frm = new Estadisticas.frmAdministradorPerfiles();
                    frm.ShowDialog();
                }
                else
                {
                    frm.BringToFront();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error); var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }
        }

        private void retiroDeMercaderiasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmRetiros");
            try
            {
                if (frm == null)
                {
                    frm = new Deposito.frmRetiros();
                    frm.ShowDialog();
                }
                else
                {
                    frm.BringToFront();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error); var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }
        }

        private void movimientosDeCajaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmCaja");
            string name = "frmCaja";
            try
            {
                if (frm == null)
                {
                    frm = new CajaChicaYGastos.frmCaja();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error); var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose();
            }
        }

        private void btnMovimientosCaja_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmConsultarMovimientosCaja");
            string name = "frmConsultarMovimientosCaja";
            try
            {
                if (frm == null)
                {
                    frm = new CajaChicaYGastos.frmConsultarMovimientosCaja();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error); var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose();
            }

        }

        private void cambiarPasswordDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmCambioPassword");
            try
            {
                if (frm == null)
                {
                    frm = new frmCambioPassword();
                    frm.ShowDialog();
                }
                else
                {
                    frm.BringToFront();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error); var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }
        }

        public void MostrarNotifyIcon(string mensaje)
        {
            notify.Visible = true;
            notify.ShowBalloonTip(3000000, "Entregas Programadas", mensaje, ToolTipIcon.Info);
        }

        private void ListarEntregaProgramada()
        {
            using (entidadesVenetoDigital context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.Pedido.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                StringBuilder mensaje = new StringBuilder();

                if (context.Pedido.Any(o => o.PedidoTipo.Nombre == PedidoTipo.Delivery &&
                                           o.EstadoPedido.Nombre == EstadoPedido.EntregaProgramada))
                {
                    DateTime dat = DateTime.Now;

                    foreach (Pedido p in context.Pedido.Include("Cliente.Telefono")
                                           .Where(o => o.PedidoTipo.Nombre == PedidoTipo.Delivery &&
                                               o.EstadoPedido.Nombre == EstadoPedido.EntregaProgramada
                                               & o.FechaHoraAviso < dat).ToList())
                    {
                        mensaje.AppendLine(p.Cliente.Apellido + " " + p.Cliente.Nombre + " - " + p.Cliente.Telefono.Numero);
                    }

                    if (!string.IsNullOrEmpty(mensaje.ToString()))
                    {
                        MostrarNotifyIcon(mensaje.ToString());
                    }
                    else
                    {
                        notify.Visible = false;
                    }
                }
                context.Dispose();
                timerPedidosProgramados.Enabled = true;
            }
        }

        private void notify_Click(object sender, EventArgs e)
        {
            ListarEntregaProgramada();
        }

        private void timerPedidosProgramados_Tick(object sender, EventArgs e)
        {
            ListarEntregaProgramada();
        }

        private void actualizacionASucursalesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmExportarActualizacion frmExportar = new frmExportarActualizacion();
            frmExportar.ShowDialog();
        }

        private void copiaDeSeguridadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCopiaSeguridad copia = new frmCopiaSeguridad();
            copia.ShowDialog();
        }

        private void desdeSucursalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmImpotarActualizacion frmImportar = new frmImpotarActualizacion();
            frmImportar.ShowDialog();
        }

        private void verTotalesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPlanillasCierre cierre = new frmPlanillasCierre();
            cierre.ShowDialog();
        }

        private void desdeNubeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmImpotarActualizacionFromWebAPI frmImportar = new frmImpotarActualizacionFromWebAPI();
            frmImportar.ShowDialog();
        }

        private void bIretiroMercaderias_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmInformeRetiros");
            try
            {
                if (frm == null)
                {
                    frm = new Informes.frmInformeRetiros();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error); var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }
        }

        private void bRemitos_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmRemitos");
            try
            {
                if (frm == null)
                {
                    frm = new frmRemitos();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }
        }

        private void bMovimientos_Click(object sender, EventArgs e)
        {
            frmMovimientos frmMovivien = new frmMovimientos();
            frmMovivien.ShowDialog();
        }

        private void bNotaPedido_Click(object sender, EventArgs e)
        {
            sfdNotaPedido.Title = "Guardar Nota de Pedido";
            sfdNotaPedido.DefaultExt = "*.xls";
            sfdNotaPedido.Filter = "Archivo de Excel (*.xls)|*.xls";

            if (sfdNotaPedido.ShowDialog() == DialogResult.OK)
            {
                Microsoft.Office.Interop.Excel.Application oXL = new Microsoft.Office.Interop.Excel.Application();
                oXL.Visible = true;
                oXL.DisplayAlerts = true;
                Microsoft.Office.Interop.Excel.Workbook mWorkBook = null;
                Microsoft.Office.Interop.Excel.Range range = null;


                try
                {
                    string pathPlantilla = Directory.GetCurrentDirectory() + @"\Plantillas\NOTA_DE_PEDIDO_VENETO.xls";
                    string pathSeleccionado = sfdNotaPedido.FileName;
                    File.Copy(pathPlantilla, pathSeleccionado, true);

                    if (System.IO.File.Exists(pathSeleccionado))
                    {
                        mWorkBook = oXL.Workbooks.Open(pathSeleccionado, false, false, 5, "", "", false, Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "", true,
                            false, 0, true, false, false);
                    }

                    Microsoft.Office.Interop.Excel.Worksheet sheet = mWorkBook.Worksheets[1] as Microsoft.Office.Interop.Excel.Worksheet;

                    #region comentados
                    // get the end of values to the right (will stop at the first empty cell)
                    //range = range.get_End(Microsoft.Office.Interop.Excel.XlDirection.xlToRight);

                    // get the end of values toward the bottom, looking in the last column (will stop at first empty cell)
                    // range = range.get_End(Microsoft.Office.Interop.Excel.XlDirection.xlDown);

                    // get the address of the bottom, right cell
                    //string downAddress = range.get_Address(
                    //    false, false, Microsoft.Office.Interop.Excel.XlReferenceStyle.xlA1,
                    //    Type.Missing, Type.Missing);

                    // Get the range, then values from a1
                    // range = sheet.get_Range("A1", downAddress);
                    #endregion

                    #region BALDES COMUNES
                    range = sheet.get_Range("A7", "A26");
                    object[,] BaldesComunesvalues = (object[,])range.Value;

                    for (int i = 1; i <= BaldesComunesvalues.GetLength(0); i++)
                    {
                        string codigoFabrica = BaldesComunesvalues[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {

                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                                try
                                {
                                    Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                    oXL.Cells[i + 6, 3] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0); //TODO: REVISAR
                                }
                                catch { }
                            }
                        }
                    }

                    #endregion

                    #region BALDES ESPECIALES
                    range = sheet.get_Range("F7", "F31");

                    object[,] BaldesEspecialesvalues = (object[,])range.Value;

                    for (int i = 1; i <= BaldesEspecialesvalues.GetLength(0); i++)
                    {
                        string codigoFabrica = BaldesEspecialesvalues[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {
                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                oXL.Cells[i + 6, 8] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0); //TODO: REVISAR
                            }
                        }
                    }

                    #endregion

                    #region BALDES EXTRAS
                    range = sheet.get_Range("K7", "K32");

                    object[,] BaldesExtrasvalues = (object[,])range.Value;

                    for (int i = 1; i <= BaldesExtrasvalues.GetLength(0); i++)
                    {
                        string codigoFabrica = BaldesExtrasvalues[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {
                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                                try
                                {
                                    Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                    oXL.Cells[i + 6, 13] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0); //TODO: REVISAR
                                }
                                catch { }
                            }
                        }
                    }

                    #endregion

                    #region POSTRES HELADOS
                    range = sheet.get_Range("A41", "A45");

                    object[,] PostresHeladosvalues = (object[,])range.Value;

                    for (int i = 1; i <= PostresHeladosvalues.GetLength(0); i++)
                    {
                        string codigoFabrica = PostresHeladosvalues[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {
                            context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                try
                                {
                                    Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                    oXL.Cells[i + 40, 3] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0);
                                }
                                catch
                                { }
                            }
                        }
                    }

                    #endregion

                    #region TORTAS HELADAS
                    range = sheet.get_Range("A50", "A53");

                    object[,] TortasHeladasvalues = (object[,])range.Value;

                    for (int i = 1; i <= TortasHeladasvalues.GetLength(0); i++)
                    {
                        string codigoFabrica = TortasHeladasvalues[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {
                            context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                try
                                {
                                    Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                    oXL.Cells[i + 49, 3] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0);
                                }
                                catch
                                { }
                            }
                        }
                    }

                    #endregion

                    #region LINEA DORADA
                    range = sheet.get_Range("A50", "A53");

                    object[,] LineaDoradavalues = (object[,])range.Value;

                    for (int i = 1; i <= LineaDoradavalues.GetLength(0); i++)
                    {
                        string codigoFabrica = LineaDoradavalues[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {
                            context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                try
                                {
                                    Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                    oXL.Cells[i + 58, 3] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0);
                                }
                                catch
                                { }
                            }
                        }
                    }

                    #endregion

                    #region VENETO 300
                    range = sheet.get_Range("A65", "A74");

                    object[,] Veneto300values = (object[,])range.Value;

                    for (int i = 1; i <= Veneto300values.GetLength(0); i++)
                    {
                        string codigoFabrica = Veneto300values[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {
                            context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                try
                                {
                                    Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                    oXL.Cells[i + 64, 3] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0);
                                }
                                catch
                                { }
                            }
                        }
                    }

                    #endregion

                    #region ENVASES PASTA Y MIEL
                    range = sheet.get_Range("A85", "A97");

                    object[,] EnvasePyMvalues = (object[,])range.Value;

                    for (int i = 1; i <= EnvasePyMvalues.GetLength(0); i++)
                    {
                        string codigoFabrica = EnvasePyMvalues[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {
                            context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                try
                                {
                                    Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                    oXL.Cells[i + 84, 3] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0);
                                }
                                catch
                                { }
                            }
                        }
                    }

                    #endregion

                    #region ENVASES TELGOPOR
                    range = sheet.get_Range("A100", "A111");

                    object[,] EnvaseTelgovalues = (object[,])range.Value;

                    for (int i = 1; i <= EnvaseTelgovalues.GetLength(0); i++)
                    {
                        string codigoFabrica = EnvaseTelgovalues[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {
                            context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                try
                                {
                                    Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                    oXL.Cells[i + 99, 3] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0);
                                }
                                catch
                                { }
                            }
                        }
                    }

                    #endregion

                    #region FREEZER
                    range = sheet.get_Range("A118", "A121");

                    object[,] Freezervalues = (object[,])range.Value;

                    for (int i = 1; i <= Freezervalues.GetLength(0); i++)
                    {
                        string codigoFabrica = Freezervalues[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {
                            context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                try
                                {
                                    Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                    oXL.Cells[i + 117, 3] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0);
                                }
                                catch
                                { }
                            }
                        }
                    }

                    #endregion

                    #region LINEA FAMILIAR
                    range = sheet.get_Range("F41", "F65");

                    object[,] LineaFamiliarvalues = (object[,])range.Value;

                    for (int i = 1; i <= LineaFamiliarvalues.GetLength(0); i++)
                    {
                        string codigoFabrica = LineaFamiliarvalues[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {
                            context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                try
                                {
                                    Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                    oXL.Cells[i + 40, 8] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0);
                                }
                                catch
                                { }
                            }
                        }
                    }

                    #endregion

                    #region BARRA VENETO
                    range = sheet.get_Range("F72", "F79");

                    object[,] BarraVenetovalues = (object[,])range.Value;

                    for (int i = 1; i <= BarraVenetovalues.GetLength(0); i++)
                    {
                        string codigoFabrica = BarraVenetovalues[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {
                            context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                try
                                {
                                    Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                    oXL.Cells[i + 71, 8] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0);
                                }
                                catch
                                { }
                            }
                        }
                    }

                    #endregion

                    #region ENVASES E INSUMOS
                    range = sheet.get_Range("F84", "F128");

                    object[,] EnvasesEInsumosvalues = (object[,])range.Value;

                    for (int i = 1; i <= EnvasesEInsumosvalues.GetLength(0); i++)
                    {
                        string codigoFabrica = EnvasesEInsumosvalues[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {
                            context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                try
                                {
                                    Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                    oXL.Cells[i + 83, 8] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0);
                                }
                                catch
                                { }
                            }
                        }
                    }

                    #endregion

                    #region LINEA IMPULSIVA
                    range = sheet.get_Range("K41", "K55");

                    object[,] lineaImpulsivavalues = (object[,])range.Value;

                    for (int i = 1; i <= lineaImpulsivavalues.GetLength(0); i++)
                    {
                        string codigoFabrica = lineaImpulsivavalues[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {

                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                                try
                                {
                                    Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                    oXL.Cells[i + 40, 13] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0); //TODO: REVISAR
                                }
                                catch { }
                            }
                        }
                    }

                    #endregion

                    #region LINEA FAMILIAR COOL CREAM
                    range = sheet.get_Range("K58", "K61");

                    object[,] lineaFamiliarCoolvalues = (object[,])range.Value;

                    for (int i = 1; i <= lineaFamiliarCoolvalues.GetLength(0); i++)
                    {
                        string codigoFabrica = lineaFamiliarCoolvalues[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {
                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                                try
                                {
                                    Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                    oXL.Cells[i + 57, 13] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0); //TODO: REVISAR
                                }
                                catch { }
                            }
                        }
                    }

                    #endregion

                    #region LINEA LA CAMPESINA
                    range = sheet.get_Range("K65", "K66");

                    object[,] lineaLaCampesinavalues = (object[,])range.Value;

                    for (int i = 1; i <= lineaLaCampesinavalues.GetLength(0); i++)
                    {
                        string codigoFabrica = lineaLaCampesinavalues[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {
                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                                try
                                {
                                    Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                    oXL.Cells[i + 64, 13] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0); //TODO: REVISAR
                                }
                                catch { }
                            }
                        }
                    }

                    #endregion

                    #region CANDY
                    range = sheet.get_Range("K71", "K76");

                    object[,] Candyvalues = (object[,])range.Value;

                    for (int i = 1; i <= Candyvalues.GetLength(0); i++)
                    {
                        string codigoFabrica = Candyvalues[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {
                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                                try
                                {
                                    Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                    oXL.Cells[i + 70, 13] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0); //TODO: REVISAR
                                }
                                catch { }
                            }
                        }
                    }

                    #endregion

                    #region ADITIVOS
                    range = sheet.get_Range("K84", "K107");

                    object[,] Aditivosvalues = (object[,])range.Value;

                    for (int i = 1; i <= Aditivosvalues.GetLength(0); i++)
                    {
                        string codigoFabrica = Aditivosvalues[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {
                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                                try
                                {
                                    Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                    oXL.Cells[i + 83, 13] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0); //TODO: REVISAR
                                }
                                catch { }
                            }
                        }
                    }

                    #endregion

                    #region ULTRACONGELADOS-CAFETERIA
                    range = sheet.get_Range("K118", "K133");

                    object[,] UltraCafetevalues = (object[,])range.Value;

                    for (int i = 1; i <= UltraCafetevalues.GetLength(0); i++)
                    {
                        string codigoFabrica = UltraCafetevalues[i, 1].ToString();

                        using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                        {
                            if (context.Producto.Any(o => o.Codigo == codigoFabrica && o.StockMaximo > o.Stock))
                            {
                                context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                                try
                                {
                                    Producto p = context.Producto.Where(o => o.Codigo == codigoFabrica).Single();
                                    oXL.Cells[i + 117, 13] = decimal.Round(p.StockMaximo, 0) - decimal.Round(p.Stock, 0); //TODO: REVISAR
                                }
                                catch { }
                            }
                        }
                    }

                    #endregion

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error al cargar excell", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ErrorBiz.SaveError(ex, this.Name, Global.Usuario);
                }
                finally
                {
                    //range = null;
                    //if (mWorkBook != null)
                    //    mWorkBook.Close(false, Missing.Value, Missing.Value);
                    //mWorkBook = null;
                    //if (oXL != null)
                    //    oXL.Quit();
                    //oXL = null;
                }

            }
        }

        private void devolucionesMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmDevoluciones");
            string name = "frmDevoluciones";
            try
            {
                if (frm == null)
                {
                    frm = new frmDevoluciones();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error); var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose();
            }
        }

        private void listadoDeBonosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmInformeBonos");
            string name = "frmInformeBonos";
            try
            {
                if (frm == null)
                {
                    frm = new Informes.frmInformeBonos();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error); var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose();
            }

        }

        private void movimientoEntreDepósitosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Deposito.frmAperturaBaldes frmAB = new Deposito.frmAperturaBaldes();
            frmAB.ShowDialog();
        }

        private void productosRankingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmProductosRanking");
            string name = "frmProductosRanking";
            try
            {
                if (frm == null)
                {
                    frm = new Sistema.frmProductosRanking();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                    frm.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error); var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose();
            }

        }

        private void emisoresDeBonosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("ABMBonos");
            string name = "ABMBonos";
            try
            {
                if (frm == null)
                {
                    frm = new ABMBonos();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                    frm.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error); var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose();
            }

        }


        private bool CheckUpdate()
        {
            Boolean doUpdate = false;

            UpdateCheckInfo info = null;

            if (ApplicationDeployment.IsNetworkDeployed)
            {
                ApplicationDeployment ad = ApplicationDeployment.CurrentDeployment;

                try
                {
                    info = ad.CheckForDetailedUpdate();
                }
                catch
                {
                    doUpdate = false;
                }

                if (info.UpdateAvailable)
                {
                    doUpdate = true;
                }
            }
            return doUpdate;
        }

        private void DoUpdate()
        {
            UpdateCheckInfo info = null;

            if (ApplicationDeployment.IsNetworkDeployed)
            {
                ApplicationDeployment ad = ApplicationDeployment.CurrentDeployment;

                try
                {
                    info = ad.CheckForDetailedUpdate();

                }
                catch (DeploymentDownloadException dde)
                {

                    MessageBox.Show("La nueva versión de la aplicación no se puede descargar en este momento. \n\nCompruebe la conexión de red o vuelva a intentarlo más tarde. Error: " + dde.Message);
                    return;
                }
                catch (InvalidDeploymentException ide)
                {

                    MessageBox.Show("No se puede comprobar si hay una nueva versión de la aplicación.El despliegue de ClickOnce está dañado.Vuelva a implementar la aplicación e inténtelo de nuevo. Error: " + ide.Message);
                    return;
                }
                catch (InvalidOperationException ioe)
                {

                    MessageBox.Show("Esta aplicación no se puede actualizar. Es probable que no sea una aplicación ClickOnce. Error: " + ioe.Message);
                    return;
                }

                if (info.UpdateAvailable)
                {
                    Boolean doUpdate = true;

                    if (doUpdate)
                    {
                        try
                        {
                            ad.Update();

                            MessageBox.Show("La aplicación se ha actualizado y se reiniciará.");
                            Application.Restart();
                        }
                        catch (DeploymentDownloadException dde)
                        {
                            MessageBox.Show("No se puede instalar la versión más reciente de la aplicación. \n\n Compruebe la conexión de red o vuelva a intentarlo más tarde. Error: " + dde);
                            return;
                        }
                    }
                }
            }
        }

        private void tmCheckUpdate_Tick(object sender, EventArgs e)
        {
            if (CheckUpdate())
            {
                notifyUpdate.Visible = true;
                notifyUpdate.ShowBalloonTip(3000000, "Actualización Veneto Pronto", "Hay una actualización disponible! \n\nHaga click aca para descargarla o cierre y abra el sistema.", ToolTipIcon.Info);
            }
        }

        private void actualizarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CheckUpdate())
            {
                if (MessageBox.Show("Hay una actualización disponible.", "Actualización", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    DoUpdate();
                }
            }
            else
                MessageBox.Show("No hay actualizaciónes disponibles.", "Actualización");


        }

        private void notifyUpdate_Click(object sender, EventArgs e)
        {
            DoUpdate();
        }

        private void notifyUpdate_MouseClick(object sender, MouseEventArgs e)
        {
            DoUpdate();
        }

        private void sistemasReceptoresDePedidosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("ABMSistemasReceptores");
            try
            {
                if (frm == null)
                {
                    frm = new ABMSistemasReceptores();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }
        }

        private void pagosOnlineToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmPagosOnline");
            try
            {
                if (frm == null)
                {
                    frm = new Informes.frmPagosOnline();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }
        }

        private void btActualizarStockDesdeExcel_Click(object sender, EventArgs e)
        {
            Form frm = MdiChildExist("frmActualizarStockExcel");
            try
            {
                if (frm == null)
                {
                    frm = new frmActualizarStockExcel();
                    frm.MdiParent = this;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                }
                else
                {
                    frm.BringToFront();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error en apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                Error err = new Error();
                err.Descripcion = ex.Message; err.Pantalla = frm.Name; err.UserId = Global.Usuario; err.Pantalla = frm.Name; err.UserId = Global.Usuario;
                err.Fecha = DateTime.Now; context.Error.AddObject(err); context.SaveChanges();
                context.Dispose(); frm.Close();
            }
        }
    }
}







