using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.Busines;

namespace VenetoDigital.UI.Moviles
{
    public partial class frmBuscarMovil : Form
    {
        Int32 idMovil;
        MovilBiz movilBiz;
        PedidoBiz pedidoBiz;

        public frmBuscarMovil()
        {
            InitializeComponent();
            dtgListado.AutoGenerateColumns = false;
            movilBiz = new MovilBiz();
        }
        private void frmBuscarMovil_Load(object sender, EventArgs e)
        {

            CargarDatos();
        }

        public DialogResult ShowDialog(out Int32 result)//DEVUELVO EL MOVIL
        {
            DialogResult dialogResult = base.ShowDialog();
            result = idMovil;
            return dialogResult;
        }

        private void CargarDatos()
        {
            pedidoBiz = new PedidoBiz();
            var moviles = from r in movilBiz.GetMovilesAbiertos()
                          select new
                          {
                              Id = r.Id,
                              Numero = r.Numero,
                              Nombre = r.Nombre,
                              TotalMP = movilBiz.GetTotalMercadoPago(r.Id).ToString("C2"),
                              TotalEfvoMP = movilBiz.GetTotalMercadoPagoEfectivo(r.Id).ToString("C2"),
                              TotalSinTkt = movilBiz.GetTotalAsignadoSinF9(r.Id).ToString(),
                              TotalTkt = movilBiz.GetTotalAsignadoConF9(r.Id).ToString(),
                              Entregas = movilBiz.GetCantidadEstadoAsignado(r.Id),
                              TotalAsignado = movilBiz.GetTotalAsignado(r.Id).ToString()
                              //TotalAsignado = pedidoBiz.GetImporteFinal(r.Id).ToString("C2")

                          }
                              into selection
                          orderby selection.Nombre
                          select selection;

            dtgListado.DataSource = moviles.ToList();

        }

        private void frmBuscarMovil_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    if (dtgListado.SelectedRows.Count != 0)
                    {
                        this.DialogResult = System.Windows.Forms.DialogResult.OK;
                        idMovil = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                        this.Close();
                    }
                    break;

                case Keys.Escape:
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;//retorno un numero inexistente
                    this.Close();
                    break;
            }
        }

        private void dtgListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dtgListado.SelectedRows.Count != 0)
            {
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                idMovil = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                this.Close();
            }
        }
    }
}
