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


namespace VenetoDigital.UI.Pedidos
{
    public partial class frmBusquedaProductos : Form
    {
        PromocionBiz biz;
        Int32 idProducto;
        bool mostrarPromociones;

        public frmBusquedaProductos(bool _MostrarPromociones)
        {
            this.Icon = Iconos.preciosIco;
            this.ShowIcon = true;

            mostrarPromociones = _MostrarPromociones;
            InitializeComponent();
            productoDataGridView.AutoGenerateColumns = false;
            biz = new PromocionBiz();
            //MUESTRO LOS FILTROS DE TIPO DE LISTA           
        }

        private void frmBusquedaProductos_Load(object sender, EventArgs e)
        {
            CargarCombos();
            gbPromociones.Visible = mostrarPromociones;

            if (mostrarPromociones)
            {
                this.Size = new Size(this.Size.Width, 540);

                var promos = from p in biz.GetPromocionesVigentes()
                             select new
                             {
                                 Nombre = p.Nombre,
                                 Mostrador = p.PrecioMostrador.ToString("C2"),
                                 Delivery = p.PrecioDelivery.ToString("C2")
                             };

                dtgPromociones.DataSource = promos.ToList();
            }
            else
            {
                this.Size = new Size(this.Size.Width, 380);
            }
        }

        private void CargarCombos()
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.Familia.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                context.SubFamilia.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;

                if (Global.VentaGranelHabilitada)
                {
                    familiaComboBox.DataSource = context.Familia.Where(o => o.FechaBaja == null).ToList();
                    Int32 idFamilia = Convert.ToInt32(familiaComboBox.SelectedValue);
                    subFamiliaComboBox.DataSource = context.SubFamilia.Where(o => o.Familia.Id == idFamilia
                        && o.FechaBaja == null).ToList();
                }
                else
                {
                    familiaComboBox.DataSource = context.Familia.Where(o => o.FechaBaja == null
                        && o.Nombre != Familia.AGranel).ToList();

                    Int32 idFamilia = Convert.ToInt32(familiaComboBox.SelectedValue);
                    subFamiliaComboBox.DataSource = context.SubFamilia.Where(o => o.Familia.Id == idFamilia
                        && o.FechaBaja == null && o.Nombre != SubFamilia.AGranel).ToList();
                }

                context.Dispose();
            }
        }

        private void familiaComboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            RellenarFiltrado();
        }

        private void RellenarFiltrado()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            subFamiliaComboBox.DataSource = context.SubFamilia.Where(o => o.Familia.Id == (Int32)(familiaComboBox.SelectedValue)).ToList();
            context.Dispose();
        }

        private void subFamiliaComboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ListarProductos();
        }

        private void ListarProductos()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            var ProductosFiltrados = from r in context.Producto.Where(o => o.SubFamilia.Id == (Int32)subFamiliaComboBox.SelectedValue && o.FechaBaja == null).ToList()
                                     select new
                                     {
                                         Id = r.Id,
                                         Codigo = r.Codigo,
                                         Nombre = r.Nombre,
                                         PrecioDelivery = r.PrecioDelivery,
                                         PrecioMostrador = r.PrecioMostrador
                                     };
            productoDataGridView.DataSource = ProductosFiltrados.ToList();
            context.Dispose();
        }

        private void ListarProductos(string Texto, bool isCodigo)//FILTRADO x CODIGO
        {

            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            if (isCodigo)
            {
                var ProductosFiltrados = from r in context.Producto
                                             .Include("SubFamilia")
                                             .Include("SubFamilia.Familia")
                                             .Where(o => o.FechaBaja == null
                                                && o.Codigo == Texto.Trim()
                                                && (Global.VentaGranelHabilitada || o.SubFamilia.Nombre != SubFamilia.AGranel)).ToList()
                                         select new
                                         {
                                             Id = r.Id,
                                             Codigo = r.Codigo,
                                             Nombre = r.Nombre,
                                             PrecioDelivery = r.PrecioDelivery,
                                             PrecioMostrador = r.PrecioMostrador
                                         };
                productoDataGridView.DataSource = ProductosFiltrados.ToList();
            }
            else
            {
                var ProductosFiltrados = from r in context.Producto
                                             .Include("SubFamilia")
                                             .Include("SubFamilia.Familia")
                                             .Where(o => o.FechaBaja == null
                                                && o.Nombre.Contains(Texto)
                                                && (Global.VentaGranelHabilitada || o.SubFamilia.Nombre != SubFamilia.AGranel)).ToList()
                                         select new
                                         {
                                             Id = r.Id,
                                             Codigo = r.Codigo,
                                             Nombre = r.Nombre,
                                             PrecioDelivery = r.PrecioDelivery,
                                             PrecioMostrador = r.PrecioMostrador
                                         };
                productoDataGridView.DataSource = ProductosFiltrados.ToList();

            }
            context.Dispose();
        }

        private void frmBusquedaProductos_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    break;
            }
        }

        private void subFamiliaComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListarProductos();
        }

        public DialogResult ShowDialog(out Int32 result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = idProducto;
            return dialogResult;
        }

        private void productoDataGridView_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    SeleccionarProducto();
                    break;

                case Keys.Tab:
                    nombreTextBox.Focus();
                    break;
            }
        }

        private void SeleccionarProducto()
        {
            idProducto = Convert.ToInt32(productoDataGridView.SelectedRows[0].Cells["Id"].Value);
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void codigoTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    ListarProductos(codigoTextBox.Text, true);
                    nombreTextBox.Text = "";
                    break;
            }
        }

        private void nombreTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    ListarProductos(nombreTextBox.Text, false);
                    codigoTextBox.Text = "";
                    break;
            }
        }

        private void productoDataGridView_DoubleClick(object sender, EventArgs e)
        {
            SeleccionarProducto();
        }
    }
}
