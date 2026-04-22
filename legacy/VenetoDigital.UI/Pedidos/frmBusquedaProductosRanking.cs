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
    public partial class frmBusquedaProductosRanking : Form
    {
        Int32 idProducto;

        public frmBusquedaProductosRanking()
        {
            this.Icon = Iconos.preciosIco;
            this.ShowIcon = true;
            InitializeComponent();
            productoDataGridView.AutoGenerateColumns = false;
        }

        private void frmBusquedaProductos_Load(object sender, EventArgs e)
        {
            CargarCombos();
        }

        private void CargarCombos()
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                context.Familia.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                context.SubFamilia.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;

                if (Global.VentaGranelHabilitada)
                {
                    IList<Familia> familias = new List<Familia>();
                    familias.Add(new Familia("TODAS", null));

                    foreach (ProductoRanking pr in context.ProductoRanking.Include("Producto.SubFamilia.Familia").Where(o => o.FechaBaja == null).ToList())
                    {
                        if (!familias.Contains(pr.Producto.SubFamilia.Familia))
                            familias.Add(pr.Producto.SubFamilia.Familia);
                    }

                    familiaComboBox.DataSource = familias.ToList();
                }
                else
                    familiaComboBox.DataSource = context.Familia.Where(o => o.FechaBaja == null
                        && o.Nombre != Familia.AGranel).ToList();

                context.Dispose();
            }

            ListarProductos();
        }

        private void familiaComboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ListarProductos();
        }

        private void ListarProductos()
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                int idfamilia = 0;

                int.TryParse(familiaComboBox.SelectedValue.ToString(), out idfamilia);

                var ProductosFiltrados = from r in context.ProductoRanking
                                         .Include("Producto")
                                         .Where(o => (idfamilia == 0 || o.Producto.SubFamilia.Familia.Id == idfamilia) && o.Producto.FechaBaja == null && o.FechaBaja == null).ToList().OrderBy(o => o.Orden)
                                         select new
                                         {
                                             Id = r.Producto.Id,
                                             Codigo = r.Producto.Codigo,
                                             Nombre = r.Producto.Nombre,
                                             PrecioDelivery = r.Producto.PrecioDelivery,
                                             PrecioMostrador = r.Producto.PrecioMostrador,
                                             Orden = r.Orden
                                         };

                productoDataGridView.DataSource = ProductosFiltrados.ToList();
                context.Dispose();
            }


            foreach (DataGridViewRow rw in productoDataGridView.Rows)
            {
                Int16 orden = 0;
                Int16.TryParse(rw.Cells["Orden"].Value.ToString(), out orden);

                if (orden <= 3)
                    rw.Cells["Imagen"].Value = IconosSmall._3star;
                else if (orden > 3 && orden <= 6)
                    rw.Cells["Imagen"].Value = IconosSmall._2star;
                else
                    rw.Cells["Imagen"].Value = IconosSmall._1star;

                rw.Cells["Imagen"].Style.BackColor = Color.White;
                rw.Cells["Imagen"].Style.SelectionBackColor = Color.White;
            }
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
                    break;
            }
        }

        private void SeleccionarProducto()
        {
            idProducto = Convert.ToInt32(productoDataGridView.SelectedRows[0].Cells["Id"].Value);
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }


        private void productoDataGridView_DoubleClick(object sender, EventArgs e)
        {
            SeleccionarProducto();
        }
    }
}
