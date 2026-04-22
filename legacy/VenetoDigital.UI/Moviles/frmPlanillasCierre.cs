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
    public partial class frmPlanillasCierre : Form
    {
        PlanillaBiz biz;
        ControlDeshabilitadoBiz controlDeshabilidadoBiz;
        public frmPlanillasCierre()
        {
            InitializeComponent();
            dtgListado.AutoGenerateColumns = false;
            biz = new PlanillaBiz();
            controlDeshabilidadoBiz = new ControlDeshabilitadoBiz();
        }

        private void frmPlanillas_Load(object sender, EventArgs e)
        {
            bool mostrar = controlDeshabilidadoBiz.IsEnabled(Global.Perfil, btnCerrarPlanilla.Name, this.Name);
            ((ToolStrip)this.Controls.Find("toolStripCierrePlanilla", false).FirstOrDefault())
                .Items.Find(btnCerrarPlanilla.Name, true).FirstOrDefault().Enabled = mostrar;

            dtgListado.Columns["TotalCierre"].Visible = mostrar;
            dtgListado.Columns["TotalSinTkt"].Visible = mostrar;
            dtgListado.Columns["TotalTkt"].Visible = mostrar;
            ListarPlanillas();
        }

        private void ListarPlanillas()
        {
            var planillas = from p in biz.GetPlanillasDisponibles()
                            select new
                            {
                                Id = p.Id,
                                FechaApertura = p.FechaApertura,
                                TotalEfvoMP = biz.GetTotalMercadoPagoEfectivo(p.Id).ToString("C2"),
                                TotalMP = biz.GetTotalMercadoPago(p.Id).ToString("C2"),
                                TotalCierre = biz.GetTotalEfectivo(p.Id).ToString("C2"),
                                TotalSinTkt = biz.GetTotalSinF9(p.Id).ToString("C2"),
                                TotalTkt = biz.GetTotalF9(p.Id).ToString("C2"),
                                Usuario = p.Usuario.UserName
                            };
            dtgListado.DataSource = planillas.ToList();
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

        private void CerrarPlanilla()
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                if (dtgListado.SelectedRows.Count > 0)
                {
                    int idPlanilla = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);

                    if (MessageBox.Show("Esta seguro de cerrar la planilla número: " + idPlanilla.ToString() +
                        " ? ", "Delivery",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                    {

                        if (biz.VerificarPlanillaPedidosPendientesDeEntrega(idPlanilla))
                        {
                            MessageBox.Show("No se puede cerrar la planilla,\r tiene pedidos pendientes de entrega", "Delivery");
                            return;
                        }

                        if (biz.VerificarPlanillaCierreMovil(idPlanilla))
                        {
                            MessageBox.Show("Debe cerrar los móviles", "Delivery");
                            return;
                        }

                        biz.CerrarPlanilla(idPlanilla);
                        biz.UpdateTotal(idPlanilla, biz.GetTotalEfectivo(idPlanilla));
                        if (MessageBox.Show("La planilla " + idPlanilla.ToString() +
                            " se cerró correctamente.\rDesea ver el reporte de pedidos? ", "Delivery",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                        {
                            try
                            {
                                Reportes.Reportes.ReportePlanilla(biz.GetPedidosReporteByPlanilla(idPlanilla));
                            }
                            catch (Exception ex)
                            {
                                ErrorBiz.SaveError(ex, this.Name, Global.Usuario);
                                MessageBox.Show("Error al mostrar el reporte");
                            }
                        }
                    }
                    ListarPlanillas();
                }
            }
            catch (Exception ex)
            {
                ErrorBiz.SaveError(ex, this.Name, Global.Usuario);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }

        }

        private void dtgListado_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    CerrarPlanilla();
                    break;
            }
        }

        private void btnCerrarPlanilla_Click(object sender, EventArgs e)
        {
            CerrarPlanilla();
        }

    }
}
