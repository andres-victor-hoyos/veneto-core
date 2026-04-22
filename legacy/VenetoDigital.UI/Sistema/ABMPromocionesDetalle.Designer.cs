namespace VenetoDigital.UI.ABMs_Grales
{
    partial class ABMPromocionesDetalle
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
            this.components = new System.ComponentModel.Container();
            this.panelEdicion = new System.Windows.Forms.Panel();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.txtPrecioMostrador = new VenetoDigital.UI.ControlesVD.TextBoxStandardDecimals();
            this.label6 = new System.Windows.Forms.Label();
            this.txtPrecioDelivery = new VenetoDigital.UI.ControlesVD.TextBoxStandardDecimals();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDescripcion = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtFechaVencimiento = new System.Windows.Forms.DateTimePicker();
            this.dtFechaInicio = new System.Windows.Forms.DateTimePicker();
            this.txtNombre = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.dtgProductos = new System.Windows.Forms.DataGridView();
            this.Idp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombrep = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAplicar = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.gbTipo = new System.Windows.Forms.GroupBox();
            this.rbSeleccion = new System.Windows.Forms.RadioButton();
            this.rbSimple = new System.Windows.Forms.RadioButton();
            this.rbCombo = new System.Windows.Forms.RadioButton();
            this.dtgSeleccion = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbSimple = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dtgCombo = new System.Windows.Forms.DataGridView();
            this.btnBorrarSimple = new System.Windows.Forms.Button();
            this.btnAgregarSimple = new System.Windows.Forms.Button();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Columna = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelEdicion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgProductos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.gbTipo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgSeleccion)).BeginInit();
            this.gbSimple.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgCombo)).BeginInit();
            this.SuspendLayout();
            // 
            // panelEdicion
            // 
            this.panelEdicion.BackColor = System.Drawing.SystemColors.Control;
            this.panelEdicion.Controls.Add(this.lblCantidad);
            this.panelEdicion.Controls.Add(this.nudCantidad);
            this.panelEdicion.Controls.Add(this.txtPrecioMostrador);
            this.panelEdicion.Controls.Add(this.label6);
            this.panelEdicion.Controls.Add(this.txtPrecioDelivery);
            this.panelEdicion.Controls.Add(this.label5);
            this.panelEdicion.Controls.Add(this.label4);
            this.panelEdicion.Controls.Add(this.txtDescripcion);
            this.panelEdicion.Controls.Add(this.label3);
            this.panelEdicion.Controls.Add(this.label2);
            this.panelEdicion.Controls.Add(this.label1);
            this.panelEdicion.Controls.Add(this.dtFechaVencimiento);
            this.panelEdicion.Controls.Add(this.dtFechaInicio);
            this.panelEdicion.Controls.Add(this.txtNombre);
            this.panelEdicion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelEdicion.Location = new System.Drawing.Point(6, 66);
            this.panelEdicion.Name = "panelEdicion";
            this.panelEdicion.Size = new System.Drawing.Size(792, 134);
            this.panelEdicion.TabIndex = 7;
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(267, 103);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(61, 13);
            this.lblCantidad.TabIndex = 16;
            this.lblCantidad.Text = "Cantidad:";
            this.lblCantidad.Visible = false;
            // 
            // nudCantidad
            // 
            this.nudCantidad.Location = new System.Drawing.Point(334, 99);
            this.nudCantidad.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.nudCantidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(43, 20);
            this.nudCantidad.TabIndex = 15;
            this.nudCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCantidad.Visible = false;
            // 
            // txtPrecioMostrador
            // 
            this.txtPrecioMostrador.Location = new System.Drawing.Point(125, 73);
            this.txtPrecioMostrador.MaxLength = 5;
            this.txtPrecioMostrador.Name = "txtPrecioMostrador";
            this.txtPrecioMostrador.Size = new System.Drawing.Size(75, 20);
            this.txtPrecioMostrador.TabIndex = 13;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(15, 77);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(107, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "Precio Mostrador:";
            // 
            // txtPrecioDelivery
            // 
            this.txtPrecioDelivery.Location = new System.Drawing.Point(125, 45);
            this.txtPrecioDelivery.MaxLength = 5;
            this.txtPrecioDelivery.Name = "txtPrecioDelivery";
            this.txtPrecioDelivery.Size = new System.Drawing.Size(75, 20);
            this.txtPrecioDelivery.TabIndex = 11;
            this.txtPrecioDelivery.Validating += new System.ComponentModel.CancelEventHandler(this.txtPrecio_Validating);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 49);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Precio Delivery:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(250, 53);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Descripcion:";
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDescripcion.Location = new System.Drawing.Point(334, 50);
            this.txtDescripcion.MaxLength = 50;
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(438, 40);
            this.txtDescripcion.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(571, 18);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Vencimiento:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(386, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Inicio:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Nombre:";
            // 
            // dtFechaVencimiento
            // 
            this.dtFechaVencimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFechaVencimiento.Location = new System.Drawing.Point(657, 14);
            this.dtFechaVencimiento.Name = "dtFechaVencimiento";
            this.dtFechaVencimiento.Size = new System.Drawing.Size(115, 20);
            this.dtFechaVencimiento.TabIndex = 2;
            // 
            // dtFechaInicio
            // 
            this.dtFechaInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFechaInicio.Location = new System.Drawing.Point(434, 14);
            this.dtFechaInicio.Name = "dtFechaInicio";
            this.dtFechaInicio.Size = new System.Drawing.Size(115, 20);
            this.dtFechaInicio.TabIndex = 1;
            // 
            // txtNombre
            // 
            this.txtNombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNombre.Location = new System.Drawing.Point(68, 14);
            this.txtNombre.MaxLength = 20;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(295, 20);
            this.txtNombre.TabIndex = 0;
            this.txtNombre.Validating += new System.ComponentModel.CancelEventHandler(this.txtNombre_Validating);
            // 
            // dtgProductos
            // 
            this.dtgProductos.AllowUserToAddRows = false;
            this.dtgProductos.AllowUserToDeleteRows = false;
            this.dtgProductos.AllowUserToResizeRows = false;
            this.dtgProductos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dtgProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgProductos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Idp,
            this.Nombrep,
            this.Cantidad});
            this.dtgProductos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgProductos.Location = new System.Drawing.Point(0, 0);
            this.dtgProductos.MultiSelect = false;
            this.dtgProductos.Name = "dtgProductos";
            this.dtgProductos.ReadOnly = true;
            this.dtgProductos.RowHeadersVisible = false;
            this.dtgProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgProductos.Size = new System.Drawing.Size(698, 240);
            this.dtgProductos.TabIndex = 9;
            // 
            // Idp
            // 
            this.Idp.DataPropertyName = "Id";
            this.Idp.HeaderText = "Id";
            this.Idp.Name = "Idp";
            this.Idp.ReadOnly = true;
            this.Idp.Visible = false;
            this.Idp.Width = 22;
            // 
            // Nombrep
            // 
            this.Nombrep.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Nombrep.DataPropertyName = "Nombrep";
            this.Nombrep.HeaderText = "Producto";
            this.Nombrep.Name = "Nombrep";
            this.Nombrep.ReadOnly = true;
            // 
            // Cantidad
            // 
            this.Cantidad.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Cantidad.DataPropertyName = "Cantidad";
            this.Cantidad.HeaderText = "Cantidad";
            this.Cantidad.MaxInputLength = 2;
            this.Cantidad.Name = "Cantidad";
            this.Cantidad.ReadOnly = true;
            this.Cantidad.Width = 74;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelar.Location = new System.Drawing.Point(693, 489);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(105, 23);
            this.btnCancelar.TabIndex = 12;
            this.btnCancelar.Text = "Salir";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnAplicar
            // 
            this.btnAplicar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAplicar.Location = new System.Drawing.Point(584, 489);
            this.btnAplicar.Name = "btnAplicar";
            this.btnAplicar.Size = new System.Drawing.Size(103, 23);
            this.btnAplicar.TabIndex = 13;
            this.btnAplicar.Text = "Aceptar";
            this.btnAplicar.UseVisualStyleBackColor = true;
            this.btnAplicar.Click += new System.EventHandler(this.btnAplicar_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // gbTipo
            // 
            this.gbTipo.Controls.Add(this.rbSeleccion);
            this.gbTipo.Controls.Add(this.rbSimple);
            this.gbTipo.Controls.Add(this.rbCombo);
            this.gbTipo.Location = new System.Drawing.Point(6, 12);
            this.gbTipo.Name = "gbTipo";
            this.gbTipo.Size = new System.Drawing.Size(792, 47);
            this.gbTipo.TabIndex = 14;
            this.gbTipo.TabStop = false;
            this.gbTipo.Text = "Tipo de Promo";
            // 
            // rbSeleccion
            // 
            this.rbSeleccion.AutoSize = true;
            this.rbSeleccion.Location = new System.Drawing.Point(113, 19);
            this.rbSeleccion.Name = "rbSeleccion";
            this.rbSeleccion.Size = new System.Drawing.Size(160, 17);
            this.rbSeleccion.TabIndex = 2;
            this.rbSeleccion.Text = "Con Selección de Productos";
            this.rbSeleccion.UseVisualStyleBackColor = true;
            this.rbSeleccion.CheckedChanged += new System.EventHandler(this.rbSeleccion_CheckedChanged);
            // 
            // rbSimple
            // 
            this.rbSimple.AutoSize = true;
            this.rbSimple.Checked = true;
            this.rbSimple.Location = new System.Drawing.Point(30, 19);
            this.rbSimple.Name = "rbSimple";
            this.rbSimple.Size = new System.Drawing.Size(56, 17);
            this.rbSimple.TabIndex = 1;
            this.rbSimple.TabStop = true;
            this.rbSimple.Text = "Simple";
            this.rbSimple.UseVisualStyleBackColor = true;
            this.rbSimple.CheckedChanged += new System.EventHandler(this.rbSimple_CheckedChanged);
            // 
            // rbCombo
            // 
            this.rbCombo.AutoSize = true;
            this.rbCombo.Location = new System.Drawing.Point(294, 19);
            this.rbCombo.Name = "rbCombo";
            this.rbCombo.Size = new System.Drawing.Size(58, 17);
            this.rbCombo.TabIndex = 0;
            this.rbCombo.Text = "Combo";
            this.rbCombo.UseVisualStyleBackColor = true;
            this.rbCombo.CheckedChanged += new System.EventHandler(this.rbCombo_CheckedChanged);
            // 
            // dtgSeleccion
            // 
            this.dtgSeleccion.AllowUserToAddRows = false;
            this.dtgSeleccion.AllowUserToDeleteRows = false;
            this.dtgSeleccion.AllowUserToResizeRows = false;
            this.dtgSeleccion.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dtgSeleccion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgSeleccion.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2});
            this.dtgSeleccion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgSeleccion.Location = new System.Drawing.Point(0, 0);
            this.dtgSeleccion.MultiSelect = false;
            this.dtgSeleccion.Name = "dtgSeleccion";
            this.dtgSeleccion.ReadOnly = true;
            this.dtgSeleccion.RowHeadersVisible = false;
            this.dtgSeleccion.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgSeleccion.Size = new System.Drawing.Size(698, 240);
            this.dtgSeleccion.TabIndex = 9;
            this.dtgSeleccion.Visible = false;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Id";
            this.dataGridViewTextBoxColumn1.HeaderText = "Id";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Visible = false;
            this.dataGridViewTextBoxColumn1.Width = 22;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Nombrep";
            this.dataGridViewTextBoxColumn2.HeaderText = "Producto";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // gbSimple
            // 
            this.gbSimple.Controls.Add(this.panel1);
            this.gbSimple.Controls.Add(this.btnBorrarSimple);
            this.gbSimple.Controls.Add(this.btnAgregarSimple);
            this.gbSimple.Location = new System.Drawing.Point(6, 206);
            this.gbSimple.Name = "gbSimple";
            this.gbSimple.Size = new System.Drawing.Size(792, 266);
            this.gbSimple.TabIndex = 7;
            this.gbSimple.TabStop = false;
            this.gbSimple.Text = "Productos:";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.dtgCombo);
            this.panel1.Controls.Add(this.dtgSeleccion);
            this.panel1.Controls.Add(this.dtgProductos);
            this.panel1.Location = new System.Drawing.Point(7, 20);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(698, 240);
            this.panel1.TabIndex = 10;
            // 
            // dtgCombo
            // 
            this.dtgCombo.AllowUserToAddRows = false;
            this.dtgCombo.AllowUserToDeleteRows = false;
            this.dtgCombo.AllowUserToResizeRows = false;
            this.dtgCombo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dtgCombo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgCombo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.Columna});
            this.dtgCombo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgCombo.Location = new System.Drawing.Point(0, 0);
            this.dtgCombo.MultiSelect = false;
            this.dtgCombo.Name = "dtgCombo";
            this.dtgCombo.ReadOnly = true;
            this.dtgCombo.RowHeadersVisible = false;
            this.dtgCombo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgCombo.Size = new System.Drawing.Size(698, 240);
            this.dtgCombo.TabIndex = 10;
            this.dtgCombo.Visible = false;
            // 
            // btnBorrarSimple
            // 
            this.btnBorrarSimple.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBorrarSimple.Location = new System.Drawing.Point(711, 56);
            this.btnBorrarSimple.Name = "btnBorrarSimple";
            this.btnBorrarSimple.Size = new System.Drawing.Size(75, 23);
            this.btnBorrarSimple.TabIndex = 8;
            this.btnBorrarSimple.Text = "Borrar";
            this.btnBorrarSimple.UseVisualStyleBackColor = true;
            this.btnBorrarSimple.Click += new System.EventHandler(this.btnBorrar_Click);
            // 
            // btnAgregarSimple
            // 
            this.btnAgregarSimple.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAgregarSimple.Location = new System.Drawing.Point(711, 27);
            this.btnAgregarSimple.Name = "btnAgregarSimple";
            this.btnAgregarSimple.Size = new System.Drawing.Size(75, 23);
            this.btnAgregarSimple.TabIndex = 7;
            this.btnAgregarSimple.Text = "Agregar";
            this.btnAgregarSimple.UseVisualStyleBackColor = true;
            this.btnAgregarSimple.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Id";
            this.dataGridViewTextBoxColumn3.HeaderText = "Id";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn3.Visible = false;
            this.dataGridViewTextBoxColumn3.Width = 22;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Nombrep";
            this.dataGridViewTextBoxColumn4.HeaderText = "Producto";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Cantidad";
            this.dataGridViewTextBoxColumn5.HeaderText = "Cantidad";
            this.dataGridViewTextBoxColumn5.MaxInputLength = 2;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn5.Width = 55;
            // 
            // Columna
            // 
            this.Columna.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.Columna.DataPropertyName = "Columna";
            this.Columna.HeaderText = "Columna";
            this.Columna.Name = "Columna";
            this.Columna.ReadOnly = true;
            this.Columna.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Columna.Width = 54;
            // 
            // ABMPromocionesDetalle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(807, 524);
            this.ControlBox = false;
            this.Controls.Add(this.gbSimple);
            this.Controls.Add(this.gbTipo);
            this.Controls.Add(this.btnAplicar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.panelEdicion);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.KeyPreview = true;
            this.Name = "ABMPromocionesDetalle";
            this.Text = "Detalle Promocion";
            this.Load += new System.EventHandler(this.frmABMPromocionesDetalle_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ABMPromocionesDetalle_KeyDown);
            this.panelEdicion.ResumeLayout(false);
            this.panelEdicion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgProductos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.gbTipo.ResumeLayout(false);
            this.gbTipo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgSeleccion)).EndInit();
            this.gbSimple.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgCombo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        protected System.Windows.Forms.Panel panelEdicion;
        private ControlesVD.TextBoxStandardDecimals txtPrecioDelivery;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private ControlesVD.TextBoxStandard txtDescripcion;
        private System.Windows.Forms.DataGridView dtgProductos;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtFechaVencimiento;
        private System.Windows.Forms.DateTimePicker dtFechaInicio;
        private ControlesVD.TextBoxStandard txtNombre;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAplicar;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private ControlesVD.TextBoxStandardDecimals txtPrecioMostrador;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Idp;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombrep;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cantidad;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.GroupBox gbTipo;
        private System.Windows.Forms.RadioButton rbSeleccion;
        private System.Windows.Forms.RadioButton rbSimple;
        private System.Windows.Forms.RadioButton rbCombo;
        private System.Windows.Forms.DataGridView dtgSeleccion;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.GroupBox gbSimple;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnBorrarSimple;
        private System.Windows.Forms.Button btnAgregarSimple;
        private System.Windows.Forms.DataGridView dtgCombo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Columna;
    }
}