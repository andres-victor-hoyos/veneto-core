using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using VenetoDigital.EF;
using System.IO;
using System.Drawing.Imaging;
using System.Linq;
using VenetoDigital.Busines;

namespace VenetoDigital.UI
{
    public partial class ABMSubZonasEntreCalles : ABMBase
    {
        private enum SubEstado { Agregar, Editar, Eliminar }
        private SubEstado subEstado;

        string pathCompleto;
        string ZonaID;
        string PathServer;
        List<SegmentoCalles> lstSegmentosNoSel = new List<SegmentoCalles>();
        List<SegmentoCalles> lstSegmentosSel = new List<SegmentoCalles>();
        List<SegmentoCalles> listSegmentoCalles = new List<SegmentoCalles>();
        ProvinciaBiz provinciaBiz;
        ConfiguracionBiz configBiz;
        SubZonaEntreCallesBiz subZonaBiz;
        SegmentoCalleBiz segmentoCalleBiz;
        LocalidadBiz localidadBiz;

        public ABMSubZonasEntreCalles()
        {
            InitializeComponent();
            cmbFiltroProvincia.Enabled = true;
            cmbFiltroLocalidad.Enabled = true;
            this.KeyDown += new KeyEventHandler(ABMSubZonaEntreCalles_KeyDown);
            provinciaBiz = new ProvinciaBiz();
            configBiz = new ConfiguracionBiz();
            subZonaBiz = new SubZonaEntreCallesBiz();
            segmentoCalleBiz = new SegmentoCalleBiz();
            localidadBiz = new LocalidadBiz();
            dtgListado.AutoGenerateColumns = false;
        }

        private void Accion_Editar()
        {
            if (dtgListado.Rows.Count == 0)
            {
                MessageBox.Show("No existen filas para eliminar");
            }
            else
            {
                subEstado = SubEstado.Editar;
                String mskTexto = dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString();
                cmbZonas.Text = dtgListado.SelectedRows[0].Cells["Zona"].Value.ToString();
                txtNombre.Text = mskTexto.Trim();
                EstablecerEstado(Estado.Edicion);
                txtNombre.Focus();
                gpbFiltro.Enabled = false;
            }
        }

        private void Accion_Eliminar()
        {

            if (MessageBox.Show("Esta seguro que desea eliminar la SubZona entre Calles " + dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString().Trim() + " ", "Atencion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {                
                int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                subZonaBiz.Delete(ID);              
            }

            ListarAllZonas();
            txtTextoBusqueda.Focus();
        }

        private void RellenarComboBoxProv()
        {
            cmbFiltroProvincia.DataSource = provinciaBiz.GetAllProvincia();
            int idProvincia = Convert.ToInt32(configBiz.GetByNombre("Provincia"));
            cmbFiltroProvincia.SelectedValue = idProvincia;
        }

        private void RellenarComboBoxLoc(string loc)
        {
            CargarComboboxLocalidades();
            cmbFiltroLocalidad.SelectedValue = Convert.ToInt32(loc);
        }

        private void CargarComboboxLocalidades()
        {            
            Int32 idProvincia = Convert.ToInt32(cmbFiltroProvincia.SelectedValue);
            cmbFiltroLocalidad.DataSource = localidadBiz.GetByProvincia(idProvincia);
        }

        private void cmbFiltroProvincia_SelectionChangeCommitted(object sender, EventArgs e)
        {
            RellenarComboBoxLoc(cmbFiltroProvincia.SelectedValue.ToString());
        }

        private void cmbFiltroLocalidad_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ListarAllZonas();

        }

        private void Accion_Agregar()
        {
            subEstado = SubEstado.Agregar;
            base.EstablecerEstado(Estado.Edicion);
            this.txtNombre.Focus();
            ptbImagen.Image = ptbImagen.ErrorImage;

            RellenarListBoxes(true);


            gpbMapa.Enabled = false;
            gpbUpload.Enabled = false;
            gpbFiltro.Enabled = false;
        }

