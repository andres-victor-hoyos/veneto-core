namespace VenetoDigital.UI.Informes
{
    partial class frmEstadisticas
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
            this.gbBusqueda = new System.Windows.Forms.GroupBox();
            this.rbAnual = new System.Windows.Forms.RadioButton();
            this.rbDiario = new System.Windows.Forms.RadioButton();
            this.rbMensual = new System.Windows.Forms.RadioButton();
            this.btnProductosVendidos = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpFechaHasta = new System.Windows.Forms.DateTimePicker();
            this.dtpFechaDesde = new System.Windows.Forms.DateTimePicker();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.cbListSistema = new System.Windows.Forms.CheckedListBox();
            this.label5 = new System.Windows.Forms.Label();
            this.chblist = new System.Windows.Forms.CheckedListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tvSubfamilias = new System.Windows.Forms.TreeView();
            this.dtphastaHoraRango = new System.Windows.Forms.DateTimePicker();
            this.dtpDesdeHoraRango = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.btnProductosPorRango = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpHastaRango = new System.Windows.Forms.DateTimePicker();
            this.dtpDesdeRango = new System.Windows.Forms.DateTimePicker();
            this.gbBusqueda.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbBusqueda
            // 
            this.gbBusqueda.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbBusqueda.Controls.Add(this.rbAnual);
            this.gbBusqueda.Controls.Add(this.rbDiario);
            this.gbBusqueda.Controls.Add(this.rbMensual);
            this.gbBusqueda.Controls.Add(this.btnProductosVendidos);
            this.gbBusqueda.Controls.Add(this.btnExportar);
            this.gbBusqueda.Controls.Add(this.label3);
            this.gbBusqueda.Controls.Add(this.label2);
            this.gbBusqueda.Controls.Add(this.dtpFechaHasta);
            this.gbBusqueda.Controls.Add(this.dtpFechaDesde);
            this.gbBusqueda.Location = new System.Drawing.Point(6, 6);
            this.gbBusqueda.Name = "gbBusqueda";
            this.gbBusqueda.Size = new System.Drawing.Size(739, 392);
            this.gbBusqueda.TabIndex = 5;
            this.gbBusqueda.TabStop = false;
            this.gbBusqueda.Text = "Buscar";
            // 
            // rbAnual
            // 
            this.rbAnual.AutoSize = true;
            this.rbAnual.Location = new System.Drawing.Point(415, 19);
            this.rbAnual.Name = "rbAnual";
            this.rbAnual.Size = new System.Drawing.Size(52, 17);
            this.rbAnual.TabIndex = 11;
            this.rbAnual.Text = "Anual";
            this.rbAnual.UseVisualStyleBackColor = true;
            this.rbAnual.CheckedChanged += new System.EventHandler(this.rbAnual_CheckedChanged);
            // 
            // rbDiario
            // 
            this.rbDiario.AutoSize = true;
            this.rbDiario.Location = new System.Drawing.Point(286, 19);
            this.rbDiario.Name = "rbDiario";
            this.rbDiario.Size = new System.Drawing.Size(52, 17);
            this.rbDiario.TabIndex = 10;
            this.rbDiario.Text = "Diario";
            this.rbDiario.UseVisualStyleBackColor = true;
            this.rbDiario.CheckedChanged += new System.EventHandler(this.rbDiario_CheckedChanged);
            // 
            // rbMensual
            // 
            this.rbMensual.AutoSize = true;
            this.rbMensual.Checked = true;
            this.rbMensual.Location = new System.Drawing.Point(344, 19);
            this.rbMensual.Name = "rbMensual";
            this.rbMensual.Size = new System.Drawing.Size(65, 17);
            this.rbMensual.TabIndex = 9;
            this.rbMensual.TabStop = true;
            this.rbMensual.Text = "Mensual";
            this.rbMensual.UseVisualStyleBackColor = true;
            this.rbMensual.CheckedChanged += new System.EventHandler(this.rbMensual_CheckedChanged);
            // 
            // btnProductosVendidos
            // 
            this.btnProductosVendidos.Image = global::VenetoDigital.UI.Iconos.CajaRegistradora;
            this.btnProductosVendidos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProductosVendidos.Location = new System.Drawing.Point(11, 172);
            this.btnProductosVendidos.Name = "btnProductosVendidos";
            this.btnProductosVendidos.Size = new System.Drawing.Size(149, 39);
            this.btnProductosVendidos.TabIndex = 8;
            this.btnProductosVendidos.Text = "Productos Vendidos";
            this.btnProductosVendidos.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnProductosVendidos.UseVisualStyleBackColor = true;
            this.btnProductosVendidos.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnExportar
            // 
            this.btnExportar.Image = global::VenetoDigital.UI.Iconos.precios;
            this.btnExportar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExportar.Location = new System.Drawing.Point(11, 114);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(149, 39);
            this.btnExportar.TabIndex = 7;
            this.btnExportar.Text = "Informe de ventas";
            this.btnExportar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExportar.UseVisualStyleBackColor = true;
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(397, 67);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Hasta:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(171, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Desde:";
            // 
            // dtpFechaHasta
            // 
            this.dtpFechaHasta.CustomFormat = "MM/yyyy";
            this.dtpFechaHasta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFechaHasta.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFechaHasta.Location = new System.Drawing.Point(441, 62);
            this.dtpFechaHasta.Name = "dtpFechaHasta";
            this.dtpFechaHasta.Size = new System.Drawing.Size(141, 22);
            this.dtpFechaHasta.TabIndex = 4;
            // 
            // dtpFechaDesde
            // 
            this.dtpFechaDesde.CustomFormat = "MM/yyyy";
            this.dtpFechaDesde.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFechaDesde.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFechaDesde.Location = new System.Drawing.Point(218, 62);
            this.dtpFechaDesde.Name = "dtpFechaDesde";
            this.dtpFechaDesde.Size = new System.Drawing.Size(141, 22);
            this.dtpFechaDesde.TabIndex = 3;
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(759, 430);
            this.tabControl1.TabIndex = 12;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.gbBusqueda);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(751, 404);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Informe";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.cbListSistema);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.chblist);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.panel1);
            this.tabPage2.Controls.Add(this.dtphastaHoraRango);
            this.tabPage2.Controls.Add(this.dtpDesdeHoraRango);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.btnProductosPorRango);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.dtpHastaRango);
            this.tabPage2.Controls.Add(this.dtpDesdeRango);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(751, 404);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Informe de productos por rango horario";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // cbListSistema
            // 
            this.cbListSistema.CheckOnClick = true;
            this.cbListSistema.FormattingEnabled = true;
            this.cbListSistema.Location = new System.Drawing.Point(7, 235);
            this.cbListSistema.Name = "cbListSistema";
            this.cbListSistema.Size = new System.Drawing.Size(312, 94);
            this.cbListSistema.TabIndex = 67;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(122, 221);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 13);
            this.label5.TabIndex = 66;
            this.label5.Text = "Sistema Receptivo:";
            // 
            // chblist
            // 
            this.chblist.CheckOnClick = true;
            this.chblist.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chblist.FormattingEnabled = true;
            this.chblist.Items.AddRange(new object[] {
            "Lunes",
            "Martes",
            "Miércoles",
            "Jueves",
            "Viernes",
            "Sabado",
            "Domingo"});
            this.chblist.Location = new System.Drawing.Point(7, 72);
            this.chblist.Name = "chblist";
            this.chblist.Size = new System.Drawing.Size(312, 140);
            this.chblist.TabIndex = 20;
            this.chblist.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.chblist_ItemCheck);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.BackColor = System.Drawing.Color.Turquoise;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(332, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(413, 20);
            this.label1.TabIndex = 19;
            this.label1.Text = "Seleccionar SubFamilia de Productos:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.tvSubfamilias);
            this.panel1.Location = new System.Drawing.Point(332, 34);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(413, 364);
            this.panel1.TabIndex = 18;
            // 
            // tvSubfamilias
            // 
            this.tvSubfamilias.CheckBoxes = true;
            this.tvSubfamilias.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvSubfamilias.Location = new System.Drawing.Point(0, 0);
            this.tvSubfamilias.Name = "tvSubfamilias";
            this.tvSubfamilias.Size = new System.Drawing.Size(413, 364);
            this.tvSubfamilias.TabIndex = 17;
            this.tvSubfamilias.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.tvSubfamilias_AfterCheck);
            // 
            // dtphastaHoraRango
            // 
            this.dtphastaHoraRango.CustomFormat = "HH:mm";
            this.dtphastaHoraRango.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtphastaHoraRango.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtphastaHoraRango.Location = new System.Drawing.Point(216, 34);
            this.dtphastaHoraRango.Name = "dtphastaHoraRango";
            this.dtphastaHoraRango.ShowUpDown = true;
            this.dtphastaHoraRango.Size = new System.Drawing.Size(103, 22);
            this.dtphastaHoraRango.TabIndex = 16;
            // 
            // dtpDesdeHoraRango
            // 
            this.dtpDesdeHoraRango.CustomFormat = "HH:mm";
            this.dtpDesdeHoraRango.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDesdeHoraRango.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDesdeHoraRango.Location = new System.Drawing.Point(106, 34);
            this.dtpDesdeHoraRango.Name = "dtpDesdeHoraRango";
            this.dtpDesdeHoraRango.ShowUpDown = true;
            this.dtpDesdeHoraRango.Size = new System.Drawing.Size(99, 22);
            this.dtpDesdeHoraRango.TabIndex = 15;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(4, 39);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(103, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "Hora Desde/ Hasta:";
            // 
            // btnProductosPorRango
            // 
            this.btnProductosPorRango.Image = global::VenetoDigital.UI.Iconos.Factura1;
            this.btnProductosPorRango.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProductosPorRango.Location = new System.Drawing.Point(7, 338);
            this.btnProductosPorRango.Name = "btnProductosPorRango";
            this.btnProductosPorRango.Size = new System.Drawing.Size(312, 39);
            this.btnProductosPorRango.TabIndex = 11;
            this.btnProductosPorRango.Text = "Ver Reporte";
            this.btnProductosPorRango.UseVisualStyleBackColor = true;
            this.btnProductosPorRango.Click += new System.EventHandler(this.btnProductosPorRango_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(30, 11);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(74, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Desde/Hasta:";
            // 
            // dtpHastaRango
            // 
            this.dtpHastaRango.CustomFormat = "dd/MM/yyyy";
            this.dtpHastaRango.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpHastaRango.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpHastaRango.Location = new System.Drawing.Point(216, 6);
            this.dtpHastaRango.Name = "dtpHastaRango";
            this.dtpHastaRango.Size = new System.Drawing.Size(103, 22);
            this.dtpHastaRango.TabIndex = 8;
            // 
            // dtpDesdeRango
            // 
            this.dtpDesdeRango.CustomFormat = "dd/MM/yyyy";
            this.dtpDesdeRango.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDesdeRango.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDesdeRango.Location = new System.Drawing.Point(106, 6);
            this.dtpDesdeRango.Name = "dtpDesdeRango";
            this.dtpDesdeRango.Size = new System.Drawing.Size(101, 22);
            this.dtpDesdeRango.TabIndex = 7;
            // 
            // frmEstadisticas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(783, 454);
            this.Controls.Add(this.tabControl1);
            this.Name = "frmEstadisticas";
            this.ShowIcon = false;
            this.Text = "Estadistica- Venta";
            this.Load += new System.EventHandler(this.frmEstadisticas_Load);
            this.gbBusqueda.ResumeLayout(false);
            this.gbBusqueda.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbBusqueda;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpFechaHasta;
        private System.Windows.Forms.DateTimePicker dtpFechaDesde;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.Button btnProductosVendidos;
        private System.Windows.Forms.RadioButton rbDiario;
        private System.Windows.Forms.RadioButton rbMensual;
        private System.Windows.Forms.RadioButton rbAnual;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btnProductosPorRango;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpHastaRango;
        private System.Windows.Forms.DateTimePicker dtpDesdeRango;
        private System.Windows.Forms.DateTimePicker dtphastaHoraRango;
        private System.Windows.Forms.DateTimePicker dtpDesdeHoraRango;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TreeView tvSubfamilias;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckedListBox chblist;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckedListBox cbListSistema;
    }
}