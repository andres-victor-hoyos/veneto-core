namespace VenetoDigital.UI
{
    partial class ABMProductos
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben eliminar; false en caso contrario, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.botonBarraAgregar = new System.Windows.Forms.ToolStripButton();
            this.botonBarraEditar = new System.Windows.Forms.ToolStripButton();
            this.botonBarraEliminar = new System.Windows.Forms.ToolStripButton();
            this.botonBarraImprimir = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.botonBarraBuscar = new System.Windows.Forms.ToolStripButton();
            this.txtTextoBusqueda = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.panelInformacion = new System.Windows.Forms.GroupBox();
            this.productoGrillaStandard = new System.Windows.Forms.DataGridView();
            this.BarraEstado = new System.Windows.Forms.StatusStrip();
            this.lblAdvertencias = new System.Windows.Forms.ToolStripStatusLabel();
            this.cmbFamilia = new System.Windows.Forms.ComboBox();
            this.cmbSubFamilia = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.bgExportar = new System.ComponentModel.BackgroundWorker();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Codigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CodigoFabrica = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CodigoBarras = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFamilia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rowSubFamilia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrecioDelivery = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrecioMostrador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StockActual = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StockMinimo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StockMaximo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Peso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolStrip1.SuspendLayout();
            this.panelInformacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.productoGrillaStandard)).BeginInit();
            this.BarraEstado.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.botonBarraAgregar,
            this.botonBarraEditar,
            this.botonBarraEliminar,
            this.botonBarraImprimir,
            this.toolStripSeparator1,
            this.botonBarraBuscar,
            this.txtTextoBusqueda,
            this.toolStripSeparator3});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1012, 25);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.TabStop = true;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // botonBarraAgregar
            // 
            this.botonBarraAgregar.Image = global::VenetoDigital.UI.Properties.Resources._90;
            this.botonBarraAgregar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.botonBarraAgregar.Name = "botonBarraAgregar";
            this.botonBarraAgregar.Size = new System.Drawing.Size(92, 22);
            this.botonBarraAgregar.Text = "Agregar (F2)";
            this.botonBarraAgregar.Click += new System.EventHandler(this.botonBarraAgregar_Click);
            // 
            // botonBarraEditar
            // 
            this.botonBarraEditar.Image = global::VenetoDigital.UI.Properties.Resources._47;
            this.botonBarraEditar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.botonBarraEditar.Name = "botonBarraEditar";
            this.botonBarraEditar.Size = new System.Drawing.Size(101, 22);
            this.botonBarraEditar.Text = "Modificar (F4)";
            this.botonBarraEditar.Click += new System.EventHandler(this.botonBarraEditar_Click);
            // 
            // botonBarraEliminar
            // 
            this.botonBarraEliminar.Image = global::VenetoDigital.UI.Properties.Resources._258;
            this.botonBarraEliminar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.botonBarraEliminar.Name = "botonBarraEliminar";
            this.botonBarraEliminar.Size = new System.Drawing.Size(93, 22);
            this.botonBarraEliminar.Text = "Eliminar (F6)";
            this.botonBarraEliminar.Click += new System.EventHandler(this.botonBarraEliminar_Click);
            // 
            // botonBarraImprimir
            // 
            this.botonBarraImprimir.Image = global::VenetoDigital.UI.Properties.Resources._76;
            this.botonBarraImprimir.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.botonBarraImprimir.Name = "botonBarraImprimir";
            this.botonBarraImprimir.Size = new System.Drawing.Size(73, 22);
            this.botonBarraImprimir.Text = "Imprimir";
            this.botonBarraImprimir.Click += new System.EventHandler(this.botonBarraImprimir_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // botonBarraBuscar
            // 
            this.botonBarraBuscar.Image = global::VenetoDigital.UI.Properties.Resources.BUSCAR;
            this.botonBarraBuscar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.botonBarraBuscar.Name = "botonBarraBuscar";
            this.botonBarraBuscar.Size = new System.Drawing.Size(62, 22);
            this.botonBarraBuscar.Text = "Buscar";
            this.botonBarraBuscar.Click += new System.EventHandler(this.botonBarraBuscar_Click);
            // 
            // txtTextoBusqueda
            // 
            this.txtTextoBusqueda.BackColor = System.Drawing.Color.White;
            this.txtTextoBusqueda.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTextoBusqueda.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTextoBusqueda.ForeColor = System.Drawing.Color.Black;
            this.txtTextoBusqueda.Name = "txtTextoBusqueda";
            this.txtTextoBusqueda.Size = new System.Drawing.Size(150, 25);
            this.txtTextoBusqueda.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTextoBusqueda_KeyDown);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // panelInformacion
            // 
            this.panelInformacion.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelInformacion.Controls.Add(this.productoGrillaStandard);
            this.panelInformacion.Location = new System.Drawing.Point(12, 89);
            this.panelInformacion.Name = "panelInformacion";
            this.panelInformacion.Size = new System.Drawing.Size(999, 349);
            this.panelInformacion.TabIndex = 1;
            this.panelInformacion.TabStop = false;
            this.panelInformacion.Text = "Productos";
            // 
            // productoGrillaStandard
            // 
            this.productoGrillaStandard.AllowUserToAddRows = false;
            this.productoGrillaStandard.AllowUserToDeleteRows = false;
            this.productoGrillaStandard.AllowUserToOrderColumns = true;
            this.productoGrillaStandard.AllowUserToResizeColumns = false;
            this.productoGrillaStandard.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.productoGrillaStandard.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.productoGrillaStandard.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.productoGrillaStandard.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.Nombre,
            this.Codigo,
            this.CodigoFabrica,
            this.CodigoBarras,
            this.colFamilia,
            this.rowSubFamilia,
            this.PrecioDelivery,
            this.PrecioMostrador,
            this.StockActual,
            this.StockMinimo,
            this.StockMaximo,
            this.Peso});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.productoGrillaStandard.DefaultCellStyle = dataGridViewCellStyle2;
            this.productoGrillaStandard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.productoGrillaStandard.Location = new System.Drawing.Point(3, 16);
            this.productoGrillaStandard.MultiSelect = false;
            this.productoGrillaStandard.Name = "productoGrillaStandard";
            this.productoGrillaStandard.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.productoGrillaStandard.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.productoGrillaStandard.RowHeadersVisible = false;
            this.productoGrillaStandard.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.productoGrillaStandard.Size = new System.Drawing.Size(993, 330);
            this.productoGrillaStandard.TabIndex = 0;
            this.productoGrillaStandard.TabStop = false;
            this.productoGrillaStandard.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.productoGrillaStandard_CellDoubleClick);
            // 
            // BarraEstado
            // 
            this.BarraEstado.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblAdvertencias});
            this.BarraEstado.Location = new System.Drawing.Point(0, 441);
            this.BarraEstado.Name = "BarraEstado";
            this.BarraEstado.Size = new System.Drawing.Size(1012, 22);
            this.BarraEstado.TabIndex = 14;
            this.BarraEstado.Text = "statusStrip1";
            // 
            // lblAdvertencias
            // 
            this.lblAdvertencias.ForeColor = System.Drawing.Color.Red;
            this.lblAdvertencias.Name = "lblAdvertencias";
            this.lblAdvertencias.Size = new System.Drawing.Size(78, 17);
            this.lblAdvertencias.Text = "Advertencias:";
            this.lblAdvertencias.Visible = false;
            // 
            // cmbFamilia
            // 
            this.cmbFamilia.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbFamilia.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFamilia.DisplayMember = "Nombre";
            this.cmbFamilia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFamilia.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbFamilia.FormattingEnabled = true;
            this.cmbFamilia.ItemHeight = 13;
            this.cmbFamilia.Location = new System.Drawing.Point(81, 45);
            this.cmbFamilia.Name = "cmbFamilia";
            this.cmbFamilia.Size = new System.Drawing.Size(208, 21);
            this.cmbFamilia.TabIndex = 17;
            this.cmbFamilia.ValueMember = "Id";
            this.cmbFamilia.SelectionChangeCommitted += new System.EventHandler(this.cmbFamilia_SelectionChangeCommitted);
            // 
            // cmbSubFamilia
            // 
            this.cmbSubFamilia.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSubFamilia.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSubFamilia.DisplayMember = "Nombre";
            this.cmbSubFamilia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubFamilia.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbSubFamilia.FormattingEnabled = true;
            this.cmbSubFamilia.ItemHeight = 13;
            this.cmbSubFamilia.Location = new System.Drawing.Point(373, 45);
            this.cmbSubFamilia.Name = "cmbSubFamilia";
            this.cmbSubFamilia.Size = new System.Drawing.Size(259, 21);
            this.cmbSubFamilia.TabIndex = 18;
            this.cmbSubFamilia.ValueMember = "Id";
            this.cmbSubFamilia.SelectionChangeCommitted += new System.EventHandler(this.cmbSubFamilia_SelectionChangeCommitted);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(37, 49);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 13);
            this.label3.TabIndex = 16;
            this.label3.Text = "Familia:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(310, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 13);
            this.label1.TabIndex = 15;
            this.label1.Text = "SubFamilia:";
            // 
            // bgExportar
            // 
            this.bgExportar.WorkerReportsProgress = true;
            this.bgExportar.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgExportar_DoWork);
            this.bgExportar.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.bgExportar_ProgressChanged);
            this.bgExportar.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgExportar_RunWorkerCompleted);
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
            this.Nombre.FillWeight = 98.82014F;
            this.Nombre.HeaderText = "Nombre";
            this.Nombre.Name = "Nombre";
            this.Nombre.ReadOnly = true;
            this.Nombre.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Nombre.Width = 50;
            // 
            // Codigo
            // 
            this.Codigo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Codigo.DataPropertyName = "Codigo";
            this.Codigo.FillWeight = 100.8369F;
            this.Codigo.HeaderText = "Codigo";
            this.Codigo.Name = "Codigo";
            this.Codigo.ReadOnly = true;
            this.Codigo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Codigo.Width = 46;
            // 
            // CodigoFabrica
            // 
            this.CodigoFabrica.DataPropertyName = "CodigoFabrica";
            this.CodigoFabrica.HeaderText = "Cod Fabrica";
            this.CodigoFabrica.Name = "CodigoFabrica";
            this.CodigoFabrica.ReadOnly = true;
            this.CodigoFabrica.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // CodigoBarras
            // 
            this.CodigoBarras.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.CodigoBarras.DataPropertyName = "CodigoBarras";
            this.CodigoBarras.FillWeight = 101.5228F;
            this.CodigoBarras.HeaderText = "CodigoBarras";
            this.CodigoBarras.Name = "CodigoBarras";
            this.CodigoBarras.ReadOnly = true;
            this.CodigoBarras.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.CodigoBarras.Width = 76;
            // 
            // colFamilia
            // 
            this.colFamilia.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colFamilia.DataPropertyName = "Familia";
            this.colFamilia.HeaderText = "Familia";
            this.colFamilia.Name = "colFamilia";
            this.colFamilia.ReadOnly = true;
            this.colFamilia.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colFamilia.Width = 45;
            // 
            // rowSubFamilia
            // 
            this.rowSubFamilia.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.rowSubFamilia.DataPropertyName = "rowSubFamilia";
            this.rowSubFamilia.FillWeight = 98.82014F;
            this.rowSubFamilia.HeaderText = "SubFamilia";
            this.rowSubFamilia.Name = "rowSubFamilia";
            this.rowSubFamilia.ReadOnly = true;
            this.rowSubFamilia.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.rowSubFamilia.Width = 64;
            // 
            // PrecioDelivery
            // 
            this.PrecioDelivery.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.PrecioDelivery.DataPropertyName = "PrecioDelivery";
            this.PrecioDelivery.HeaderText = "PrecioDelivery";
            this.PrecioDelivery.Name = "PrecioDelivery";
            this.PrecioDelivery.ReadOnly = true;
            this.PrecioDelivery.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PrecioDelivery.Width = 81;
            // 
            // PrecioMostrador
            // 
            this.PrecioMostrador.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.PrecioMostrador.DataPropertyName = "PrecioMostrador";
            this.PrecioMostrador.HeaderText = "PrecioMostrador";
            this.PrecioMostrador.Name = "PrecioMostrador";
            this.PrecioMostrador.ReadOnly = true;
            this.PrecioMostrador.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PrecioMostrador.Width = 90;
            // 
            // StockActual
            // 
            this.StockActual.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.StockActual.DataPropertyName = "StockActual";
            this.StockActual.HeaderText = "Stock Actual";
            this.StockActual.Name = "StockActual";
            this.StockActual.ReadOnly = true;
            this.StockActual.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.StockActual.Width = 74;
            // 
            // StockMinimo
            // 
            this.StockMinimo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.StockMinimo.DataPropertyName = "StockMinimo";
            this.StockMinimo.HeaderText = "Stock Minimo";
            this.StockMinimo.Name = "StockMinimo";
            this.StockMinimo.ReadOnly = true;
            this.StockMinimo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.StockMinimo.Width = 77;
            // 
            // StockMaximo
            // 
            this.StockMaximo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.StockMaximo.DataPropertyName = "StockMaximo";
            this.StockMaximo.HeaderText = "Stock Maximo";
            this.StockMaximo.Name = "StockMaximo";
            this.StockMaximo.ReadOnly = true;
            this.StockMaximo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Peso
            // 
            this.Peso.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Peso.DataPropertyName = "Peso";
            this.Peso.HeaderText = "Peso";
            this.Peso.Name = "Peso";
            this.Peso.ReadOnly = true;
            this.Peso.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Peso.Visible = false;
            // 
            // ABMProductos
            // 
            this.ClientSize = new System.Drawing.Size(1012, 463);
            this.Controls.Add(this.cmbFamilia);
            this.Controls.Add(this.cmbSubFamilia);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panelInformacion);
            this.Controls.Add(this.BarraEstado);
            this.Controls.Add(this.toolStrip1);
            this.KeyPreview = true;
            this.Name = "ABMProductos";
            this.ShowIcon = false;
            this.Text = "Productos";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.ABMProductos_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ABMProductos_KeyDown);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.panelInformacion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.productoGrillaStandard)).EndInit();
            this.BarraEstado.ResumeLayout(false);
            this.BarraEstado.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        protected System.Windows.Forms.ToolStrip toolStrip1;
        protected System.Windows.Forms.ToolStripButton botonBarraAgregar;
        protected System.Windows.Forms.ToolStripButton botonBarraEditar;
        protected System.Windows.Forms.ToolStripButton botonBarraEliminar;
        private System.Windows.Forms.ToolStripButton botonBarraImprimir;
        protected System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton botonBarraBuscar;
        public System.Windows.Forms.ToolStripTextBox txtTextoBusqueda;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.DataGridView productoGrillaStandard;
        private System.Windows.Forms.GroupBox panelInformacion;
        private System.Windows.Forms.StatusStrip BarraEstado;
        private System.Windows.Forms.ToolStripStatusLabel lblAdvertencias;
        private System.Windows.Forms.ComboBox cmbFamilia;
        private System.Windows.Forms.ComboBox cmbSubFamilia;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.ComponentModel.BackgroundWorker bgExportar;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Codigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn CodigoFabrica;
        private System.Windows.Forms.DataGridViewTextBoxColumn CodigoBarras;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFamilia;
        private System.Windows.Forms.DataGridViewTextBoxColumn rowSubFamilia;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrecioDelivery;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrecioMostrador;
        private System.Windows.Forms.DataGridViewTextBoxColumn StockActual;
        private System.Windows.Forms.DataGridViewTextBoxColumn StockMinimo;
        private System.Windows.Forms.DataGridViewTextBoxColumn StockMaximo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Peso;
    }
}
