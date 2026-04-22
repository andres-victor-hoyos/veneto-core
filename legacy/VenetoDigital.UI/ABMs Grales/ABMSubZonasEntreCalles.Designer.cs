namespace VenetoDigital.UI
{
    partial class ABMSubZonasEntreCalles
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ABMSubZonasEntreCalles));
            this.dtgListado = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.gpbFiltro = new System.Windows.Forms.GroupBox();
            this.cmbFiltroLocalidad = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbFiltroProvincia = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panelImagen = new System.Windows.Forms.Panel();
            this.ptbImagen = new System.Windows.Forms.PictureBox();
            this.gpbListadosSegmentos = new System.Windows.Forms.GroupBox();
            this.btnQuitarZub = new System.Windows.Forms.Button();
            this.btnAgregarSub = new System.Windows.Forms.Button();
            this.lstSegSel = new System.Windows.Forms.ListBox();
            this.lstSegNoSel = new System.Windows.Forms.ListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbZonas = new System.Windows.Forms.ComboBox();
            this.gpbUpload = new System.Windows.Forms.GroupBox();
            this.btnCargar = new System.Windows.Forms.Button();
            this.gpbMapa = new System.Windows.Forms.GroupBox();
            this.btnMapas = new System.Windows.Forms.Button();
            this.txtNombre = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Zona = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelInformacion.SuspendLayout();
            this.panelEdicion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).BeginInit();
            this.gpbFiltro.SuspendLayout();
            this.panelImagen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbImagen)).BeginInit();
            this.gpbListadosSegmentos.SuspendLayout();
            this.gpbUpload.SuspendLayout();
            this.gpbMapa.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelInformacion
            // 
            this.panelInformacion.AutoSize = true;
            this.panelInformacion.Controls.Add(this.dtgListado);
            this.panelInformacion.Location = new System.Drawing.Point(3, 262);
            this.panelInformacion.Size = new System.Drawing.Size(544, 348);
            // 
            // panelEdicion
            // 
            this.panelEdicion.Controls.Add(this.txtNombre);
            this.panelEdicion.Controls.Add(this.gpbMapa);
            this.panelEdicion.Controls.Add(this.gpbUpload);
            this.panelEdicion.Controls.Add(this.label6);
            this.panelEdicion.Controls.Add(this.cmbZonas);
            this.panelEdicion.Controls.Add(this.label1);
            this.panelEdicion.Controls.Add(this.gpbListadosSegmentos);
            this.panelEdicion.Location = new System.Drawing.Point(0, 89);
            this.panelEdicion.Size = new System.Drawing.Size(1020, 168);
            // 
            // dtgListado
            // 
            this.dtgListado.AllowUserToAddRows = false;
            this.dtgListado.AllowUserToDeleteRows = false;
            this.dtgListado.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dtgListado.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgListado.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgListado.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.Nombre,
            this.Zona});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgListado.DefaultCellStyle = dataGridViewCellStyle2;
            this.dtgListado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgListado.Location = new System.Drawing.Point(0, 0);
            this.dtgListado.MultiSelect = false;
            this.dtgListado.Name = "dtgListado";
            this.dtgListado.ReadOnly = true;
            this.dtgListado.RowHeadersVisible = false;
            this.dtgListado.RowTemplate.Height = 20;
            this.dtgListado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgListado.Size = new System.Drawing.Size(544, 348);
            this.dtgListado.TabIndex = 0;
            this.dtgListado.SelectionChanged += new System.EventHandler(this.dtgListado_SelectionChanged);
            // 
            // gpbFiltro
            // 
            this.gpbFiltro.Controls.Add(this.cmbFiltroLocalidad);
            this.gpbFiltro.Controls.Add(this.label5);
            this.gpbFiltro.Controls.Add(this.cmbFiltroProvincia);
            this.gpbFiltro.Controls.Add(this.label4);
            this.gpbFiltro.Location = new System.Drawing.Point(3, 28);
            this.gpbFiltro.Name = "gpbFiltro";
            this.gpbFiltro.Size = new System.Drawing.Size(512, 55);
            this.gpbFiltro.TabIndex = 6;
            this.gpbFiltro.TabStop = false;
            this.gpbFiltro.Text = "Filtros";
            // 
            // cmbFiltroLocalidad
            // 
            this.cmbFiltroLocalidad.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cmbFiltroLocalidad.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFiltroLocalidad.DisplayMember = "Nombre";
            this.cmbFiltroLocalidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroLocalidad.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbFiltroLocalidad.FormattingEnabled = true;
            this.cmbFiltroLocalidad.Location = new System.Drawing.Point(309, 24);
            this.cmbFiltroLocalidad.Name = "cmbFiltroLocalidad";
            this.cmbFiltroLocalidad.Size = new System.Drawing.Size(157, 21);
            this.cmbFiltroLocalidad.TabIndex = 9;
            this.cmbFiltroLocalidad.ValueMember = "Id";
            this.cmbFiltroLocalidad.SelectionChangeCommitted += new System.EventHandler(this.cmbFiltroLocalidad_SelectionChangeCommitted);
            this.cmbFiltroLocalidad.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbFiltroLocalidad_KeyDown);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(249, 27);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Localidad:";
            // 
            // cmbFiltroProvincia
            // 
            this.cmbFiltroProvincia.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cmbFiltroProvincia.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFiltroProvincia.DisplayMember = "Nombre";
            this.cmbFiltroProvincia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroProvincia.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbFiltroProvincia.FormattingEnabled = true;
            this.cmbFiltroProvincia.Location = new System.Drawing.Point(69, 24);
            this.cmbFiltroProvincia.Name = "cmbFiltroProvincia";
            this.cmbFiltroProvincia.Size = new System.Drawing.Size(157, 21);
            this.cmbFiltroProvincia.TabIndex = 7;
            this.cmbFiltroProvincia.ValueMember = "Id";
            this.cmbFiltroProvincia.SelectionChangeCommitted += new System.EventHandler(this.cmbFiltroProvincia_SelectionChangeCommitted);
            this.cmbFiltroProvincia.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbFiltroProvincia_KeyDown);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 27);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Provincia:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Nombre:";
            // 
            // panelImagen
            // 
            this.panelImagen.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelImagen.AutoSize = true;
            this.panelImagen.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.panelImagen.Controls.Add(this.ptbImagen);
            this.panelImagen.Location = new System.Drawing.Point(550, 260);
            this.panelImagen.Name = "panelImagen";
            this.panelImagen.Size = new System.Drawing.Size(473, 354);
            this.panelImagen.TabIndex = 11;
            // 
            // ptbImagen
            // 
            this.ptbImagen.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.ptbImagen.BackColor = System.Drawing.SystemColors.Control;
            this.ptbImagen.ErrorImage = global::VenetoDigital.UI.Properties.Resources.SinImagen;
            this.ptbImagen.Image = global::VenetoDigital.UI.Properties.Resources.SinImagen;
            this.ptbImagen.InitialImage = global::VenetoDigital.UI.Properties.Resources.Cargando;
            this.ptbImagen.Location = new System.Drawing.Point(0, 0);
            this.ptbImagen.Name = "ptbImagen";
            this.ptbImagen.Size = new System.Drawing.Size(470, 351);
            this.ptbImagen.TabIndex = 9;
            this.ptbImagen.TabStop = false;
            // 
            // gpbListadosSegmentos
            // 
            this.gpbListadosSegmentos.Controls.Add(this.btnQuitarZub);
            this.gpbListadosSegmentos.Controls.Add(this.btnAgregarSub);
            this.gpbListadosSegmentos.Controls.Add(this.lstSegSel);
            this.gpbListadosSegmentos.Controls.Add(this.lstSegNoSel);
            this.gpbListadosSegmentos.Controls.Add(this.label3);
            this.gpbListadosSegmentos.Controls.Add(this.label2);
            this.gpbListadosSegmentos.Location = new System.Drawing.Point(284, 8);
            this.gpbListadosSegmentos.Name = "gpbListadosSegmentos";
            this.gpbListadosSegmentos.Size = new System.Drawing.Size(522, 159);
            this.gpbListadosSegmentos.TabIndex = 21;
            this.gpbListadosSegmentos.TabStop = false;
            this.gpbListadosSegmentos.Text = "Segmentos de Calle";
            // 
            // btnQuitarZub
            // 
            this.btnQuitarZub.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnQuitarZub.Location = new System.Drawing.Point(245, 54);
            this.btnQuitarZub.Name = "btnQuitarZub";
            this.btnQuitarZub.Size = new System.Drawing.Size(32, 31);
            this.btnQuitarZub.TabIndex = 26;
            this.btnQuitarZub.Text = "<";
            this.btnQuitarZub.UseVisualStyleBackColor = true;
            this.btnQuitarZub.Click += new System.EventHandler(this.btnQuitarZub_Click);
            // 
            // btnAgregarSub
            // 
            this.btnAgregarSub.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAgregarSub.Location = new System.Drawing.Point(245, 104);
            this.btnAgregarSub.Name = "btnAgregarSub";
            this.btnAgregarSub.Size = new System.Drawing.Size(32, 31);
            this.btnAgregarSub.TabIndex = 25;
            this.btnAgregarSub.Text = ">";
            this.btnAgregarSub.UseVisualStyleBackColor = true;
            this.btnAgregarSub.Click += new System.EventHandler(this.btnAgregarSub_Click);
            // 
            // lstSegSel
            // 
            this.lstSegSel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lstSegSel.DisplayMember = "Nombre";
            this.lstSegSel.FormattingEnabled = true;
            this.lstSegSel.Location = new System.Drawing.Point(295, 31);
            this.lstSegSel.Name = "lstSegSel";
            this.lstSegSel.Size = new System.Drawing.Size(200, 121);
            this.lstSegSel.TabIndex = 24;
            this.lstSegSel.ValueMember = "Id";
            // 
            // lstSegNoSel
            // 
            this.lstSegNoSel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lstSegNoSel.DisplayMember = "Nombre";
            this.lstSegNoSel.FormattingEnabled = true;
            this.lstSegNoSel.Location = new System.Drawing.Point(30, 31);
            this.lstSegNoSel.Name = "lstSegNoSel";
            this.lstSegNoSel.Size = new System.Drawing.Size(200, 121);
            this.lstSegNoSel.TabIndex = 23;
            this.lstSegNoSel.ValueMember = "Id";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(27, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 13);
            this.label3.TabIndex = 22;
            this.label3.Text = "No Seleccionados:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(292, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 13);
            this.label2.TabIndex = 21;
            this.label2.Text = "Seleccionados:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 60);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(46, 13);
            this.label6.TabIndex = 23;
            this.label6.Text = "Zonas:";
            // 
            // cmbZonas
            // 
            this.cmbZonas.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cmbZonas.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbZonas.DisplayMember = "Nombre";
            this.cmbZonas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbZonas.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbZonas.FormattingEnabled = true;
            this.cmbZonas.Location = new System.Drawing.Point(72, 60);
            this.cmbZonas.Name = "cmbZonas";
            this.cmbZonas.Size = new System.Drawing.Size(195, 21);
            this.cmbZonas.TabIndex = 22;
            this.cmbZonas.ValueMember = "Id";
            // 
            // gpbUpload
            // 
            this.gpbUpload.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gpbUpload.Controls.Add(this.btnCargar);
            this.gpbUpload.Location = new System.Drawing.Point(812, 4);
            this.gpbUpload.Name = "gpbUpload";
            this.gpbUpload.Size = new System.Drawing.Size(150, 80);
            this.gpbUpload.TabIndex = 24;
            this.gpbUpload.TabStop = false;
            this.gpbUpload.Text = "Cargar Foto";
            // 
            // btnCargar
            // 
            this.btnCargar.Location = new System.Drawing.Point(6, 32);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(75, 23);
            this.btnCargar.TabIndex = 0;
            this.btnCargar.Text = "Cargar";
            this.btnCargar.UseVisualStyleBackColor = true;
            this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            // 
            // gpbMapa
            // 
            this.gpbMapa.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gpbMapa.Controls.Add(this.btnMapas);
            this.gpbMapa.Location = new System.Drawing.Point(812, 90);
            this.gpbMapa.Name = "gpbMapa";
            this.gpbMapa.Size = new System.Drawing.Size(148, 75);
            this.gpbMapa.TabIndex = 25;
            this.gpbMapa.TabStop = false;
            this.gpbMapa.Text = "Mapas";
            // 
            // btnMapas
            // 
            this.btnMapas.Location = new System.Drawing.Point(6, 28);
            this.btnMapas.Name = "btnMapas";
            this.btnMapas.Size = new System.Drawing.Size(75, 23);
            this.btnMapas.TabIndex = 0;
            this.btnMapas.Text = "Buscar";
            this.btnMapas.UseVisualStyleBackColor = true;
            this.btnMapas.Click += new System.EventHandler(this.btnMapas_Click);
            // 
            // txtNombre
            // 
            this.txtNombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNombre.Location = new System.Drawing.Point(72, 19);
            this.txtNombre.MaxLength = 25;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(195, 20);
            this.txtNombre.TabIndex = 26;
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "Id";
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            this.Id.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Id.Visible = false;
            // 
            // Nombre
            // 
            this.Nombre.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Nombre.DataPropertyName = "Nombre";
            this.Nombre.HeaderText = "Nombre";
            this.Nombre.Name = "Nombre";
            this.Nombre.ReadOnly = true;
            this.Nombre.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Nombre.Width = 50;
            // 
            // Zona
            // 
            this.Zona.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Zona.DataPropertyName = "Zona";
            this.Zona.HeaderText = "Zona";
            this.Zona.Name = "Zona";
            this.Zona.ReadOnly = true;
            this.Zona.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ABMSubZonasEntreCalles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1033, 637);
            this.Controls.Add(this.panelImagen);
            this.Controls.Add(this.gpbFiltro);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Location = new System.Drawing.Point(0, 0);
            this.Name = "ABMSubZonasEntreCalles";
            this.ShowIcon = true;
            this.Text = "Sub-Zonas entre Calles";
            this.Load += new System.EventHandler(this.ABMSubZonasEntreCalles_Load);
            this.Controls.SetChildIndex(this.gpbFiltro, 0);
            this.Controls.SetChildIndex(this.panelImagen, 0);
            this.Controls.SetChildIndex(this.panelInformacion, 0);
            this.Controls.SetChildIndex(this.panelEdicion, 0);
            this.panelInformacion.ResumeLayout(false);
            this.panelEdicion.ResumeLayout(false);
            this.panelEdicion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).EndInit();
            this.gpbFiltro.ResumeLayout(false);
            this.gpbFiltro.PerformLayout();
            this.panelImagen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ptbImagen)).EndInit();
            this.gpbListadosSegmentos.ResumeLayout(false);
            this.gpbListadosSegmentos.PerformLayout();
            this.gpbUpload.ResumeLayout(false);
            this.gpbMapa.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private VenetoDigital.UI.ControlesVD.GrillaStandard dtgListado;
        private System.Windows.Forms.GroupBox gpbFiltro;
        private System.Windows.Forms.ComboBox cmbFiltroLocalidad;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbFiltroProvincia;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelImagen;
        private System.Windows.Forms.PictureBox ptbImagen;
        private System.Windows.Forms.GroupBox gpbListadosSegmentos;
        private System.Windows.Forms.Button btnQuitarZub;
        private System.Windows.Forms.Button btnAgregarSub;
        private System.Windows.Forms.ListBox lstSegSel;
        private System.Windows.Forms.ListBox lstSegNoSel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbZonas;
        private System.Windows.Forms.GroupBox gpbUpload;
        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.GroupBox gpbMapa;
        private System.Windows.Forms.Button btnMapas;
        private VenetoDigital.UI.ControlesVD.TextBoxStandard txtNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Zona;
    }
}