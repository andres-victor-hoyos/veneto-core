using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.Fiscal.Entities;
using VenetoDigital.UI.Fiscal;
using VenetoDigital.UI.ImpresionComandas;
using VenetoDigital.UI.Productos;

namespace VenetoDigital.UI
{
    public partial class Panel_de_Configuracion : Form
    {
        private const string LedLimpiar = "0C";
        private const string LedAbajo = "0A";

        int idProvincia;
        ProvinciaBiz provinciaBiz;
        ConfiguracionBiz configBiz;
        LocalidadBiz localidadBiz;
        IPrint print;
        Fiscal.Services.IInvoiceService InvoiceService;

        public Panel_de_Configuracion()
        {
            InitializeComponent();
            provinciaBiz = new ProvinciaBiz();
            configBiz = new ConfiguracionBiz();
            localidadBiz = new LocalidadBiz();
            print = new Print();
            InvoiceService = new Fiscal.Services.InvoiceService();
        }

        private void Panel_de_Configuracion_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {

            cmbProvincia.DataSource = provinciaBiz.GetAllProvincia();
            idProvincia = Convert.ToInt32(configBiz.GetByNombre("Provincia"));
            cmbProvincia.SelectedValue = idProvincia;
            //LOCALIDAD            
            RellenarComboLocalidad();
            int idLocalidad = Convert.ToInt32(configBiz.GetByNombre("Localidad"));
            cmbLocalidad.SelectedValue = idLocalidad;
            //CARPETA COMPARTIDA
            txtIp.Text = configBiz.GetByNombre("ServerIp");
            //PROMEDIO BALDES
            txtPromedioKgBalde.Text = configBiz.GetByNombre("PromedioBalde");
            //PROMEDIO BOCHA
            txtKiloBocha.Text = configBiz.GetByNombre("PromedioBocha");
            //STOCK UNICO
            string valor = configBiz.GetByNombre("HabilitarStockUnico");
            cboxHabilitarStockUnico.Checked = valor == "True" ? true : false;
            //COBRAR ENVIO
            string envio = configBiz.GetByNombre("CobrarEnvio");
            cbCobrarEnvio.Checked = envio == "True" ? true : false;

            txtSucursal.Text = configBiz.GetByNombre("Sucursal");

            string ventaGranel = configBiz.GetByNombre("HabilitarVentaGranel");
            cbHabilitarVentaGranel.Checked = ventaGranel == "True" ? true : false;

            //COMANDERA EPSON
            chbImprimirESCPOS.Checked = Seteos.Default.IsESCPOS;
            lblComandera.Text = Seteos.Default.ImpresoraComandas;

            //impresion otros sistemas
            string permitirImpresionOtrosSistemas = configBiz.GetByNombre("ImprimirComandaOtrosSistemas");
            cbPermitirImpresionOtrosSistemas.Checked = permitirImpresionOtrosSistemas == "True" ? true : false;


            //impresion otros sistemas
            string MovilesPropios = configBiz.GetByNombre("MovilesPropios");
            cbMostrarVehiculosPropios.Checked = MovilesPropios == "True" ? true : false;


            // guid sucursal
            txtIdSucursal.Text = configBiz.GetByNombre("SucursalGuid"); ;

            // guid sucursal
            txtUrl.Text = configBiz.GetByNombre("UriServer"); ;


            //ptoventa            
            txtPtoVenta.Text = FiscalInfo.Default.PuntoVentaShort.ToString();

            txtDomicilioComercial.Text = FiscalInfo.Default.DomicilioComercial;

            //Tipo de facturacion
            if (FiscalInfo.Default.TipoFacturacion == (short)TipoFacturacion.Papel)
            {
                rbPapel.Checked = true;
            }
            else if (FiscalInfo.Default.TipoFacturacion == (short)TipoFacturacion.Electronica)
            {
                rbElectronica.Checked = true;
            }
            else
            {
                rbElectronicaHomologacion.Checked = true;
            }


            try
            {
                //FISCAL LISTO PUERTOS SERIES DISPONIBLES EN SO.
                foreach (string s in SerialPort.GetPortNames())
                {
                    cmbPuerto.Items.Add(s);
                    cmbVisorPrecios.Items.Add(s);
                }

                if (FiscalInfo.Default.TipoFacturacion == (short)TipoFacturacion.Papel)
                {
                    cmbPuerto.SelectedItem = Seteos.Default.FiscalPuerto;
                    cmbMarca.SelectedIndex = 1;
                }
                else
                    cmbMarca.SelectedIndex = 0;


                ckbServidordeTickets.Checked = Seteos.Default.ServidorDeTickets;
                cbHabilitarComandaEnFiscal.Checked = Seteos.Default.ComandaDesdeFiscal;
                cbmessagesOn.Checked = Seteos.Default.messagesOn;


                if (Seteos.Default.LedActivo)
                    cmbVisorPrecios.SelectedItem = Seteos.Default.PuertoLed;

                btnVisorPrecios.Enabled = Seteos.Default.LedActivo;
                cbActivarLed.Checked = Seteos.Default.LedActivo;
                cmbVisorPrecios.Enabled = Seteos.Default.LedActivo;

                //GET ENCABEZADO Y COLA
                //if (ckbServidordeTickets.Checked && Seteos.Default.FiscalModo == "Operativo")
                //{
                //    Fiscal.ImpresionFiscal tiquet = new Fiscal.ImpresionFiscal(Convert.ToInt16(Seteos.Default.FiscalPuerto.Substring(3, 1)));
                //    Dictionary<int, string> lista = new Dictionary<int, string>(){
                //{1,""},{2,""},{3,""},{4,""},{5,""},{6,""},{7,""},{8,""},{9,""},{10,""},{11,""},{12,""},{13,""},{14,""},{15,""},{16,""},{17,""},{18,""},{19,""},{20,""},
                //};

                //    ReturnEntity resultado = tiquet.SetOrGetEncabezadoyColaTiquetFiscal(ref lista, "G");
                //    txtFila1.Text = lista.Where(o => o.Key == 1).FirstOrDefault().Value.ToString();
                //}


                txtApiVeneto.Text = configBiz.GetByNombre(EF.Configuracion.ApiUrl);



                if (FiscalInfo.Default.ServicioDeAfip == Constantes.afipServicioSinItems)
                    rbWsfe.Checked = true;
                else if (FiscalInfo.Default.ServicioDeAfip == Constantes.afipServicioConItems)
                    rbWsmtxca.Checked = true;
                else
                { // save default
                    rbWsfe.Checked = true;
                    FiscalInfo.Default.ServicioDeAfip = Constantes.afipServicioSinItems;           
                    FiscalInfo.Default.Save();

                }

                if (RecuperarConfiguracionesEnWebservice() == false)
                    MessageBox.Show("Error al recuperar configuraciones del webservice", "Veneto Pronto", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!Guid.TryParse(txtIdSucursal.Text, out Guid guid))
                MessageBox.Show("Revise si es correcto el id de sucursal");
            else
            {
                if (MessageBox.Show("Acepta las modificaciones de configuraciones generales?", "Cambio de Configuracion General", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
                {
                    GuardarConfigGeneral();
                }
            }
        }

        private bool GuardarConfigGeneral()
        {
            configBiz.SaveByName("Provincia", cmbProvincia.SelectedValue.ToString());
            configBiz.SaveByName("ServerIp", txtIp.Text);
            configBiz.SaveByName("Localidad", cmbLocalidad.SelectedValue.ToString());
            configBiz.SaveByName("PromedioBalde", txtPromedioKgBalde.Text);
            configBiz.SaveByName("PromedioBocha", txtKiloBocha.Text);
            configBiz.SaveByName("HabilitarStockUnico", cboxHabilitarStockUnico.Checked.ToString());
            configBiz.SaveByName("CobrarEnvio", cbCobrarEnvio.Checked.ToString());
            configBiz.SaveByName("Sucursal", txtSucursal.Text);
            configBiz.SaveByName("HabilitarVentaGranel", cbHabilitarVentaGranel.Checked.ToString());
            configBiz.SaveByName("ImprimirComandaOtrosSistemas", cbPermitirImpresionOtrosSistemas.Checked.ToString());
            configBiz.SaveByName("SucursalGuid", txtIdSucursal.Text);
            configBiz.SaveByName("UriServer", txtUrl.Text);
            configBiz.SaveByName("MovilesPropios", cbMostrarVehiculosPropios.Checked.ToString());


            Global.VentaGranelHabilitada = cbHabilitarVentaGranel.Checked;
            Seteos.Default.ImpresoraComandas = lblComandera.Text;
            Seteos.Default.IsESCPOS = chbImprimirESCPOS.Checked;
            Seteos.Default.Save();
            return true;
        }

        private bool GuardarConfigStock()
        {
            configBiz.SaveByName("PromedioBalde", txtPromedioKgBalde.Text);
            configBiz.SaveByName("PromedioBocha", txtKiloBocha.Text);
            configBiz.SaveByName("HabilitarStockUnico", cboxHabilitarStockUnico.Checked.ToString());

            return true;
        }


        private bool GuardarConfigFiscal()
        {
            if (rbPapel.Checked)
            {
                if (cbActivarLed.Checked && cmbPuerto.SelectedItem != null && cmbVisorPrecios.SelectedItem != null && cmbPuerto.SelectedItem.ToString() == cmbVisorPrecios.SelectedItem.ToString())
                {
                    MessageBox.Show("El puerto fiscal y el puerto led no pueden ser el mismo");
                    return false;
                }

                if (cmbMarca.SelectedIndex > 0 && cmbPuerto.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione correctamente la impresora y puerto fiscal");
                    return false;
                }

                Seteos.Default.ServidorDeTickets = ckbServidordeTickets.Checked;
                if (cmbPuerto.SelectedItem != null)
                    Seteos.Default.FiscalPuerto = cmbPuerto.SelectedItem.ToString();
                else
                    Seteos.Default.FiscalPuerto = string.Empty;

                if (cbActivarLed.Checked && cmbVisorPrecios.SelectedItem != null)
                    Seteos.Default.PuertoLed = cmbVisorPrecios.SelectedItem.ToString();


                Seteos.Default.LedActivo = cbActivarLed.Checked;

                Seteos.Default.ComandaDesdeFiscal = cbHabilitarComandaEnFiscal.Checked;
                Seteos.Default.messagesOn = cbmessagesOn.Checked;

            }


            if (rbElectronica.Checked)
            {
                FiscalInfo.Default.TipoFacturacion = (short)TipoFacturacion.Electronica;
            }
            else if (rbElectronicaHomologacion.Checked)
            {
                FiscalInfo.Default.TipoFacturacion = (short)TipoFacturacion.ElectronicaHomologacion;
            }
            else
            {
                FiscalInfo.Default.TipoFacturacion = (short)TipoFacturacion.Papel;
            }


            configBiz.SaveByName(EF.Configuracion.ApiUrl, txtApiVeneto.Text);
            Seteos.Default.Save();


            if (GuardarConfiguracionesEnWebservice() == false)
            {
                MessageBox.Show("Error al guardar configuraciones en el webservice", "Veneto Pronto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            if (rbWsfe.Checked)
                FiscalInfo.Default.ServicioDeAfip = Constantes.afipServicioSinItems;
            else
                FiscalInfo.Default.ServicioDeAfip = Constantes.afipServicioConItems;

            FiscalInfo.Default.CuitLong = Convert.ToInt64(txtCuit.Text);
            FiscalInfo.Default.PuntoVentaShort = Convert.ToInt16(txtPtoVenta.Text);
            FiscalInfo.Default.DomicilioComercial = txtDomicilioComercial.Text;
            FiscalInfo.Default.Save();




            return true;

        }


        private bool GuardarConfiguracionesEnWebservice()
        {
            try
            {
                long cuit = Convert.ToInt64(txtCuit.Text);
                string puntoVenta = txtPtoVenta.Text;


                List<Config> configs = new List<Config>
                {
                    new Config()
                    {
                        Id = Constantes.afipCuit,
                        Value = cuit.ToString()
                    },
                    new Config()
                    {
                        Id = Constantes.afipPuntoVenta,
                        Value = puntoVenta
                    },
                    new Config()
                    {
                        Id = Constantes.afipIsProd,
                        Value = rbElectronica.Checked.ToString()
                    }
                };


                bool ok = InvoiceService.UpdateConfig(configs);

                return ok;
            }
            catch (Exception ex)
            {
                ErrorBiz.SaveError(ex, "Fiscal", Global.Usuario);
                return false;
            }

        }


        private bool RecuperarConfiguracionesEnWebservice()
        {


            List<Config> rt = InvoiceService.GetAllConfigs();

            if (rt == null)
                return false;

            foreach (var item in rt)
            {
                if (item.Id == Constantes.afipCuit)
                    txtCuit.Text = item.Value;
                if (item.Id == Constantes.afipPuntoVenta)
                    txtPtoVenta.Text = item.Value;
            }

            return true;

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbProvincia_SelectionChangeCommitted(object sender, EventArgs e)
        {
            idProvincia = (Int32)cmbProvincia.SelectedValue;
            RellenarComboLocalidad();
            int idLocalidad = Convert.ToInt32(configBiz.GetByNombre("Localidad"));
            cmbLocalidad.SelectedValue = idLocalidad;
        }

        private void RellenarComboLocalidad()
        {
            cmbLocalidad.DataSource = localidadBiz.GetByProvincia(idProvincia);
        }

        private void cboxHabilitarStockUnico_MouseClick(object sender, MouseEventArgs e)
        {
            if (cboxHabilitarStockUnico.Checked == true)
                MessageBox.Show("El Stock de los productos se descontará sin discriminar gustos. Stock único", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            if (cmbMarca.SelectedIndex == 0 || cmbPuerto.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione impresora y puerto");
                return;
            }
            Cursor.Current = Cursors.WaitCursor;

            try
            {
                var fiscalContext = new Context(print);
                fiscalContext.SetStrategy((TipoFacturacion)FiscalInfo.Default.TipoFacturacion);

                ReturnEntity rt = fiscalContext.StatusConRespuestas();

                if (rt.Estado)
                    MessageBox.Show("Conexion OK");
                else
                {
                    ErrorBiz.SaveError(new Exception(rt.MensajeError), "Fiscal", Global.Usuario);
                    MessageBox.Show("Error: " + rt.MensajeError);
                }
            }
            catch (Exception ex)
            {
                ErrorBiz.SaveError(ex, "Fiscal", Global.Usuario);
                MessageBox.Show("Error al imprimir: " + ex.Message, "Veneto");
                return;
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }

        }

        private void chbImprimirEpson_CheckedChanged(object sender, EventArgs e)
        {
            if (chbImprimirESCPOS.Checked)
                btnSeleecionarEPSON.Enabled = true;
            else
                btnSeleecionarEPSON.Enabled = false;
        }

        private void btnSeleecionarEPSON_Click(object sender, EventArgs e)
        {
            PrintDialog pri = new PrintDialog();
            if (pri.ShowDialog() == DialogResult.OK)
            {
                //pri.ShowHelp = false;
                lblComandera.Text = pri.PrinterSettings.PrinterName;
            }
        }

        private void btnResetStock_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Esta accion reseta el stock de todos los productos en cero", "Veneto Pronto",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (!StockBiz.ResetStock())
                    MessageBox.Show("Error al resetear el stock");
                else
                    MessageBox.Show("Reseteo completado correctamente");
            }
        }

        private void btnVisorPrecios_Click(object sender, EventArgs e)
        {
            try
            {
                SerialPort sport = new SerialPort(cmbVisorPrecios.SelectedItem.ToString(), 9600, Parity.None, 8, StopBits.One);
                sport.Open();
                sport.Write(FromHex(LedLimpiar));
                sport.Write("TOTAL:");
                sport.Write(FromHex(LedAbajo));
                sport.Write("$100.00");
                sport.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en envio de mensaje. " + ex.Message);
            }

        }

        public static string FromHex(string hex)
        {
            hex = hex.Replace("-", "");
            byte[] raw = new byte[hex.Length / 2];
            for (int i = 0; i < raw.Length; i++)
            {
                raw[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return Encoding.ASCII.GetString(raw);
        }

        private void cbActivarLed_CheckedChanged(object sender, EventArgs e)
        {
            cmbVisorPrecios.Enabled = cbActivarLed.Checked;
            btnVisorPrecios.Enabled = cbActivarLed.Checked;
        }

        private void cmbMarca_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbPuerto.Enabled = cmbMarca.SelectedIndex > 0;
            btnTest.Enabled = cmbMarca.SelectedIndex > 0;

            cbmessagesOn.Enabled = cmbMarca.SelectedIndex > 0;
            if (!cbmessagesOn.Enabled)
                cbmessagesOn.Checked = false;

            cbHabilitarComandaEnFiscal.Enabled = cmbMarca.SelectedIndex > 0;
            if (!cbHabilitarComandaEnFiscal.Enabled)
                cbHabilitarComandaEnFiscal.Checked = false;

            if (cmbMarca.SelectedIndex == 0)
                cmbPuerto.Items.Clear();
            else
            {
                cmbPuerto.Items.Clear();
                foreach (string s in SerialPort.GetPortNames())
                {
                    cmbPuerto.Items.Add(s);

                }

                if (cmbPuerto.Items.Count > 0)
                    cmbPuerto.SelectedIndex = 0;
            }


        }

        private void btnGuardarDatisFiscal_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Acepta las modificaciones de configuraciones de impresion fiscales?", "Cambio de configuración Fiscal", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                GuardarConfigFiscal();
            }
        }

        private void btnGuardarStock_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Acepta las modificaciones de configuracion del stock?", "Cambio de configuración Stock", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                GuardarConfigStock();
            }
        }

        private void btnConfigurarPrecio_Click(object sender, EventArgs e)
        {
            ProductoBiz productoBiz = new ProductoBiz();
            int prodid = productoBiz.GetProductoIdByCodigo("624");// producto envio
            frmDetalleProductos frmDetalleProductos = new frmDetalleProductos(prodid);// producto envio
            frmDetalleProductos.ShowDialog();
        }

        private void cbCobrarEnvio_CheckedChanged(object sender, EventArgs e)
        {
            btnConfigurarPrecio.Enabled = cbCobrarEnvio.Checked;
        }

        private void rbPapel_CheckedChanged(object sender, EventArgs e)
        {
            gbImpresionLocal.Enabled = true;
            gbDatosFiscales.Enabled = false;

        }

        private void rbElectronica_CheckedChanged(object sender, EventArgs e)
        {
            gbImpresionLocal.Enabled = false;
            gbDatosFiscales.Enabled = true;
        }

        private void rbElectronicaHomologacion_CheckedChanged(object sender, EventArgs e)
        {
            gbImpresionLocal.Enabled = false;
            gbDatosFiscales.Enabled = true;
        }
    }
}
