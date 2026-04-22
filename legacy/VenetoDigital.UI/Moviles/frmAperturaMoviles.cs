using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Moviles
{
    public partial class frmAperturaMoviles : Form
    {

        public frmAperturaMoviles()
        {
            InitializeComponent();
        }

        private void OcultarColumnas()
        {
            dtgListado.Columns["Id"].Visible = false;
        }

        private void CargarMoviles()//BUSCO LOS MOVILES QUE NO ESTAN ABIERTOS
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                var moviles = from r in context.Persona.OfType<Movil>().Where(o => o.Abierto == false && o.FechaBaja == null).ToList()
                              select new { Id = r.Id, Numero = r.Numero, Nombre = r.Nombre, Domicilio = r.Direccion };
                dtgListado.DataSource = moviles.ToList();
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            if (dtgListado.SelectedRows.Count != 0)
            {
                if (MessageBox.Show("Desea Habilitar el Movil " + dtgListado.SelectedRows[0].Cells["Numero"].Value.ToString(), "Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                {
                    using (entidadesVenetoDigital context = new entidadesVenetoDigital(Conexion.GetConexion()))
                    {
                        Int32 idMovil = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                        Movil movil = context.Persona.OfType<Movil>().Where(o => o.Id == idMovil).FirstOrDefault();
                        movil.Abierto = true;
                        movil.FechaApertura = DateTime.Now;
                        context.SaveChanges();
                        context.Dispose();
                    }
                }

                CargarMoviles();
            }
        }

        private void frmAperturaMoviles_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    break;
            }
        }

        private void frmAperturaMoviles_Enter(object sender, EventArgs e)
        {
            CargarMoviles();
            OcultarColumnas();
        }
    }
}
