using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Pedidos
{
    public partial class frmConfirmarCliente : Form
    {
        int IdClienteEncontrado;
        protected Cliente.Estado estadoCliente;
        int idLocalidad;
        CommonBiz commonBiz; 

        #region INICIO DE FORMULARIO
        public frmConfirmarCliente(int IdCliente, Cliente.Estado estado, string telefono)
        {

            estadoCliente = estado;
            IdClienteEncontrado = IdCliente;
            InitializeComponent();
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            idLocalidad = Convert.ToInt32(context.Configuracion.Where(o => o.Nombre == "Localidad").FirstOrDefault().Valor);
            txtTelefonoNumero.Text = telefono;
            context.Dispose();
            txtApellido.Focus();
        }


        public frmConfirmarCliente(int IdCliente, Cliente.Estado estado)
        {
            estadoCliente = estado;
            IdClienteEncontrado = IdCliente;
            InitializeComponent();
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            idLocalidad = Convert.ToInt32(context.Configuracion.Where(o => o.Nombre == "Localidad").FirstOrDefault().Valor);
            context.Dispose();
        }

        private void frmConfirmarCliente_Load(object sender, EventArgs e)
        {
            commonBiz = new CommonBiz();
            RevisarLocalidadCliente();

            switch (estadoCliente)
            {
                case Cliente.Estado.Editar:
                    EditarDatosCliente(IdClienteEncontrado);
                    break;
                case Cliente.Estado.FaltaDomicilio:
                    AgregarDomicilio(IdClienteEncontrado);
                    break;
                case Cliente.Estado.AConfirmar:
                    txtTelefonoNumero.Focus();
                    break;
            }


        }

        private void RevisarLocalidadCliente()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.ContextOptions.LazyLoadingEnabled = true;
            if (estadoCliente == Cliente.Estado.Editar)
                idLocalidad = context.Persona.OfType<Cliente>().Where(o => o.Id == IdClienteEncontrado).FirstOrDefault().Domicilio.Calle.Localidad.Id;

            CargarLocalidad();

            if (estadoCliente == Cliente.Estado.FaltaDomicilio || estadoCliente == Cliente.Estado.AConfirmar)
                cmbLocalidad.SelectedValue = idLocalidad;
            else
                cmbLocalidad.SelectedValue = idLocalidad;

            CargarCalles();
            CargarBarrio_SubZona();

            context.Dispose();
        }

        private void frmConfirmarCliente_Shown(object sender, EventArgs e)
        {
            if (estadoCliente == Cliente.Estado.FaltaDomicilio)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                lblMigracion.Text = context.Persona.OfType<Cliente>().Where(o => o.Id == IdClienteEncontrado && o.FechaBaja == null).FirstOrDefault().Migrar;
                gbDatosAMigrar.Visible = true;
                txtNotas.Height = 50;
                context.Dispose();
            }
        }
        #endregion

        private void EditarDatosCliente(int _Idcliente)
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.ContextOptions.LazyLoadingEnabled = true;
            Cliente cliente = context.Persona.OfType<Cliente>().Where(o => o.Id == _Idcliente && o.FechaBaja == null).FirstOrDefault();
            txtApellido.Text = cliente.Apellido;
            txtNombre.Text = cliente.Nombre;
            if (cliente.Domicilio != null && cliente.Domicilio.Calle != null)
            {
                gbDatosAMigrar.Visible = false;
                cmbCalles.SelectedValue = cliente.Domicilio.Calle.Id;
                txtDomicilioNumero.Text = cliente.Domicilio.Numero.ToString();
                txtDomicilioDepto.Text = cliente.Domicilio.Departamento;
                txtPiso.Text = cliente.Domicilio.Piso.ToString();
                txtTorre.Text = cliente.Domicilio.Torre;
                if (cliente.Domicilio.Barrio != null)
                    cmbBarrios.SelectedIndex = cmbBarrios.FindStringExact(cliente.Domicilio.Barrio.Nombre);

                if (cliente.Domicilio.SubZonaEntreCalles != null)
                    cmbSubZona.SelectedIndex = cmbSubZona.FindStringExact(cliente.Domicilio.SubZonaEntreCalles.Nombre);
            }
            else
            {
                lblMigracion.Text = cliente.Migrar;
                gbDatosAMigrar.Visible = true;
                txtNotas.Height = 50;
            }
            txtTelefonoNumero.Text = cliente.Telefono.Numero;
            txtEmail.Text = cliente.Email;
            chkAutorizaMail.Checked = cliente.AutorizacionEnvioMail ?? false;
            txtNotas.Text = cliente.Nota;
            context.Dispose();
            IdClienteEncontrado = _Idcliente;
        }

        private void ConfirmarCliente(int idcliente)
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.ContextOptions.LazyLoadingEnabled = true;
                //((ObjectQuery)queryCliente).MergeOption = MergeOption.NoTracking;

                Cliente cliente = context.Persona.OfType<Cliente>().Where(o => o.Id == idcliente && o.FechaBaja == null).FirstOrDefault();
                cliente.Apellido = txtApellido.Text;
                cliente.Nombre = txtNombre.Text;
                int idCalle = Convert.ToInt32(cmbCalles.SelectedValue);
                cliente.Domicilio.Calle = context.Calle.Where(c => c.Id == idCalle).FirstOrDefault();
                cliente.Domicilio.Numero = txtDomicilioNumero.Text;
                cliente.Domicilio.Departamento = txtDomicilioDepto.Text;
                cliente.Domicilio.Piso = txtPiso.Text;
                cliente.Domicilio.Torre = txtTorre.Text;

                //SUB-ZONA
                cliente.Domicilio.SubZonaEntreCalles = cmbSubZona.SelectedItem != null ? commonBiz.GetSubZonaEntreCalles(((SubZonaEntreCalles)cmbSubZona.SelectedItem).Id, context) : null;

                //BARRIO 
                cliente.Domicilio.Barrio = cmbBarrios.SelectedItem != null ? commonBiz.GetBarrio(((Barrio)cmbBarrios.SelectedItem).Id, context) : null;

                cliente.Telefono.Numero = txtTelefonoNumero.Text;
                cliente.Email = txtEmail.Text;
                cliente.AutorizacionEnvioMail = chkAutorizaMail.Checked;
                cliente.UltimaActualizacion = DateTime.Now;
                cliente.Nota = txtNotas.Text;
                context.SaveChanges();
                context.Dispose();
                this.DialogResult = System.Windows.Forms.DialogResult.Yes;
                this.Close();
            }
        }

        private void ConfirmarDomicilioCliente(int Idcliente)
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.ContextOptions.LazyLoadingEnabled = true;
            Cliente cliente = context.Persona.OfType<Cliente>().Where(o => o.Id == Idcliente && o.FechaBaja == null).FirstOrDefault();
            cliente.Apellido = txtApellido.Text;
            cliente.Nombre = txtNombre.Text;
            Domicilio domicilio = new Domicilio();
            int idCalle = Convert.ToInt32(cmbCalles.SelectedValue);
            if (idCalle != 0)
            {
                domicilio.Calle = context.Calle.Where(c => c.Id == idCalle).FirstOrDefault();
                domicilio.Numero = txtDomicilioNumero.Text;
                domicilio.Departamento = txtDomicilioDepto.Text;
                domicilio.Piso = txtPiso.Text;
                domicilio.Torre = txtTorre.Text;
            }
            //SUB-ZONA
            SubZonaEntreCalles subZonaEntreCalles = commonBiz.GetSubZonaEntreCalles(((SubZonaEntreCalles)cmbSubZona.SelectedItem).Id, context);
            domicilio.SubZonaEntreCalles = subZonaEntreCalles;


            //BARRIO                
            Barrio barrio = commonBiz.GetBarrio(((Barrio)cmbBarrios.SelectedItem).Id, context);
            domicilio.Barrio = barrio;

            cliente.Domicilio = domicilio;
            cliente.Email = txtEmail.Text;
            cliente.Nota = txtNotas.Text;
            cliente.AutorizacionEnvioMail = chkAutorizaMail.Checked;
            cliente.UltimaActualizacion = DateTime.Now;
            context.SaveChanges();
            context.Dispose();
            this.DialogResult = System.Windows.Forms.DialogResult.Yes;
            this.Close();
        }

        #region BUSCAR CLIENTE
        private void BuscarClienteXTelefono()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.ContextOptions.LazyLoadingEnabled = true;
            if (estadoCliente == Cliente.Estado.AConfirmar)
            {
                List<Cliente> listClientes = context.Persona.OfType<Cliente>().Where(o => o.Telefono.Numero.Equals(txtTelefonoNumero.Text)
                    && o.FechaBaja == null).ToList();
                if (listClientes.Count > 1)
                {
                    frmListaClientes frmListadoClientes = new frmListaClientes(listClientes, false);
                    int clienteSeleccionadoId;

                    if (frmListadoClientes.ShowDialog(out clienteSeleccionadoId) == System.Windows.Forms.DialogResult.OK)
                    {
                        EditarDatosCliente(clienteSeleccionadoId);
                        btnAceptar.Focus();
                        estadoCliente = Cliente.Estado.Editar;
                    }
                }
                else if ((listClientes.Count == 1))
                {
                    EditarDatosCliente(listClientes.First().Id);
                    estadoCliente = Cliente.Estado.Editar;
                }
                else
                {
                    if (MessageBox.Show("No existe cliente, desea crearlo??", "Crear Cliente", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.OK)
                    {
                        txtApellido.Focus();
                        estadoCliente = Cliente.Estado.AgregarCliente;
                        txtApellido.Text = "";
                        txtNombre.Text = "";
                        cmbCalles.SelectedValue = 0;
                        txtDomicilioNumero.Text = "";
                        txtDomicilioDepto.Text = "";
                        txtPiso.Text = "";
                        txtTorre.Text = "";
                        cmbBarrios.SelectedValue = 0;
                        cmbSubZona.SelectedValue = 0;
                        //txtTelefonoCodigo.Text = "";                       
                        txtEmail.Text = "";
                        chkAutorizaMail.Checked = false;
                        txtNotas.Text = "";
                    }
                }
            }
            context.Dispose();
        }


        private void BuscarClienteXApellido()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.ContextOptions.LazyLoadingEnabled = true;
            if (estadoCliente == Cliente.Estado.AConfirmar)
            {
                context.ContextOptions.LazyLoadingEnabled = true;
                List<Cliente> listClientes = context.Persona.OfType<Cliente>().Where(o => o.Apellido.Contains(txtApellido.Text) && o.FechaBaja == null).ToList();
                if (listClientes.Count > 1)
                {
                    frmListaClientes frmListadoClientes = new frmListaClientes(listClientes, false);
                    int clienteSeleccionadoId;

                    if (frmListadoClientes.ShowDialog(out clienteSeleccionadoId) == System.Windows.Forms.DialogResult.OK)
                    {
                        EditarDatosCliente(clienteSeleccionadoId);
                        btnAceptar.Focus();
                    }
                }
                else if ((listClientes.Count == 1))
                {
                    EditarDatosCliente(listClientes.First().Id);
                    btnAceptar.Focus();
                }
                else
                {
                    if (MessageBox.Show("No existe cliente, desea crearlo??", "Crear Cliente", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.OK)
                    {
                        estadoCliente = Cliente.Estado.AgregarCliente;
                        txtNombre.Text = "";
                        cmbCalles.SelectedValue = 0;
                        txtDomicilioNumero.Text = "";
                        txtDomicilioDepto.Text = "";
                        txtPiso.Text = "";
                        txtTorre.Text = "";
                        cmbBarrios.SelectedValue = 0;
                        cmbSubZona.SelectedValue = 0;
                        //txtTelefonoCodigo.Text = "";
                        txtTelefonoNumero.Text = "";
                        txtEmail.Text = "";
                        chkAutorizaMail.Checked = false;
                        txtNotas.Text = "";
                    }
                }

            }
            context.Dispose();
        }
        #endregion

        private void AgregarDomicilio(int Idcliente)
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.ContextOptions.LazyLoadingEnabled = true;
            Cliente cliente = context.Persona.OfType<Cliente>().Where(o => o.Id == Idcliente && o.FechaBaja == null).FirstOrDefault();
            txtApellido.Text = cliente.Apellido;
            txtNombre.Text = cliente.Nombre;
            if (cliente.Domicilio != null)
            {
                cmbCalles.SelectedValue = cliente.Domicilio.Calle;
                txtDomicilioNumero.Text = cliente.Domicilio.Numero.ToString();
                txtDomicilioDepto.Text = cliente.Domicilio.Departamento;
                if (cliente.Domicilio.Barrio != null)
                    cmbBarrios.SelectedItem = cliente.Domicilio.Barrio;

                if (cliente.Domicilio.SubZonaEntreCalles != null)
                    cmbSubZona.SelectedItem = cliente.Domicilio.SubZonaEntreCalles;
            }

            txtTelefonoNumero.Text = cliente.Telefono.Numero;
            txtEmail.Text = cliente.Email;
            chkAutorizaMail.Checked = cliente.AutorizacionEnvioMail ?? false;
            txtNotas.Text = cliente.Nota;
            context.Dispose();
        }

        #region CARGAR COMBOS
        private void CargarLocalidad()
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.Localidad.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;

                var localidades = from l in context.Localidad.Where(o => o.FechaBaja == null)
                                  select new
                                  {
                                      Id = l.Id,
                                      Nombre = l.Nombre
                                  };

                cmbLocalidad.DataSource = localidades.OrderBy(loc => loc.Nombre).ToList();
            }
        }

        private void CargarCalles()
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.Calle.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;

                var calles = from l in context.Calle.Where(o => o.Localidad.Id == idLocalidad && o.FechaBaja == null)
                             select new
                             {
                                 Id = l.Id,
                                 Nombre = l.Nombre
                             };

                cmbCalles.Text = string.Empty;
                cmbCalles.DataSource = calles.OrderBy(o => o.Nombre).ToList();
            }
        }

        private void CargarBarrio_SubZona()
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.Barrio.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;

                Barrio barrio = new Barrio(0, "SIN BARRIO ASOCIADO");
                cmbBarrios.Items.Clear();
                cmbBarrios.Items.Add(barrio);
                List<Barrio> barrios = context.Barrio.Include("Localidad")
                                  .Where(o => o.Localidad.Id == idLocalidad).OrderBy(o => o.Nombre).ToList();
                cmbBarrios.Items.AddRange(barrios.ToArray());
                cmbBarrios.SelectedItem = barrio;

                SubZonaEntreCalles subZona = new SubZonaEntreCalles(0, "SIN SUB-ZONA ASOCIADA");
                cmbSubZona.Items.Clear();
                cmbSubZona.Items.Add(subZona);
                List<SubZonaEntreCalles> subZonas = context.SubZonaEntreCalles.Include("Localidad")
                                  .Where(o => o.Localidad.Id == idLocalidad).OrderBy(o => o.Nombre).ToList();
                cmbSubZona.Items.AddRange(subZonas.ToArray());
                cmbSubZona.SelectedItem = subZona;
            }
        }

        #endregion

        private void AgregarCalle()
        {
            if (cmbCalles.SelectedItem == null)
            {
                if (MessageBox.Show("No existe la calle, Desea agregarla?", "Agregar Calle", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.OK)
                {
                    var contextCalle = new entidadesVenetoDigital(Conexion.GetConexion());
                    Calle calle = new Calle(cmbCalles.Text, null, contextCalle.Localidad.Where(o => o.Id == idLocalidad).FirstOrDefault());
                    contextCalle.Calle.AddObject(calle);
                    contextCalle.SaveChanges();
                    CargarCalles();
                    cmbCalles.SelectedValue = calle.Id;
                }
            }
        }

        #region EVENTOS DE CONTROLES Y VALIDACIONES
        private void cmbCalles_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetter(e.KeyChar))
                e.KeyChar = char.ToUpper(e.KeyChar);
        }

        private void cmbCalles_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    AgregarCalle();
                    break;
            }
        }

        public DialogResult ShowDialog(out int result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = IdClienteEncontrado;
            return dialogResult;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.No;
            this.Close();
        }

        private void frmConfirmarCliente_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    break;
            }
        }

        private void txtTelefonoNumero_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    BuscarClienteXTelefono();
                    txtApellido.Focus();
                    break;
            }
        }

        private bool ValidarCampos()
        {
            errorProvider.Clear();
            bool bStatus = true;
            if (txtTelefonoNumero.Text == "")
            {
                errorProvider.SetError(txtTelefonoNumero, "Ingresar Número de Telefono");
                bStatus = false;
            }

            if (txtApellido.Text == "")
            {
                errorProvider.SetError(txtApellido, "Ingresar Apellido");
                bStatus = false;
            }

            if (txtDomicilioNumero.Text == "")
            {
                errorProvider.SetError(txtDomicilioNumero, "Ingresar Numero");
                bStatus = false;
            }

            if (cmbCalles.SelectedValue == null || Convert.ToInt32(cmbCalles.SelectedValue) == 0 || string.IsNullOrEmpty(cmbCalles.Text))
            {
                errorProvider.SetError(cmbCalles, "Ingresar Calle");
                bStatus = false;
            }

            return bStatus;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            switch (estadoCliente)
            {
                case Cliente.Estado.AConfirmar:
                    ConfirmarCliente();
                    break;
                case Cliente.Estado.FaltaDomicilio:
                    ConfirmarDomicilioCliente(IdClienteEncontrado);
                    break;
                case Cliente.Estado.Editar:
                    ConfirmarCliente(IdClienteEncontrado);
                    break;
                case Cliente.Estado.AgregarCliente:
                    AgregarCliente();
                    break;


            }
        }

        private void ConfirmarCliente()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.ContextOptions.LazyLoadingEnabled = true;
            Cliente cliente = new Cliente();
            cliente.Apellido = txtApellido.Text;
            cliente.Nombre = txtNombre.Text;
            Domicilio domicilio = new Domicilio();
            int idCalle = Convert.ToInt32(cmbCalles.SelectedValue);
            domicilio.Calle = context.Calle.Where(c => c.Id == idCalle).FirstOrDefault();
            domicilio.Numero = txtDomicilioNumero.Text;
            domicilio.Departamento = txtDomicilioDepto.Text;
            domicilio.Piso = txtPiso.Text;
            domicilio.Torre = txtTorre.Text;

            //SUB-ZONA
            SubZonaEntreCalles subZonaEntreCalles = commonBiz.GetSubZonaEntreCalles(((SubZonaEntreCalles)cmbSubZona.SelectedItem).Id, context);
            domicilio.SubZonaEntreCalles = subZonaEntreCalles;


            //BARRIO                
            Barrio barrio = commonBiz.GetBarrio(((Barrio)cmbBarrios.SelectedItem).Id, context);
            domicilio.Barrio = barrio;

            cliente.Domicilio = domicilio;
            Telefono telefonoPrincipal = new Telefono();

            telefonoPrincipal.Numero = txtTelefonoNumero.Text;
            cliente.Telefono = telefonoPrincipal;
            cliente.Email = txtEmail.Text;
            cliente.AutorizacionEnvioMail = chkAutorizaMail.Checked;
            cliente.UltimaActualizacion = DateTime.Now;
            cliente.Nota = txtNotas.Text;
            context.SaveChanges();
            context.Dispose();
            IdClienteEncontrado = cliente.Id;
            this.DialogResult = System.Windows.Forms.DialogResult.Yes;
            this.Close();
        }

        private void AgregarCliente()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            Cliente cliente = new Cliente();
            cliente.Apellido = txtApellido.Text;
            cliente.Nombre = txtNombre.Text;
            Domicilio domicilio = new Domicilio();
            int idCalle = Convert.ToInt32(cmbCalles.SelectedValue);
            domicilio.Calle = context.Calle.Where(c => c.Id == idCalle).FirstOrDefault();
            domicilio.Numero = txtDomicilioNumero.Text;
            domicilio.Departamento = txtDomicilioDepto.Text;
            domicilio.Piso = txtPiso.Text;
            domicilio.Torre = txtTorre.Text;

            //SUB-ZONA
            SubZonaEntreCalles subZonaEntreCalles = commonBiz.GetSubZonaEntreCalles(((SubZonaEntreCalles)cmbSubZona.SelectedItem).Id, context);
            domicilio.SubZonaEntreCalles = subZonaEntreCalles;


            //BARRIO                
            Barrio barrio = commonBiz.GetBarrio(((Barrio)cmbBarrios.SelectedItem).Id, context);
            domicilio.Barrio = barrio;

            cliente.Domicilio = domicilio;
            Telefono telefonoPrincipal = new Telefono();
            telefonoPrincipal.Numero = txtTelefonoNumero.Text;
            cliente.Telefono = telefonoPrincipal;
            cliente.Email = txtEmail.Text;
            cliente.AutorizacionEnvioMail = chkAutorizaMail.Checked;
            cliente.UltimaActualizacion = DateTime.Now;
            cliente.Nota = txtNotas.Text;
            context.Persona.AddObject(cliente);
            context.SaveChanges();
            context.Dispose();
            IdClienteEncontrado = cliente.Id;
            this.DialogResult = System.Windows.Forms.DialogResult.Yes;
            this.Close();
        }

        private void txtApellido_KeyDown(object sender, KeyEventArgs e)
        {
            if (estadoCliente == Cliente.Estado.AConfirmar)
            {
                switch (e.KeyCode)
                {
                    case Keys.Enter:
                        BuscarClienteXApellido();
                        break;
                }
            }
        }

        #endregion

        private void cmbLocalidad_SelectionChangeCommitted(object sender, EventArgs e)
        {
            idLocalidad = Convert.ToInt32(cmbLocalidad.SelectedValue);
            CargarCalles();
            CargarBarrio_SubZona();
        }
    }
}
