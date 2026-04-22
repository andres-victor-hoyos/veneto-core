namespace VenetoDigital.UI.Deposito
{
    partial class frmActualizarStockExcel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmActualizarStockExcel));
            this.openCargarExcelDialog = new System.Windows.Forms.OpenFileDialog();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtgNuevoStockEnExcel = new System.Windows.Forms.DataGridView();
            this.dtgStockActual = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblCantProdExcel = new System.Windows.Forms.Label();
            this.lblCantProdSistema = new System.Windows.Forms.Label();
            this.lblCantActualizados = new System.Windows.Forms.Label();
            this.lblCantNoEncontrada = new System.Windows.Forms.Label();
            this.lblCantNoActualizada = new System.Windows.Forms.Label();
            this.lblRepetidos = new System.Windows.Forms.Label();
            this.lblCantEliminada = new System.Windows.Forms.Label();
            this.btnVerNoEncontradosYDuplicados = new System.Windows.Forms.Button();
            this.btnTotales = new System.Windows.Forms.Button();
            this.btnQuitarDeStock = new System.Windows.Forms.Button();
            this.btnSumarAStock = new System.Windows.Forms.Button();
            this.btnCargarExcel = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgNuevoStockEnExcel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgStockActual)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // openCargarExcelDialog
            // 
            this.openCargarExcelDialog.FileName = "openCargarExcelDialog";
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox1.Controls.Add(this.dtgNuevoStockEnExcel);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 88);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(468, 726);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Nuevo Stock en Excel";
            // 
            // dtgNuevoStockEnExcel
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgNuevoStockEnExcel.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgNuevoStockEnExcel.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgNuevoStockEnExcel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgNuevoStockEnExcel.Location = new System.Drawing.Point(3, 16);
            this.dtgNuevoStockEnExcel.Name = "dtgNuevoStockEnExcel";
            this.dtgNuevoStockEnExcel.ReadOnly = true;
            this.dtgNuevoStockEnExcel.Size = new System.Drawing.Size(462, 707);
            this.dtgNuevoStockEnExcel.TabIndex = 5;
            // 
            // dtgStockActual
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgStockActual.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dtgStockActual.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgStockActual.DefaultCellStyle = dataGridViewCellStyle3;
            this.dtgStockActual.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgStockActual.Location = new System.Drawing.Point(3, 16);
            this.dtgStockActual.Name = "dtgStockActual";
            this.dtgStockActual.ReadOnly = true;
            this.dtgStockActual.Size = new System.Drawing.Size(462, 711);
            this.dtgStockActual.TabIndex = 5;
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox2.Controls.Add(this.dtgStockActual);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(544, 84);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(468, 730);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Stock Actual";
            // 
            // lblCantProdExcel
            // 
            this.lblCantProdExcel.AutoSize = true;
            this.lblCantProdExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantProdExcel.Location = new System.Drawing.Point(291, 55);
            this.lblCantProdExcel.Name = "lblCantProdExcel";
            this.lblCantProdExcel.Size = new System.Drawing.Size(0, 17);
            this.lblCantProdExcel.TabIndex = 7;
            // 
            // lblCantProdSistema
            // 
            this.lblCantProdSistema.AutoSize = true;
            this.lblCantProdSistema.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantProdSistema.Location = new System.Drawing.Point(550, 61);
            this.lblCantProdSistema.Name = "lblCantProdSistema";
            this.lblCantProdSistema.Size = new System.Drawing.Size(0, 17);
            this.lblCantProdSistema.TabIndex = 8;
            // 
            // lblCantActualizados
            // 
            this.lblCantActualizados.AutoSize = true;
            this.lblCantActualizados.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantActualizados.Location = new System.Drawing.Point(490, 430);
            this.lblCantActualizados.Name = "lblCantActualizados";
            this.lblCantActualizados.Size = new System.Drawing.Size(0, 17);
            this.lblCantActualizados.TabIndex = 9;
            // 
            // lblCantNoEncontrada
            // 
            this.lblCantNoEncontrada.AutoSize = true;
            this.lblCantNoEncontrada.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantNoEncontrada.Location = new System.Drawing.Point(843, 64);
            this.lblCantNoEncontrada.Name = "lblCantNoEncontrada";
            this.lblCantNoEncontrada.Size = new System.Drawing.Size(0, 17);
            this.lblCantNoEncontrada.TabIndex = 17;
            // 
            // lblCantNoActualizada
            // 
            this.lblCantNoActualizada.AutoSize = true;
            this.lblCantNoActualizada.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantNoActualizada.Location = new System.Drawing.Point(493, 460);
            this.lblCantNoActualizada.Name = "lblCantNoActualizada";
            this.lblCantNoActualizada.Size = new System.Drawing.Size(0, 17);
            this.lblCantNoActualizada.TabIndex = 16;
            // 
            // lblRepetidos
            // 
            this.lblRepetidos.AutoSize = true;
            this.lblRepetidos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRepetidos.Location = new System.Drawing.Point(550, 31);
            this.lblRepetidos.Name = "lblRepetidos";
            this.lblRepetidos.Size = new System.Drawing.Size(0, 17);
            this.lblRepetidos.TabIndex = 18;
            // 
            // lblCantEliminada
            // 
            this.lblCantEliminada.AutoSize = true;
            this.lblCantEliminada.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantEliminada.Location = new System.Drawing.Point(490, 582);
            this.lblCantEliminada.Name = "lblCantEliminada";
            this.lblCantEliminada.Size = new System.Drawing.Size(0, 17);
            this.lblCantEliminada.TabIndex = 20;
            // 
            // btnVerNoEncontradosYDuplicados
            // 
            this.btnVerNoEncontradosYDuplicados.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnVerNoEncontradosYDuplicados.ForeColor = System.Drawing.Color.Red;
            this.btnVerNoEncontradosYDuplicados.Image = global::VenetoDigital.UI.Properties.Resources._85324_file_warning_icon;
            this.btnVerNoEncontradosYDuplicados.Location = new System.Drawing.Point(846, 18);
            this.btnVerNoEncontradosYDuplicados.Name = "btnVerNoEncontradosYDuplicados";
            this.btnVerNoEncontradosYDuplicados.Size = new System.Drawing.Size(153, 43);
            this.btnVerNoEncontradosYDuplicados.TabIndex = 24;
            this.btnVerNoEncontradosYDuplicados.Tag = "";
            this.btnVerNoEncontradosYDuplicados.Text = "No Encontrados y Duplicados";
            this.btnVerNoEncontradosYDuplicados.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnVerNoEncontradosYDuplicados.UseVisualStyleBackColor = true;
            this.btnVerNoEncontradosYDuplicados.Click += new System.EventHandler(this.btnVerNoEncontradosYDuplicados_Click);
            // 
            // btnTotales
            // 
            this.btnTotales.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTotales.Image = global::VenetoDigital.UI.Properties.Resources.Totales1;
            this.btnTotales.Location = new System.Drawing.Point(493, 25);
            this.btnTotales.Name = "btnTotales";
            this.btnTotales.Size = new System.Drawing.Size(45, 55);
            this.btnTotales.TabIndex = 23;
            this.btnTotales.Tag = "";
            this.btnTotales.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnTotales.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTotales.UseVisualStyleBackColor = true;
            this.btnTotales.Click += new System.EventHandler(this.btnTotales_Click);
            // 
            // btnQuitarDeStock
            // 
            this.btnQuitarDeStock.Enabled = false;
            this.btnQuitarDeStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuitarDeStock.Image = global::VenetoDigital.UI.Properties.Resources._61439_minus_icon;
            this.btnQuitarDeStock.Location = new System.Drawing.Point(484, 509);
            this.btnQuitarDeStock.Name = "btnQuitarDeStock";
            this.btnQuitarDeStock.Size = new System.Drawing.Size(54, 53);
            this.btnQuitarDeStock.TabIndex = 19;
            this.btnQuitarDeStock.Tag = "";
            this.btnQuitarDeStock.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnQuitarDeStock.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQuitarDeStock.UseVisualStyleBackColor = true;
            this.btnQuitarDeStock.Click += new System.EventHandler(this.btnQuitarDeStock_Click);
            // 
            // btnSumarAStock
            // 
            this.btnSumarAStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSumarAStock.Image = global::VenetoDigital.UI.Properties.Resources.MasAdd;
            this.btnSumarAStock.Location = new System.Drawing.Point(484, 360);
            this.btnSumarAStock.Name = "btnSumarAStock";
            this.btnSumarAStock.Size = new System.Drawing.Size(54, 53);
            this.btnSumarAStock.TabIndex = 4;
            this.btnSumarAStock.Tag = "";
            this.btnSumarAStock.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnSumarAStock.UseVisualStyleBackColor = true;
            this.btnSumarAStock.Click += new System.EventHandler(this.btnSumarAStock_Click);
            // 
            // btnCargarExcel
            // 
            this.btnCargarExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCargarExcel.Image = global::VenetoDigital.UI.Properties.Resources._2993694_brand_brands_excel_logo_logos_icon__1_;
            this.btnCargarExcel.Location = new System.Drawing.Point(12, 25);
            this.btnCargarExcel.Name = "btnCargarExcel";
            this.btnCargarExcel.Size = new System.Drawing.Size(153, 43);
            this.btnCargarExcel.TabIndex = 1;
            this.btnCargarExcel.Tag = "";
            this.btnCargarExcel.Text = "Cargar Excel";
            this.btnCargarExcel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCargarExcel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCargarExcel.UseVisualStyleBackColor = true;
            this.btnCargarExcel.Click += new System.EventHandler(this.btnCargarExcel_Click);
            // 
            // frmActualizarStockExcel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1025, 826);
            this.Controls.Add(this.btnVerNoEncontradosYDuplicados);
            this.Controls.Add(this.btnTotales);
            this.Controls.Add(this.lblCantEliminada);
            this.Controls.Add(this.btnQuitarDeStock);
            this.Controls.Add(this.lblRepetidos);
            this.Controls.Add(this.lblCantNoEncontrada);
            this.Controls.Add(this.lblCantNoActualizada);
            this.Controls.Add(this.lblCantActualizados);
            this.Controls.Add(this.lblCantProdSistema);
            this.Controls.Add(this.lblCantProdExcel);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btnSumarAStock);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnCargarExcel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmActualizarStockExcel";
            this.Text = "Actualizar Stock desde Excel";
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgNuevoStockEnExcel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgStockActual)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnCargarExcel;
        private System.Windows.Forms.OpenFileDialog openCargarExcelDialog;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dtgNuevoStockEnExcel;
        private System.Windows.Forms.Button btnSumarAStock;
        private System.Windows.Forms.DataGridView dtgStockActual;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblCantProdExcel;
        private System.Windows.Forms.Label lblCantProdSistema;
        private System.Windows.Forms.Label lblCantActualizados;
        private System.Windows.Forms.Label lblCantNoEncontrada;
        private System.Windows.Forms.Label lblCantNoActualizada;
        private System.Windows.Forms.Label lblRepetidos;
        private System.Windows.Forms.Button btnQuitarDeStock;
        private System.Windows.Forms.Label lblCantEliminada;
        private System.Windows.Forms.Button btnTotales;
        private System.Windows.Forms.Button btnVerNoEncontradosYDuplicados;
    }
}