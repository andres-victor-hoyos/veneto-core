using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Moviles
{
    public partial class frmMovimientosCierrreMovil : Form
    {
        MovilBiz movilBiz;
        public frmMovimientosCierrreMovil()
        {
            InitializeComponent();
            movilBiz = new MovilBiz();
        }

        private void CargarDatos()
        {
            var moviles = from r in movilBiz.GetMovilesAbiertos().ToList()
                          select new
                          {
                              Id = r.Id,
                              Numero = r.Numero,
                              Nombre = r.Nombre,
                              FechaApertura = r.FechaApertura
                          }
                              into selection
                              orderby selection.Nombre
                              select selection;

            dtgListado.DataSource = moviles.ToList();
        }

        private void frmMovimientosCierrreMovil_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void movimientosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dtgListado.SelectedRows.Count > 0)
            {               
                Int32 idMovil = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                frmMovimientos frmMov = new frmMovimientos(idMovil);
                frmMov.ShowDialog();
            }
            CargarDatos();
        }

        private void cierreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dtgListado.SelectedRows.Count > 0)
            {
                Int32 idMovil = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                frmCierreMovil frmMovimientosCierre = new frmCierreMovil(idMovil);
                frmMovimientosCierre.ShowDialog();
                CargarDatos();

            }
        }

        private void frmMovimientosCierrreMovil_Enter(object sender, EventArgs e)
        {
            CargarDatos();
        }


    }
}
