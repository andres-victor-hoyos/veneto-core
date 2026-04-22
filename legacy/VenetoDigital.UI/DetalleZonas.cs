using System;
using System.Data;
using System.Windows.Forms;
using VenetoDigital.EF;
using VenetoDigital.UI.ABMs_Grales.Detalles;
using System.IO;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Linq;
using VenetoDigital.Busines;

namespace VenetoDigital.UI
{

    public partial class DetalleZonas : Form
    {
        // Window1 Win = null;
        private Int32 IdZona;
        private string NombreZona;
        string pathServer;
        ProvinciaBiz provinciaBiz;
        ConfiguracionBiz configBiz;
        LocalidadBiz localidadBiz;
        BarrioBiz barrioBiz;
        SubZonaEntreCallesBiz subZonaBiz;

        public DetalleZonas()
        {
            InitializeComponent();
            provinciaBiz = new ProvinciaBiz();
            configBiz = new ConfiguracionBiz();
            localidadBiz = new LocalidadBiz();
            barrioBiz = new BarrioBiz();
            subZonaBiz = new SubZonaEntreCallesBiz();
        }

        public DetalleZonas(Int32 id, string nombre)
        {
            provinciaBiz = new ProvinciaBiz();
            configBiz = new ConfiguracionBiz();
            localidadBiz = new LocalidadBiz();
            InitializeComponent();
            this.KeyPreview = true;
            NombreZona = nombre;
            IdZona = id;
        }

        private void DetalleZonas_Load(object sender, EventArgs e)
        {
            //CARGA INICIAL
            RellenarComboBoxProv();
            int idLocalidad = Convert.ToInt32(configBiz.GetByNombre("Localidad"));
            CargarComboboxLocalidades(idLocalidad);
            ListarBarrios();
            ListarSubZonaEntreCalle();
            //IMAGEN
            pathServer = configBiz.GetByNombre("ServerIp");
            pictureBoxImagen.ImageLocation = Path.GetFullPath(pathServer + "/Images/Zonas/Zona_" + IdZona + ".jpg");
        }

        private void RellenarComboBoxProv()
        {
            cmbProvincia.DataSource = provinciaBiz.GetAllProvincia();
            int idProvincia = Convert.ToInt32(configBiz.GetByNombre("Provincia"));
            cmbProvincia.SelectedValue = idProvincia;
        }


        private void CargarComboboxLocalidades(Int32 IdLocalidad)
        {
            cmbLocalidad.DataSource = localidadBiz.GetByProvincia((int)cmbProvincia.SelectedValue);
            cmbLocalidad.SelectedValue = IdLocalidad;
        }

        #region RELLENO DE LISTBOXES

        private void ListarBarrios()
        {
            lstBarriosSel.DataSource = barrioBiz.GetByZona(IdZona);
            lstBarriosNoSel.DataSource = barrioBiz.GetByLocalidadAndZonaNull((Int32)cmbLocalidad.SelectedValue);
        }

        private void ListarSubZonaEntreCalle()
        {
            lstZubSel.DataSource = subZonaBiz.GetByZona(IdZona);
            lstZubNoSel.DataSource = subZonaBiz.GetByLocalidadAndZonaNull((Int32)cmbLocalidad.SelectedValue);
        }

        #endregion

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (lstBarriosNoSel.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un Item");
            }
            else
            {
               
                //Zona zona = context.Zona.Include("Barrio").Where(o => o.Id == IdZona).FirstOrDefault();
                //Barrio barrio = context.Barrio.Where(o => o.Id == (Int32)lstBarriosNoSel.SelectedValue).FirstOrDefault();
                //zona.Barrio.Add(barrio);
                //context.SaveChanges();
                ListarBarrios();
            }
        }

        private void cmbLocalidad_SelectionChangeCommitted(object sender, EventArgs e)
        {
            lstBarriosNoSel.DataSource = null;
            ListarBarrios();
            ListarSubZonaEntreCalle();
        }

