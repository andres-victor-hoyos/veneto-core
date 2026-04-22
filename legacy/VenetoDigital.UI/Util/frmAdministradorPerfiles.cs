using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Estadisticas
{
    public partial class frmAdministradorPerfiles : Form
    {
        public frmAdministradorPerfiles()
        {
            InitializeComponent();
            dtgListado.AutoGenerateColumns = false;
            dtgListado.ReadOnly = false;
        }

        private void frmAdministradorPerfiles_Load(object sender, EventArgs e)
        {
            CargarPermisos();
        }

        private void CargarPermisos()
        {
            entidadesVenetoDigital context = new entidadesVenetoDigital(Conexion.GetConexion());

            List<ControlDeshabilitado> lista = new List<ControlDeshabilitado>();
            foreach (ControlDeshabilitado menu in context.ControlDeshabilitado.Include("Perfil").ToList().OrderBy(o => o.Descripcion))
            {
                ControlDeshabilitado nuevo = new ControlDeshabilitado();
                nuevo.Descripcion = menu.Descripcion;
                nuevo.Id = menu.Id;
                nuevo.Administrador = menu.Perfil.Where(o => o.Id == Perfil.Administrador).FirstOrDefault() == null ? true : false;
                nuevo.Cajero = menu.Perfil.Where(o => o.Id == Perfil.Cajero).FirstOrDefault() == null ? true : false;
                nuevo.Supervisor = menu.Perfil.Where(o => o.Id == Perfil.Supervisor).FirstOrDefault() == null ? true : false;
                nuevo.Auditor = true;
                lista.Add(nuevo);
            }

            //deshabilito  la columna
            DataGridViewCheckBoxColumn ch1 = new DataGridViewCheckBoxColumn();
            ch1 = (DataGridViewCheckBoxColumn)dtgListado.Columns["Auditor"];
            ch1.ReadOnly = true;
            dtgListado.DataSource = lista.ToList();
        }

        private void bntCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Desea guadar los cambios?", "Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
            {
                GuardarDatos();
                this.Close();
            }
        }

        private void GuardarDatos()
        {
            Cursor.Current = Cursors.WaitCursor;
            entidadesVenetoDigital context = new entidadesVenetoDigital(Conexion.GetConexion());
            Perfil cajero = context.Perfil.Include("ControlDeshabilitado").Where(o => o.Id == Perfil.Cajero).FirstOrDefault();
            cajero.ControlDeshabilitado.Clear(); ;
            Perfil supervisor = context.Perfil.Include("ControlDeshabilitado").Where(o => o.Id == Perfil.Supervisor).FirstOrDefault();
            supervisor.ControlDeshabilitado.Clear(); ;
            Perfil administrador = context.Perfil.Include("ControlDeshabilitado").Where(o => o.Id == Perfil.Administrador).FirstOrDefault();
            administrador.ControlDeshabilitado.Clear(); ;

            foreach (DataGridViewRow rw in dtgListado.Rows)
            {
                if (!Convert.ToBoolean(rw.Cells["Cajero"].Value))
                {
                    int IdControl = Convert.ToInt16(rw.Cells["Id"].Value);
                    ControlDeshabilitado control = context.ControlDeshabilitado.Where(o => o.Id == IdControl).FirstOrDefault();
                    cajero.ControlDeshabilitado.Add(control);
                }

                if (!Convert.ToBoolean(rw.Cells["Supervisor"].Value))
                {
                    int IdControl = Convert.ToInt16(rw.Cells["Id"].Value);
                    ControlDeshabilitado control = context.ControlDeshabilitado.Where(o => o.Id == IdControl).FirstOrDefault();
                    supervisor.ControlDeshabilitado.Add(control);
                }

                if (!Convert.ToBoolean(rw.Cells["Administrador"].Value))
                {
                    int IdControl = Convert.ToInt16(rw.Cells["Id"].Value);
                    ControlDeshabilitado control = context.ControlDeshabilitado.Where(o => o.Id == IdControl).FirstOrDefault();
                    administrador.ControlDeshabilitado.Add(control);
                }
            }
            context.SaveChanges();
            Cursor.Current = Cursors.Default;
        }
    }


}

