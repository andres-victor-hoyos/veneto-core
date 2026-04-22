namespace VenetoDigital.UI
{
	partial class ABMBase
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
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.botonBarraAgregar = new System.Windows.Forms.ToolStripButton();
            this.botonBarraEditar = new System.Windows.Forms.ToolStripButton();
            this.botonBarraEliminar = new System.Windows.Forms.ToolStripButton();
            this.botonBarraImprimir = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.botonBarraAceptar = new System.Windows.Forms.ToolStripButton();
            this.botonBarraCancelar = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.botonBarraBuscar = new System.Windows.Forms.ToolStripButton();
            this.txtTextoBusqueda = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.panelEdicion = new System.Windows.Forms.Panel();
            this.panelInformacion = new System.Windows.Forms.Panel();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.Location = new System.Drawing.Point(0, 454);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(913, 22);
            this.statusStrip1.TabIndex = 0;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.botonBarraAgregar,
            this.botonBarraEditar,
            this.botonBarraEliminar,
            this.botonBarraImprimir,
            this.toolStripSeparator1,
            this.botonBarraAceptar,
            this.botonBarraCancelar,
            this.toolStripSeparator2,
            this.botonBarraBuscar,
            this.txtTextoBusqueda,
            this.toolStripSeparator3});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(913, 25);
            this.toolStrip1.TabIndex = 0;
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
            // botonBarraAceptar
            // 
            this.botonBarraAceptar.Image = global::VenetoDigital.UI.Properties.Resources.aceptar;
            this.botonBarraAceptar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.botonBarraAceptar.Name = "botonBarraAceptar";
            this.botonBarraAceptar.Size = new System.Drawing.Size(68, 22);
            this.botonBarraAceptar.Text = "Aceptar";
            this.botonBarraAceptar.Click += new System.EventHandler(this.botonBarraAceptar_Click);
            // 
            // botonBarraCancelar
            // 
            this.botonBarraCancelar.Image = global::VenetoDigital.UI.Properties.Resources.salir;
            this.botonBarraCancelar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.botonBarraCancelar.Name = "botonBarraCancelar";
            this.botonBarraCancelar.Size = new System.Drawing.Size(101, 22);
            this.botonBarraCancelar.Text = "Cancelar (Esc)";
            this.botonBarraCancelar.Click += new System.EventHandler(this.botonBarraCancelar_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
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
            this.txtTextoBusqueda.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTextoBusqueda.Name = "txtTextoBusqueda";
            this.txtTextoBusqueda.Size = new System.Drawing.Size(200, 25);
            this.txtTextoBusqueda.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTextoBusqueda_KeyDown);
            this.txtTextoBusqueda.Click += new System.EventHandler(this.txtTextoBusqueda_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // panelEdicion
            // 
            this.panelEdicion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelEdicion.BackColor = System.Drawing.SystemColors.Control;
            this.panelEdicion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelEdicion.Location = new System.Drawing.Point(0, 28);
            this.panelEdicion.Name = "panelEdicion";
            this.panelEdicion.Size = new System.Drawing.Size(901, 36);
            this.panelEdicion.TabIndex = 3;
            // 
            // panelInformacion
            // 
            this.panelInformacion.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelInformacion.BackColor = System.Drawing.SystemColors.Control;
            this.panelInformacion.Location = new System.Drawing.Point(0, 70);
            this.panelInformacion.Name = "panelInformacion";
            this.panelInformacion.Size = new System.Drawing.Size(901, 381);
            this.panelInformacion.TabIndex = 4;
            // 
            // ABMBase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(913, 476);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.panelEdicion);
            this.Controls.Add(this.panelInformacion);
            this.Name = "ABMBase";
            this.ShowIcon = false;
            this.Text = "VenetoDigital";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.ABMBase_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

        protected System.Windows.Forms.StatusStrip statusStrip1;
		protected System.Windows.Forms.ToolStripButton botonBarraEditar;
        protected System.Windows.Forms.ToolStripButton botonBarraEliminar;
		protected System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
		protected System.Windows.Forms.ToolStripButton botonBarraAceptar;
		protected System.Windows.Forms.ToolStripButton botonBarraCancelar;
        protected System.Windows.Forms.Panel panelInformacion;
        protected System.Windows.Forms.ToolStripButton botonBarraAgregar;
        protected System.Windows.Forms.Panel panelEdicion;
        protected System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton botonBarraImprimir;
        private System.Windows.Forms.ToolStripButton botonBarraBuscar;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        public System.Windows.Forms.ToolStripTextBox txtTextoBusqueda;
	}
}