        private void cmbProvincia_SelectionChangeCommitted(object sender, EventArgs e)
        {
            lstBarriosNoSel.DataSource = null;
            CargarComboboxLocalidades((Int32)cmbProvincia.SelectedValue);
            cmbLocalidad.Focus();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (lstBarriosSel.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un Item");
            }
            else
            {
                QuitarBarrio();
            }
        }
        private void btnDesaBarrios_Click(object sender, EventArgs e)
        {
            if (lstBarriosSel.Items.Count == 0)
            {
                MessageBox.Show("El listado esta vacio", "Veneto Pronto");
            }
            else
            {
                //Zona zona =  context.Zona.Where(o => o.Id == IdZona).FirstOrDefault();
                //zona.Barrio.Clear();
                //context.SaveChanges();
                ListarBarrios();
            }
        }

        public void QuitarBarrio()
        {
            //Zona zona = context.Zona.Where(o => o.Id == IdZona).FirstOrDefault();
            //Barrio barrio = zona.Barrio.Where(o => o.Id == (Int32)lstBarriosSel.SelectedValue).FirstOrDefault();
            //zona.Barrio.Remove(barrio);
            //context.SaveChanges();
            ListarBarrios();
        }

        public void QuitarSubZonaEntreCalles()
        {
            //Zona zona = context.Zona.Where(o => o.Id == IdZona).FirstOrDefault();
            //SubZonaEntreCalles subZonaentreCalles = zona.SubZonaEntreCalles.Where(o => o.Id == (Int32)lstZubSel.SelectedValue).FirstOrDefault();
            //zona.SubZonaEntreCalles.Remove(subZonaentreCalles);
            //context.SaveChanges();
            ListarSubZonaEntreCalle();
        }

        public System.Drawing.Image ResizeImageFromFile(String OriginalFile, int NewWidth, int MaxHeight, bool OnlyResizeIfWider)
        {
            System.Drawing.Image FullsizeImage = System.Drawing.Image.FromFile(OriginalFile);

            // Prevent using images internal thumbnail
            FullsizeImage.RotateFlip(System.Drawing.RotateFlipType.Rotate180FlipNone);
            FullsizeImage.RotateFlip(System.Drawing.RotateFlipType.Rotate180FlipNone);

            if (OnlyResizeIfWider)
            {
                if (FullsizeImage.Width <= NewWidth)
                {
                    NewWidth = FullsizeImage.Width;
                }
            }

            int NewHeight = FullsizeImage.Height * NewWidth / FullsizeImage.Width;
            if (NewHeight > MaxHeight)
            {
                // Resize with height instead
                NewWidth = FullsizeImage.Width * MaxHeight / FullsizeImage.Height;
                NewHeight = MaxHeight;
            }

            System.Drawing.Image NewImage = FullsizeImage.GetThumbnailImage(NewWidth, NewHeight, null, IntPtr.Zero);

            // Clear handle to original file so that we can overwrite it if necessary
            FullsizeImage.Dispose();

            return NewImage;
        }

        public static void SaveQualifiedImage(string path, System.Drawing.Image img, int quality, string mimeType)
        {
            if (quality < 0 || quality > 100)
                throw new ArgumentOutOfRangeException("quality must be between 0 and 100.");


            // Encoder parameter for image quality
            EncoderParameter qualityParam =
                new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
            // Jpeg image codec
            ImageCodecInfo jpegCodec = GetEncoderInfo(mimeType);

            EncoderParameters encoderParams = new EncoderParameters(1);
            encoderParams.Param[0] = qualityParam;

            img.Save(path, jpegCodec, encoderParams);
        }

        private static ImageCodecInfo GetEncoderInfo(string mimeType)
        {
            // Get image codecs for all image formats
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageEncoders();

            // Find the correct image codec
            for (int i = 0; i < codecs.Length; i++)
                if (codecs[i].MimeType == mimeType)
                    return codecs[i];
            return null;
        }

        private void RedimencionaryGuardar(string pathImagen)
        {
            System.Drawing.Image resizedImage = ResizeImageFromFile(pathImagen, 467, 348, false);
            SaveQualifiedImage(Path.GetFullPath(pathServer + "/Images/Zonas/Zona_" + IdZona + ".jpg"), resizedImage, 100, "image/jpeg");
        }

