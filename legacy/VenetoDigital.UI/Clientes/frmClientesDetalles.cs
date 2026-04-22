using System;
using System.Data;
using System.Windows.Forms;
using System.Linq;
using VenetoDigital.EF;
using VenetoDigital.UI.Clientes;
using System.Collections.Generic;
using System.Collections;
using VenetoDigital.CrossCutting.Security;


namespace VenetoDigital.UI.Clientes
{
    public partial class frmClientesDetalles : Form
    {
        Int32 Idcliente;
        List<Telefono> telefonosAlternativos;
        List<Domicilio> domiciliosAlternativos;
        List<TarjetaDeCredito> tarjetasDeCredito;
        bool isNewCliente = false;
        Int32 idLocalidad;
        Crypto crypto;

        public frmClientesDetalles(int cCliente)
        {
            isNewCliente = cCliente == 0;
            InitializeComponent();
            dtgTarjetasdecredito.AutoGenerateColumns = false;
            dtgTelefonos.AutoGenerateColumns = false;
            dtgDomicilios.AutoGenerateColumns = false;
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.Configuracion.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                context.Persona.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;

                if (isNewCliente || context.Persona.OfType<Cliente>().Include("Domicilio.Calle.Localidad").Where(o => o.Id == cCliente).FirstOrDefault().Domicilio == null)
                    idLocalidad = Convert.ToInt32(context.Configuracion.Where(o => o.Nombre == "Localidad").FirstOrDefault().Valor);
                else
                    idLocalidad = context.Persona.OfType<Cliente>().Include("Domicilio.Calle.Localidad").Where(o => o.Id == cCliente).FirstOrDefault().Domicilio.Calle.Localidad.Id;

                context.Dispose();
            }
            tarjetasDeCredito = new List<TarjetaDeCredito>();
            telefonosAlternativos = new List<Telefono>();
            domiciliosAlternativos = new List<Domicilio>();

            CargarCalles();
            CargarCombos();
            crypto = new Crypto();
            if (!isNewCliente)
            {
                Idcliente = cCliente;
                CargaInicialCliente();
            }
        }

        private void CargaInicialCliente()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            //context.ContextOptions.LazyLoadingEnabled = true;
            context.Persona.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;

            Cliente cliente = context.Persona.OfType<Cliente>()
                .Include("TarjetaDeCredito.EntidadFinanciera")
                    .Include("TarjetaDeCredito.Banco").Include("Domicilio").Include("Domicilio.SubZonaEntreCalles")
                    .Include("Domicilio.Calle").Include("Domicilio.Calle.Localidad").Include("Domicilio.Barrio").Include("Domicilio.TipoDomicilio")
                    .Include("Telefono").Include("TelefonoAlternativo").Include("DomicilioAlternativo").Include("DomicilioAlternativo.SubZonaEntreCalles")
                    .Include("DomicilioAlternativo.Calle").Include("DomicilioAlternativo.Calle.Localidad").Include("DomicilioAlternativo.Barrio")
                    .Include("DomicilioAlternativo.TipoDomicilio")
                    .Where(o => o.Id == Idcliente).FirstOrDefault();

            //DATOS BASICOS
            txtApellido.Text = cliente.Apellido;
            txtNombre.Text = cliente.Nombre;
            txtEmail.Text = cliente.Email;
            txtNombre.Text = cliente.Nombre;
            txtNotas.Text = cliente.Nota;
            checkAutoriza.Checked = (Boolean)cliente.AutorizacionEnvioMail;

            //TELEFOO PRINCIPAL
            txtTelefono.Text = cliente.Telefono.Numero;

            //DOMICILIO PRINCIPAL
            if (cliente.Domicilio != null)
            {
                txtDomicilioNumero.Text = cliente.Domicilio.Numero.ToString();
                txtPiso.Text = cliente.Domicilio.Piso.ToString();
                txtTorre.Text = cliente.Domicilio.Torre;
                txtDomicilioDepto.Text = cliente.Domicilio.Departamento;
                cmbCalles.SelectedValue = cliente.Domicilio.Calle.Id;
                cmbLocalidad.SelectedValue = cliente.Domicilio.Calle.Localidad.Id;
                cmbSubZona.SelectedIndex = cliente.Domicilio.SubZonaEntreCalles != null ? cmbSubZona.FindString(cliente.Domicilio.SubZonaEntreCalles.Nombre) : cmbSubZona.SelectedIndex;
                cmbBarrios.SelectedIndex = cliente.Domicilio.Barrio != null ? cmbBarrios.FindString(cliente.Domicilio.Barrio.Nombre) : cmbBarrios.SelectedIndex;
            }
            else
            {
                cmbLocalidad.SelectedValue = idLocalidad;
                txtMigrar.Visible = true;
                txtMigrar.Text = cliente.Migrar;
                cmbCalles.SelectedText = string.Empty;

            }


