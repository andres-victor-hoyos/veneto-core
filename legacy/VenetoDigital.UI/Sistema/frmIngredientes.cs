using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;


namespace VenetoDigital.UI.Productos
{
    public partial class frmIngredientes : Form
    {
        
        Ingrediente ingrediente;
        
        public frmIngredientes()
        {
           
            InitializeComponent();
        }

        private void frmBusquedaProductos_Load(object sender, EventArgs e)
        {
            CargarCombos();
            ListarProductos();

        }

        private void CargarCombos()
        {            
            var contextCombos = new entidadesVenetoDigital(Conexion.GetConexion());
            //COMBO FAMILIAS
            List<Familia> lstFamilia = new List<Familia>();
            lstFamilia.Add(new Familia("TODAS", null));
            lstFamilia.Add(new Familia("··········", null));
            lstFamilia.AddRange(contextCombos.Familia.ToList());
            familiaComboBox.DataSource = lstFamilia.ToList();

            //COMBO SUBFAMILIA
            Int32 idFamilia = Convert.ToInt32(familiaComboBox.SelectedValue);
            List<SubFamilia> lstSubFamilia = new List<SubFamilia>();
            lstSubFamilia.Add(new SubFamilia("TODAS"));
            lstSubFamilia.AddRange(contextCombos.SubFamilia.Where(o => o.Familia.Id == idFamilia).ToList());
            subFamiliaComboBox.DataSource = lstSubFamilia;
        }

        private void familiaComboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (familiaComboBox.SelectedItem.ToString() != "··········")
            {
                if (familiaComboBox.SelectedItem.ToString() != "TODAS")
                {
                    //subFamiliaComboBox.DataSource = context.SubFamilia.Where(o => o.Familia.Id == (Int32)(familiaComboBox.SelectedValue)).ToList();
                    ListarProductos();
                    
                }
                else
                {
                    List<SubFamilia> lstSubFamilia = new List<SubFamilia>();
                    lstSubFamilia.Add(new SubFamilia("TODAS"));
                    subFamiliaComboBox.DataSource = lstSubFamilia.ToList();
                    ListarAllProductos();
                }
            }
        }

        private void subFamiliaComboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ListarProductos();
        }

        private void ListarProductos()
        {
            if (subFamiliaComboBox.SelectedItem.ToString() == "TODAS")//SI ESTA SELECCIONADO TODAS, MUESTRO TODAS
            {
                ListarAllProductos();
            }
            else
            {
               // context = new entidadesVenetoDigital(Conexion.GetConexion());
               // context.ContextOptions.LazyLoadingEnabled = false;

                //CARGO LAS DIFERENTES LISTAS
                //string[] lstLista = context.Configuracion.Where(o => o.Nombre == "ListasdePreciosABMProductos").FirstOrDefault().Valor.Split(new Char[] { ',' });
                //int lista1 = Convert.ToInt32(lstLista[0]);
                //int lista2 = Convert.ToInt32(lstLista[1]);
                //int lista3 = Convert.ToInt32(lstLista[2]);

                //Int32 idSubFamilia = (Int32)subFamiliaComboBox.SelectedValue;

                //var ProductosFiltrados = from r in context.Producto.Include("SubFamilia")
                //                             .Where(o => o.FechaBaja == null && o.SubFamilia.Id == idSubFamilia).ToList()
                //                         select new
                //                         {
                //                             Id = r.Id,
                //                             Nombre = r.Nombre,
                //                             Codigo = r.Codigo,
                //                             CodigoBarras = r.Codigo_de_Barras,
                //                             SubFamilia = r.SubFamilia
                //                         };

               // productoDataGridView.DataSource = ProductosFiltrados.ToList();
                OcultarColumnas();//OCULTO LA COLUMNA ID
            }
        }

        private void ListarAllProductos()
        {         
            //var ProductosFiltrados = from r in context.Producto.Include("SubFamilia").Where(o => o.FechaBaja == null).ToList()
            //                         select new
            //                         {
            //                             Id = r.Id,
            //                             Nombre = r.Nombre,
            //                             Codigo = r.Codigo,
            //                             CodigoBarras = r.Codigo_de_Barras,
            //                             SubFamilia = r.SubFamilia
            //                         };

           // productoDataGridView.DataSource = ProductosFiltrados.ToList();
            OcultarColumnas();//OCULTO LA COLUMNA ID
        }

        private void OcultarColumnas()
        {
            if (productoDataGridView.RowCount != 0)
            {
                productoDataGridView.Columns[0].Visible = false;
            }
        }

        private void frmBusquedaProductos_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:                   
                    this.Close();
                    ingrediente = null;
                    break;
            }
        }

        public DialogResult ShowDialog(out Ingrediente result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = ingrediente;
            return dialogResult;
        }

        private void productoDataGridView_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    Accion_Seleccionar();
                    break;
            }
        }

        private void codigoTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    ListarProductos(codigoTextBox.Text);
                    break;
            }
        }

        private void ListarProductos(string textoBusqueda)
        {
            if (codigoTextBox.Focused)
            { 
                //var ProductosFiltrados = from r in context.Producto.Include("SubFamilia")
                //                             .Where(o => o.FechaBaja == null
                //                             && o.Codigo.Contains(textoBusqueda)).ToList()
                //                         select new
                //                         {
                //                             Id = r.Id,
                //                             Nombre = r.Nombre,
                //                             Codigo = r.Codigo,
                //                             CodigoBarras = r.Codigo_de_Barras,
                //                             SubFamilia = r.SubFamilia
                //                         };

                //productoDataGridView.DataSource = ProductosFiltrados.ToList();

            }
            else if (nombreTextBox.Focused)
            {
                //var ProductosFiltrados = from r in context.Producto.Include("SubFamilia")
                //                             .Where(o => o.FechaBaja == null
                //                             && o.Nombre.Contains(textoBusqueda)).ToList()
                //                         select new
                //                         {
                //                             Id = r.Id,
                //                             Nombre = r.Nombre,
                //                             Codigo = r.Codigo,
                //                             CodigoBarras = r.Codigo_de_Barras,
                //                             SubFamilia = r.SubFamilia
                //                         };

              // productoDataGridView.DataSource = ProductosFiltrados.ToList();
            }
            
            OcultarColumnas();//OCULTO LA COLUMNA ID 
        }

        private void nombreTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    ListarProductos(nombreTextBox.Text);
                    break;
            }

        }

        private void Accion_Seleccionar()
        {
            lblProducto.Text = productoDataGridView.SelectedRows[0].Cells["Nombre"].Value.ToString();
            txtCantidad.Text = "1";
        
        }

        private void productoDataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Accion_Seleccionar();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            Accion_Aceptar();
        }

        private void Accion_Aceptar()
        {
            ingrediente = new Ingrediente();
            ingrediente.Cantidad = Convert.ToInt32(txtCantidad.Text);
            Int32 idProducto =(Int32)productoDataGridView.SelectedRows[0].Cells["Id"].Value;
            //ingrediente.IngredienteProducto = context.Producto.Where(o => o.Id == idProducto).FirstOrDefault(); ;
            //ingrediente.Kg = Convert.ToDecimal(txtKgramos.Text);
            //this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            ingrediente = null;
            this.Close();
        }
    }
}
