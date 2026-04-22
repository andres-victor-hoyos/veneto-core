using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Sistema
{
    public partial class frmProductosRanking : Form
    {
        int indexSeleccionado;
        public frmProductosRanking()
        {
            InitializeComponent();
            productoDataGridView.AutoGenerateColumns = false;
        }

        private void frmProductosRanking_Load(object sender, EventArgs e)
        {
            CargarRanking();
        }

        private void CargarRanking()
        {
            dtgRanking.ClearSelection();

            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                var rank = from r in context.ProductoRanking.Where(o => o.FechaBaja == null).OrderBy(o => o.Orden)
                           select new
                           {
                               Id = r.Id,
                               Codigo = r.Producto.Codigo,
                               Nombre = r.Producto.Nombre,
                               PrecioDelivery = r.Producto.PrecioDelivery,
                               PrecioMostrador = r.Producto.PrecioMostrador,
                               Orden = r.Orden
                           };
                dtgRanking.DataSource = rank.ToList();

                SeleccionarFilaEditada(indexSeleccionado);
            }
        }

        private void SeleccionarFilaEditada(int numeroFila)
        {
            if (dtgRanking.RowCount > 0)
            {
                if (dtgRanking.RowCount > numeroFila)
                {
                    dtgRanking.Rows[numeroFila].Selected = true;
                    dtgRanking.Rows[numeroFila].Cells[2].Selected = true;
                }
                else if (dtgRanking.RowCount == numeroFila)
                {
                    dtgRanking.Rows[numeroFila - 1].Selected = true;
                    dtgRanking.Rows[numeroFila - 1].Cells[2].Selected = true;
                }
                dtgRanking.Focus();
            }
        }

        private void ListarProductos()
        {
            using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
            {
                string nombre = nombreTextBox.Text;
                string codigo = codigoTextBox.Text;
                context.Producto.MergeOption = System.Data.Entity.Core.Objects.MergeOption.NoTracking;
                var ProductosFiltrados = from r in context.Producto.Where(o => o.FechaBaja == null && (nombre == "" || o.Nombre.Contains(nombre))
                                         && (codigo == "" || o.Codigo == codigo)).ToList()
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
        }

        private void nombreTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                ListarProductos();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (productoDataGridView.SelectedRows.Count == 0)
                MessageBox.Show("Seleccione un producto!");
            else
            {
                int idp = Convert.ToInt32(productoDataGridView.SelectedRows[0].Cells["Id"].Value.ToString());

                using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                {
                    if (context.ProductoRanking.Any(o => o.Producto.Id == idp && o.FechaBaja == null))
                    {
                        MessageBox.Show("El producto ya esta cargado!");
                        return;
                    }
                    int orden;
                    if (dtgRanking.SelectedRows.Count > 0)
                        orden = context.ProductoRanking.Where(o => o.FechaBaja == null).Max(o => o.Orden) + 1;
                    else
                        orden = 1;


                    ProductoRanking p = new ProductoRanking();
                    p.Producto = context.Producto.Where(o => o.Id == idp).SingleOrDefault();
                    p.Descripcion = string.Empty;
                    p.Orden = Convert.ToInt16(orden);

                    context.SaveChanges();
                }

                CargarRanking();
            }

        }

        private void frmProductosRanking_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                string nombrep = dtgRanking.SelectedRows[0].Cells["dataGridViewTextBoxColumn3"].Value.ToString();
                if (MessageBox.Show("Borra el producto " + nombrep + " ?", "Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                    {

                        Int16 contador = 1;
                        foreach (ProductoRanking pr in context.ProductoRanking.Where(o => o.FechaBaja == null).OrderBy(o => o.Orden).ToList())
                        {
                            int id = Convert.ToInt32(dtgRanking.SelectedRows[0].Cells["dataGridViewTextBoxColumn1"].Value.ToString());
                            if (pr.Id == id)
                                pr.FechaBaja = DateTime.Now;
                            else
                            {

                                pr.Orden = contador;
                                contador++;
                            }
                        }

                        context.SaveChanges();
                    }

                    CargarRanking();
                }
            }
        }

        private void btnSubir_Click(object sender, EventArgs e)
        {
            if (dtgRanking.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dtgRanking.SelectedRows[0].Cells["dataGridViewTextBoxColumn1"].Value.ToString());
                Int16 orden = Convert.ToInt16(dtgRanking.SelectedRows[0].Cells["Orden"].Value.ToString());
                orden--;



                using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                {
                    if (orden >= 1)
                    {
                        ProductoRanking prdeAbajo = context.ProductoRanking.Where(o => o.Orden == orden && o.FechaBaja == null).SingleOrDefault();
                        prdeAbajo.Orden++;

                        ProductoRanking prSeleccionado = context.ProductoRanking.Where(o => o.Id == id).SingleOrDefault();
                        prSeleccionado.Orden--;
                        context.SaveChanges();
                        indexSeleccionado = dtgRanking.SelectedRows[0].Index - 1;
                        CargarRanking();
                    }
                }


            }

        }

        private void btnBajar_Click(object sender, EventArgs e)
        {
            if (dtgRanking.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dtgRanking.SelectedRows[0].Cells["dataGridViewTextBoxColumn1"].Value.ToString());
                Int16 orden = Convert.ToInt16(dtgRanking.SelectedRows[0].Cells["Orden"].Value.ToString());
                orden++;
                indexSeleccionado = dtgRanking.SelectedRows[0].Index;

                using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                {
                    Int16 max = context.ProductoRanking.Where(o => o.FechaBaja == null).Max(o => o.Orden);
                    if (orden <= max)
                    {
                        ProductoRanking prdeAbajo = context.ProductoRanking.Where(o => o.Orden == orden && o.FechaBaja == null).SingleOrDefault();
                        prdeAbajo.Orden--;

                        ProductoRanking prSeleccionado = context.ProductoRanking.Where(o => o.Id == id).SingleOrDefault();
                        prSeleccionado.Orden++;
                        context.SaveChanges();
                        indexSeleccionado = dtgRanking.SelectedRows[0].Index + 1;
                        CargarRanking();
                    }
                }
            }

        }
    }
}

