using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;
using VenetoDigital.Busines;
using VenetoDigital.EF.Partial_Clasess;

namespace VenetoDigital.UI.Pedidos
{
    public partial class frmPedidoDevuelto : Form
    {
        PedidoBiz pedidoBiz = new PedidoBiz();

        int productosCount;

        public int ProductosCount
        {
            get { return productosCount; }
        }

        public bool CancelarPedido
        {
            get { return chkCancelarPedido.Checked; }
        }

        Int32 _IdPedido;
        public frmPedidoDevuelto(Int32 IdPedido, bool opcionCancelarVisible = false)
        {
            _IdPedido = IdPedido;
            InitializeComponent();
            dtgListado.AutoGenerateColumns = false;
            dtgListado.ReadOnly = false;

            chkCancelarPedido.Visible = opcionCancelarVisible;

            productosCount = GetProductosStock().Count;
        }

        private List<ProductoStock> GetProductosStock()
        {
            return pedidoBiz.GetProductosStock(_IdPedido);
        }

        private void frmPedidoDevuelto_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            List<ProductoStock> datos = GetProductosStock();
            var prod = from r in datos
                       select new
                       {
                           idItem = r.IdProducto,
                           Item = r.Nombre,
                           Cantidad = r.Cantidad
                       };

            dtgListado.DataSource = prod.ToList();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            GuardarDatos();
        }

        private void GuardarDatos()
        {
            if (MessageBox.Show("Esta seguro que desea ingresar a stock o merma los productos seleccionados?", "Devolucion de productos", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                List<ProductoStock> productosDevueltos = new List<ProductoStock>();
                List<ProductoStock> productosMerma = new List<ProductoStock>();

                foreach (DataGridViewRow row in dtgListado.Rows)
                {
                    if (Convert.ToBoolean(row.Cells["IngresarStock"].Value) == true)
                    {
                        ProductoStock prod = new ProductoStock();
                        prod.Cantidad = Convert.ToDecimal(row.Cells["Cantidad"].Value);
                        prod.IdProducto = Convert.ToInt32(row.Cells["IdItem"].Value);
                        productosDevueltos.Add(prod);
                    }
                    else if (Convert.ToBoolean(row.Cells["Merma"].Value) == true)
                    {
                        ProductoStock prod = new ProductoStock();
                        prod.Cantidad = Convert.ToDecimal(row.Cells["Cantidad"].Value);
                        prod.IdProducto = Convert.ToInt32(row.Cells["IdItem"].Value);
                        productosMerma.Add(prod);
                    }
                }

                // DEVUELVO AL STOCK
                StockBiz.SumarProductosDevueltos(productosDevueltos, _IdPedido, Global.Usuario);
                // GUARDO MERMA PARA ANALISIS
                StockBiz.IngresarMerma(productosMerma);
                this.Close();
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
        }

        private void dtgListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            DataGridViewCheckBoxCell ch1 = new DataGridViewCheckBoxCell();
            ch1 = (DataGridViewCheckBoxCell)dtgListado.Rows[e.RowIndex].Cells[e.ColumnIndex];

            if (ch1.Value == null)
                ch1.Value = false;

            dtgListado.Rows[e.RowIndex].Cells["Merma"].Value = false;
            dtgListado.Rows[e.RowIndex].Cells["IngresarStock"].Value = false;
            dtgListado.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmPedidoDevuelto_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    AccionCancelar();
                    break;
            }
        }

        private void AccionCancelar()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            AccionCancelar();
        }
    }
}
