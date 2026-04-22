namespace VenetoDigital.UI.CajaChicaYGastos
{
    partial class frmMovimientosXCaja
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabIngresos = new System.Windows.Forms.TabPage();
            this.btnImprimirIngresos = new System.Windows.Forms.Button();
            this.dtgIngresos = new System.Windows.Forms.DataGridView();
            this._IdIngreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._FechaIngreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._NotaIngreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabGastos = new System.Windows.Forms.TabPage();
            this.btnImprimirGastos = new System.Windows.Forms.Button();
            this.dtgGastos = new System.Windows.Forms.DataGridView();
            this._IdEgreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._FechaEgreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._ImporteEgreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._NotaEgreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._TipoEgreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabMoviles = new System.Windows.Forms.TabPage();
            this.btnImprimirMoviles = new System.Windows.Forms.Button();
            this.dtgMoviles = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FormaDePago = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabVentas = new System.Windows.Forms.TabPage();
            this.btnImprimirVentas = new System.Windows.Forms.Button();
            this.dtgVentas = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.lblMontoInicial = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblMontoFinal = new System.Windows.Forms.Label();
            this.lblFechaApertura = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblFechaCierre = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabIngresos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgIngresos)).BeginInit();
            this.tabGastos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgGastos)).BeginInit();
            this.tabMoviles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgMoviles)).BeginInit();
            this.tabVentas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgVentas)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabIngresos);
            this.tabControl1.Controls.Add(this.tabGastos);
            this.tabControl1.Controls.Add(this.tabMoviles);
            this.tabControl1.Controls.Add(this.tabVentas);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(12, 91);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(855, 457);
            this.tabControl1.TabIndex = 37;
            // 
            // tabIngresos
            // 
            this.tabIngresos.Controls.Add(this.btnImprimirIngresos);
            this.tabIngresos.Controls.Add(this.dtgIngresos);
            this.tabIngresos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabIngresos.Location = new System.Drawing.Point(4, 24);
            this.tabIngresos.Name = "tabIngresos";
            this.tabIngresos.Padding = new System.Windows.Forms.Padding(3);
            this.tabIngresos.Size = new System.Drawing.Size(847, 429);
            this.tabIngresos.TabIndex = 0;
            this.tabIngresos.Text = "Ingresos";
            this.tabIngresos.UseVisualStyleBackColor = true;
            // 
            // btnImprimirIngresos
            // 
            this.btnImprimirIngresos.Location = new System.Drawing.Point(704, 389);
            this.btnImprimirIngresos.Name = "btnImprimirIngresos";
            this.btnImprimirIngresos.Size = new System.Drawing.Size(119, 23);
            this.btnImprimirIngresos.TabIndex = 52;
            this.btnImprimirIngresos.Text = "Imprimir";
            this.btnImprimirIngresos.UseVisualStyleBackColor = true;
            this.btnImprimirIngresos.Click += new System.EventHandler(this.btnImprimirIngresos_Click);
            // 
            // dtgIngresos
            // 
            this.dtgIngresos.AllowUserToAddRows = false;
            this.dtgIngresos.AllowUserToDeleteRows = false;
            this.dtgIngresos.AllowUserToResizeRows = false;
            this.dtgIngresos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgIngresos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._IdIngreso,
            this._FechaIngreso,
            this.dataGridViewTextBoxColumn2,
            this._NotaIngreso,
            this.dataGridViewTextBoxColumn3});
            this.dtgIngresos.Location = new System.Drawing.Point(3, 3);
            this.dtgIngresos.Name = "dtgIngresos";
            this.dtgIngresos.ReadOnly = true;
            this.dtgIngresos.RowHeadersVisible = false;
            this.dtgIngresos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgIngresos.Size = new System.Drawing.Size(841, 380);
            this.dtgIngresos.TabIndex = 51;
            // 
            // _IdIngreso
            // 
            this._IdIngreso.DataPropertyName = "_IdIngreso";
            this._IdIngreso.HeaderText = "Id";
            this._IdIngreso.Name = "_IdIngreso";
            this._IdIngreso.ReadOnly = true;
            this._IdIngreso.Visible = false;
            // 
            // _FechaIngreso
            // 
            this._FechaIngreso.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this._FechaIngreso.DataPropertyName = "_FechaIngreso";
            this._FechaIngreso.HeaderText = "Fecha";
            this._FechaIngreso.Name = "_FechaIngreso";
            this._FechaIngreso.ReadOnly = true;
            this._FechaIngreso.Width = 66;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn2.DataPropertyName = "_ImporteIngreso";
            this.dataGridViewTextBoxColumn2.HeaderText = "Importe";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Width = 74;
            // 
            // _NotaIngreso
            // 
            this._NotaIngreso.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this._NotaIngreso.DataPropertyName = "_NotaIngreso";
            this._NotaIngreso.HeaderText = "Nota";
            this._NotaIngreso.Name = "_NotaIngreso";
            this._NotaIngreso.ReadOnly = true;
            this._NotaIngreso.Width = 58;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn3.DataPropertyName = "_TipoIngreso";
            this.dataGridViewTextBoxColumn3.HeaderText = "Tipo Ingreso";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // tabGastos
            // 
            this.tabGastos.Controls.Add(this.btnImprimirGastos);
            this.tabGastos.Controls.Add(this.dtgGastos);
            this.tabGastos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabGastos.Location = new System.Drawing.Point(4, 24);
            this.tabGastos.Name = "tabGastos";
            this.tabGastos.Padding = new System.Windows.Forms.Padding(3);
            this.tabGastos.Size = new System.Drawing.Size(847, 429);
            this.tabGastos.TabIndex = 1;
            this.tabGastos.Text = "Gastos";
            this.tabGastos.UseVisualStyleBackColor = true;
            // 
            // btnImprimirGastos
            // 
            this.btnImprimirGastos.Location = new System.Drawing.Point(704, 389);
            this.btnImprimirGastos.Name = "btnImprimirGastos";
            this.btnImprimirGastos.Size = new System.Drawing.Size(119, 23);
            this.btnImprimirGastos.TabIndex = 53;
            this.btnImprimirGastos.Text = "Imprimir";
            this.btnImprimirGastos.UseVisualStyleBackColor = true;
            this.btnImprimirGastos.Click += new System.EventHandler(this.btnImprimirGastos_Click);
            // 
            // dtgGastos
            // 
            this.dtgGastos.AllowUserToAddRows = false;
            this.dtgGastos.AllowUserToDeleteRows = false;
            this.dtgGastos.AllowUserToResizeRows = false;
            this.dtgGastos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgGastos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._IdEgreso,
            this._FechaEgreso,
            this._ImporteEgreso,
            this._NotaEgreso,
            this._TipoEgreso});
            this.dtgGastos.Location = new System.Drawing.Point(3, 3);
            this.dtgGastos.Name = "dtgGastos";
            this.dtgGastos.ReadOnly = true;
            this.dtgGastos.RowHeadersVisible = false;
            this.dtgGastos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgGastos.Size = new System.Drawing.Size(841, 380);
            this.dtgGastos.TabIndex = 50;
            // 
            // _IdEgreso
            // 
            this._IdEgreso.DataPropertyName = "_IdEgreso";
            this._IdEgreso.HeaderText = "Id";
            this._IdEgreso.Name = "_IdEgreso";
            this._IdEgreso.ReadOnly = true;
            this._IdEgreso.Visible = false;
            // 
            // _FechaEgreso
            // 
            this._FechaEgreso.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this._FechaEgreso.DataPropertyName = "_FechaEgreso";
            this._FechaEgreso.HeaderText = "Fecha";
            this._FechaEgreso.Name = "_FechaEgreso";
            this._FechaEgreso.ReadOnly = true;
            this._FechaEgreso.Width = 66;
            // 
            // _ImporteEgreso
            // 
            this._ImporteEgreso.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this._ImporteEgreso.DataPropertyName = "_ImporteEgreso";
            this._ImporteEgreso.HeaderText = "Importe";
            this._ImporteEgreso.Name = "_ImporteEgreso";
            this._ImporteEgreso.ReadOnly = true;
            this._ImporteEgreso.Width = 74;
            // 
            // _NotaEgreso
            // 
            this._NotaEgreso.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this._NotaEgreso.DataPropertyName = "_NotaEgreso";
            this._NotaEgreso.HeaderText = "Nota";
            this._NotaEgreso.Name = "_NotaEgreso";
            this._NotaEgreso.ReadOnly = true;
            this._NotaEgreso.Width = 58;
            // 
            // _TipoEgreso
            // 
            this._TipoEgreso.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._TipoEgreso.DataPropertyName = "_TipoEgreso";
            this._TipoEgreso.HeaderText = "Tipo Egreso";
            this._TipoEgreso.Name = "_TipoEgreso";
            this._TipoEgreso.ReadOnly = true;
            // 
            // tabMoviles
            // 
            this.tabMoviles.Controls.Add(this.btnImprimirMoviles);
            this.tabMoviles.Controls.Add(this.dtgMoviles);
            this.tabMoviles.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabMoviles.Location = new System.Drawing.Point(4, 24);
            this.tabMoviles.Name = "tabMoviles";
            this.tabMoviles.Size = new System.Drawing.Size(847, 429);
            this.tabMoviles.TabIndex = 2;
            this.tabMoviles.Text = "Moviles";
            this.tabMoviles.UseVisualStyleBackColor = true;
            // 
            // btnImprimirMoviles
            // 
            this.btnImprimirMoviles.Location = new System.Drawing.Point(704, 391);
            this.btnImprimirMoviles.Name = "btnImprimirMoviles";
            this.btnImprimirMoviles.Size = new System.Drawing.Size(119, 23);
            this.btnImprimirMoviles.TabIndex = 54;
            this.btnImprimirMoviles.Text = "Imprimir";
            this.btnImprimirMoviles.UseVisualStyleBackColor = true;
            this.btnImprimirMoviles.Click += new System.EventHandler(this.btnImprimirMoviles_Click);
            // 
            // dtgMoviles
            // 
            this.dtgMoviles.AllowUserToAddRows = false;
            this.dtgMoviles.AllowUserToDeleteRows = false;
            this.dtgMoviles.AllowUserToResizeRows = false;
            this.dtgMoviles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgMoviles.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.FormaDePago,
            this.dataGridViewTextBoxColumn7});
            this.dtgMoviles.Location = new System.Drawing.Point(0, 0);
            this.dtgMoviles.Name = "dtgMoviles";
            this.dtgMoviles.ReadOnly = true;
            this.dtgMoviles.RowHeadersVisible = false;
            this.dtgMoviles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgMoviles.Size = new System.Drawing.Size(847, 385);
            this.dtgMoviles.TabIndex = 52;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "_IdMovil";
            this.dataGridViewTextBoxColumn1.HeaderText = "Id";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Visible = false;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn4.DataPropertyName = "_FechaMovil";
            this.dataGridViewTextBoxColumn4.HeaderText = "Fecha";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.Width = 66;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn5.DataPropertyName = "_ImporteMovil";
            this.dataGridViewTextBoxColumn5.HeaderText = "Importe";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.Width = 74;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn6.DataPropertyName = "_ConceptoMovil";
            this.dataGridViewTextBoxColumn6.HeaderText = "Concepto";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            this.dataGridViewTextBoxColumn6.Width = 84;
            // 
            // FormaDePago
            // 
            this.FormaDePago.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.FormaDePago.DataPropertyName = "_FormaDePagoMovil";
            this.FormaDePago.HeaderText = "Forma De Pago";
            this.FormaDePago.Name = "FormaDePago";
            this.FormaDePago.ReadOnly = true;
            this.FormaDePago.Width = 83;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn7.DataPropertyName = "_ApellidoMovil";
            this.dataGridViewTextBoxColumn7.HeaderText = "Apellido";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // tabVentas
            // 
            this.tabVentas.Controls.Add(this.btnImprimirVentas);
            this.tabVentas.Controls.Add(this.dtgVentas);
            this.tabVentas.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabVentas.Location = new System.Drawing.Point(4, 24);
            this.tabVentas.Name = "tabVentas";
            this.tabVentas.Size = new System.Drawing.Size(847, 429);
            this.tabVentas.TabIndex = 3;
            this.tabVentas.Text = "Ventas";
            this.tabVentas.UseVisualStyleBackColor = true;
            // 
            // btnImprimirVentas
            // 
            this.btnImprimirVentas.Location = new System.Drawing.Point(704, 388);
            this.btnImprimirVentas.Name = "btnImprimirVentas";
            this.btnImprimirVentas.Size = new System.Drawing.Size(119, 23);
            this.btnImprimirVentas.TabIndex = 55;
            this.btnImprimirVentas.Text = "Imprimir";
            this.btnImprimirVentas.UseVisualStyleBackColor = true;
            this.btnImprimirVentas.Click += new System.EventHandler(this.btnImprimirVentas_Click);
            // 
            // dtgVentas
            // 
            this.dtgVentas.AllowUserToAddRows = false;
            this.dtgVentas.AllowUserToDeleteRows = false;
            this.dtgVentas.AllowUserToResizeRows = false;
            this.dtgVentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgVentas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9,
            this.dataGridViewTextBoxColumn10,
            this.dataGridViewTextBoxColumn11});
            this.dtgVentas.Location = new System.Drawing.Point(0, 0);
            this.dtgVentas.Name = "dtgVentas";
            this.dtgVentas.ReadOnly = true;
            this.dtgVentas.RowHeadersVisible = false;
            this.dtgVentas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgVentas.Size = new System.Drawing.Size(847, 382);
            this.dtgVentas.TabIndex = 52;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "_IdVenta";
            this.dataGridViewTextBoxColumn8.HeaderText = "Id";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            this.dataGridViewTextBoxColumn8.Visible = false;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn9.DataPropertyName = "_FechaVenta";
            this.dataGridViewTextBoxColumn9.HeaderText = "Fecha";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            this.dataGridViewTextBoxColumn9.Width = 66;
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn10.DataPropertyName = "_ImporteVenta";
            this.dataGridViewTextBoxColumn10.HeaderText = "Importe";
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.ReadOnly = true;
            this.dataGridViewTextBoxColumn10.Width = 74;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn11.DataPropertyName = "_FormaDePagoVenta";
            this.dataGridViewTextBoxColumn11.HeaderText = "Forma De Pago";
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.ReadOnly = true;
            this.dataGridViewTextBoxColumn11.Width = 83;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(628, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 15);
            this.label1.TabIndex = 38;
            this.label1.Text = "Monto Inicial: ";
            // 
            // lblMontoInicial
            // 
            this.lblMontoInicial.AutoSize = true;
            this.lblMontoInicial.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMontoInicial.Location = new System.Drawing.Point(717, 18);
            this.lblMontoInicial.Name = "lblMontoInicial";
            this.lblMontoInicial.Size = new System.Drawing.Size(27, 15);
            this.lblMontoInicial.TabIndex = 39;
            this.lblMontoInicial.Text = "$ 0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(628, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 15);
            this.label2.TabIndex = 40;
            this.label2.Text = "Monto Final: ";
            // 
            // lblMontoFinal
            // 
            this.lblMontoFinal.AutoSize = true;
            this.lblMontoFinal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMontoFinal.Location = new System.Drawing.Point(717, 34);
            this.lblMontoFinal.Name = "lblMontoFinal";
            this.lblMontoFinal.Size = new System.Drawing.Size(27, 15);
            this.lblMontoFinal.TabIndex = 41;
            this.lblMontoFinal.Text = "$ 0";
            // 
            // lblFechaApertura
            // 
            this.lblFechaApertura.AutoSize = true;
            this.lblFechaApertura.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaApertura.Location = new System.Drawing.Point(138, 21);
            this.lblFechaApertura.Name = "lblFechaApertura";
            this.lblFechaApertura.Size = new System.Drawing.Size(0, 15);
            this.lblFechaApertura.TabIndex = 42;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(355, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 18);
            this.label3.TabIndex = 43;
            this.label3.Text = "Cierre:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(16, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(122, 18);
            this.label4.TabIndex = 44;
            this.label4.Text = "CAJA Apertura:";
            // 
            // lblFechaCierre
            // 
            this.lblFechaCierre.AutoSize = true;
            this.lblFechaCierre.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaCierre.Location = new System.Drawing.Point(420, 22);
            this.lblFechaCierre.Name = "lblFechaCierre";
            this.lblFechaCierre.Size = new System.Drawing.Size(0, 15);
            this.lblFechaCierre.TabIndex = 45;
            // 
            // frmMovimientosXCaja
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(891, 560);
            this.Controls.Add(this.lblFechaCierre);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblFechaApertura);
            this.Controls.Add(this.lblMontoFinal);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblMontoInicial);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tabControl1);
            this.Name = "frmMovimientosXCaja";
            this.Text = "Movimientos por Caja";
            this.tabControl1.ResumeLayout(false);
            this.tabIngresos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgIngresos)).EndInit();
            this.tabGastos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgGastos)).EndInit();
            this.tabMoviles.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgMoviles)).EndInit();
            this.tabVentas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgVentas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabIngresos;
        private System.Windows.Forms.TabPage tabGastos;
        private System.Windows.Forms.TabPage tabMoviles;
        private System.Windows.Forms.TabPage tabVentas;
        private System.Windows.Forms.DataGridView dtgIngresos;
        private System.Windows.Forms.DataGridViewTextBoxColumn _IdIngreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn _FechaIngreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn _NotaIngreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridView dtgGastos;
        private System.Windows.Forms.DataGridViewTextBoxColumn _IdEgreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn _FechaEgreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn _ImporteEgreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn _NotaEgreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn _TipoEgreso;
        private System.Windows.Forms.DataGridView dtgMoviles;
        private System.Windows.Forms.DataGridView dtgVentas;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblMontoInicial;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblMontoFinal;
        private System.Windows.Forms.Label lblFechaApertura;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblFechaCierre;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn FormaDePago;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.Button btnImprimirIngresos;
        private System.Windows.Forms.Button btnImprimirGastos;
        private System.Windows.Forms.Button btnImprimirMoviles;
        private System.Windows.Forms.Button btnImprimirVentas;
    }
}