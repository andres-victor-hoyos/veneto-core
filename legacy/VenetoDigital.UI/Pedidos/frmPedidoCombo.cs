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
    public partial class frmPedidoCombo : Form
    {
        Int32 idCombo;
        List<DatosItem> Combo;
        List<PedidoPromoProducto> promoProductoTemp;
        decimal Precio;
        Int32 listaprecio;
        bool seleccionarGustos;
        public frmPedidoCombo(Int32 _idCombo, List<DatosItem> _Combo, Int32 _lista, bool _seleccionarGustos)
        {
            seleccionarGustos = _seleccionarGustos;
            listaprecio = _lista;
            Combo = _Combo;
            idCombo = _idCombo;
            InitializeComponent();
            clbColumna1.SelectionMode = SelectionMode.One;
            clbColumna2.SelectionMode = SelectionMode.One;
        }

        private void frmPedidoCombo_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    break;
            }
        }

        private void frmPedidoCombo_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            clbColumna1.DisplayMember = "Nombre";
            clbColumna1.ValueMember = "Id";

            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.ContextOptions.LazyLoadingEnabled = true;
            var combo = from r in context.PromocionCombo.Where(o => o.Promocion.Id == idCombo && o.Columna == 1).ToList()
                        select new Producto
                        {
                            Id = r.Producto.Id,
                            Nombre = r.Producto.Nombre
                        };

            clbColumna1.Items.AddRange(combo.ToArray());

            clbColumna2.DisplayMember = "Nombre";
            clbColumna2.ValueMember = "Id";
            var combo2 = from r in context.PromocionCombo.Where(o => o.Promocion.Id == idCombo && o.Columna == 2).ToList()
                        select new Producto
                        {
                            Id = r.Producto.Id,
                            Nombre = r.Producto.Nombre
                        };

            clbColumna2.Items.AddRange(combo2.ToArray());

            Promocion PROMO = context.Promocion.Where(o => o.Id == idCombo).FirstOrDefault();
            Precio = VenetoDigital.Busines.PrecioBiz.GetPrecioPromocion(listaprecio, PROMO);
            lblNombre.Text = PROMO.Nombre;

             
            if(!seleccionarGustos ||  !context.PromocionCombo.Any(o => o.Promocion.Id == idCombo &&
                o.Producto.SubFamilia.Nombre == SubFamilia.AGranel))
            {
                gbGustos1.Visible = false;
                gbGustos2.Visible = false;
                //this.Size = new System.Drawing.Size(665, 360);
               // btnCancelar.Location = new Point(402, 285);
                //btnAceptar.Location = new Point(516, 285); 
            }


            promoProductoTemp = new List<PedidoPromoProducto>();
            context.Dispose();

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (clbColumna1.CheckedItems.Count > 0 && clbColumna2.CheckedItems.Count > 0)
            {
                DatosItem dat = new DatosItem();
                dat.Cantidad = 1;
                dat.IdPromo = idCombo;
                dat.IsPromo = true;
                dat.PrecioPromo = Precio;
                dat.PromoNombre = lblNombre.Text;
                dat.PromoProducto.AddRange(promoProductoTemp);
                Combo.Add(dat);
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }
            else 
            {
                MessageBox.Show("Seleccione una opcion", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public DialogResult ShowDialog(out List<DatosItem> result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = Combo;
            return dialogResult;
        }

        private void clbColumna1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            for (int ix = 0; ix < clbColumna1.Items.Count; ++ix)
                if (ix != e.Index) clbColumna1.SetItemChecked(ix, false);

            if (e.NewValue == CheckState.Checked)
            {
                var context = new entidadesVenetoDigital(Conexion.GetConexion());
                context.ContextOptions.LazyLoadingEnabled = true;
                Int32 idProducto = ((Producto)clbColumna1.SelectedItem).Id;
                Producto producto = context.Producto.Where(o => o.Id == idProducto).FirstOrDefault();
                PedidoPromoProducto datItemBorrar = promoProductoTemp.Where(o => o.Columna == 1).FirstOrDefault();
                promoProductoTemp.Remove(datItemBorrar);
                PedidoPromoProducto prod = new PedidoPromoProducto();
                prod.IdProducto = ((Producto)clbColumna1.SelectedItem).Id;
                prod.ProductoNombre = ((Producto)clbColumna1.SelectedItem).Nombre;
                prod.Columna = 1;
                if (producto.SubFamilia.Nombre == SubFamilia.AGranel && seleccionarGustos)
                {
                    List<Producto> gustos = new List<Producto>();
                    frmGustos frm = new frmGustos(gustos, producto.Nombre, producto.PrecioMostrador, producto.PrecioDelivery, string.Empty, producto.Descripcion);
                    if (frm.ShowDialog(out gustos) == System.Windows.Forms.DialogResult.Cancel)
                    {
                        // return;
                    }
                    else
                    {
                        foreach (Producto produ in gustos)
                        {
                            PedidoPromoGustoTemp gusto = new PedidoPromoGustoTemp();
                            gusto.IdProducto = produ.Id;
                            gusto.ProductoNombre = produ.Nombre;
                            prod.PromoGusto.Add(gusto);
                        }
                    }
                }               
                promoProductoTemp.Add(prod);
                CargarGustos();
                context.Dispose();
            }
        }

        private void CargarGustos()
        {
            if (promoProductoTemp.Where(o => o.Columna == 1).FirstOrDefault() != null)
            {
                var grillaGustos = from r in promoProductoTemp.Where(o => o.Columna == 1).FirstOrDefault().PromoGusto
                                   select new
                                   {
                                       Nombre = r.ProductoNombre
                                   };

                dtgGustos.DataSource = grillaGustos.ToList();
            }
            else
            {
                dtgGustos.DataSource = null;
            }


            if (promoProductoTemp.Where(o => o.Columna == 2).FirstOrDefault() != null)
            {
                var grillaGustos2 = from r in promoProductoTemp.Where(o => o.Columna == 2).FirstOrDefault().PromoGusto
                                    select new
                                    {
                                        Nombre = r.ProductoNombre
                                    };

                dtgGustos2.DataSource = grillaGustos2.ToList();
            }
            else
            {
                dtgGustos2.DataSource = null;
            }
        }

        private void clbColumna2_ItemCheck(object sender, ItemCheckEventArgs e)
        {
             for (int ix = 0; ix < clbColumna2.Items.Count; ++ix)
                if (ix != e.Index) clbColumna2.SetItemChecked(ix, false);

             if (e.NewValue == CheckState.Checked)
             {
                 PedidoPromoProducto datItemBorrar = promoProductoTemp.Where(o => o.Columna == 2).FirstOrDefault();
                 promoProductoTemp.Remove(datItemBorrar);

                 var context = new entidadesVenetoDigital(Conexion.GetConexion());
                 context.ContextOptions.LazyLoadingEnabled = true;
                 Int32 idProducto = ((Producto)clbColumna2.SelectedItem).Id;
                 Producto producto = context.Producto.Where(o => o.Id == idProducto).FirstOrDefault();                 
                 PedidoPromoProducto prod = new PedidoPromoProducto();
                 prod.IdProducto = ((Producto)clbColumna2.SelectedItem).Id;
                 prod.ProductoNombre = ((Producto)clbColumna2.SelectedItem).Nombre;
                 prod.Columna = 2;

                 if (producto.SubFamilia.Nombre == SubFamilia.AGranel && seleccionarGustos)
                 {

                     List<Producto> gustos = new List<Producto>();
                     frmGustos frm = new frmGustos(gustos, producto.Nombre, producto.PrecioMostrador, producto.PrecioDelivery, string.Empty, producto.Descripcion);
                     if (frm.ShowDialog(out gustos) == System.Windows.Forms.DialogResult.Cancel)
                     {
                         // return;
                     }
                     else
                     {
                         foreach (Producto produ in gustos)
                         {
                             PedidoPromoGustoTemp gusto = new PedidoPromoGustoTemp();
                             gusto.IdProducto = produ.Id;
                             gusto.ProductoNombre = produ.Nombre;
                             prod.PromoGusto.Add(gusto);
                         }
                     }
                 }                 

                 promoProductoTemp.Add(prod);
                 CargarGustos();
                 context.Dispose();
             }
        }   
    }
}
