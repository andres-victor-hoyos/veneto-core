using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;
using VenetoDigital.Busines;
using VenetoDigital.UI.Pedidos;

namespace VenetoDigital.UI.Moviles
{
    public partial class frmPlanillas : Form
    {
        PlanillaBiz biz;
        public frmPlanillas()
        {
            InitializeComponent();
            dtgListado.AutoGenerateColumns = false;
            biz = new PlanillaBiz();
        }

        private void frmPlanillas_Load(object sender, EventArgs e)
        {
            ListarPlanillas();
        }

        private void ListarPlanillas()
        {
            var planillas = from p in biz.GetPlanillasDisponibles()
                            select new
                            {
                                Id = p.Id,
                                FechaApertura = p.FechaApertura,
                                Usuario = p.Usuario.UserName
                            };
            dtgListado.DataSource = planillas.ToList();


            int[] perfilesAdmins = { Perfil.Administrador, Perfil.Auditor, Perfil.Supervisor };

            btnAgregar.Enabled = perfilesAdmins.Contains(Global.Perfil);
            btnEliminar.Enabled = perfilesAdmins.Contains(Global.Perfil);
        }


        private void AbrirFrmPedidos()
        {
            if (dtgListado.SelectedRows.Count > 0)
            {
                Cursor.Current = Cursors.WaitCursor;
                frmPedidos frm = new frmPedidos();
                try
                {
                    frm.MdiParent = Application.OpenForms["Main"];
                    frm.WindowState = FormWindowState.Maximized;
                    Global.Planilla = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                    frm.Show();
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

                this.Close();
            }

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            biz.AddPlanilla(Global.Usuario);
            ListarPlanillas();
        }

        private void btnTrabajar_Click(object sender, EventArgs e)
        {
            AbrirFrmPedidos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dtgListado.RowCount > 0)
            {
                int idPlanilla = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                if (MessageBox.Show("Esta seguro de eliminar la planilla " + idPlanilla.ToString(), "Delivery", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.OK)
                {                    
                    List<Pedido> lista = biz.GetPedidosByPlanilla(idPlanilla);                    
                    if (lista.Count > 0)
                    {
                        MessageBox.Show("La planilla " + idPlanilla.ToString() + " tiene " + lista.Count() + " pedidos relacionados.\rNo se puede Eliminar",
                            "Planillas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        biz.DeletePlanilla(idPlanilla);
                        MessageBox.Show("La planilla " + idPlanilla.ToString() + " no tenía pedidos relacionados y se eliminó correctamente.");
                    }
                    ListarPlanillas();
                }
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmPlanillas_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    this.Close();
                    break;
            }
        }

        private void dtgListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            AbrirFrmPedidos();
        }

        private void dtgListado_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    AbrirFrmPedidos();
                    break;
            }
        }
    }
}
