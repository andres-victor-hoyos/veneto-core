using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;
using VenetoDigital.EF.Partial_Clasess;

namespace VenetoDigital.UI.Pedidos
{
    public partial class frmPedidoPromoSeleccion : Form
    {
        Int32 idPromo;
        List<DatosItem> Promo;
        List<PedidoPromoProducto> productosDisponibles;
        List<PedidoPromoProducto> productosSeleccionados;
        decimal Precio;
        Int32 listaprecio;
        int cantidad;

        public frmPedidoPromoSeleccion(Int32 _idCombo, List<DatosItem> _Promo, Int32 _lista)
        {
            Promo = _Promo;
            listaprecio = _lista;
            idPromo = _idCombo;
            InitializeComponent();
        }

        private void frmPedidoPromo_Load(object sender, EventArgs e)
        {
            productosDisponibles = new List<PedidoPromoProducto>();
            productosSeleccionados = new List<PedidoPromoProducto>();
            CargarDatos();
        }
        
        private void CargarDatos()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.ContextOptions.LazyLoadingEnabled = true;
            Promocion promo = context.Promocion.Where(x => x.Id == idPromo).FirstOrDefault();
            cantidad = (int)promo.Cantidad;
            lblCantidad.Text = "CANTIDAD: " + cantidad.ToString();

            foreach (PromocionConSeleccion promoprod in promo.PromocionConSeleccion)
            {
                PedidoPromoProducto produ = new PedidoPromoProducto();
                produ.IdProducto = promoprod.Producto.Id;
                produ.ProductoNombre = promoprod.Producto.Nombre;                
                productosDisponibles.Add(produ);
            }

            var prod = from r in productosDisponibles
                       select new
                           {
                               _Id = r.IdProducto,
                               _Nombre = r.ProductoNombre 
                           }
                           ;

            Precio = VenetoDigital.Busines.PrecioBiz.GetPrecioPromocion(listaprecio, promo);
            lblNombre.Text = promo.Nombre;
            dtgDisponibles.DataSource = prod.ToList();
            context.Dispose();
        }      

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (cantidad > productosSeleccionados.Count)
            {
                MessageBox.Show("Seleccionar los productos restantes hasta llegar a la cantidad de: " + cantidad.ToString(), "Delivery");
            }
            else
            {
                DatosItem dat = new DatosItem();
                dat.Cantidad = 1;
                dat.IdPromo = idPromo;
                dat.IsPromo = true;
                dat.PrecioPromo = Precio;
                dat.PromoNombre = lblNombre.Text;
                dat.PromoProducto.AddRange(productosSeleccionados);
                Promo.Add(dat);
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }
        }

        public DialogResult ShowDialog(out List<DatosItem> result)
        {          
            DialogResult dialogResult = base.ShowDialog();
            result = Promo;
            return dialogResult;
        }

        private void frmPedidoPromo_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    break;
            }
        }

        private void btnMenos_Click(object sender, EventArgs e)
        {
            if ( productosSeleccionados.Count > 0 )
            {
                int idP = Convert.ToInt32(dtgSeleccionados.SelectedRows[0].Cells["Id"].Value);
                productosSeleccionados.Remove(productosSeleccionados.Where(o => o.IdProducto == idP).FirstOrDefault());
                ListarSeleccionados();
            }
        }

        private void btnMas_Click(object sender, EventArgs e)
        {
            if (productosSeleccionados.Count < cantidad)
            {
                PedidoPromoProducto produ = new PedidoPromoProducto();
                produ.IdProducto = Convert.ToInt32(dtgDisponibles.SelectedRows[0].Cells["_Id"].Value);
                produ.ProductoNombre = dtgDisponibles.SelectedRows[0].Cells["_Nombre"].Value.ToString();
                productosSeleccionados.Add(produ);
                ListarSeleccionados();
            }
            else
                MessageBox.Show("Alcanzó la totalidad de productos seleccionables", "Delivery");
        }

        private void ListarSeleccionados()
        {
            var prod = from r in productosSeleccionados
                       select new
                       {
                           Id = r.IdProducto,
                           _Nombre = r.ProductoNombre
                       }
                             ;

            dtgSeleccionados.DataSource = prod.ToList();
        }
    }
}
