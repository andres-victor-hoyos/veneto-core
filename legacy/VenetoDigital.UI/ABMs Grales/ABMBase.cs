using System;
using System.Windows.Forms;


namespace VenetoDigital.UI
{
    public partial class ABMBase : Form
    {
        protected enum Estado { Edicion, Informacion }

        protected Estado estadoActual;

        public ABMBase()
        {
            InitializeComponent();
            EstablecerEstado(Estado.Informacion);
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
                    botonBarraImprimir.Enabled = false;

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
                    botonBarraImprimir.Enabled = true;

                    estadoActual = Estado.Informacion;

                    txtTextoBusqueda.Focus();

                    break;
            }
        }

        protected virtual void botonBarraAgregar_Click(object sender, EventArgs e) { }

        protected virtual void botonBarraEditar_Click(object sender, EventArgs e) { }

        protected virtual void botonBarraEliminar_Click(object sender, EventArgs e) { }

        protected virtual void botonBarraImprimir_Click(object sender, EventArgs e) { }

        protected virtual void botonBarraAceptar_Click(object sender, EventArgs e) { }

        protected virtual void botonBarraCancelar_Click(object sender, EventArgs e) { }

        protected virtual void menuItemAgregar_Click(object sender, EventArgs e) { }

        protected virtual void menuItemEditar_Click(object sender, EventArgs e) { }

        protected virtual void menuItemEliminar_Click(object sender, EventArgs e) { }

        protected virtual void menuItemAceptar_Click(object sender, EventArgs e) { }

        protected virtual void menuItemCancelar_Click(object sender, EventArgs e) { }

        protected virtual void botonBarraBuscar_Click(object sender, EventArgs e) { }

        protected virtual void txtTextoBusqueda_KeyDown(object sender, KeyEventArgs e) { }

        private void txtTextoBusqueda_Click(object sender, EventArgs e)
        {

        }

        private void ABMBase_Load(object sender, EventArgs e)
        {

        }
    }
}