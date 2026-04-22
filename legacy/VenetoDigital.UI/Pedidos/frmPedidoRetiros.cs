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
using VenetoDigital.EF.Partial_Clasess;
using VenetoDigital.UI.Pedidos;

namespace VenetoDigital.UI.Pedidos
{
    public partial class frmPedidoRetiros : Form
    {
        int idClienteRetira;
        int idUsuario;
        string concepto;
        Retiro retiro;
        PersonaBiz personaBiz;

        public frmPedidoRetiros(int _idCliente, string _concepto, int _Usuario)
        {
            InitializeComponent();
            idClienteRetira = _idCliente;
            idUsuario = _Usuario;
            concepto = _concepto;
        }

        private void frmRetiros_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    this.Close();
                    break;
            }
        }


        private void backgroundWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            VenetoDigital.Busines.StockBiz.RestarDelStockporProducto(Convert.ToInt32(e.Argument));
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            if (idUsuario == 0)
            {
                MessageBox.Show("Seleccione un autorizador", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                retiro = new Retiro();
                if (txtConcepto.Text == "AGREGAR TEXTO OPCIONAL....")
                    retiro.Concepto = string.Empty;
                else
                    retiro.Concepto = txtConcepto.Text;
                retiro.Retira = context.Persona.Where(o => o.Id == idClienteRetira).FirstOrDefault();
                retiro.Autoriza = context.Persona.OfType<Usuario>().Where(o => o.Id == idUsuario).FirstOrDefault();
            }
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();

        }

        private void textBox3_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Return:
                    using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                    {
                        context.ContextOptions.LazyLoadingEnabled = true;

                        if (context.Persona.OfType<Usuario>()
                     .Any(o => o.UserName.Equals(txtAutoriza.Text)
                         && o.FechaBaja == null))
                        {
                            idUsuario = context.Persona.OfType<Usuario>()
                             .Where(o => o.UserName.Equals(txtAutoriza.Text)
                                 && o.FechaBaja == null).FirstOrDefault().Id;

                            txtAutorizaNombre.Text = context.Persona.OfType<Usuario>()
                             .Where(o => o.UserName.Equals(txtAutoriza.Text)
                                 && o.FechaBaja == null).FirstOrDefault().GetInformacionGral().ToString();
                        }
                    }

                    if (idUsuario != 0)
                    {
                        btnGrabar.Enabled = true;
                        btnGrabar.Focus();
                    }

                    break;

                case Keys.Escape:
                    txtAutoriza.Text = string.Empty;
                    break;
            }

        }

        public DialogResult ShowDialog(out Retiro result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = retiro;
            return dialogResult;
        }

        private void frmPedidoRetiros_Load(object sender, EventArgs e)
        {

            txtConcepto.SelectAll();

            personaBiz = new PersonaBiz();
            if (!string.IsNullOrEmpty(concepto))
                txtConcepto.Text = concepto;

            CargarDatosCliente(idClienteRetira);

            if (idUsuario > 0)
            {
                using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                {
                    context.ContextOptions.LazyLoadingEnabled = true;

                    Usuario u = context.Persona.OfType<Usuario>()
                                 .Where(o => o.Id == idUsuario).FirstOrDefault();
                    txtAutorizaNombre.Text = u.GetInformacionGral().ToString();

                    txtAutoriza.Text = u.UserName;
                }

            }
        }

        private void txtApellido_KeyDown(object sender, KeyEventArgs e)
        {
            List<Cliente> listClientes = new List<Cliente>();
            if (e.KeyCode == Keys.Return && txtApellido.Text != "")
            {

                int telefono = 0;

                if (Int32.TryParse(txtApellido.Text, out telefono)) //busqueda por telefono
                {
                    listClientes = personaBiz.GetClientesXTelefono(txtApellido.Text);

                    if (listClientes.Count > 1)
                    {
                        frmListaClientes frmListadoClientes = new frmListaClientes(listClientes, false);
                        int idCliente;
                        DialogResult result = frmListadoClientes.ShowDialog(out idCliente);
                        if (result == System.Windows.Forms.DialogResult.OK)
                            CargarDatosCliente(idCliente);
                    }
                    else if ((listClientes.Count == 1))
                    {
                        CargarDatosCliente(listClientes.First().Id);
                    }
                    else
                        MessageBox.Show("No se encuentra el cliente", "No encuentro el cliente");
                }
                else //busqueda por nombre, apellido
                {
                    listClientes = personaBiz.GetClientesXApellido(txtApellido.Text);

                    if (listClientes.Count > 1)
                    {
                        frmListaClientes frmListadoClientes = new frmListaClientes(listClientes, false);
                        int idCliente;
                        DialogResult result = frmListadoClientes.ShowDialog(out idCliente);
                        if (result == System.Windows.Forms.DialogResult.OK)
                            CargarDatosCliente(idCliente);
                    }
                    else if ((listClientes.Count == 1))
                    {
                        CargarDatosCliente(listClientes.First().Id);
                    }
                    else
                        MessageBox.Show("No se encuentra el cliente", "No encuentro el cliente");
                }
            }
        }

        private void CargarDatosCliente(int idCliente)
        {
            Cliente cli = personaBiz.GetClienteById(idCliente);
            lblRetira.Text = cli.ToString();
            idClienteRetira = idCliente;
            txtApellido.Text = string.Empty;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