        private void Accion_Aceptar()
        {
            bool existe = false;
            switch (subEstado)
            {
                case SubEstado.Agregar:
                    {
                        existe = subZonaBiz.Existe(txtNombre.Text.Trim());
                        if (existe)
                        {
                            MessageBox.Show("No se puede agregar. Ya existe una SubZona con dicho nombre.");
                            txtNombre.Text = "";
                        }
                        else
                        {
                            //var context = new entidadesVenetoDigital(Conexion.GetConexion());
                            //SubZonaEntreCalles newentidad = new SubZonaEntreCalles();
                            //newentidad.Nombre = txtNombre.Text;

                            //newentidad.Zona = context.Zona.Where(f => f.Id == (int)(cmbZonas.SelectedValue)).FirstOrDefault();
                            //newentidad.Localidad = context.Localidad.Where(f => f.Id == (int)(cmbFiltroLocalidad.SelectedValue) && f.FechaBaja == null).FirstOrDefault();

                            //foreach (SegmentoCalles seg in lstSegmentosSel)
                            //{
                            //    newentidad.SegmentoCalles.Add(seg);
                            //}

                            subZonaBiz.Add(txtNombre.Text, (int)(cmbZonas.SelectedValue), (int)(cmbFiltroLocalidad.SelectedValue), lstSegmentosSel);
                            //context.SubZonaEntreCalles.AddObject(newentidad);
                            //context.SaveChanges();
                            //context.Dispose();
                            txtNombre.Text = "";
                            ListarAllZonas();
                        }
                        break;
                    }
                case SubEstado.Editar:
                    {
                        existe = subZonaBiz.Existe(txtNombre.Text.Trim());

                        if (existe)
                        {
                            MessageBox.Show("No se puede modificar. Ya existe una familia con dicho nombre.");
                            txtNombre.Text = "";
                        }
                        else
                        {
                            //var context = new entidadesVenetoDigital(Conexion.GetConexion());
                            int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                            //SubZonaEntreCalles entidadSeleccionada = context.SubZonaEntreCalles.Where(s => s.Id == ID).FirstOrDefault();
                            // entidadSeleccionada.Nombre = txtNombre.Text;

                            //foreach (SegmentoCalles seg in lstSegmentosSel)
                            //{
                            //    entidadSeleccionada.SegmentoCalles.Add(seg);
                            //}

                            subZonaBiz.Edit(ID, txtNombre.Text, (int)(cmbZonas.SelectedValue), (int)(cmbFiltroLocalidad.SelectedValue), lstSegmentosSel);
                            txtNombre.Text = "";
                            ListarAllZonas();
                        }
                        break;
                    }
            }
            EstablecerEstado(Estado.Informacion);
        }

        private void CambiarIdSegmentoCalles()
        {
            foreach (DataRowView item in lstSegSel.Items)
            {
                //SegmentoCalles segmentoSeleccionado = LogicHelper.GetEntidad_X_Id<SegmentoCalles>(1);
                //segmentoSeleccionado.SubZonaEntreCalles = LogicHelper.GetEntidad_X_Id<SubZonaEntreCalles>(Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value.ToString()));
                // LogicHelper.UpdateEntidad<SegmentoCalles>(segmentoSeleccionado);
            }

        }

        private void Accion_Cancelar()
        {
            txtNombre.Text = "";
            EstablecerEstado(Estado.Informacion);
            txtTextoBusqueda.Focus();
            mostrarImagen();
            gpbFiltro.Enabled = true;
            gpbMapa.Enabled = false;

            gpbUpload.Enabled = false;
            RellenarListBoxes(false);
        }

        private void Accion_Buscar()
        {
            string textoBusqueda = txtTextoBusqueda.Text;

            if (textoBusqueda != "")
            {

                Int32 localidad;
                if (Int32.TryParse(cmbFiltroLocalidad.SelectedValue.ToString(), out localidad))
                {
                    var listadoCompleto = from r in subZonaBiz.GetByLocalidadAndNombre(localidad, textoBusqueda)
                                          select new
                                          {
                                              Id = r.Id,
                                              Nombre = r.Nombre
                                          };
                    dtgListado.DataSource = listadoCompleto.ToList();
                }
            }
            else

                txtTextoBusqueda.Focus();
        }

        private void txtTextoBusqueda_DoOnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { Accion_Buscar(); }

        }

