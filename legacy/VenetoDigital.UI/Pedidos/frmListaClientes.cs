using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Pedidos
{
    public partial class frmListaClientes : Form
    {

        List<Cliente> ListOfClientes;
        Int32 clienteSeleccionado;
        PersonaBiz personaBiz;

        public frmListaClientes(List<Cliente> clientes, bool selDomicilio)
        {
            InitializeComponent();
            ListOfClientes = clientes;
            dtgListado.AutoGenerateColumns = false;

            if (selDomicilio) rdbDomicilio.Select();
            else rdbApellido.Select();
        }

        private void frmListaClientes_Load(object sender, EventArgs e)
        {
            personaBiz = new PersonaBiz();
            CargarListaClientes();
        }

        private void CargarListaClientes()
        {
            var clientesList = from r in ListOfClientes
                               select new
                               {
                                   Id = r.Id,
                                   Nombre = r.ToString(), //Apellido + " " + r.Nombre,
                                   Domicilio = (r != null && r.Domicilio != null) ? r.Domicilio.ToString() : "",
                                   Telefono = (r.Telefono != null) ? r.Telefono.ToString() : ""
                               };

            dtgListado.DataSource = clientesList.OrderByDescending(t => t.Domicilio).ToList();
            OcultarColumnas();

            txtTextoBusqueda.Focus();
        }

        private void OcultarColumnas()
        {
            if (dtgListado.Rows.Count != 0)
            {
                dtgListado.Columns["Id"].Visible = false;
            }
        }

        private void dtgListado_DoubleClick(object sender, EventArgs e)
        {
            SeleccionarCliente();
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void SeleccionarCliente()
        {
            clienteSeleccionado = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
        }

        public DialogResult ShowDialog(out Int32 result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = clienteSeleccionado;
            return dialogResult;
        }

        private void frmListaClientes_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    clienteSeleccionado = 0;
                    this.Close();
                    break;

                case Keys.Enter:

                    break;
            }
        }

        private void dtgListado_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    SeleccionarCliente();
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                    break;
            }
        }

        private void txtTextoBusqueda_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    if (txtTextoBusqueda.Text != "")
                    {

                        if (rdbApellido.Checked) ListOfClientes = personaBiz.GetClientesXApellido(txtTextoBusqueda.Text);
                        if (rdbDomicilio.Checked) ListOfClientes = personaBiz.GetClientesXCalle(txtTextoBusqueda.Text);
                        if (rdbTelefono.Checked) ListOfClientes = personaBiz.GetClientesXTelefono(txtTextoBusqueda.Text);


                        if (ListOfClientes.Count > 0)
                            CargarListaClientes();
                        else
                        {
                            dtgListado.DataSource = null;
                            txtTextoBusqueda.Focus();
                        }

                        e.Handled = e.SuppressKeyPress = true;
                    }
                    break;
            }
        }

        private void dtgListado_KeyDown_1(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    SeleccionarCliente();
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                    break;

                case Keys.Tab:
                    txtTextoBusqueda.Focus();
                    break;
            }
        }

        private void dtgListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            SeleccionarCliente();
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

    }
}
