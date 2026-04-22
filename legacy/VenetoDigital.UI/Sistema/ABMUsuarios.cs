using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using VenetoDigital.EF;
using System.Linq;
using VenetoDigital.CrossCutting.Security;
using VenetoDigital.Busines;

namespace VenetoDigital.UI
{
    public partial class ABMUsuarios : Form
    {
        protected enum Estado { Edicion, Informacion }
        private enum SubEstado { Agregar, Editar, Eliminar }
        private SubEstado subEstado;
        protected Estado estadoActual;
        List<Perfil> perfiles;
        Crypto crypto;
        UsuarioBiz Biz;

        public ABMUsuarios()
        {
            InitializeComponent();
            EstablecerEstado(Estado.Informacion);
            dtgListado.AutoGenerateColumns = false;
            crypto = new Crypto();
            Biz = new UsuarioBiz();
        }

        private void ABMProductos_Load(object sender, EventArgs e)
        {
            CargarPerfiles();
            ListarAllUsuarios();
        }

        private void ListarAllUsuarios()
        {
            var UsuariosFiltrados = from r in Biz.GetAll()
                                    select new
                                    {
                                        Id = r.Id,
                                        Username = r.UserName,
                                        Nombre = r.Nombre,
                                        Email = r.Email,
                                        Apellido = r.Apellido,
                                        Perfil = r.Perfil.Nombre,
                                        PerfilId = r.Perfil.Id,
                                        password = r.Password
                                    };

            dtgListado.DataSource = UsuariosFiltrados.ToList();

        }


        protected void EstablecerEstado(Estado estado)
        {
            switch (estado)
            {
                case Estado.Edicion:
                    panelInformacion.Enabled = false;
                    panelEdicion.Enabled = true;
                    botonBarraAceptar.Enabled = true;
                    botonBarraCancelar.Enabled = true;
                    botonBarraAgregar.Enabled = false;
                    botonBarraEditar.Enabled = false;
                    botonBarraEliminar.Enabled = false;
                    botonBarraBuscar.Enabled = false;
                    txtTextoBusqueda.Enabled = false;
                    estadoActual = Estado.Edicion;
                    txtTextoBusqueda.Focus();

                    break;

                case Estado.Informacion:
                    panelInformacion.Enabled = true;
                    panelEdicion.Enabled = false;
                    botonBarraAceptar.Enabled = false;
                    botonBarraCancelar.Enabled = false;
                    botonBarraAgregar.Enabled = true;
                    botonBarraEditar.Enabled = true;
                    botonBarraEliminar.Enabled = true;
                    botonBarraBuscar.Enabled = true;
                    txtTextoBusqueda.Enabled = true;
                    estadoActual = Estado.Informacion;
                    txtTextoBusqueda.Focus();
                    break;
            }
        }

        private void botonBarraCancelar_Click(object sender, EventArgs e) { Accion_Cancelar(); }

        private void Accion_Cancelar()
        {
            errorProvider.Clear();
            Limpiar();
            EstablecerEstado(Estado.Informacion);
        }

        private void botonBarraAceptar_Click(object sender, EventArgs e) { Accion_Aceptar(); }

