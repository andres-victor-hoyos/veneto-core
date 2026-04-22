namespace VenetoDigital.UI
{
    partial class DetalleZonas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DetalleZonas));
            this.grpBarrios = new System.Windows.Forms.GroupBox();
            this.btnDesaBarrios = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.lstBarriosSel = new System.Windows.Forms.ListBox();
            this.lstBarriosNoSel = new System.Windows.Forms.ListBox();
            this.cmbProvincia = new System.Windows.Forms.ComboBox();
            this.grpSubzonaentrecalles = new System.Windows.Forms.GroupBox();
            this.btnDesasignarSub = new System.Windows.Forms.Button();
            this.btnQuitarZub = new System.Windows.Forms.Button();
            this.btnAgregarSub = new System.Windows.Forms.Button();
            this.lstZubSel = new System.Windows.Forms.ListBox();
            this.lstZubNoSel = new System.Windows.Forms.ListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbLocalidad = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.gprbSalir = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnAgregarFoto = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnBuscarMapas = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBoxImagen = new System.Windows.Forms.PictureBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.grpBarrios.SuspendLayout();
            this.grpSubzonaentrecalles.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxImagen)).BeginInit();
            this.SuspendLayout();
            // 
            // grpBarrios
            // 
            this.grpBarrios.Controls.Add(this.btnDesaBarrios);
            this.grpBarrios.Controls.Add(this.label4);
            this.grpBarrios.Controls.Add(this.label2);
            this.grpBarrios.Controls.Add(this.btnAgregar);
            this.grpBarrios.Controls.Add(this.btnQuitar);
            this.grpBarrios.Controls.Add(this.lstBarriosSel);
            this.grpBarrios.Controls.Add(this.lstBarriosNoSel);
            this.grpBarrios.Location = new System.Drawing.Point(12, 81);
            this.grpBarrios.Name = "grpBarrios";
            this.grpBarrios.Size = new System.Drawing.Size(514, 208);
            this.grpBarrios.TabIndex = 4;
            this.grpBarrios.TabStop = false;
            this.grpBarrios.Text = "Barrios";
            // 
            // btnDesaBarrios
            // 
            this.btnDesaBarrios.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDesaBarrios.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDesaBarrios.Location = new System.Drawing.Point(340, 179);
            this.btnDesaBarrios.Name = "btnDesaBarrios";
            this.btnDesaBarrios.Size = new System.Drawing.Size(126, 20);
            this.btnDesaBarrios.TabIndex = 12;
            this.btnDesaBarrios.Text = "Desasignar todos";
            this.btnDesaBarrios.UseVisualStyleBackColor = true;
            this.btnDesaBarrios.Click += new System.EventHandler(this.btnDesaBarrios_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(11, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "No Seleccionados:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(276, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Seleccionados:";
            // 
            // btnAgregar
            // 
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAgregar.Location = new System.Drawing.Point(231, 97);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(32, 31);
            this.btnAgregar.TabIndex = 3;
            this.btnAgregar.Text = ">";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnQuitar
            // 
            this.btnQuitar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnQuitar.Location = new System.Drawing.Point(231, 60);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(32, 31);
            this.btnQuitar.TabIndex = 2;
            this.btnQuitar.Text = "<";
            this.btnQuitar.UseVisualStyleBackColor = true;
            this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click);
            // 
            // lstBarriosSel
            // 
            this.lstBarriosSel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lstBarriosSel.DisplayMember = "Nombre";
            this.lstBarriosSel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstBarriosSel.FormattingEnabled = true;
            this.lstBarriosSel.ItemHeight = 15;
            this.lstBarriosSel.Location = new System.Drawing.Point(279, 34);
            this.lstBarriosSel.Name = "lstBarriosSel";
            this.lstBarriosSel.Size = new System.Drawing.Size(200, 139);
            this.lstBarriosSel.TabIndex = 1;
            this.lstBarriosSel.Tag = "";
            this.lstBarriosSel.ValueMember = "Id";
            // 
            // lstBarriosNoSel
            // 
            this.lstBarriosNoSel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lstBarriosNoSel.DisplayMember = "Nombre";
            this.lstBarriosNoSel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstBarriosNoSel.FormattingEnabled = true;
            this.lstBarriosNoSel.ItemHeight = 15;
            this.lstBarriosNoSel.Location = new System.Drawing.Point(13, 34);
            this.lstBarriosNoSel.Name = "lstBarriosNoSel";
            this.lstBarriosNoSel.Size = new System.Drawing.Size(200, 139);
            this.lstBarriosNoSel.TabIndex = 0;
            this.lstBarriosNoSel.ValueMember = "Id";
            // 
            // cmbProvincia
            // 
            this.cmbProvincia.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProvincia.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProvincia.DisplayMember = "Nombre";
            this.cmbProvincia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProvincia.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbProvincia.FormattingEnabled = true;
            this.cmbProvincia.Location = new System.Drawing.Point(70, 12);
            this.cmbProvincia.Name = "cmbProvincia";
            this.cmbProvincia.Size = new System.Drawing.Size(136, 21);
            this.cmbProvincia.TabIndex = 4;
            this.cmbProvincia.ValueMember = "Id";
            this.cmbProvincia.SelectionChangeCommitted += new System.EventHandler(this.cmbProvincia_SelectionChangeCommitted);
            // 
            // grpSubzonaentrecalles
            // 
            this.grpSubzonaentrecalles.Controls.Add(this.btnDesasignarSub);
            this.grpSubzonaentrecalles.Controls.Add(this.btnQuitarZub);
            this.grpSubzonaentrecalles.Controls.Add(this.btnAgregarSub);
            this.grpSubzonaentrecalles.Controls.Add(this.lstZubSel);
            this.grpSubzonaentrecalles.Controls.Add(this.lstZubNoSel);
            this.grpSubzonaentrecalles.Controls.Add(this.label3);
            this.grpSubzonaentrecalles.Controls.Add(this.label1);
            this.grpSubzonaentrecalles.Location = new System.Drawing.Point(12, 298);
            this.grpSubzonaentrecalles.Name = "grpSubzonaentrecalles";
            this.grpSubzonaentrecalles.Size = new System.Drawing.Size(514, 211);
            this.grpSubzonaentrecalles.TabIndex = 5;
            this.grpSubzonaentrecalles.TabStop = false;
            this.grpSubzonaentrecalles.Text = "Sub-Zona entre Calles";
            // 
            // btnDesasignarSub
            // 
            this.btnDesasignarSub.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDesasignarSub.Location = new System.Drawing.Point(340, 177);
            this.btnDesasignarSub.Name = "btnDesasignarSub";
            this.btnDesasignarSub.Size = new System.Drawing.Size(126, 20);
            this.btnDesasignarSub.TabIndex = 15;
            this.btnDesasignarSub.Text = "Desasignar todos";
            this.btnDesasignarSub.UseVisualStyleBackColor = true;
            this.btnDesasignarSub.Click += new System.EventHandler(this.btnDesasignarSub_Click);
            // 
            // btnQuitarZub
            // 
            this.btnQuitarZub.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnQuitarZub.Location = new System.Drawing.Point(229, 75);
            this.btnQuitarZub.Name = "btnQuitarZub";
            this.btnQuitarZub.Size = new System.Drawing.Size(32, 31);
            this.btnQuitarZub.TabIndex = 14;
            this.btnQuitarZub.Text = "<";
            this.btnQuitarZub.UseVisualStyleBackColor = true;
            this.btnQuitarZub.Click += new System.EventHandler(this.btnQuitarZub_Click);
            // 
            // btnAgregarSub
            // 
            this.btnAgregarSub.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAgregarSub.Location = new System.Drawing.Point(229, 111);
            this.btnAgregarSub.Name = "btnAgregarSub";
            this.btnAgregarSub.Size = new System.Drawing.Size(32, 31);
            this.btnAgregarSub.TabIndex = 13;
            this.btnAgregarSub.Text = ">";
            this.btnAgregarSub.UseVisualStyleBackColor = true;
            this.btnAgregarSub.Click += new System.EventHandler(this.btnAgregarSub_Click);
            // 
            // lstZubSel
            // 
            this.lstZubSel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lstZubSel.DisplayMember = "Nombre";
            this.lstZubSel.FormattingEnabled = true;
            this.lstZubSel.Location = new System.Drawing.Point(279, 38);
            this.lstZubSel.Name = "lstZubSel";
            this.lstZubSel.Size = new System.Drawing.Size(200, 134);
            this.lstZubSel.TabIndex = 12;
            this.lstZubSel.ValueMember = "Id";
            // 
            // lstZubNoSel
            // 
            this.lstZubNoSel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lstZubNoSel.DisplayMember = "Nombre";
            this.lstZubNoSel.FormattingEnabled = true;
            this.lstZubNoSel.Location = new System.Drawing.Point(14, 38);
            this.lstZubNoSel.Name = "lstZubNoSel";
            this.lstZubNoSel.Size = new System.Drawing.Size(200, 134);
            this.lstZubNoSel.TabIndex = 11;
            this.lstZubNoSel.ValueMember = "Id";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(11, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "No Seleccionados:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(276, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Seleccionados:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(222, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 13);
            this.label6.TabIndex = 8;
            this.label6.Text = "Localidades:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(7, 16);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Provincias:";
            // 
            // cmbLocalidad
            // 
            this.cmbLocalidad.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLocalidad.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLocalidad.DisplayMember = "Nombre";
            this.cmbLocalidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLocalidad.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbLocalidad.FormattingEnabled = true;
            this.cmbLocalidad.Location = new System.Drawing.Point(291, 12);
            this.cmbLocalidad.Name = "cmbLocalidad";
            this.cmbLocalidad.Size = new System.Drawing.Size(205, 21);
            this.cmbLocalidad.TabIndex = 5;
            this.cmbLocalidad.ValueMember = "Id";
            this.cmbLocalidad.SelectionChangeCommitted += new System.EventHandler(this.cmbLocalidad_SelectionChangeCommitted);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.gprbSalir);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.groupBox4);
            this.groupBox2.Controls.Add(this.groupBox3);
            this.groupBox2.Controls.Add(this.panel1);
            this.groupBox2.Location = new System.Drawing.Point(532, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(466, 497);
            this.groupBox2.TabIndex = 13;
            this.groupBox2.TabStop = false;
            this.groupBox2.Tag = "+";
            // 
            // gprbSalir
            // 
            this.gprbSalir.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gprbSalir.Location = new System.Drawing.Point(12, 446);
            this.gprbSalir.Name = "gprbSalir";
            this.gprbSalir.Size = new System.Drawing.Size(427, 44);
            this.gprbSalir.TabIndex = 22;
            this.gprbSalir.TabStop = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.DimGray;
            this.label7.Location = new System.Drawing.Point(9, 74);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(236, 15);
            this.label7.TabIndex = 21;
            this.label7.Text = "Doble Click Para Pantalla Completa";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btnAgregarFoto);
            this.groupBox4.Location = new System.Drawing.Point(6, 13);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(103, 55);
            this.groupBox4.TabIndex = 20;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Cargar Foto";
            // 
            // btnAgregarFoto
            // 
            this.btnAgregarFoto.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAgregarFoto.Location = new System.Drawing.Point(6, 19);
            this.btnAgregarFoto.Name = "btnAgregarFoto";
            this.btnAgregarFoto.Size = new System.Drawing.Size(64, 28);
            this.btnAgregarFoto.TabIndex = 14;
            this.btnAgregarFoto.Text = "Cargar";
            this.btnAgregarFoto.UseVisualStyleBackColor = true;
            this.btnAgregarFoto.Click += new System.EventHandler(this.btnAgregarFoto_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnBuscarMapas);
            this.groupBox3.Location = new System.Drawing.Point(115, 13);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(341, 55);
            this.groupBox3.TabIndex = 19;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Mapas";
            // 
            // btnBuscarMapas
            // 
            this.btnBuscarMapas.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnBuscarMapas.Location = new System.Drawing.Point(6, 19);
            this.btnBuscarMapas.Name = "btnBuscarMapas";
            this.btnBuscarMapas.Size = new System.Drawing.Size(134, 28);
            this.btnBuscarMapas.TabIndex = 14;
            this.btnBuscarMapas.Text = "Buscar Mapas";
            this.btnBuscarMapas.UseVisualStyleBackColor = true;
            this.btnBuscarMapas.Click += new System.EventHandler(this.btnBuscarMapas_Click);
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.pictureBoxImagen);
            this.panel1.Location = new System.Drawing.Point(9, 92);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(447, 348);
            this.panel1.TabIndex = 17;
            // 
            // pictureBoxImagen
            // 
            this.pictureBoxImagen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBoxImagen.ErrorImage = global::VenetoDigital.UI.Properties.Resources.SinImagen;
            this.pictureBoxImagen.InitialImage = global::VenetoDigital.UI.Properties.Resources.Cargando;
            this.pictureBoxImagen.Location = new System.Drawing.Point(0, 0);
            this.pictureBoxImagen.Name = "pictureBoxImagen";
            this.pictureBoxImagen.Size = new System.Drawing.Size(447, 348);
            this.pictureBoxImagen.TabIndex = 0;
            this.pictureBoxImagen.TabStop = false;
            // 
            // txtNombre
            // 
            this.txtNombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNombre.Location = new System.Drawing.Point(70, 43);
            this.txtNombre.MaxLength = 100;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(426, 20);
            this.txtNombre.TabIndex = 14;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(19, 47);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(47, 13);
            this.label8.TabIndex = 15;
            this.label8.Text = "Nombre:";
            // 
            // btnGuardar
            // 
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnGuardar.Location = new System.Drawing.Point(883, 515);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(115, 21);
            this.btnGuardar.TabIndex = 16;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSalir.Location = new System.Drawing.Point(794, 515);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(83, 21);
            this.btnSalir.TabIndex = 17;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // DetalleZonas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1010, 539);
            this.ControlBox = false;
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmbLocalidad);
            this.Controls.Add(this.grpSubzonaentrecalles);
            this.Controls.Add(this.cmbProvincia);
            this.Controls.Add(this.grpBarrios);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "DetalleZonas";
            this.Text = "Detalle Zona:";
            this.Load += new System.EventHandler(this.DetalleZonas_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DetalleZonas_KeyDown);
            this.grpBarrios.ResumeLayout(false);
            this.grpBarrios.PerformLayout();
            this.grpSubzonaentrecalles.ResumeLayout(false);
            this.grpSubzonaentrecalles.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxImagen)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpBarrios;
        private System.Windows.Forms.GroupBox grpSubzonaentrecalles;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox lstBarriosNoSel;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.ListBox lstBarriosSel;
        private System.Windows.Forms.ComboBox cmbProvincia;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbLocalidad;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ListBox lstZubNoSel;
        private System.Windows.Forms.ListBox lstZubSel;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnDesaBarrios;
        private System.Windows.Forms.Button btnQuitarZub;
        private System.Windows.Forms.Button btnAgregarSub;
        private System.Windows.Forms.Button btnDesasignarSub;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBoxImagen;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btnAgregarFoto;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnBuscarMapas;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox gprbSalir;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnSalir;

    }
}