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

namespace VenetoDigital.UI
{
    public partial class frmRemitos : Form
    {
        public frmRemitos()
        {
            InitializeComponent();
        }

        private void frmRemitos_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    break;
                case Keys.Enter:

                    break;
            }
        }

        private void frmRemitos_Load(object sender, EventArgs e)
        {
            CargarRemitos();
            Cargarproductos();
        }

        private void CargarRemitos()
        {
            try
            {
                using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                {
                    //FILTRO FECHAS
                    DateTime d = new DateTime(dtpFechaDesde.Value.Year, dtpFechaDesde.Value.Month, dtpFechaDesde.Value.Day, 0, 0, 0);
                    DateTime h = new DateTime(dtpFechaHasta.Value.Year, dtpFechaHasta.Value.Month, dtpFechaHasta.Value.Day, 23, 59, 59);

                    var listado = from r in context.Remito
                                      .Include("Usuario")
                                      .Where(o => o.Fecha >= d
                                                && o.Fecha <= h).ToList()
                                  select new
                                  {
                                      Id = r.Id,
                                      Numero = r.Numero,
                                      Fecha = r.Fecha,
                                      UsuarioCarga = r.Usuario,
                                      Tipo = r.Tipo.ToString()
                                  };
                    dgListado.DataSource = listado.ToList();
                }
            }
            catch (Exception ex)
            {
                ErrorBiz.SaveError(ex, this.Name, Global.Usuario);
            }
        }

        private void Cargarproductos()
        {
            if (dgListado.SelectedRows.Count > 0)
            {
                using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                {
                    Int32 idremito = Convert.ToInt32(dgListado.SelectedRows[0].Cells["Id"].Value);
                    var listado = from p in context.RemitoLog
                                      .Include("Producto")
                                      .Where(o => o.Remito.Id == idremito)
                                      .ToList()
                                  select new
                                  {
                                      Producto = p.Producto.ToString(),
                                      Cantidad = p.Cantidad,
                                      CantidadAnterior = p.CantidadAnterior,
                                      CantidadIngresada = p.CantidadIngresada
                                  };
                    dtgProductos.DataSource = listado.ToList();
                }
            }
        }

        private void dgListado_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Cargarproductos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarRemitos();
        }
    }
}
