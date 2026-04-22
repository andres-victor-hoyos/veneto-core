namespace VenetoDigital.UI.Pedidos
{
    partial class frmPedidoPromo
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
            this.lblNombre = new System.Windows.Forms.Label();
            this.gbGustos = new System.Windows.Forms.GroupBox();
            this.dtgGustos = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this._Gusto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.gbProductos = new System.Windows.Forms.GroupBox();
            this.dtgProductos = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.btnGustos = new System.Windows.Forms.Button();
            this.lblInfo = new System.Windows.Forms.Label();
            this.NombreGusto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Producto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Es_a_Granel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrecioDelivery = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._IdProd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Producto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Es_a_Granel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._PrecioMostrador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._PrecioDelivery = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbGustos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgGustos)).BeginInit();
            this.gbProductos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgProductos)).BeginInit();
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
            this.gbGustos.Controls.Add(this.dtgGustos);
            this.gbGustos.Location = new System.Drawing.Point(16, 276);
            this.gbGustos.Name = "gbGustos";
            this.gbGustos.Size = new System.Drawing.Size(636, 153);
            this.gbGustos.TabIndex = 42;
            this.gbGustos.TabStop = false;
            this.gbGustos.Text = "Gustos";
            // 
            // dtgGustos
            // 
            this.dtgGustos.AllowUserToAddRows = false;
            this.dtgGustos.AllowUserToDeleteRows = false;
            this.dtgGustos.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dtgGustos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgGustos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dtgGustos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgGustos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._Gusto});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgGustos.DefaultCellStyle = dataGridViewCellStyle2;
            this.dtgGustos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgGustos.Location = new System.Drawing.Point(3, 16);
            this.dtgGustos.MultiSelect = false;
            this.dtgGustos.Name = "dtgGustos";
            this.dtgGustos.ReadOnly = true;
            this.dtgGustos.RowHeadersVisible = false;
            this.dtgGustos.RowTemplate.Height = 20;
            this.dtgGustos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgGustos.Size = new System.Drawing.Size(630, 134);
            this.dtgGustos.TabIndex = 0;
            this.dtgGustos.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtgGustos_KeyDown);
            // 
            // _Gusto
            // 
            this._Gusto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._Gusto.DataPropertyName = "_Gusto";
            this._Gusto.HeaderText = "Gusto";
            this._Gusto.Name = "_Gusto";
            this._Gusto.ReadOnly = true;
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
            this.gbProductos.Controls.Add(this.dtgProductos);
            this.gbProductos.Location = new System.Drawing.Point(12, 38);
            this.gbProductos.Name = "gbProductos";
            this.gbProductos.Size = new System.Drawing.Size(636, 183);
            this.gbProductos.TabIndex = 45;
            this.gbProductos.TabStop = false;
            this.gbProductos.Text = "Productos";
            // 
            // dtgProductos
            // 
            this.dtgProductos.AllowUserToAddRows = false;
            this.dtgProductos.AllowUserToDeleteRows = false;
            this.dtgProductos.AllowUserToResizeRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dtgProductos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dtgProductos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dtgProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgProductos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._IdProd,
            this._Producto,
            this._Es_a_Granel,
            this._PrecioMostrador,
            this._PrecioDelivery});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgProductos.DefaultCellStyle = dataGridViewCellStyle4;
            this.dtgProductos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgProductos.Location = new System.Drawing.Point(3, 16);
            this.dtgProductos.MultiSelect = false;
            this.dtgProductos.Name = "dtgProductos";
            this.dtgProductos.ReadOnly = true;
            this.dtgProductos.RowHeadersVisible = false;
            this.dtgProductos.RowTemplate.Height = 20;
            this.dtgProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgProductos.Size = new System.Drawing.Size(630, 164);
            this.dtgProductos.TabIndex = 0;
            this.dtgProductos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgProductos_CellClick);
            // 
            // btnGustos
            // 
            this.btnGustos.Enabled = false;
            this.btnGustos.Location = new System.Drawing.Point(233, 227);
            this.btnGustos.Name = "btnGustos";
            this.btnGustos.Size = new System.Drawing.Size(170, 43);
            this.btnGustos.TabIndex = 46;
            this.btnGustos.Text = "Seleccionar Gustos";
            this.btnGustos.UseVisualStyleBackColor = true;
            this.btnGustos.Click += new System.EventHandler(this.btnGustos_Click);
            // 
            // lblInfo
            // 
            this.lblInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfo.ForeColor = System.Drawing.Color.Red;
            this.lblInfo.Location = new System.Drawing.Point(12, 432);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(257, 23);
            this.lblInfo.TabIndex = 47;
            this.lblInfo.Text = "Boton Suprimir/Delete para borrar gustos.";
            this.lblInfo.Visible = false;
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
            // _IdProd
            // 
            this._IdProd.DataPropertyName = "_IdProd";
            this._IdProd.HeaderText = "Id";
            this._IdProd.Name = "_IdProd";
            this._IdProd.ReadOnly = true;
            this._IdProd.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._IdProd.Visible = false;
            this._IdProd.Width = 22;
            // 
            // _Producto
            // 
            this._Producto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._Producto.DataPropertyName = "_Producto";
            this._Producto.HeaderText = "Producto";
            this._Producto.Name = "_Producto";
            this._Producto.ReadOnly = true;
            this._Producto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // _Es_a_Granel
            // 
            this._Es_a_Granel.DataPropertyName = "_Es_a_Granel";
            this._Es_a_Granel.HeaderText = "granel";
            this._Es_a_Granel.Name = "_Es_a_Granel";
            this._Es_a_Granel.ReadOnly = true;
            this._Es_a_Granel.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._Es_a_Granel.Visible = false;
            this._Es_a_Granel.Width = 42;
            // 
            // _PrecioMostrador
            // 
            this._PrecioMostrador.DataPropertyName = "_PrecioMostrador";
            this._PrecioMostrador.HeaderText = "PrecioMostrador";
            this._PrecioMostrador.Name = "_PrecioMostrador";
            this._PrecioMostrador.ReadOnly = true;
            this._PrecioMostrador.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._PrecioMostrador.Visible = false;
            this._PrecioMostrador.Width = 90;
            // 
            // _PrecioDelivery
            // 
            this._PrecioDelivery.DataPropertyName = "_PrecioDelivery";
            this._PrecioDelivery.HeaderText = "PrecioDelivery";
            this._PrecioDelivery.Name = "_PrecioDelivery";
            this._PrecioDelivery.ReadOnly = true;
            this._PrecioDelivery.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._PrecioDelivery.Visible = false;
            this._PrecioDelivery.Width = 81;
            // 
            // frmPedidoPromo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(664, 488);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.btnGustos);
            this.Controls.Add(this.gbProductos);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.gbGustos);
            this.Controls.Add(this.lblNombre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmPedidoPromo";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Promociones";
            this.Load += new System.EventHandler(this.frmPedidoPromo_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmPedidoPromo_KeyDown);
            this.gbGustos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgGustos)).EndInit();
            this.gbProductos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgProductos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.GroupBox gbGustos;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.GroupBox gbProductos;
        private System.Windows.Forms.Button btnGustos;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.DataGridViewTextBoxColumn NombreGusto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Producto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Es_a_Granel;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrecioDelivery;
        private ControlesVD.GrillaStandard dtgGustos;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Gusto;
        private ControlesVD.GrillaStandard dtgProductos;
        private System.Windows.Forms.DataGridViewTextBoxColumn _IdProd;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Producto;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Es_a_Granel;
        private System.Windows.Forms.DataGridViewTextBoxColumn _PrecioMostrador;
        private System.Windows.Forms.DataGridViewTextBoxColumn _PrecioDelivery;
    }
}