using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.EF;
using VenetoDigital.EF.Partial_Clasess;

namespace VenetoDigital.UI.Moviles
{
    public partial class frm_F12_MediosdePago : Form
    {
        List<Rechazo> rechazos;
        List<FormaDePago> formasDePago;
        ResultadoF12 resultado;
        bool F9;
        FormaDePago formaDePagoSeleccionada;

        public frm_F12_MediosdePago(bool _f9, FormaDePago _formaDePagoSeleccionada)
        {
            InitializeComponent();
            F9 = _f9;
            formaDePagoSeleccionada = _formaDePagoSeleccionada;           
        }

        private void frm_F12_MediosdePago_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    this.Close();
                    break;
                case Keys.Enter:
                    btnAceptar_Click(null, null);
                    break;
            }
        }

        public DialogResult ShowDialog(out ResultadoF12 result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = resultado;
            return dialogResult;
        }

        private void CargarCheqs()
        {
            cblMediosdePago.Items.AddRange(new List<FormaDePago>(formasDePago).ToArray());
            cblRechazos.Items.AddRange(new List<Rechazo>(rechazos).ToArray());
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (cblMediosdePago.SelectedItems.Count != 0 && cblRechazos.SelectedItems.Count != 0)
            {
                resultado = new ResultadoF12();
                resultado.Rechazo = (Rechazo)cblRechazos.SelectedItem;
                resultado.FormaDePago = (FormaDePago)cblMediosdePago.SelectedItem;
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Debe seleccionar una forma de pago y/o un rechazo", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
            resultado = null;
        }

        private void cblMediosdePago_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            for (int ix = 0; ix < cblMediosdePago.Items.Count; ++ix)
                if (ix != e.Index) cblMediosdePago.SetItemChecked(ix, false);
        }

        private void cblRechazos_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            for (int ix = 0; ix < cblRechazos.Items.Count; ++ix)
                if (ix != e.Index) cblRechazos.SetItemChecked(ix, false);
        }

        private void cblMediosdePago_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((FormaDePago)cblMediosdePago.SelectedItem != null)
            {
                FormaDePago formadePago = (FormaDePago)cblMediosdePago.SelectedItem;
                cblMediosdePago.SetItemChecked(cblMediosdePago.SelectedIndex, true);

                switch (formadePago.Nombre)
                {
                    case "No Pagado":
                        cblRechazos.Items.Clear();
                        cblRechazos.Items.AddRange(new List<Rechazo>(rechazos).ToArray());
                        cblRechazos.SelectedIndex = 0;
                        cblRechazos.SetItemChecked(0, true);
                        break;
                    default:
                        cblRechazos.Items.Clear();
                        cblRechazos.Items.AddRange(new List<Rechazo>(rechazos.Where(o => o.Nombre == "Entregado").ToList()).ToArray());
                        cblRechazos.SelectedIndex = 0;
                        cblRechazos.SetItemChecked(0, true);
                        break;
                }
            }
        }

        private void frm_F12_MediosdePago_Load(object sender, EventArgs e)
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                if (F9)
                {
                    rechazos = context.Rechazos.Where(o => o.Habilitado == true && o.VisibleF9).ToList();
                    formasDePago = context.FormaDePago.Where(o => o.Visible == true && o.VisibleF9).ToList();
                }
                else
                {
                    rechazos = context.Rechazos.Where(o => o.Habilitado == true).ToList();
                    formasDePago = context.FormaDePago.Where(o => o.Visible == true).ToList();
                }
                CargarCheqs();
                cblMediosdePago.SelectedItem = (FormaDePago)formasDePago.FirstOrDefault();
                cblMediosdePago.Text = formaDePagoSeleccionada.Nombre;
            }
        }

        private void cblRechazos_SelectedIndexChanged(object sender, EventArgs e)
        {
            cblRechazos.SetItemChecked(cblRechazos.SelectedIndex, true);
        }
    }
}
