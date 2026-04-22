namespace VenetoDigital.UI.Pedidos
{
    partial class frmPedidoPromoSeleccion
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
            this.lblNombre = new System.Windows.Forms.Label();
            this.gbGustos = new System.Windows.Forms.GroupBox();
            this.dtgSeleccionados = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.gbProductos = new System.Windows.Forms.GroupBox();
            this.dtgDisponibles = new System.Windows.Forms.DataGridView();
            this._Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NombreGusto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Producto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Es_a_Granel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrecioDelivery = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnMenos = new System.Windows.Forms.Button();
            this.btnMas = new System.Windows.Forms.Button();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.gbGustos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgSeleccionados)).BeginInit();
            this.gbProductos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgDisponibles)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNombre
            // 
            this.lblNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(12, 9);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(633, 26);
            this.lblNombre.TabIndex = 21;
            this.lblNombre.Text = "Nombre Promo";
            // 
            // gbGustos
            // 
            this.gbGustos.Controls.Add(this.dtgSeleccionados);
            this.gbGustos.Location = new System.Drawing.Point(350, 38);
            this.gbGustos.Name = "gbGustos";
            this.gbGustos.Size = new System.Drawing.Size(302, 409);
            this.gbGustos.TabIndex = 42;
            this.gbGustos.TabStop = false;
            this.gbGustos.Text = "Seleccionados";
            // 
            // dtgSeleccionados
            // 
            this.dtgSeleccionados.AllowUserToAddRows = false;
            this.dtgSeleccionados.AllowUserToDeleteRows = false;
            this.dtgSeleccionados.AllowUserToResizeColumns = false;
            this.dtgSeleccionados.AllowUserToResizeRows = false;
            this.dtgSeleccionados.BackgroundColor = System.Drawing.Color.White;
            this.dtgSeleccionados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgSeleccionados.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2});
            this.dtgSeleccionados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgSeleccionados.Location = new System.Drawing.Point(3, 16);
            this.dtgSeleccionados.MultiSelect = false;
            this.dtgSeleccionados.Name = "dtgSeleccionados";
            this.dtgSeleccionados.ReadOnly = true;
            this.dtgSeleccionados.RowHeadersVisible = false;
            this.dtgSeleccionados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgSeleccionados.Size = new System.Drawing.Size(296, 390);
            this.dtgSeleccionados.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn1.DataPropertyName = "_Nombre";
            this.dataGridViewTextBoxColumn1.HeaderText = "Nombre";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "_Id";
            this.dataGridViewTextBoxColumn2.HeaderText = "_Id";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Visible = false;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.Location = new System.Drawing.Point(403, 453);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(108, 23);
            this.btnCancelar.TabIndex = 44;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnAceptar
            // 
            this.btnAceptar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAceptar.Location = new System.Drawing.Point(517, 453);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(135, 23);
            this.btnAceptar.TabIndex = 43;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // gbProductos
            // 
            this.gbProductos.Controls.Add(this.dtgDisponibles);
            this.gbProductos.Location = new System.Drawing.Point(12, 38);
            this.gbProductos.Name = "gbProductos";
            this.gbProductos.Size = new System.Drawing.Size(288, 406);
            this.gbProductos.TabIndex = 45;
            this.gbProductos.TabStop = false;
            this.gbProductos.Text = "Disponibles";
            // 
            // dtgDisponibles
            // 
            this.dtgDisponibles.AllowUserToAddRows = false;
            this.dtgDisponibles.AllowUserToDeleteRows = false;
            this.dtgDisponibles.AllowUserToResizeColumns = false;
            this.dtgDisponibles.AllowUserToResizeRows = false;
            this.dtgDisponibles.BackgroundColor = System.Drawing.Color.White;
            this.dtgDisponibles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgDisponibles.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._Nombre,
            this._Id});
            this.dtgDisponibles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgDisponibles.Location = new System.Drawing.Point(3, 16);
            this.dtgDisponibles.MultiSelect = false;
            this.dtgDisponibles.Name = "dtgDisponibles";
            this.dtgDisponibles.ReadOnly = true;
            this.dtgDisponibles.RowHeadersVisible = false;
            this.dtgDisponibles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgDisponibles.Size = new System.Drawing.Size(282, 387);
            this.dtgDisponibles.TabIndex = 0;
            // 
            // _Nombre
            // 
            this._Nombre.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._Nombre.DataPropertyName = "_Nombre";
            this._Nombre.HeaderText = "Nombre";
            this._Nombre.Name = "_Nombre";
            this._Nombre.ReadOnly = true;
            // 
            // _Id
            // 
            this._Id.DataPropertyName = "_Id";
            this._Id.HeaderText = "_Id";
            this._Id.Name = "_Id";
            this._Id.ReadOnly = true;
            this._Id.Visible = false;
            // 
            // NombreGusto
            // 
            this.NombreGusto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.NombreGusto.DataPropertyName = "Nombre";
            this.NombreGusto.HeaderText = "Gusto";
            this.NombreGusto.Name = "NombreGusto";
            this.NombreGusto.ReadOnly = true;
            // 
            // Producto
            // 
            this.Producto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Producto.DataPropertyName = "Nombre";
            this.Producto.HeaderText = "Producto";
            this.Producto.Name = "Producto";
            this.Producto.ReadOnly = true;
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "Id";
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            this.Id.Visible = false;
            this.Id.Width = 41;
            // 
            // Es_a_Granel
            // 
            this.Es_a_Granel.DataPropertyName = "Es_a_Granel";
            this.Es_a_Granel.HeaderText = "granel";
            this.Es_a_Granel.Name = "Es_a_Granel";
            this.Es_a_Granel.ReadOnly = true;
            this.Es_a_Granel.Visible = false;
            this.Es_a_Granel.Width = 61;
            // 
            // PrecioDelivery
            // 
            this.PrecioDelivery.HeaderText = "PrecioDelivery";
            this.PrecioDelivery.Name = "PrecioDelivery";
            this.PrecioDelivery.ReadOnly = true;
            this.PrecioDelivery.Visible = false;
            // 
            // btnMenos
            // 
            this.btnMenos.Image = global::VenetoDigital.UI.Properties.Resources._165;
            this.btnMenos.Location = new System.Drawing.Point(303, 128);
            this.btnMenos.Name = "btnMenos";
            this.btnMenos.Size = new System.Drawing.Size(40, 23);
            this.btnMenos.TabIndex = 47;
            this.btnMenos.UseVisualStyleBackColor = true;
            this.btnMenos.Click += new System.EventHandler(this.btnMenos_Click);
            // 
            // btnMas
            // 
            this.btnMas.Image = global::VenetoDigital.UI.Properties.Resources._167;
            this.btnMas.Location = new System.Drawing.Point(303, 90);
            this.btnMas.Name = "btnMas";
            this.btnMas.Size = new System.Drawing.Size(40, 23);
            this.btnMas.TabIndex = 46;
            this.btnMas.UseVisualStyleBackColor = true;
            this.btnMas.Click += new System.EventHandler(this.btnMas_Click);
            // 
            // lblCantidad
            // 
            this.lblCantidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidad.Location = new System.Drawing.Point(15, 453);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(282, 26);
            this.lblCantidad.TabIndex = 48;
            this.lblCantidad.Text = "CANTIDAD:";
            // 
            // frmPedidoPromoSeleccion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(664, 488);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.btnMenos);
            this.Controls.Add(this.btnMas);
            this.Controls.Add(this.gbProductos);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.gbGustos);
            this.Controls.Add(this.lblNombre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmPedidoPromoSeleccion";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmPedidoPromo_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmPedidoPromo_KeyDown);
            this.gbGustos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgSeleccionados)).EndInit();
            this.gbProductos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgDisponibles)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.GroupBox gbGustos;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.GroupBox gbProductos;
        private System.Windows.Forms.DataGridViewTextBoxColumn NombreGusto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Producto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Es_a_Granel;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrecioDelivery;
        private System.Windows.Forms.Button btnMas;
        private System.Windows.Forms.Button btnMenos;
        private System.Windows.Forms.DataGridView dtgDisponibles;
        private System.Windows.Forms.DataGridView dtgSeleccionados;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Id;
        private System.Windows.Forms.Label lblCantidad;
    }
}