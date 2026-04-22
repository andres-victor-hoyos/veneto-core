using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;
using VenetoDigital.UI.Pedidos;

namespace VenetoDigital.UI.Clientes
{
    public partial class frmBuscarCliente : Form
    {
        Int32 clienteId;
        PersonaBiz personaBiz;
        public frmBuscarCliente()
        {
            InitializeComponent();
            personaBiz = new PersonaBiz();
        }

        public DialogResult ShowDialog(out Int32 result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = clienteId;
            return dialogResult;
        }

        private void textBoxStandard1_KeyDown(object sender, KeyEventArgs e)
        {
            Int32 clienteSeleccionadoId;

            if (e.KeyCode == Keys.Return)
            {
                List<Cliente> listClientes = personaBiz.GetClientesXApellido(txtApellido.Text);
                if (listClientes.Count > 0)
                {
                    frmListaClientes frmListadoClientes = new frmListaClientes(listClientes, false);

                    DialogResult result = frmListadoClientes.ShowDialog(out clienteSeleccionadoId);
                    if (result == System.Windows.Forms.DialogResult.OK)
                    {
                        clienteId = clienteSeleccionadoId;
                        this.DialogResult = System.Windows.Forms.DialogResult.OK;
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("No se encuentra el cliente", "No encuentro el cliente");
                }

            }
        }

        private void frmBuscarCliente_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    this.Close();
                    break;
            }
        }

        private void txtTelefono_KeyDown(object sender, KeyEventArgs e)
        {
            Int32 clienteSeleccionadoId;

            if (e.KeyCode == Keys.Return)
            {
                List<Cliente> listClientes = personaBiz.GetClientesXTelefono(txtTelefono.Text);

                if (listClientes.Count > 0)
                {
                    frmListaClientes frmListadoClientes = new frmListaClientes(listClientes, false);

                    DialogResult result = frmListadoClientes.ShowDialog(out clienteSeleccionadoId);
                    if (result == System.Windows.Forms.DialogResult.OK)
                    {
                        clienteId = clienteSeleccionadoId;
                        this.DialogResult = System.Windows.Forms.DialogResult.OK;
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("No se encuentra el cliente", "No encuentro el cliente");
                }
            }
        }
    }
}
