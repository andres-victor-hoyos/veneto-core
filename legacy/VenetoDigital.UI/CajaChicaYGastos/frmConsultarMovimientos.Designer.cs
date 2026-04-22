namespace VenetoDigital.UI.CajaChicaYGastos
{
    partial class frmConsultarMovimientosCaja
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnFiltrarXFechas = new System.Windows.Forms.Button();
            this.dtpFechaDesde = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpFechaHasta = new System.Windows.Forms.DateTimePicker();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgCajas = new System.Windows.Forms.DataGridView();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.IdCaja = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._FechaEgreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._ImporteEgreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._NotaEgreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Gastos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Ingresos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Ventas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._MontoFinal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgCajas)).BeginInit();
            this.SuspendLayout();
            // 
            // btnFiltrarXFechas
            // 
            this.btnFiltrarXFechas.Location = new System.Drawing.Point(72, 90);
            this.btnFiltrarXFechas.Name = "btnFiltrarXFechas";
            this.btnFiltrarXFechas.Size = new System.Drawing.Size(135, 23);
            this.btnFiltrarXFechas.TabIndex = 30;
            this.btnFiltrarXFechas.Text = "Filtrar por fechas";
            this.btnFiltrarXFechas.UseVisualStyleBackColor = true;
            this.btnFiltrarXFechas.Click += new System.EventHandler(this.button1_Click);
            // 
            // dtpFechaDesde
            // 
            this.dtpFechaDesde.CustomFormat = "dd\'/\'MM\'/\'yyyy hh\':\'mm tt";
            this.dtpFechaDesde.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFechaDesde.Location = new System.Drawing.Point(51, 12);
            this.dtpFechaDesde.Name = "dtpFechaDesde";
            this.dtpFechaDesde.Size = new System.Drawing.Size(156, 20);
            this.dtpFechaDesde.TabIndex = 29;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 13);
            this.label2.TabIndex = 28;
            this.label2.Text = "Desde";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 27;
            this.label1.Text = "Hasta";
            // 
            // dtpFechaHasta
            // 
            this.dtpFechaHasta.CustomFormat = "dd\'/\'MM\'/\'yyyy hh\':\'mm tt";
            this.dtpFechaHasta.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFechaHasta.Location = new System.Drawing.Point(51, 38);
            this.dtpFechaHasta.Name = "dtpFechaHasta";
            this.dtpFechaHasta.Size = new System.Drawing.Size(156, 20);
            this.dtpFechaHasta.TabIndex = 26;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.dgCajas);
            this.groupBox1.Location = new System.Drawing.Point(12, 119);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(842, 434);
            this.groupBox1.TabIndex = 36;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Cajas";
            // 
            // dgCajas
            // 
            this.dgCajas.AllowUserToAddRows = false;
            this.dgCajas.AllowUserToDeleteRows = false;
            this.dgCajas.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgCajas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgCajas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgCajas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IdCaja,
            this._FechaEgreso,
            this._ImporteEgreso,
            this._NotaEgreso,
            this._Gastos,
            this._Ingresos,
            this._Ventas,
            this._MontoFinal});
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgCajas.DefaultCellStyle = dataGridViewCellStyle7;
            this.dgCajas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgCajas.Location = new System.Drawing.Point(3, 16);
            this.dgCajas.Name = "dgCajas";
            this.dgCajas.ReadOnly = true;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgCajas.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgCajas.RowHeadersVisible = false;
            this.dgCajas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgCajas.Size = new System.Drawing.Size(836, 415);
            this.dgCajas.TabIndex = 49;
            this.dgCajas.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgCajas_CellMouseDoubleClick);
            // 
            // btnImprimir
            // 
            this.btnImprimir.Location = new System.Drawing.Point(713, 90);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(135, 23);
            this.btnImprimir.TabIndex = 37;
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.UseVisualStyleBackColor = true;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // IdCaja
            // 
            this.IdCaja.DataPropertyName = "_IdCaja";
            this.IdCaja.HeaderText = "Id";
            this.IdCaja.Name = "IdCaja";
            this.IdCaja.ReadOnly = true;
            this.IdCaja.Visible = false;
            // 
            // _FechaEgreso
            // 
            this._FechaEgreso.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._FechaEgreso.DataPropertyName = "_FechaApertura";
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.SkyBlue;
            this._FechaEgreso.DefaultCellStyle = dataGridViewCellStyle2;
            this._FechaEgreso.HeaderText = "Fecha Apertura";
            this._FechaEgreso.Name = "_FechaEgreso";
            this._FechaEgreso.ReadOnly = true;
            // 
            // _ImporteEgreso
            // 
            this._ImporteEgreso.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._ImporteEgreso.DataPropertyName = "_FechaCierre";
            this._ImporteEgreso.HeaderText = "Fecha Cierre";
            this._ImporteEgreso.Name = "_ImporteEgreso";
            this._ImporteEgreso.ReadOnly = true;
            // 
            // _NotaEgreso
            // 
            this._NotaEgreso.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._NotaEgreso.DataPropertyName = "_MontonInicial";
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.SkyBlue;
            this._NotaEgreso.DefaultCellStyle = dataGridViewCellStyle3;
            this._NotaEgreso.HeaderText = "Monto Inicial";
            this._NotaEgreso.Name = "_NotaEgreso";
            this._NotaEgreso.ReadOnly = true;
            // 
            // _Gastos
            // 
            this._Gastos.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._Gastos.DataPropertyName = "_Gastos";
            this._Gastos.HeaderText = "Gastos";
            this._Gastos.Name = "_Gastos";
            this._Gastos.ReadOnly = true;
            // 
            // _Ingresos
            // 
            this._Ingresos.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._Ingresos.DataPropertyName = "_Ingresos";
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.SkyBlue;
            this._Ingresos.DefaultCellStyle = dataGridViewCellStyle4;
            this._Ingresos.HeaderText = "Ingresos";
            this._Ingresos.Name = "_Ingresos";
            this._Ingresos.ReadOnly = true;
            // 
            // _Ventas
            // 
            this._Ventas.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._Ventas.DataPropertyName = "_Ventas";
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.SkyBlue;
            this._Ventas.DefaultCellStyle = dataGridViewCellStyle5;
            this._Ventas.HeaderText = "Ventas";
            this._Ventas.Name = "_Ventas";
            this._Ventas.ReadOnly = true;
            // 
            // _MontoFinal
            // 
            this._MontoFinal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._MontoFinal.DataPropertyName = "_MontoFinal";
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._MontoFinal.DefaultCellStyle = dataGridViewCellStyle6;
            this._MontoFinal.HeaderText = "Monto Final";
            this._MontoFinal.Name = "_MontoFinal";
            this._MontoFinal.ReadOnly = true;
            // 
            // frmConsultarMovimientosCaja
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(866, 555);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnFiltrarXFechas);
            this.Controls.Add(this.dtpFechaDesde);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtpFechaHasta);
            this.Name = "frmConsultarMovimientosCaja";
            this.ShowIcon = false;
            this.Text = "Consultar Movimientos Caja";
            this.Load += new System.EventHandler(this.frmConsultarMovimientosCaja_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgCajas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnFiltrarXFechas;
        private System.Windows.Forms.DateTimePicker dtpFechaDesde;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpFechaHasta;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgCajas;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdCaja;
        private System.Windows.Forms.DataGridViewTextBoxColumn _FechaEgreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn _ImporteEgreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn _NotaEgreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Gastos;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Ingresos;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Ventas;
        private System.Windows.Forms.DataGridViewTextBoxColumn _MontoFinal;
    }
}