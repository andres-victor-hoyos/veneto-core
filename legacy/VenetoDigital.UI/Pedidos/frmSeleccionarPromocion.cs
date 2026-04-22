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
    public partial class frmSeleccionarPromocion : Form
    {
        Int32 idTipolista;
        List<DatosItem> promos;
        bool seleccionarGustos;

        public frmSeleccionarPromocion( List<DatosItem> promoSeleccionadas, Int32 intTipoLista, bool _seleccionarGustos)
        {
            seleccionarGustos = _seleccionarGustos;
            promos = promoSeleccionadas;
            idTipolista = intTipoLista;
            InitializeComponent();            
        }

        private void frmPedidoPromocion_Load(object sender, EventArgs e)
        {    
            CargarPromos();
        }

        private void CargarPromos()
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());

            foreach (Promocion promo in context.Promocion.Where(a => a.FechaVencimiento >= DateTime.Now).ToList())
            {
                Button btn = new Button();
                btn.Text = promo.Nombre.ToUpper() + " - " + VenetoDigital.Busines.PrecioBiz.GetPrecioPromocion(idTipolista.ToString(), promo);
                btn.Width = 150;
                btn.Height = 50;
                btn.Font = new Font(btn.Font, FontStyle.Bold);
                btn.Name = promo.Id.ToString();
                btn.Click += new EventHandler(DynamicButton_Click);
                flowLayoutPanel1.Controls.Add(btn);
            }
            context.Dispose();
        }

        private void DynamicButton_Click(object sender, EventArgs e)
        {
            Int32 id = Convert.ToInt32(((Button)(sender)).Name);
            AgregarPromo(id);
        }

        public DialogResult ShowDialog(out List<DatosItem> result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = promos;
            return dialogResult;
        }      

        private void frmPedidoPromocion_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    break;
            }
        }

        private void AgregarPromo(Int32 idpromo)
        {
            var context = new entidadesVenetoDigital(Conexion.GetConexion());
            context.ContextOptions.LazyLoadingEnabled = true;
            Promocion promo = context.Promocion.Where(o => o.Id == idpromo).FirstOrDefault();

            if (promo.PromocionTipo.Nombre == PromocionTipo.Simple)//ABRO LA 
            {
                if (promo.PromocionSimple.Any(o => o.Producto.SubFamilia.Nombre == SubFamilia.AGranel) && seleccionarGustos)
                {
                    this.Visible = false;
                    frmPedidoPromo frmP = new frmPedidoPromo(idpromo, promos, idTipolista, seleccionarGustos);
                    if (frmP.ShowDialog() == System.Windows.Forms.DialogResult.Cancel)
                    {
                        this.Visible = true;
                    }
                    else
                    {
                        this.DialogResult = System.Windows.Forms.DialogResult.OK;
                        this.Close();
                    }
                }
                else
                {
                    DatosItem dat = new DatosItem();
                    dat.Cantidad = 1;
                    dat.IdPromo = idpromo;
                    dat.IsPromo = true;
                    dat.PrecioPromo = VenetoDigital.Busines.PrecioBiz.GetPrecioPromocion(idTipolista, promo);
                    dat.PromoNombre = promo.Nombre;

                    foreach (PromocionSimple prod in promo.PromocionSimple)
                    {
                        PedidoPromoProducto produ = new PedidoPromoProducto();
                        produ.IdProducto = prod.Producto.Id;
                        produ.ProductoNombre = prod.Producto.Nombre;
                        dat.PromoProducto.Add(produ);
                    }
                    promos.Add(dat);
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                    this.Close();
                }
            }
            else if (promo.PromocionTipo.Nombre == PromocionTipo.Combo)
            {
                this.Visible = false;
                frmPedidoCombo frmP = new frmPedidoCombo(idpromo, promos, idTipolista, seleccionarGustos);
                if (frmP.ShowDialog() == System.Windows.Forms.DialogResult.Cancel)
                {
                    this.Visible = true;
                }
                else
                {
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                    this.Close();
                }
            }
            else if (promo.PromocionTipo.Nombre == PromocionTipo.Seleccion)
            {
                this.Visible = false;

                frmPedidoPromoSeleccion frmP = new frmPedidoPromoSeleccion(idpromo, promos, idTipolista);
                if (frmP.ShowDialog() == System.Windows.Forms.DialogResult.Cancel)
                {
                    this.Visible = true;
                }
                else
                {
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                    this.Close();
                }
            }


            context.Dispose();
        }
    }
}