            //TARJETAS
            if (cliente.TarjetaDeCredito.Count > 0)
            {
                tarjetasDeCredito.Clear();
                foreach (TarjetaDeCredito tar in cliente.TarjetaDeCredito)
                {
                    tar.CodigoSeguridad = tar.CodigoSeguridad;
                    tar.Numero = tar.Numero;
                }

                tarjetasDeCredito.AddRange(cliente.TarjetaDeCredito);
            }

            //TELEFONOS ALTERNATIVOS
            if (cliente.TelefonoAlternativo.Count > 0)
            {
                telefonosAlternativos.Clear();
                telefonosAlternativos.AddRange(cliente.TelefonoAlternativo);
            }

            //DOMICILIOS ALTERNATIVOS
            if (cliente.DomicilioAlternativo.Count > 0)
            {
                domiciliosAlternativos.Clear();
                domiciliosAlternativos.AddRange(cliente.DomicilioAlternativo);
            }

            context.Dispose();
            //LLENO LOS DATAGRIDVIEW
            CargarGrillas();
        }

        private void CargarGrillas()
        {
            var tarjetas = from t in tarjetasDeCredito.ToList()
                           select new
                           {
                               Id = t.Id,
                               Numero = Global.UsuarioConPermisosTarjeta ? crypto.Decrypt(t.Numero) : t.NumeroOfuscado,
                               FechaVencimientoDesde = t.VencimientoDesde,
                               FechaVencimientoHasta = t.VencimientoHasta,
                               Nota = t.Nota,
                               Banco = t.Banco.Nombre,
                               EntidadFinanciera = t.EntidadFinanciera.Nombre,
                               CodigoSeguridad = Global.UsuarioConPermisosTarjeta ? crypto.Decrypt(t.CodigoSeguridad) : t.CodigoSeguridadOfuscado
                           };

            dtgTarjetasdecredito.DataSource = tarjetas.ToList();

            var domicilios = from t in domiciliosAlternativos.ToList()
                             select new
                             {
                                 Id = t.Id,
                                 Domicilio = t.ToString()

                             };

            dtgDomicilios.DataSource = domicilios.ToList();

            var telefonos = from t in telefonosAlternativos.ToList()
                            select new
                            {
                                Id = t.Id,
                                Telefono = t.ToString()

                            };
            dtgTelefonos.DataSource = telefonos.ToList();
        }

        private void Accion_Cancelar()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private void ClientesDetalles_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    Accion_Cancelar();
                    break;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Accion_Cancelar();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (tabGeneral.SelectedIndex == 0)
            {
                Telefono newtelefono = new Telefono();
                frmNewTelefono frmNewtelef = new frmNewTelefono();
                DialogResult result = frmNewtelef.ShowDialog(out newtelefono);
                if (result == System.Windows.Forms.DialogResult.OK)
                {
                    telefonosAlternativos.Add(newtelefono);
                }
            }
            else if (tabGeneral.SelectedIndex == 1)
            {
                Domicilio newDomicilioAlternativo = new Domicilio();
                frmNewDomicilio domicilioAlt = new frmNewDomicilio();
                domicilioAlt.ShowDialog(out newDomicilioAlternativo);
                if (newDomicilioAlternativo != null)
                {
                    domiciliosAlternativos.Add(newDomicilioAlternativo);
                }
            }
            else if (tabGeneral.SelectedIndex == 2)
            {
                TarjetaDeCredito newTarjetadecredito = new TarjetaDeCredito();
                frmNewTarjetas tarjeta = new frmNewTarjetas();
                DialogResult result = tarjeta.ShowDialog(out newTarjetadecredito);
                if (newTarjetadecredito != null)
                {
                    tarjetasDeCredito.Add(newTarjetadecredito);
                }

            }

            CargarGrillas();
        }

        private void btnDeshacer_Click(object sender, EventArgs e)
        {
            CargaInicialCliente();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            if (!isNewCliente)
            {
                if (Validar())
                {
                    //BORRO TARJETAS
                    foreach (TarjetaDeCredito ta in context.TarjetaDeCredito.Where(o => o.Cliente.Id == Idcliente).ToList())
                    {
                        context.DeleteObject(ta);
                    }

                    //BORRO DOMICILIOS ALTERNATIVOS
                    foreach (Domicilio don in context.Domicilio.Where(o => o.ClienteDomAlternativo.Id == Idcliente).ToList())
                    {
                        context.DeleteObject(don);
                    }


                    //BORRO TELEFONOS ALTERNATIVO                   
                    foreach (Telefono tele in context.Telefono.Where(o => o.ClienteTelAlternativo.Id == Idcliente).ToList())
                    {
                        context.DeleteObject(tele);
                    }

                    // context.SaveChanges();
                    // context = new entidadesVenetoDigital(Conexion.GetConexion());
                    context.ContextOptions.LazyLoadingEnabled = true;

                    Cliente cliente = context.Persona.OfType<Cliente>().Where(o => o.Id == Idcliente).FirstOrDefault();
                    cliente.Nombre = txtNombre.Text;
                    cliente.Apellido = txtApellido.Text;
                    cliente.AutorizacionEnvioMail = checkAutoriza.Checked;
                    cliente.Email = txtEmail.Text;
                    cliente.Nota = txtNotas.Text;
                    cliente.UltimaActualizacion = DateTime.Now;
                    //TELEFONO PRINCIPAL                    
                    
                    cliente.Telefono.Numero = txtTelefono.Text;
                    //DOMICILIO                   
                    int idcalle = Convert.ToInt32(cmbCalles.SelectedValue);
                    if (cliente.Domicilio == null)
                        cliente.Domicilio = new Domicilio();
                    cliente.Domicilio.Calle = context.Calle.Where(o => o.Id == idcalle).FirstOrDefault();
                    cliente.Domicilio.Departamento = txtDomicilioDepto.Text;
                    cliente.Domicilio.Numero = txtDomicilioNumero.Text;
                    cliente.Domicilio.Piso = txtPiso.Text;
                    cliente.Domicilio.TipoDomicilio = context.TipoDomicilio.Where(o => o.Id == 1).FirstOrDefault();
                    cliente.Domicilio.Torre = txtTorre.Text;
                    //DOMICILIO OPCIONALES
                    int idbarrio = cmbBarrios.SelectedItem != null ? ((Barrio)(cmbBarrios.SelectedItem)).Id : 0;
                    cliente.Domicilio.Barrio = context.Barrio.Where(o => o.Id == idbarrio).FirstOrDefault();

                    int idSub = cmbSubZona.SelectedItem != null ? ((SubZonaEntreCalles)(cmbSubZona.SelectedItem)).Id : 0;
                    cliente.Domicilio.SubZonaEntreCalles = context.SubZonaEntreCalles.Where(o => o.Id == idSub).FirstOrDefault();


                    //TELEFONOS ALTERNATIVOS
                    foreach (Telefono tel in telefonosAlternativos)
                    {
                        Telefono newtel = new Telefono();
                        newtel.Numero = tel.Numero;                        
                        cliente.TelefonoAlternativo.Add(newtel);
                    }


                    //DOMICILIOS ALTERNATIVOS
                    foreach (Domicilio dom in domiciliosAlternativos)
                    {
                        Domicilio newdom = new Domicilio();
                        newdom.Numero = dom.Numero;
                        newdom.Piso = dom.Piso;
                        newdom.SubZonaEntreCalles = dom.SubZonaEntreCalles != null ? context.SubZonaEntreCalles.Where(o => o.Id == dom.SubZonaEntreCalles.Id).FirstOrDefault() : null;
                        newdom.TipoDomicilio = context.TipoDomicilio.Where(o => o.Id == dom.TipoDomicilio.Id).FirstOrDefault();
                        newdom.Torre = dom.Torre;
                        newdom.Departamento = dom.Departamento;
                        newdom.Calle = context.Calle.Where(o => o.Id == dom.Calle.Id).FirstOrDefault();
                        newdom.Barrio = dom.Barrio != null ? context.Barrio.Where(o => o.Id == dom.Barrio.Id).FirstOrDefault() : null;
                        cliente.DomicilioAlternativo.Add(newdom);
                    }

                    //TARJETAS DE CREDITO
                    foreach (TarjetaDeCredito ta in tarjetasDeCredito)
                    {
                        TarjetaDeCredito tarj = new TarjetaDeCredito();
                        tarj.Banco = context.Banco.Where(o => o.Id == ta.Banco.Id).FirstOrDefault();
                        tarj.CodigoSeguridad = ta.CodigoSeguridad;
                        tarj.EntidadFinanciera = context.EntidadFinanciera.Where(o => o.Id == ta.EntidadFinanciera.Id).FirstOrDefault();
                        tarj.Nota = ta.Nota;
                        tarj.Numero = ta.Numero;
                        tarj.UltimaActualizacion = DateTime.Now;
                        tarj.VencimientoDesde = ta.VencimientoDesde;
                        tarj.VencimientoHasta = ta.VencimientoHasta;
                        tarj.RegistracionAutorizada = ta.RegistracionAutorizada;
                        cliente.TarjetaDeCredito.Add(tarj);
                    }

                    context.SaveChanges();
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                    this.Close();
                }
            }
            else
            {
                if (Validar())
                {
                    Cliente cliente = new Cliente();
                    cliente.Nombre = txtNombre.Text;
                    cliente.Apellido = txtApellido.Text;
                    cliente.AutorizacionEnvioMail = checkAutoriza.Checked;
                    cliente.Email = txtEmail.Text;
                    cliente.Nota = txtNotas.Text;
                    cliente.UltimaActualizacion = DateTime.Now;
                    //TELEFONO PRINCIPAL
                    cliente.Telefono = new Telefono();                   
                    cliente.Telefono.Numero = txtTelefono.Text;
                    //DOMICILIO
                    cliente.Domicilio = new Domicilio();
                    int idcalle = Convert.ToInt32(cmbCalles.SelectedValue);
                    cliente.Domicilio.Calle = context.Calle.Where(o => o.Id == idcalle).FirstOrDefault();
                    cliente.Domicilio.Departamento = txtDomicilioDepto.Text;
                    cliente.Domicilio.Numero = txtDomicilioNumero.Text;
                    cliente.Domicilio.Piso = txtPiso.Text;
                    cliente.Domicilio.TipoDomicilio = context.TipoDomicilio.Where(o => o.Id == 1).FirstOrDefault();
                    cliente.Domicilio.Torre = txtTorre.Text;

                    //DOMICILIO OPCIONALES
                    int idbarrio = cmbBarrios.SelectedItem != null ? ((Barrio)(cmbBarrios.SelectedItem)).Id : 0;
                    cliente.Domicilio.Barrio = context.Barrio.Where(o => o.Id == idbarrio).FirstOrDefault();

                    int idSub = cmbSubZona.SelectedItem != null ? ((SubZonaEntreCalles)(cmbSubZona.SelectedItem)).Id : 0;
                    cliente.Domicilio.SubZonaEntreCalles = context.SubZonaEntreCalles.Where(o => o.Id == idSub).FirstOrDefault();



                    //TELEFONOS ALTERNATIVOS
                    foreach (Telefono tel in telefonosAlternativos)
                    {
                        Telefono newtel = new Telefono();
                        newtel.Numero = tel.Numero;
                        cliente.TelefonoAlternativo.Add(newtel);
                    }


                    //DOMICILIOS ALTERNATIVOS
                    foreach (Domicilio dom in domiciliosAlternativos)
                    {
                        Domicilio newdom = new Domicilio();
                        newdom.Numero = dom.Numero;
                        newdom.Piso = dom.Piso;
                        newdom.SubZonaEntreCalles = dom.SubZonaEntreCalles != null ? context.SubZonaEntreCalles.Where(o => o.Id == dom.SubZonaEntreCalles.Id).FirstOrDefault() : null;
                        newdom.TipoDomicilio = context.TipoDomicilio.Where(o => o.Id == dom.TipoDomicilio.Id).FirstOrDefault();
                        newdom.Torre = dom.Torre;
                        newdom.Departamento = dom.Departamento;
                        newdom.Calle = context.Calle.Where(o => o.Id == dom.Calle.Id).FirstOrDefault();
                        newdom.Barrio = dom.Barrio != null ? context.Barrio.Where(o => o.Id == dom.Barrio.Id).FirstOrDefault() : null;
                        cliente.DomicilioAlternativo.Add(newdom);
                    }

                    //TARJETAS DE CREDITO
                    foreach (TarjetaDeCredito ta in tarjetasDeCredito)
                    {
                        TarjetaDeCredito tarj = new TarjetaDeCredito();
                        tarj.Banco = context.Banco.Where(o => o.Id == ta.Banco.Id).FirstOrDefault();
                        tarj.CodigoSeguridad = ta.CodigoSeguridad;
                        tarj.EntidadFinanciera = context.EntidadFinanciera.Where(o => o.Id == ta.EntidadFinanciera.Id).FirstOrDefault();
                        tarj.Nota = ta.Nota;
                        tarj.Numero = ta.Numero;
                        tarj.UltimaActualizacion = DateTime.Now;
                        tarj.VencimientoDesde = ta.VencimientoDesde;
                        tarj.VencimientoHasta = ta.VencimientoHasta;
                        tarj.RegistracionAutorizada = ta.RegistracionAutorizada;
                        cliente.TarjetaDeCredito.Add(tarj);
                    }

                    context.Persona.AddObject(cliente);
                    context.SaveChanges();
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                    this.Close();
                }
            }
        }

        private bool Validar()
        {
            bool bStatus = true;

            if (string.IsNullOrEmpty(txtDomicilioNumero.Text))
            {
                errorProvider.SetError(txtDomicilioNumero, "Ingresar Domicilio Principal");
                bStatus = false;
            }

            if (string.IsNullOrEmpty(txtApellido.Text))
            {
                errorProvider.SetError(txtApellido, "Ingresar Apellido");
                bStatus = false;
            }

            if (string.IsNullOrEmpty(txtTelefono.Text))
            {
                errorProvider.SetError(txtTelefono, "Ingresar Telefono Principal");
                bStatus = false;

            }

            if (!string.IsNullOrEmpty(txtEmail.Text))
            {
                System.Text.RegularExpressions.Regex reg = new System.Text.RegularExpressions.Regex("^[^@]+@([-\\w]+\\.)+[A-Za-z]{2,4}$");
                if (!reg.IsMatch(txtEmail.Text))
                {
                    errorProvider.SetError(txtEmail, "Ingresar email válido");
                    bStatus = false;
                }
            }

            if (cmbCalles.SelectedValue == null)
            {
                errorProvider.SetError(cmbCalles, "Ingresar Calle");
                bStatus = false;
            }

            return bStatus;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (tabGeneral.SelectedIndex == 0)
            {
                if (dtgTelefonos.SelectedRows.Count > 0)
                {
                    telefonosAlternativos.RemoveAt(dtgTelefonos.SelectedRows[0].Index);
                    dtgTelefonos.DataSource = telefonosAlternativos;
                }
            }
            else if (tabGeneral.SelectedIndex == 1)
            {
                if (dtgDomicilios.SelectedRows.Count > 0)
                {
                    domiciliosAlternativos.RemoveAt(dtgDomicilios.SelectedRows[0].Index);
                    dtgDomicilios.DataSource = domiciliosAlternativos;
                }

            }
            else if (tabGeneral.SelectedIndex == 2)
            {
                if (dtgTarjetasdecredito.SelectedRows.Count > 0)
                {
                    tarjetasDeCredito.RemoveAt(dtgTarjetasdecredito.SelectedRows[0].Index);
                    dtgTarjetasdecredito.DataSource = tarjetasDeCredito;
                }
            }
            CargarGrillas();
        }

        public DialogResult ShowDialog(out int result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = Idcliente;
            return dialogResult;
        }

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            if (tabGeneral.SelectedIndex == 0)
            {
                if (dtgTelefonos.SelectedRows.Count > 0)
                {
                    Telefono newtelefono = telefonosAlternativos.ElementAt(dtgTelefonos.SelectedRows[0].Index);
                    frmNewTelefono frmNewtelef = new frmNewTelefono(newtelefono);
                    if (frmNewtelef.ShowDialog(out newtelefono) == System.Windows.Forms.DialogResult.OK)
                    {
                        telefonosAlternativos.RemoveAt(dtgTelefonos.SelectedRows[0].Index);
                        telefonosAlternativos.Add(newtelefono);
                    }
                }
            }
            else if (tabGeneral.SelectedIndex == 1)
            {
                if (dtgDomicilios.SelectedRows.Count > 0)
                {
                    Domicilio domicilioAlt = domiciliosAlternativos.ElementAt(dtgDomicilios.SelectedRows[0].Index);
                    frmNewDomicilio frmD = new frmNewDomicilio(domicilioAlt);
                    if (frmD.ShowDialog(out domicilioAlt) == System.Windows.Forms.DialogResult.OK)
                    {
                        domiciliosAlternativos.RemoveAt(dtgDomicilios.SelectedRows[0].Index);
                        domiciliosAlternativos.Add(domicilioAlt);
                    }
                }
            }
            else if (tabGeneral.SelectedIndex == 2)
            {
                if (Global.UsuarioConPermisosTarjeta)
                {
                    if (dtgTarjetasdecredito.SelectedRows.Count > 0)
                    {
                        TarjetaDeCredito newTarjetadecredito = tarjetasDeCredito.ElementAt(dtgTarjetasdecredito.SelectedRows[0].Index);
                        frmNewTarjetas tarjeta = new frmNewTarjetas(newTarjetadecredito);
                        if (tarjeta.ShowDialog(out newTarjetadecredito) == System.Windows.Forms.DialogResult.OK)
                        {
                            tarjetasDeCredito.RemoveAt(dtgTarjetasdecredito.SelectedRows[0].Index);
                            tarjetasDeCredito.Add(newTarjetadecredito);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No tiene permisos para editar tarjetas de credito");
                }

            }

            CargarGrillas();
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

        private void CargarCalles()
        {
            cmbCalles.Text = string.Empty;
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            var calles = from l in context.Calle.Where(o => o.Localidad.Id == idLocalidad && o.FechaBaja == null)
                         select new
                         {
                             Id = l.Id,
                             Nombre = l.Nombre
                         };

            cmbCalles.DataSource = calles.ToList();
            context.Dispose();
        }

        private void CargarCombos()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            var localidades = from l in context.Localidad.Where(o => o.FechaBaja == null)
                              select new
                              {
                                  Id = l.Id,
                                  Nombre = l.Nombre
                              };

            cmbLocalidad.DataSource = localidades.ToList();
            if (isNewCliente)
                cmbLocalidad.SelectedValue = idLocalidad;

            CargarBarrios();
            CargarSubZonas();
            context.Dispose();
        }

        private void CargarSubZonas()
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                SubZonaEntreCalles subZona = new SubZonaEntreCalles(0, "SIN SUB-ZONA ASOCIADA");
                cmbSubZona.Items.Add(subZona);
                List<SubZonaEntreCalles> subZonas = context.SubZonaEntreCalles.Include("Localidad")
                                  .Where(o => o.Localidad.Id == idLocalidad).ToList();
                cmbSubZona.Items.AddRange(subZonas.ToArray());
                cmbSubZona.SelectedItem = subZona;

                context.Dispose();
            }
        }

        private void CargarBarrios()
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                Barrio barrio = new Barrio(0, "SIN BARRIO ASOCIADO");
                cmbBarrios.Items.Add(barrio);
                List<Barrio> barrios = context.Barrio.Include("Localidad")
                                  .Where(o => o.Localidad.Id == idLocalidad).ToList();
                cmbBarrios.Items.AddRange(barrios.ToArray());
                cmbBarrios.SelectedItem = barrio;

                context.Dispose();
            }
        }

        private void cmbCalles_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsLetter(e.KeyChar))
                e.KeyChar = Char.ToUpper(e.KeyChar);
        }

        private void cmbLocalidad_SelectionChangeCommitted(object sender, EventArgs e)
        {
            idLocalidad = Convert.ToInt32(cmbLocalidad.SelectedValue);
            CargarCalles();
            CargarBarrios();
            CargarSubZonas();
        }

    }
}