        private void Accion_Aceptar()
        {
            if (!validarContrasenia())
            {
                MessageBox.Show("Revise la contraseña ingresada", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!(ValidarCampos(txtUsuario) && ValidarCampos(txtContraseña) && ValidarCampos(txtNombre)))
                return;

            if (Biz.ExisteUsuario(txtUsuario.Text) && subEstado == SubEstado.Agregar)
            {
                MessageBox.Show("Ya existe el Usuario.\rSeleccione un Usuario diferente.", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if(cklPerfil.SelectedItem == null)
            {
                MessageBox.Show("Seleccione Perfil.", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            errorProvider.Clear();

            Cursor.Current = Cursors.WaitCursor;
            switch (subEstado)
            {
                case SubEstado.Agregar:
                    {
                        Usuario newentidad = new Usuario();
                        newentidad.Nombre = txtNombre.Text;
                        newentidad.UserName = txtUsuario.Text;
                        newentidad.Apellido = txtApellido.Text;
                        newentidad.Password = crypto.Encrypt(txtContraseña.Text);
                        int idPerfil = ((Perfil)cklPerfil.SelectedItem).Id;
                        newentidad.Email = txtEmail.Text;
                        Biz.Add(newentidad, idPerfil);
                        Limpiar();

                        break;
                    }
                case SubEstado.Editar:
                    {
                        int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                        int idPerfil = ((Perfil)cklPerfil.SelectedItem).Id;
                        Biz.Edit(ID, txtNombre.Text, txtUsuario.Text, txtApellido.Text, crypto.Encrypt(txtContraseña.Text), idPerfil, txtEmail.Text);
                        Limpiar();
                        break;
                    }
            }
            EstablecerEstado(Estado.Informacion);
            ListarAllUsuarios();
            Cursor.Current = Cursors.Default;
        }

        private void Limpiar()
        {
            txtEmail.Text = string.Empty;
            txtApellido.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtUsuario.Text = string.Empty;
            txtContraseña.Text = string.Empty;
            txtRepetir.Text = string.Empty;
            if ((cklPerfil.SelectedIndex > -1))
                cklPerfil.SetItemChecked(cklPerfil.SelectedIndex, false);
            cklPerfil.SelectedItems.Clear();
        }

        private bool validarContrasenia()
        {
            bool valid = true;
            if (txtContraseña.Text.ToUpper() != txtRepetir.Text.ToUpper())
                valid = false;
            return valid;
        }

        private void botonBarraAgregar_Click(object sender, EventArgs e) { Accion_Agregar(); }

        private void Accion_Agregar()
        {
            subEstado = SubEstado.Agregar;
            EstablecerEstado(Estado.Edicion);
            txtUsuario.Focus();
            Limpiar();
        }

        private void botonBarraEliminar_Click(object sender, EventArgs e) { Accion_Eliminar(); }

        private void Accion_Eliminar()
        {
            if (MessageBox.Show("Esta seguro que desea eliminar el Usuario " + dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString().Trim() + " ", "Atencion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                Biz.Delete(ID);

            }

            ListarAllUsuarios();
            txtTextoBusqueda.Focus();
        }

        private void botonBarraEditar_Click(object sender, EventArgs e) { Accion_Editar(); }

        private void Accion_Editar()
        {
            if (dtgListado.SelectedCells.Count != 0)
            {
                subEstado = SubEstado.Editar;
                EstablecerEstado(Estado.Edicion);
                txtUsuario.Text = dtgListado.SelectedRows[0].Cells["Username"].Value.ToString();
                txtNombre.Text = dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString();
                txtApellido.Text = dtgListado.SelectedRows[0].Cells["Apellido"].Value.ToString();
                txtContraseña.Text = crypto.Decrypt(dtgListado.SelectedRows[0].Cells["Password"].Value.ToString());
                txtEmail.Text = dtgListado.SelectedRows[0].Cells["Email"].Value.ToString();
                txtRepetir.Text = crypto.Decrypt(dtgListado.SelectedRows[0].Cells["Password"].Value.ToString());
                int idPerfilSeleccionado = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["PerfilId"].Value);
                cklPerfil.SelectedItem = perfiles.Where(o => o.Id == idPerfilSeleccionado).FirstOrDefault();
                cklPerfil.SetItemChecked(cklPerfil.SelectedIndex, true);
                txtUsuario.Focus();
            }
        }

        private void txtTextoBusqueda_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) Accion_Buscar();
        }

        private void Accion_Buscar()
        {
            var UsuariosFiltrados = from r in Biz.GetByName(txtTextoBusqueda.Text)
                                    select new
                                    {
                                        Id = r.Id,
                                        Username = r.UserName,
                                        Nombre = r.Nombre,
                                        Email = r.Email,
                                        Apellido = r.Apellido,
                                        Perfil = r.Perfil.Nombre,
                                        PerfilId = r.Perfil.Id,
                                        password = r.Password
                                    };

            dtgListado.DataSource = UsuariosFiltrados.ToList();

        }


        private void botonBarraBuscar_Click(object sender, EventArgs e)
        {
            Accion_Buscar();
        }

        private void ABMProductos_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F2:
                    Accion_Agregar();
                    break;
                case Keys.F4:
                    Accion_Editar();
                    break;
                case Keys.Escape:
                    Accion_Cancelar();
                    break;
                case Keys.F6:
                    Accion_Eliminar();
                    break;
            }
        }

        private bool ValidarCampos(TextBox texbox)
        {
            bool bStatus = true;

            if (texbox.Text == "")
            {
                errorProvider.SetError(texbox, "Ingresar Dato");
                bStatus = false;
            }
            return bStatus;

        }

        void CargarPerfiles()
        {
            perfiles = Biz.GetPerfiles();
            cklPerfil.Items.AddRange(new List<Perfil>(perfiles).ToArray()); //OJO PERFORMANCE 
        }

        private void cklPerfil_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            for (int ix = 0; ix < cklPerfil.Items.Count; ++ix)
                if (ix != e.Index) cklPerfil.SetItemChecked(ix, false);
        }
    }
}