        private void msktxtNombre_DoOnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { Accion_Aceptar(); }
        }

        private void Accion_Imprimir()
        {
            Cursor.Current = Cursors.WaitCursor;
            DataTable tablaImpresion = new DataTable();
            tablaImpresion.Columns.Add(new DataColumn("Id", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Nombre", Type.GetType("System.String")));


            foreach (DataGridViewRow rw in dtgListado.Rows)
            {
                DataRow dr = tablaImpresion.NewRow();
                dr["Id"] = 1;
                dr["Nombre"] = rw.Cells["Nombre"].ToString();
                tablaImpresion.Rows.Add(dr);
            }
            //SimpleReportViewer viewer = new SimpleReportViewer();
            //viewer.dataSource = tablaImpresion;
            //VenetoDigital.UI.Reportes.RptSubZonaEntreCalles rpt = new Reportes.RptSubZonaEntreCalles();
            //viewer.ShowReport(rpt);
            Cursor.Current = Cursors.Default;
        }

        private void ABMSubZonaEntreCalles_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F2:
                    Accion_Agregar();
                    break;
                case Keys.F4:
                    Accion_Editar();
                    break;
                case Keys.F6:
                    Accion_Eliminar();
                    break;
                case Keys.Escape:
                    Accion_Cancelar();
                    break;
            }
        }

        private void ListarAllZonas()
        {
            Int32 localidad;

            if (cmbFiltroLocalidad.SelectedValue == null)
            {
                localidad = Convert.ToInt32(configBiz.GetByNombre("Localidad"));
                var listadoCompleto = from r in subZonaBiz.GetByLocalidad(localidad)
                                      select new
                                      {
                                          Id = r.Id,
                                          Nombre = r.Nombre
                                      };
                dtgListado.DataSource = listadoCompleto.ToList();
            }
            
            else 
            {
                localidad = Int32.Parse(cmbFiltroLocalidad.SelectedValue.ToString());

                var listadoCompleto = from r in subZonaBiz.GetByLocalidad(localidad)
                                      select new
                                      {
                                          Id = r.Id,
                                          Nombre = r.Nombre
                                      };
                dtgListado.DataSource = listadoCompleto.ToList();
            }
        }

        public void mostrarImagen()
        {
            try
            {
                ptbImagen.ImageLocation = Path.GetFullPath(PathServer + "Images/SubZonasEC/SubZonasEC_" + dtgListado.SelectedRows[0].Cells["Id"].Value.ToString() + ".jpg");
            }
            catch { }
        }

        private void btnAgregarSub_Click(object sender, EventArgs e)
        {
            if (lstSegNoSel.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un Item");
            }
            else
            {
                //agrego
                SegmentoCalles newsegmento = lstSegmentosNoSel.Find(o => o.Id == Convert.ToInt32(lstSegNoSel.SelectedValue));
                lstSegmentosSel.Add(newsegmento);
                //quito
                lstSegmentosNoSel.Remove(newsegmento);
            }
            lstSegSel.DataSource = null;
            lstSegNoSel.DataSource = null;
            lstSegNoSel.DataSource = lstSegmentosNoSel;
            lstSegSel.DataSource = lstSegmentosSel;
        }

        private void btnQuitarZub_Click(object sender, EventArgs e)
        {
            if (lstSegSel.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un Item");
            }
            else
            {
                //agrego
                SegmentoCalles newsegmento = lstSegmentosSel.Find(o => o.Id == Convert.ToInt32(lstSegSel.SelectedValue));
                lstSegmentosNoSel.Add(newsegmento);
                //quito
                lstSegmentosSel.Remove(newsegmento);
            }
            lstSegSel.DataSource = null;
            lstSegNoSel.DataSource = null;
            lstSegNoSel.DataSource = lstSegmentosNoSel;
            lstSegSel.DataSource = lstSegmentosSel;
        }

        protected override void botonBarraAgregar_Click(object sender, EventArgs e) { Accion_Agregar(); }

        protected override void botonBarraEditar_Click(object sender, EventArgs e) { Accion_Editar(); }

        protected override void botonBarraEliminar_Click(object sender, EventArgs e) { Accion_Eliminar(); }

        protected override void botonBarraBuscar_Click(object sender, EventArgs e) { Accion_Buscar(); }

        protected override void botonBarraImprimir_Click(object sender, EventArgs e) { Accion_Imprimir(); }

        protected override void botonBarraAceptar_Click(object sender, EventArgs e) { Accion_Aceptar(); }

        protected override void botonBarraCancelar_Click(object sender, EventArgs e) { Accion_Cancelar(); }

        protected override void txtTextoBusqueda_KeyDown(object sender, KeyEventArgs e) { txtTextoBusqueda_DoOnKeyDown(e); }

        private void msktxtNombre_KeyDown(object sender, KeyEventArgs e) { msktxtNombre_DoOnKeyDown(e); }

        private void btnMapas_Click(object sender, EventArgs e)
        {
            Maps.frmBingMap map = new Maps.frmBingMap(string.Empty);
            map.Show();
        }

        private void btnCargar_Click(object sender, EventArgs e)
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
                ZonaID = dtgListado.SelectedRows[0].Cells["Id"].Value.ToString();
                pathCompleto = fDialog.FileName;
                ptbImagen.ImageLocation = fDialog.FileName;//Path.GetFullPath(Seteos.Default.ServerIp + "Images/SubZonasEC/SubZonasEC_" + dtgListado.SelectedRows[0].Cells["Id"].Value.ToString() + ".jpg");
            }
        }

        private void RedimencionaryGuardar(string pathImagen)
        {
            System.Drawing.Image resizedImage = ResizeImageFromFile(pathImagen, 467, 348, false);
            SaveQualifiedImage(Path.GetFullPath(PathServer + "Images/SubZonasEC/SubZonasEC_" + ZonaID + ".jpg"), resizedImage, 100, "image/jpeg");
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

        private void ABMSubZonasEntreCalles_Load(object sender, EventArgs e)
        {

            int idLocalidad = Convert.ToInt32(configBiz.GetByNombre("Localidad"));
            listSegmentoCalles = segmentoCalleBiz.GetAllByLocalidad(idLocalidad);
            ListarAllZonas();
            RellenarComboBoxProv();
            RellenarComboBoxLoc(idLocalidad.ToString());
            PathServer = configBiz.GetByNombre("ServerIp");

            try
            {

                ptbImagen.ImageLocation = Path.GetFullPath(PathServer + "Images/SubZonasEC/SubZonasEC_" + dtgListado.SelectedRows[0].Cells["Id"].Value.ToString() + ".jpg");

            }
            catch { }

        }

        private void RellenarListBoxes(bool isNewSubZona)
        {

            if (dtgListado.SelectedRows.Count != 0 && !isNewSubZona)
            {
                lstSegmentosNoSel.Clear(); lstSegmentosSel.Clear();

                foreach (SegmentoCalles sc in listSegmentoCalles)
                {
                    if (sc.SubZonaEntreCalles.Id == Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value.ToString()))
                    {
                        lstSegmentosSel.Add(sc);
                    }
                    else
                    {
                        lstSegmentosNoSel.Add(sc);
                    }
                }
                lstSegNoSel.DataSource = null; lstSegSel.DataSource = null;
                lstSegNoSel.DataSource = lstSegmentosNoSel;
                lstSegSel.DataSource = lstSegmentosSel;
            }
            else
            {
                lstSegNoSel.DataSource = listSegmentoCalles;
                lstSegmentosSel.Clear();
                lstSegSel.DataSource = lstSegmentosSel;
            }
        }

        private void dtgListado_SelectionChanged(object sender, EventArgs e)
        {
            mostrarImagen();
            RellenarListBoxes(false);

        }

        private void cmbFiltroProvincia_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    if (cmbFiltroProvincia.SelectedValue != null)
                    {
                        RellenarComboBoxLoc(cmbFiltroProvincia.SelectedValue.ToString());
                        cmbFiltroLocalidad.Focus();
                    }
                    else
                    {
                        MessageBox.Show("No Selecciono Provincia");
                    }
                    break;
            }

        }

        private void cmbFiltroLocalidad_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    if (cmbFiltroLocalidad.SelectedValue != null)
                    {
                        ListarAllZonas();
                    }
                    else
                    {
                        MessageBox.Show("No Selecciono Localidad");
                    }

                    break;
            }
        }
    }
}

