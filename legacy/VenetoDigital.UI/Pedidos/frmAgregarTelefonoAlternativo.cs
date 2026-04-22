using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Pedidos
{
    public partial class frmAgregarTelefonoAlternativo : Form
    {
        entidadesVenetoDigital context;
        bool datosModificados = false;
        Cliente cliente;

        public frmAgregarTelefonoAlternativo(entidadesVenetoDigital ctxContext, Cliente clienteSeleccionado)
        {
            InitializeComponent();
            context = ctxContext;
            cliente = clienteSeleccionado;
        }


        public DialogResult ShowDialog(out bool result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = datosModificados;
            return dialogResult;
        }

        private void GuardarDatos()
        {
            if (txtCodigo.Text == "" || txtNumero.Text == "") MessageBox.Show("Debe llenar código y número");
            else
            {
                int idTipoTelefono = Convert.ToInt32(cmbTiposTelefono.SelectedValue);
                cliente.TelefonoAlternativo.Add(new Telefono(txtNumero.Text, null));

                datosModificados = true;

                context.SaveChanges();
                this.Close();
            }
        }

        private void frmAgregarTelefonoAlternativo_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    GuardarDatos();
                    break;

                case Keys.Escape:
                    this.Close();
                    break;
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            GuardarDatos();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
