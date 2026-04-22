using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Moviles
{
    public partial class frmCargaMoviles : Form
    {
        Int32 idMovil;        
        public frmCargaMoviles(Int32 IdMovil)
        {
            InitializeComponent();
            idMovil = IdMovil;
        }

        private void frmCargaMoviles_Load(object sender, EventArgs e)
        {
            //context = new entidadesVenetoDigital(Conexion.GetConexion());
            //context.ContextOptions.LazyLoadingEnabled = true;           
            //itemProductoGrillaStandard.DataSource =  context.CargaMovil.Where(o => o.Movil.Id == idMovil).FirstOrDefault().ItemProducto.ToList();
            //cargaMovil = new CargaMovil();
            
        }

        private void txtCodProducto_KeyDown(object sender, KeyEventArgs e)
        {  
            //context = new entidadesVenetoDigital(Conexion.GetConexion());
            //switch (e.KeyCode)
            //{
            //    case Keys.Enter:
            //        producto = new Producto();
            //        itemProducto = new ItemProducto();

            //        String codProducto = txtCodProducto.Text;
            //        producto = context.Producto.Where(o => o.Codigo == codProducto).FirstOrDefault();

            //        if (producto != null)
            //        {
            //           //lleno itemProducto
            //            itemProducto.Producto = producto;

            //            if (cargaMovil.ItemProducto.Any(o => o.Producto.Id == producto.Id))
            //            {
            //                int cantidad = cargaMovil.ItemProducto.Where(o => o.Producto.Id == producto.Id).FirstOrDefault().Cantidad;
            //                cargaMovil.ItemProducto.Where(o => o.Producto.Id == producto.Id).FirstOrDefault().Cantidad = cantidad + 1;
            //                break;
            //            }
            //            else
            //            {
            //                itemProducto.Cantidad = 1;

            //            }
            //           // agrego a la carga
            //            cargaMovil.ItemProducto.Add(itemProducto);

            //        }
            //        break;
            //}
            //itemProductoGrillaStandard.DataSource = cargaMovil.ItemProducto.ToList();OcultarColumnas() ;
        }

        private void OcultarColumnas()
        {
            itemProductoGrillaStandard.Columns["Id"].Visible = false;
            itemProductoGrillaStandard.Columns["CargaMovil"].Visible = false;
        }
    }
}
