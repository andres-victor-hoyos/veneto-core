using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;

namespace VenetoDigital.UI.ABMs_Grales
{
    public partial class ABMPromociones : Form
    {
        protected enum Estado { Edicion, Informacion }
        private enum SubEstado { Agregar, Editar, Eliminar }        
        protected Estado estadoActual;
        entidadesVenetoDigital context;

        public ABMPromociones()
        {
            InitializeComponent();
            EstablecerEstado(Estado.Informacion);
            dtgListado.AutoGenerateColumns = false;
        }

        protected void EstablecerEstado(Estado estado)
        {
            switch (estado)
            {
                case Estado.Edicion:
                    panelInformacion.Enabled = false;
                    botonBarraAgregar.Enabled = false;
                    //btnAgregarCombo.Enabled = false;
                    botonBarraEditar.Enabled = false;
                    botonBarraBuscar.Enabled = false;
                    txtTextoBusqueda.Enabled = false;
                    estadoActual = Estado.Edicion;
                    txtTextoBusqueda.Focus();
                    break;

                case Estado.Informacion:
                    panelInformacion.Enabled = true;
                    botonBarraAgregar.Enabled = true;
                    //btnAgregarCombo.Enabled = true;
                    botonBarraEditar.Enabled = true;
                    botonBarraBuscar.Enabled = true;
                    txtTextoBusqueda.Enabled = true;
                    estadoActual = Estado.Informacion;
                    txtTextoBusqueda.Focus();
                    break;
            }
        }

        private void ListarPromos()
        {
            var contextListar = new entidadesVenetoDigital(Conexion.GetConexion());
            if (chBoxVigentes.Checked)
            {
                var Promos = from r in contextListar.Promocion.Include("PromocionTipo").Where(a => a.FechaVencimiento >= DateTime.Now).ToList()
                             select new
                             {
                                 Id = r.Id,
                                 Nombre = r.Nombre,
                                 Descripcion = r.Descripcion,
                                 Fecha_Inicio = r.FechaInicio,
                                 Fecha_Vencimiento = r.FechaVencimiento,
                                 PrecioDelivery = r.PrecioDelivery,
                                 PrecioMostrador = r.PrecioMostrador,
                                 Tipo = r.PromocionTipo.Nombre 

                             };
                dtgListado.DataSource = Promos.ToList();
            }
            else
            {
                var Promos = from r in contextListar.Promocion.Include("PromocionTipo").ToList()
                             select new
                             {
                                 Id = r.Id,
                                 Nombre = r.Nombre,
                                 Descripcion = r.Descripcion,
                                 Fecha_Inicio = r.FechaInicio,
                                 Fecha_Vencimiento = r.FechaVencimiento,
                                 PrecioDelivery = r.PrecioDelivery,
                                 PrecioMostrador = r.PrecioMostrador,
                                 Tipo = r.PromocionTipo.Nombre

                             };
                dtgListado.DataSource = Promos.ToList();
            }
            contextListar.Dispose();
        }

        private void Accion_Agregar()
        {   
            EstablecerEstado(Estado.Edicion);            
            ABMPromocionesDetalle frmDetalle = new ABMPromocionesDetalle();
            frmDetalle.ShowDialog();
            EstablecerEstado(Estado.Informacion);
            ListarPromos();
        }

        private void Accion_Editar()
        {
            if (dtgListado.SelectedRows.Count != 0)
            {  
                EstablecerEstado(Estado.Edicion);
                Int32 idPromocion = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                ABMPromocionesDetalle frmDetalle = new ABMPromocionesDetalle(idPromocion);
                frmDetalle.ShowDialog();               
                               
                EstablecerEstado(Estado.Informacion);
                ListarPromos();
            }
        }

        public virtual void Accion_Buscar()
        {
            string textoBusqueda = txtTextoBusqueda.Text;
            var contextBusqueda = new entidadesVenetoDigital(Conexion.GetConexion());

            if (chBoxVigentes.Checked)
            {
                var PromocionesFiltrados = from r in contextBusqueda.Promocion.
                                               Include("PromocionTipo")
                                               .Where(o => o.Nombre.Contains(textoBusqueda) &&
                    o.FechaVencimiento >= DateTime.Now).ToList()
                                           select new
                                           {
                                               Id = r.Id,
                                               Nombre = r.Nombre,
                                               Descripcion = r.Descripcion,
                                               Fecha_Inicio = r.FechaInicio,
                                               Fecha_Vencimiento = r.FechaVencimiento,
                                               PrecioDelivery = r.PrecioDelivery,
                                               PrecioMostrador = r.PrecioMostrador,
                                               Tipo = r.PromocionTipo.Nombre


                                           };

                dtgListado.DataSource = PromocionesFiltrados.ToList();
            }
            else
            {
                var PromocionesFiltrados = from r in contextBusqueda
                                               .Promocion.
                                               Include("PromocionTipo").Where(o => o.Nombre.Contains(textoBusqueda))
                                               .ToList()
                                           select new
                                           {
                                               Id = r.Id,
                                               Nombre = r.Nombre,
                                               Descripcion = r.Descripcion,
                                               Fecha_Inicio = r.FechaInicio,
                                               Fecha_Vencimiento = r.FechaVencimiento,
                                               PrecioDelivery = r.PrecioDelivery,
                                               PrecioMostrador = r.PrecioMostrador,
                                               Tipo = r.PromocionTipo.Nombre

                                           };

                dtgListado.DataSource = PromocionesFiltrados.ToList();
            }
            contextBusqueda.Dispose();
            txtTextoBusqueda.Focus();
        }

        private void botonBarraAgregar_Click(object sender, EventArgs e)
        {
            Accion_Agregar();
        }

        private void botonBarraEditar_Click(object sender, EventArgs e)
        {
            Accion_Editar();
        }

        private void ABMPromociones_Load(object sender, EventArgs e)
        {
            context = new entidadesVenetoDigital(Conexion.GetConexion());
            ListarPromos();
        }

        private void chBoxValidos_CheckedChanged(object sender, EventArgs e)
        {
            ListarPromos();
        }

        private void txtTextoBusqueda_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    Accion_Buscar();
                    txtTextoBusqueda.Text = "";
                    break;

                case Keys.Escape:
                    ListarPromos();
                    txtTextoBusqueda.Text = "";
                    break;
            }
        }
    }
}
