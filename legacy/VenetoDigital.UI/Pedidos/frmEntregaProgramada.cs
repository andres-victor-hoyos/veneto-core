using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;
using VenetoDigital.EF.Partial_Clasess;

namespace VenetoDigital.UI.Pedidos
{
    public partial class frmEntregaProgramada : Form
    {
        DatosPedido pedido;
        bool deshabilitarAdvertencia;
        public frmEntregaProgramada(DatosPedido xPedido)
        {
            InitializeComponent();
            pedido = xPedido;
            deshabilitarAdvertencia = false;
        }

        public DialogResult ShowDialog(out DatosPedido result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = pedido;
            return dialogResult;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            CargarDatosalPedido();
            this.Close();
        }

        private void CargarDatosalPedido()
        {
            if (chBoxhabilitarProgramacion.Checked)
            {
                if (chkMantenerPrecio.Checked)
                    pedido.Adelanto = string.IsNullOrEmpty(adelantoTextBox.Text) ? 0 : Convert.ToDecimal(adelantoTextBox.Text);
                pedido.FechaHoraAviso = fechaHoraAvisoDateTimePicker.Value;
                if (chkMantenerPrecio.Checked)
                    pedido.FechaMantenerPrecio = DateTime.Now;
                pedido.DeshabilitarAdvertencia = deshabilitarAdvertencia;
                pedido.FechaEntregaProgramada = fechaEntregaDateTimePicker.Value;
                pedido.Pagado = pagadoCheckBox.Checked;
                pedido.EstadoPedido = EstadoPedido.EntregaProgramada;
                pedido.EstadoPedidoDescripcion = "ENTREGA PROGRAMADA";
            }
            else
            {
                pedido.EstadoPedido = EstadoPedido.EnPreparacion;
                pedido.EstadoPedidoDescripcion = "EN PREPARACION";
                pedido.Adelanto = null;
                pedido.FechaHoraAviso = null;
                pedido.FechaMantenerPrecio = null;
                pedido.FechaEntregaProgramada = null;
                pedido.Pagado = null;
            }
        }

        private void chkMantenerPrecio_Click(object sender, EventArgs e)
        {
            if (chkMantenerPrecio.Checked)
            {
                if (MessageBox.Show("Desea mantener el precio", "Mantener Precio", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                {
                    adelantoTextBox.Enabled = true;
                }
                else
                {
                    chkMantenerPrecio.Checked = false;
                    adelantoTextBox.Enabled = false;
                }
            }
        }

        private void frmEntregaProgramada_Load(object sender, EventArgs e)
        {
            if (pedido.FechaEntregaProgramada == null)
            {
                DateTime now = DateTime.Now.AddMinutes(30);
                DateTime dt = new DateTime(now.Year,
                           now.Month,
                           now.Day,
                           now.Hour,
                           now.Minute,
                           0);
                fechaEntregaDateTimePicker.Value = dt;
                fechaHoraAvisoDateTimePicker.Value = dt.AddMinutes(-30);
            }
            else
            {
                CargarDatosPedidoModificado();
            }
        }

        private void CargarDatosPedidoModificado()
        {
            gpbPanel.Enabled = true;
            chBoxhabilitarProgramacion.Checked = true;

            DateTime fep = (DateTime)pedido.FechaEntregaProgramada;
            DateTime dt = new DateTime(fep.Year,
                       fep.Month,
                       fep.Day,
                       fep.Hour,
                       fep.Minute,
                       0);
            fechaEntregaDateTimePicker.Value = dt;

            if (pedido.FechaHoraAviso == null)//SI LA HORA DE AVISO ES NULL DESHABILITO PORQUE NO TIENE
            {
                fechaHoraAvisoDateTimePicker.Enabled = false;
            }
            else
            {
                DateTime fha = (DateTime)pedido.FechaHoraAviso;
                DateTime dtfha = new DateTime(fha.Year,
                           fha.Month,
                           fha.Day,
                           fha.Hour,
                           fha.Minute,
                           0);

                fechaHoraAvisoDateTimePicker.Value = dtfha;
            }
            pagadoCheckBox.Checked = pedido.Pagado != null ? true : false;

            if (pedido.FechaMantenerPrecio != null)//POR SI MANTENGO EL PRECIO
                chkMantenerPrecio.Checked = true;
            adelantoTextBox.Text = pedido.Adelanto.ToString();

            if (pedido.DeshabilitarAdvertencia == null)
                deshabilitarAdvertenciaCheckBox.Enabled = false;
            else
                deshabilitarAdvertenciaCheckBox.Checked = (bool)pedido.DeshabilitarAdvertencia;
        }

        private void frmEntregaProgramada_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    break;
            }
        }

        private void chBoxhabilitarProgramacion_CheckedChanged(object sender, EventArgs e)
        {
            gpbPanel.Enabled = true;
        }
      

        public void Invisible_chBoxhabilitarProgramacion(bool b)
        {
            chBoxhabilitarProgramacion.Visible = !b;
        }

    }
}
