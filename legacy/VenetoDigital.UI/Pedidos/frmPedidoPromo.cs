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
    public partial class frmPedidoPromo : Form
    {
        Int32 idPromo;
        List<DatosItem> Promo;
        List<PedidoPromoProducto> promoProductoTemp;
        decimal Precio;
        Int32 listaprecio;
        bool seleccionarGustos;

        public frmPedidoPromo(Int32 _idCombo, List<DatosItem> _Promo, Int32 _lista, bool _seleccionarGustos)
        {
            seleccionarGustos = _seleccionarGustos;
            Promo = _Promo;
            listaprecio = _lista;
            idPromo = _idCombo;
            InitializeComponent();
        }

        private void frmPedidoPromo_Load(object sender, EventArgs e)
        {
            promoProductoTemp = new List<PedidoPromoProducto>();
            CargarDatos();
            btnGustos.Enabled = dtgProductos.SelectedRows[0].Cells["_Es_a_Granel"].Value.ToString() == "TRUE";    
        }
        
        private void CargarDatos()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.ContextOptions.LazyLoadingEnabled = true;
            Promocion promo = context.Promocion.Where(x => x.Id == idPromo).FirstOrDefault();
            
            foreach (PromocionSimple promoprod in promo.PromocionSimple)
            {
                int cantidad = promoprod.Cantidad;
                for (int i = 1; i <= cantidad; i++)
                {

                    PedidoPromoProducto produ = new PedidoPromoProducto();
                    produ.IdProducto = promoprod.Producto.Id;
                    produ.ProductoNombre = promoprod.Producto.Nombre;
                    produ.Granel = promoprod.Producto.SubFamilia.Nombre == SubFamilia.AGranel;                    
                    promoProductoTemp.Add(produ);
                }
            }

            var prod = from r in promoProductoTemp
                       select new
                           {
                               _IdProd = r.IdProducto,
                               _Producto = r.ProductoNombre,
                               _Es_a_Granel = r.Granel ? "TRUE" : "FALSE",
                               _PrecioMostrador = promo.PrecioMostrador.ToString(),
                               _PrecioDelivery = promo.PrecioDelivery.ToString()
                           }
                           ;

            Precio = VenetoDigital.Busines.PrecioBiz.GetPrecioPromocion(listaprecio, promo);
            lblNombre.Text = promo.Nombre;
            dtgProductos.DataSource = prod.ToList();
            context.Dispose();
        }      

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (promoProductoTemp.Any(o => o.Granel && (o.PromoGusto == null | o.PromoGusto.Count == 0)))
            {
                if (MessageBox.Show("Posee productos a granel sin gustos seleccionados. \r\n Desea seleccionarlos? ", "Delivery",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information) == System.Windows.Forms.DialogResult.No)
                {
                    DatosItem dat = new DatosItem();
                    dat.Cantidad = 1;
                    dat.IdPromo = idPromo;
                    dat.IsPromo = true;
                    dat.PrecioPromo = Precio;
                    dat.PromoNombre = lblNombre.Text;
                    dat.PromoProducto.AddRange(promoProductoTemp);
                    Promo.Add(dat);
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                    this.Close();
                }
            }
            else
            {
                DatosItem dat = new DatosItem();
                dat.Cantidad = 1;
                dat.IdPromo = idPromo;
                dat.IsPromo = true;
                dat.PrecioPromo = Precio;
                dat.PromoNombre = lblNombre.Text;
                dat.PromoProducto.AddRange(promoProductoTemp);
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

        private void btnGustos_Click(object sender, EventArgs e)
        {   
            Int32 indexItem = dtgProductos.SelectedRows[0].Index;
            PedidoPromoProducto pprotemp = promoProductoTemp.ElementAt(indexItem);
            List<Producto> gustos = new List<Producto>();

            string nombreProducto = dtgProductos.SelectedRows[0].Cells["_Producto"].Value.ToString();
            decimal precioMostrador =  Convert.ToDecimal(dtgProductos.SelectedRows[0].Cells["_PrecioMostrador"].Value);
            decimal precioDelivery =  Convert.ToDecimal(dtgProductos.SelectedRows[0].Cells["_PrecioDelivery"].Value);

            frmGustos frm = new frmGustos(gustos, nombreProducto, precioMostrador, precioDelivery, string.Empty, string.Empty);
            if (frm.ShowDialog(out gustos) == System.Windows.Forms.DialogResult.Cancel)
            {               
                //TODO. REVISAR SINO TIENE QUE IR ALGO ACA
            }
            else
            {
                foreach (Producto prod in gustos)
                {
                    PedidoPromoGustoTemp gusto = new PedidoPromoGustoTemp();
                    gusto.IdProducto = prod.Id;
                    gusto.ProductoNombre = prod.Nombre;
                    pprotemp.PromoGusto.Add(gusto);
                }

                var gustosPromo = from r in pprotemp.PromoGusto
                           select new
                           {                               
                               _Gusto = r.ProductoNombre
                           }
                           ;
                dtgGustos.DataSource = gustosPromo.ToList();
                VerificarInfo();
            }
        }

        private void dtgProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btnGustos.Enabled = dtgProductos.SelectedRows[0].Cells["_Es_a_Granel"].Value.ToString() == "TRUE";
            MostrarGustosSeleccionados();
        }

        private void MostrarGustosSeleccionados()
        {
            Int32 indexItem = dtgProductos.SelectedRows[0].Index;
            PedidoPromoProducto pprotemp = promoProductoTemp.ElementAt(indexItem);
            var gustosPromo = from r in pprotemp.PromoGusto
                              select new
                              {
                                  _Gusto = r.ProductoNombre
                              };
            dtgGustos.DataSource = gustosPromo.ToList();
            VerificarInfo();
        }

        private void dtgGustos_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Delete:
                    Int32 idGusto = dtgGustos.SelectedRows[0].Index;
                    Int32 indexItem = dtgProductos.SelectedRows[0].Index;
                    PedidoPromoProducto pprotemp = promoProductoTemp.ElementAt(indexItem);
                    pprotemp.PromoGusto.RemoveAt(idGusto);
                    MostrarGustosSeleccionados();
                    break;
            }
        }

        void VerificarInfo()
        {
            lblInfo.Visible = dtgGustos.Rows.Count > 0 ? true : false;
        }
    }
}
