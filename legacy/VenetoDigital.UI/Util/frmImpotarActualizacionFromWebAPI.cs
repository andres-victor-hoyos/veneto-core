using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;

namespace VenetoDigital.UI
{
    public partial class frmImpotarActualizacionFromWebAPI : Form
    {

        NovedadBiz novedadBiz;
        ConfiguracionBiz configBiz;
        List<NovedadPorSucursal> lista;
        ProductoBiz productoBiz;

        public frmImpotarActualizacionFromWebAPI()
        {
            InitializeComponent();
            novedadBiz = new NovedadBiz();
            configBiz = new ConfiguracionBiz();
            productoBiz = new ProductoBiz();

            dtgListado.AutoGenerateColumns = false;
        }

        private void btnBuscarNovedades_Click(object sender, EventArgs e)
        {
            BuscarNovedades();
        }

        private void BuscarNovedades()
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                Guid guidsucursal = new Guid(configBiz.GetByNombre("SucursalGuid"));

                var r = novedadBiz.GetAllNovedadesBySucursalAsync(guidsucursal);
                if (string.IsNullOrEmpty(r.Result.Mensaje))
                {
                    var novedades = from n in r.Result.Novedades
                                    select new
                                    {
                                        Id = n.Id,
                                        Fecha = n.NovedadSucursal.Fecha,
                                        //Operacion = n.NovedadSucursal.Operacion,
                                        Producto = n.NovedadSucursal.Producto.Nombre,
                                        PrecioDelivery = n.NovedadSucursal.Producto.PrecioDelivery.ToString("C2"),
                                        PrecioMostrador = n.NovedadSucursal.Producto.PrecioMostrador.ToString("C2")
                                    };

                    dtgListado.DataSource = novedades.ToList();
                }
                else
                    MessageBox.Show("Error en coneccion: " + r.Result.Mensaje, "Novedades");

                Cursor.Current = Cursors.Default;
            }
            catch (Exception ex)
            {
                ErrorBiz.SaveError(ex, this.Name, Global.Usuario);
                MessageBox.Show("Error en coneccion: " + ex.Message, "Novedades");
            }
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            try
            {

                foreach (NovedadPorSucursal n in lista)
                {
                    if (productoBiz.UpdatePrecio(n))
                    {
                        novedadBiz.UpdateNovedadAplied(n.Id);

                        //todo:hacer log
                    }
                }

                MessageBox.Show("Cambios aplicados con exito");
                BuscarNovedades();

            }
            catch (Exception ex)
            {
                using (var context = new entidadesVenetoDigital(Conexion.GetConexion()))
                {
                    //TODO: ENVIAR ERROR A CENTRAL
                    Error erro = new Error();
                    erro.Descripcion = ex.Message;
                    erro.UserId = Global.Usuario;
                    erro.Fecha = DateTime.Now;
                    erro.Pantalla = this.Name;
                    context.Error.AddObject(erro);
                    context.SaveChanges();
                }
            }

            Cursor.Current = Cursors.Default;


        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
