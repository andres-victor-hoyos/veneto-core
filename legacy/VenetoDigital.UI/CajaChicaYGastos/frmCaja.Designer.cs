namespace VenetoDigital.UI.CajaChicaYGastos
{
    partial class frmCaja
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnNuevoGasto = new System.Windows.Forms.Button();
            this.btnNuevoIngreso = new System.Windows.Forms.Button();
            this.dgGastos = new System.Windows.Forms.DataGridView();
            this.btnEliminarGasto = new System.Windows.Forms.Button();
            this.btnEliminarIngreso = new System.Windows.Forms.Button();
            this.gbEgresos = new System.Windows.Forms.GroupBox();
            this.mnuFiscal = new System.Windows.Forms.MenuStrip();
            this.cierresFiscalesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cierreXToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnCierreZ = new System.Windows.Forms.ToolStripMenuItem();
            this.cambiarMontoInicialToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gbIngresos = new System.Windows.Forms.GroupBox();
            this.dgIngresos = new System.Windows.Forms.DataGridView();
            this.lblMontoInicial = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblFechaApertura = new System.Windows.Forms.Label();
            this._IdEgreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._FechaEgreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._ImporteEgreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._NotaEgreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._TipoEgreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._IdIngreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._FechaIngreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._NotaIngreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgGastos)).BeginInit();
            this.gbEgresos.SuspendLayout();
            this.mnuFiscal.SuspendLayout();
            this.gbIngresos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgIngresos)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnNuevoGasto
            // 
            this.btnNuevoGasto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNuevoGasto.Location = new System.Drawing.Point(791, 127);
            this.btnNuevoGasto.Name = "btnNuevoGasto";
            this.btnNuevoGasto.Size = new System.Drawing.Size(100, 45);
            this.btnNuevoGasto.TabIndex = 57;
            this.btnNuevoGasto.Text = "Nuevo Egreso";
            this.btnNuevoGasto.UseVisualStyleBackColor = true;
            this.btnNuevoGasto.Click += new System.EventHandler(this.btnNuevoGasto_Click);
            // 
            // btnNuevoIngreso
            // 
            this.btnNuevoIngreso.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNuevoIngreso.Location = new System.Drawing.Point(791, 463);
            this.btnNuevoIngreso.Name = "btnNuevoIngreso";
            this.btnNuevoIngreso.Size = new System.Drawing.Size(100, 45);
            this.btnNuevoIngreso.TabIndex = 49;
            this.btnNuevoIngreso.Text = "Nuevo Ingreso";
            this.btnNuevoIngreso.UseVisualStyleBackColor = true;
            this.btnNuevoIngreso.Click += new System.EventHandler(this.btnNuevoIngreso_Click);
            // 
            // dgGastos
            // 
            this.dgGastos.AllowUserToAddRows = false;
            this.dgGastos.AllowUserToDeleteRows = false;
            this.dgGastos.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgGastos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgGastos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgGastos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._IdEgreso,
            this._FechaEgreso,
            this._ImporteEgreso,
            this._NotaEgreso,
            this._TipoEgreso});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgGastos.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgGastos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgGastos.Location = new System.Drawing.Point(3, 16);
            this.dgGastos.Name = "dgGastos";
            this.dgGastos.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgGastos.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgGastos.RowHeadersVisible = false;
            this.dgGastos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgGastos.Size = new System.Drawing.Size(775, 242);
            this.dgGastos.TabIndex = 48;
            // 
            // btnEliminarGasto
            // 
            this.btnEliminarGasto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEliminarGasto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarGasto.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnEliminarGasto.Location = new System.Drawing.Point(791, 178);
            this.btnEliminarGasto.Name = "btnEliminarGasto";
            this.btnEliminarGasto.Size = new System.Drawing.Size(100, 23);
            this.btnEliminarGasto.TabIndex = 63;
            this.btnEliminarGasto.Text = "Eliminar Egreso";
            this.btnEliminarGasto.UseVisualStyleBackColor = true;
            this.btnEliminarGasto.Click += new System.EventHandler(this.btnEliminarGasto_Click);
            // 
            // btnEliminarIngreso
            // 
            this.btnEliminarIngreso.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEliminarIngreso.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarIngreso.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnEliminarIngreso.Location = new System.Drawing.Point(791, 514);
            this.btnEliminarIngreso.Name = "btnEliminarIngreso";
            this.btnEliminarIngreso.Size = new System.Drawing.Size(100, 23);
            this.btnEliminarIngreso.TabIndex = 64;
            this.btnEliminarIngreso.Text = "Eliminar Ingreso";
            this.btnEliminarIngreso.UseVisualStyleBackColor = true;
            this.btnEliminarIngreso.Click += new System.EventHandler(this.btnEliminarIngreso_Click);
            // 
            // gbEgresos
            // 
            this.gbEgresos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbEgresos.Controls.Add(this.dgGastos);
            this.gbEgresos.Location = new System.Drawing.Point(4, 111);
            this.gbEgresos.Name = "gbEgresos";
            this.gbEgresos.Size = new System.Drawing.Size(781, 261);
            this.gbEgresos.TabIndex = 64;
            this.gbEgresos.TabStop = false;
            this.gbEgresos.Text = "Egresos";
            // 
            // mnuFiscal
            // 
            this.mnuFiscal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cierresFiscalesToolStripMenuItem,
            this.cambiarMontoInicialToolStripMenuItem});
            this.mnuFiscal.Location = new System.Drawing.Point(0, 0);
            this.mnuFiscal.Name = "mnuFiscal";
            this.mnuFiscal.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.mnuFiscal.Size = new System.Drawing.Size(935, 24);
            this.mnuFiscal.TabIndex = 68;
            this.mnuFiscal.Text = "menuStrip1";
            // 
            // cierresFiscalesToolStripMenuItem
            // 
            this.cierresFiscalesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cierreXToolStripMenuItem,
            this.btnCierreZ});
            this.cierresFiscalesToolStripMenuItem.Image = global::VenetoDigital.UI.Properties.Resources.money;
            this.cierresFiscalesToolStripMenuItem.Name = "cierresFiscalesToolStripMenuItem";
            this.cierresFiscalesToolStripMenuItem.Size = new System.Drawing.Size(114, 20);
            this.cierresFiscalesToolStripMenuItem.Text = "Cierres Fiscales";
            // 
            // cierreXToolStripMenuItem
            // 
            this.cierreXToolStripMenuItem.AutoSize = false;
            this.cierreXToolStripMenuItem.Name = "cierreXToolStripMenuItem";
            this.cierreXToolStripMenuItem.Size = new System.Drawing.Size(232, 30);
            this.cierreXToolStripMenuItem.Text = "Cierre \"&X\" (Cambio Turno Cajero)";
            this.cierreXToolStripMenuItem.Click += new System.EventHandler(this.cierreXToolStripMenuItem_Click);
            // 
            // btnCierreZ
            // 
            this.btnCierreZ.AutoSize = false;
            this.btnCierreZ.Name = "btnCierreZ";
            this.btnCierreZ.Size = new System.Drawing.Size(232, 30);
            this.btnCierreZ.Text = "Cierre \"&Z\" (Jornada Fiscal)";
            this.btnCierreZ.Click += new System.EventHandler(this.cierreZJornadaFiscalToolStripMenuItem_Click);
            // 
            // cambiarMontoInicialToolStripMenuItem
            // 
            this.cambiarMontoInicialToolStripMenuItem.Image = global::VenetoDigital.UI.Properties.Resources.dollar;
            this.cambiarMontoInicialToolStripMenuItem.Name = "cambiarMontoInicialToolStripMenuItem";
            this.cambiarMontoInicialToolStripMenuItem.Size = new System.Drawing.Size(153, 20);
            this.cambiarMontoInicialToolStripMenuItem.Text = "Cambiar Monto Inicial";
            this.cambiarMontoInicialToolStripMenuItem.Click += new System.EventHandler(this.cambiarMontoInicialToolStripMenuItem_Click);
            // 
            // gbIngresos
            // 
            this.gbIngresos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbIngresos.Controls.Add(this.dgIngresos);
            this.gbIngresos.Location = new System.Drawing.Point(7, 378);
            this.gbIngresos.Name = "gbIngresos";
            this.gbIngresos.Size = new System.Drawing.Size(778, 257);
            this.gbIngresos.TabIndex = 65;
            this.gbIngresos.TabStop = false;
            this.gbIngresos.Text = "Ingresos";
            // 
            // dgIngresos
            // 
            this.dgIngresos.AllowUserToAddRows = false;
            this.dgIngresos.AllowUserToDeleteRows = false;
            this.dgIngresos.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgIngresos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgIngresos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgIngresos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._IdIngreso,
            this._FechaIngreso,
            this.dataGridViewTextBoxColumn2,
            this._NotaIngreso,
            this.dataGridViewTextBoxColumn3});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgIngresos.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgIngresos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgIngresos.Location = new System.Drawing.Point(3, 16);
            this.dgIngresos.Name = "dgIngresos";
            this.dgIngresos.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgIngresos.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgIngresos.RowHeadersVisible = false;
            this.dgIngresos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgIngresos.Size = new System.Drawing.Size(772, 238);
            this.dgIngresos.TabIndex = 49;
            // 
            // lblMontoInicial
            // 
            this.lblMontoInicial.AutoSize = true;
            this.lblMontoInicial.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMontoInicial.Location = new System.Drawing.Point(108, 26);
            this.lblMontoInicial.Name = "lblMontoInicial";
            this.lblMontoInicial.Size = new System.Drawing.Size(31, 17);
            this.lblMontoInicial.TabIndex = 51;
            this.lblMontoInicial.Text = "$ 0";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(198, 26);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(114, 17);
            this.label11.TabIndex = 53;
            this.label11.Text = "Fecha Apertura: ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(8, 26);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(94, 17);
            this.label8.TabIndex = 50;
            this.label8.Text = "Monto Inicial: ";
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.lblFechaApertura);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.lblMontoInicial);
            this.groupBox1.Location = new System.Drawing.Point(4, 27);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(781, 78);
            this.groupBox1.TabIndex = 66;
            this.groupBox1.TabStop = false;
            // 
            // lblFechaApertura
            // 
            this.lblFechaApertura.AutoSize = true;
            this.lblFechaApertura.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaApertura.Location = new System.Drawing.Point(318, 26);
            this.lblFechaApertura.Name = "lblFechaApertura";
            this.lblFechaApertura.Size = new System.Drawing.Size(29, 17);
            this.lblFechaApertura.TabIndex = 54;
            this.lblFechaApertura.Text = "xxx";
            // 
            // _IdEgreso
            // 
            this._IdEgreso.DataPropertyName = "_IdEgreso";
            this._IdEgreso.HeaderText = "Id";
            this._IdEgreso.Name = "_IdEgreso";
            this._IdEgreso.ReadOnly = true;
            this._IdEgreso.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._IdEgreso.Visible = false;
            // 
            // _FechaEgreso
            // 
            this._FechaEgreso.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this._FechaEgreso.DataPropertyName = "_FechaEgreso";
            this._FechaEgreso.HeaderText = "Fecha";
            this._FechaEgreso.Name = "_FechaEgreso";
            this._FechaEgreso.ReadOnly = true;
            this._FechaEgreso.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._FechaEgreso.Width = 43;
            // 
            // _ImporteEgreso
            // 
            this._ImporteEgreso.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this._ImporteEgreso.DataPropertyName = "_ImporteEgreso";
            this._ImporteEgreso.HeaderText = "Importe";
            this._ImporteEgreso.Name = "_ImporteEgreso";
            this._ImporteEgreso.ReadOnly = true;
            this._ImporteEgreso.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._ImporteEgreso.Width = 48;
            // 
            // _NotaEgreso
            // 
            this._NotaEgreso.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this._NotaEgreso.DataPropertyName = "_NotaEgreso";
            this._NotaEgreso.HeaderText = "Nota";
            this._NotaEgreso.Name = "_NotaEgreso";
            this._NotaEgreso.ReadOnly = true;
            this._NotaEgreso.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._NotaEgreso.Width = 36;
            // 
            // _TipoEgreso
            // 
            this._TipoEgreso.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._TipoEgreso.DataPropertyName = "_TipoEgreso";
            this._TipoEgreso.HeaderText = "Tipo Egreso";
            this._TipoEgreso.Name = "_TipoEgreso";
            this._TipoEgreso.ReadOnly = true;
            this._TipoEgreso.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // _IdIngreso
            // 
            this._IdIngreso.DataPropertyName = "_IdIngreso";
            this._IdIngreso.HeaderText = "Id";
            this._IdIngreso.Name = "_IdIngreso";
            this._IdIngreso.ReadOnly = true;
            this._IdIngreso.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._IdIngreso.Visible = false;
            // 
            // _FechaIngreso
            // 
            this._FechaIngreso.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this._FechaIngreso.DataPropertyName = "_FechaIngreso";
            this._FechaIngreso.HeaderText = "Fecha";
            this._FechaIngreso.Name = "_FechaIngreso";
            this._FechaIngreso.ReadOnly = true;
            this._FechaIngreso.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._FechaIngreso.Width = 43;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn2.DataPropertyName = "_ImporteIngreso";
            this.dataGridViewTextBoxColumn2.HeaderText = "Importe";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn2.Width = 48;
            // 
            // _NotaIngreso
            // 
            this._NotaIngreso.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this._NotaIngreso.DataPropertyName = "_NotaIngreso";
            this._NotaIngreso.HeaderText = "Nota";
            this._NotaIngreso.Name = "_NotaIngreso";
            this._NotaIngreso.ReadOnly = true;
            this._NotaIngreso.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._NotaIngreso.Width = 36;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn3.DataPropertyName = "_TipoIngreso";
            this.dataGridViewTextBoxColumn3.HeaderText = "Tipo Ingreso";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // frmCaja
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(935, 659);
            this.Controls.Add(this.gbEgresos);
            this.Controls.Add(this.gbIngresos);
            this.Controls.Add(this.btnNuevoGasto);
            this.Controls.Add(this.mnuFiscal);
            this.Controls.Add(this.btnEliminarIngreso);
            this.Controls.Add(this.btnEliminarGasto);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnNuevoIngreso);
            this.MinimumSize = new System.Drawing.Size(943, 686);
            this.Name = "frmCaja";
            this.ShowIcon = false;
            this.Text = "Caja";
            ((System.ComponentModel.ISupportInitialize)(this.dgGastos)).EndInit();
            this.gbEgresos.ResumeLayout(false);
            this.mnuFiscal.ResumeLayout(false);
            this.mnuFiscal.PerformLayout();
            this.gbIngresos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgIngresos)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnNuevoGasto;
        private System.Windows.Forms.Button btnNuevoIngreso;
        private System.Windows.Forms.DataGridView dgGastos;
        private System.Windows.Forms.Button btnEliminarGasto;
        private System.Windows.Forms.Button btnEliminarIngreso;
        private System.Windows.Forms.GroupBox gbEgresos;
        private System.Windows.Forms.MenuStrip mnuFiscal;
        private System.Windows.Forms.ToolStripMenuItem cierresFiscalesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cierreXToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem btnCierreZ;
        private System.Windows.Forms.GroupBox gbIngresos;
        private System.Windows.Forms.Label lblMontoInicial;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblFechaApertura;
        private System.Windows.Forms.DataGridView dgIngresos;
        private System.Windows.Forms.ToolStripMenuItem cambiarMontoInicialToolStripMenuItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn _IdEgreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn _FechaEgreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn _ImporteEgreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn _NotaEgreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn _TipoEgreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn _IdIngreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn _FechaIngreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn _NotaIngreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
    }
}