        private void btnBuscarMapas_Click(object sender, EventArgs e)
        {
            //VenetoDigital.UI.Maps.MainWindow map = new Maps.MainWindow();
            // map.ShowDialog();
        }

        private void btnAgregarFoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog fDialog = new OpenFileDialog();
            fDialog.Title = "Abrir Archivo de Imagen";
            //To apply filter, which only allows the files with the name or extension specified to be selected. in this example i m only using jpeg and GIF files
            fDialog.Filter = "JPG Files|*.jpg";
            fDialog.CheckFileExists = true;
            fDialog.CheckPathExists = true;
            //To set the Initial Directory property ,means which directory to show when the open file dialog windows opens
            //fDialog.InitialDirectory = @"C:\";
            //if the user has clicked the OK button after choosing a file,To display a MessageBox with the path of the file:
            if (fDialog.ShowDialog() == DialogResult.OK)
            {
                RedimencionaryGuardar(fDialog.FileName);
                pictureBoxImagen.ImageLocation = Path.GetFullPath(pathServer + "/Images/Zonas/Zona_" + IdZona + ".jpg");
            }
        }

        private void btnQuitarZub_Click(object sender, EventArgs e)
        {
            if (lstZubSel.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un Item");
            }
            else
            {
                QuitarSubZonaEntreCalles();
            }
        }

        private void btnAgregarSub_Click(object sender, EventArgs e)
        {
            if (lstZubNoSel.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un Item");
            }
            else
            {
            //    context = new entidadesVenetoDigital(Conexion.GetConexion());
            //    Zona zona = context.Zona.Include("Barrio").Where(o => o.Id == IdZona).FirstOrDefault();
            //    SubZonaEntreCalles subzona = context.SubZonaEntreCalles.Where(o => o.Id == (Int32)lstZubNoSel.SelectedValue).FirstOrDefault();
            //    zona.SubZonaEntreCalles.Add(subzona);
            //    context.SaveChanges();
                ListarSubZonaEntreCalle();
            }

        }

        private void btnDesasignarSub_Click(object sender, EventArgs e)
        {
            if (lstZubSel.Items.Count == 0)
            {
                MessageBox.Show("El listado esta vacio", "Veneto Pronto");
            }
            else
            {
                //Zona zona = context.Zona.Where(o => o.Id == IdZona).FirstOrDefault();
                //zona.SubZonaEntreCalles.Clear();
                //context.SaveChanges();
                ListarSubZonaEntreCalle();
            }
        }

        public void AutoComplete(ComboBox cb, System.Windows.Forms.KeyPressEventArgs e)
        {
            string strFindStr = "";

            if (e.KeyChar == (char)8)
            {
                if (cb.SelectionStart <= 1)
                {
                    cb.Text = "";
                    return;
                }

                if (cb.SelectionLength == 0)
                    strFindStr = cb.Text.Substring(0, cb.Text.Length - 1);
                else
                    strFindStr = cb.Text.Substring(0, cb.SelectionStart - 1);
            }
            else
            {
                if (cb.SelectionLength == 0)
                    strFindStr = cb.Text + e.KeyChar;
                else
                    strFindStr = cb.Text.Substring(0, cb.SelectionStart) + e.KeyChar;
            }

            int intIdx = -1;

            // Search the string in the ComboBox list.

            intIdx = cb.FindString(strFindStr);

            if (intIdx != -1)
            {
                cb.SelectedText = "";
                cb.SelectedIndex = intIdx;
                cb.SelectionStart = strFindStr.Length;
                cb.SelectionLength = cb.Text.Length;
                e.Handled = true;
            }

        }

        private void cmbProvincia_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.AutoComplete(this.cmbProvincia, e);
        }

        private void cmbLocalidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.AutoComplete(this.cmbLocalidad, e);

        }

        private void pictureBoxImagen_DoubleClick(object sender, EventArgs e)
        {
            frmImagenesFullScrean fullScrean = new frmImagenesFullScrean(Path.GetFullPath(pathServer + "Images/Zonas/Zona_" + IdZona + ".jpg"));
            fullScrean.ShowDialog();
        }

        private void DetalleZonas_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    break;
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            //TODO: GUARDAR
        }


    }

}
