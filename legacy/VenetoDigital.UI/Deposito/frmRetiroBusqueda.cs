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
    public partial class frmRetiroBusqueda : Form
    {
        Int32 idPersona;
        TipoPersona.Tipo tipo;
        public frmRetiroBusqueda(TipoPersona.Tipo _tipo)
        {
            InitializeComponent();
            tipo = _tipo;
            dtgListado.AutoGenerateColumns = false;
        }

        private void frmRetiroBusqueda_Load(object sender, EventArgs e)
        {
            Cargar();
        }

        private void Cargar()
        {
            switch (tipo)
            {
                case TipoPersona.Tipo.Cliente:
                    rb1.Text = "Apellido";
                    rb2.Text = "Dirección";
                    break;

                case TipoPersona.Tipo.Usuario:
                    rb1.Text = "Usuario";
                    rb2.Text = "Apellido";
                    break;

                case TipoPersona.Tipo.Movil:
                    rb1.Text = "Móvil";
                    rb2.Text = "Nombre";
                    break;
            }
        }

        public DialogResult ShowDialog(out Int32 result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = idPersona;
            return dialogResult;
        }

        private void frmRetiroBusqueda_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    this.Close();
                    break;
            }
        }

        private void txtBusqueda_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    BuscarPersona();
                    break;
            }
        }

        private void BuscarPersona()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.ContextOptions.LazyLoadingEnabled = true;
            switch (tipo)
            {
                case TipoPersona.Tipo.Cliente:
                    List<Cliente> clientes;
                    if(rb1.Checked)
                        clientes = context.Persona.OfType<Cliente>().Where(o => o.Apellido.Contains(txtBusqueda.Text) && o.FechaBaja == null).ToList();
                    else
                        clientes = context.Persona.OfType<Cliente>().Where(o => o.Domicilio.Calle.Nombre.Contains(txtBusqueda.Text) && o.FechaBaja == null).ToList();

                    var client = from c in  clientes
                                 select new {
                                 Id = c.Id,
                                 Infogral = c.GetInformacionGral()
                                 };

                    dtgListado.DataSource = client.Count() > 0 ? client.ToList() : null;

                    break;

                case TipoPersona.Tipo.Usuario:
                    List<Usuario> usuarios;
                    if(rb1.Checked)
                        usuarios = context.Persona.OfType<Usuario>().Where(o => o.UserName.Contains(txtBusqueda.Text) && o.FechaBaja == null).ToList();
                    else
                        usuarios = context.Persona.OfType<Usuario>().Where(o => o.Apellido.Contains(txtBusqueda.Text) && o.FechaBaja == null).ToList();

                    var usuar = from c in usuarios
                                 select new {
                                 Id = c.Id,
                                 Infogral = c.GetInformacionGral()
                                 };

                    dtgListado.DataSource = usuar.Count() > 0 ? usuar.ToList() : null;
                    break;

                case TipoPersona.Tipo.Movil:
                    List<Movil> moviles = new List<Movil>();;
                    Int32 numero = 0;

                    if(rb1.Checked )
                    {
                         if(Int32.TryParse(txtBusqueda.Text, out numero))
                             moviles = context.Persona.OfType<Movil>().Where(o => o.Numero == numero && o.FechaBaja == null).ToList();
                    }                       
                    else
                        moviles = context.Persona.OfType<Movil>().Where(o => o.Apellido.Contains(txtBusqueda.Text) && o.FechaBaja == null).ToList();

                    var mov = from c in moviles
                                 select new {
                                 Id = c.Id,
                                 Infogral = c.GetInformacionGral()
                                 };

                    dtgListado.DataSource = mov.Count() > 0 ? mov.ToList() : null;
                    break;
            }
            context.Dispose();
        }

        private void dtgListado_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    SeleccionarCliente();
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                    this.Close();
                    break;
            }
        }

        private void SeleccionarCliente()
        {
            idPersona = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
        }

        private void dtgListado_DoubleClick(object sender, EventArgs e)
        {
            SeleccionarCliente();
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }
    }
}
