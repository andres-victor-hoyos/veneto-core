using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Deposito
{
    public partial class frmConsultaRetiros : Form
    {
        public frmConsultaRetiros()
        {
            InitializeComponent();
            dtgListado.AutoGenerateColumns = false;
        }

        private void frmConsultaRetiros_Load(object sender, EventArgs e)
        {
            dtpFechaDesde.Value = DateTime.Now.AddMonths(-1);
            Listar();
        }

        private void Listar()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.ContextOptions.LazyLoadingEnabled = true;
            DateTime fechaDesde = dtpFechaDesde.Value;
            DateTime fechaHasta = dtpFechaHasta.Value;

            var retiros = from r in context.Retiro.Where(o => o.Fecha >= fechaDesde
                                            && o.Fecha <= fechaHasta).ToList()
                          select new {
                          _Id = r.Id,
                          _Concepto = r.Concepto,
                          _Pedido_Id = r.Pedido.Id,
                          _Fecha = r.Fecha,
                          _Cliente = r.Pedido.Cliente != null ? r.Pedido.Cliente.GetInformacionGral().ToString() : "Sin Cliente",
                          _Direccion = r.Pedido.Cliente != null ? r.Pedido.Cliente.Domicilio.ToString() : "Sin Dirección"
                          };

           dtgListado.DataSource = retiros.ToList();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Listar();
        }

        private void MostrarDetalle()
        {
            if (dtgListado.SelectedRows.Count != 0)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                context.ContextOptions.LazyLoadingEnabled = true;
                var context2 = new entidadesVenetoDigital(Conexion.GetConexion());
                context2.ContextOptions.LazyLoadingEnabled = true;
                Int32 idpedido = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["_Pedido_Id"].Value);
                Int32 idretiro = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["_Id"].Value);
                Retiro retiro = context2.Retiro.Where(o => o.Id == idretiro).FirstOrDefault();
                Pedido pedido = context.Pedido.Where(o => o.Id == idpedido).FirstOrDefault();
                StringBuilder stringb = new StringBuilder();
                stringb.AppendLine(retiro.GetInformacionGral().ToString());
                stringb.AppendLine("Pedido:");
                stringb.AppendLine(pedido.GetInformacionItems().ToString());
                txtItemsPedido.Text = stringb.ToString();

                context.Dispose();
                context2.Dispose();
            }
            else
            {
                txtItemsPedido.Text = string.Empty;
            }
        }

        private void dtgListado_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            MostrarDetalle();
        }


    }
}
