namespace VenetoDigital.UI.Mostrador
{
    partial class frmPuntoDeVenta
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPuntoDeVenta));
            this.btnCerrarTicket = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.dtgListado = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.esPromo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IdGuid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrecioModificado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Subtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnDelivery = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblImagenAdvertencia = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblProducto = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblPrecio = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.backgroundWorkerPedidos = new System.ComponentModel.BackgroundWorker();
            this.gbFotter = new System.Windows.Forms.GroupBox();
            this.dtgPedidos = new System.Windows.Forms.DataGridView();
            this._Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Cliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Telefono = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Domicilio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Precio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._FormaPago = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblImpresionTicket = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblf2 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblInfoDescuento = new System.Windows.Forms.Label();
            this.pbDetalle = new System.Windows.Forms.PictureBox();
            this.ttDetalle = new System.Windows.Forms.ToolTip(this.components);
            this.panel3 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.rbtUltimasVentas = new System.Windows.Forms.RichTextBox();
            this.cmbLista = new VenetoDigital.UI.ControlesVD.ComboBoxListaPrecios();
            this.txtCantidad = new VenetoDigital.UI.ControlesVD.TextBoxStandardOnlyNumbers();
            this.txtPrecio = new VenetoDigital.UI.ControlesVD.TextBoxStandardDecimals();
            this.txtCodProducto = new VenetoDigital.UI.ControlesVD.TextBoxStandardOnlyNumbers();
            this.label9 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).BeginInit();
            this.groupBox5.SuspendLayout();
            this.panel1.SuspendLayout();
            this.gbFotter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgPedidos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDetalle)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCerrarTicket
            // 
            this.btnCerrarTicket.BackColor = System.Drawing.Color.White;
            this.btnCerrarTicket.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrarTicket.Location = new System.Drawing.Point(4, 121);
            this.btnCerrarTicket.Margin = new System.Windows.Forms.Padding(4);
            this.btnCerrarTicket.Name = "btnCerrarTicket";
            this.btnCerrarTicket.Size = new System.Drawing.Size(119, 56);
            this.btnCerrarTicket.TabIndex = 3;
            this.btnCerrarTicket.TabStop = false;
            this.btnCerrarTicket.Text = "Cerrar Ticket";
            this.btnCerrarTicket.UseVisualStyleBackColor = false;
            this.btnCerrarTicket.Click += new System.EventHandler(this.btnCerrarTicket_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.White;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.Location = new System.Drawing.Point(4, 185);
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(119, 56);
            this.btnCancelar.TabIndex = 4;
            this.btnCancelar.TabStop = false;
            this.btnCancelar.Text = "Cancelar Ticket";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // dtgListado
            // 
            this.dtgListado.AllowUserToAddRows = false;
            this.dtgListado.AllowUserToDeleteRows = false;
            this.dtgListado.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.dtgListado.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgListado.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtgListado.BackgroundColor = System.Drawing.Color.White;
            this.dtgListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgListado.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.ColProducto,
            this.Cantidad,
            this.esPromo,
            this.IdGuid,
            this.PrecioModificado,
            this.Total,
            this.Subtotal});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgListado.DefaultCellStyle = dataGridViewCellStyle2;
            this.dtgListado.Location = new System.Drawing.Point(515, 113);
            this.dtgListado.Margin = new System.Windows.Forms.Padding(4);
            this.dtgListado.MultiSelect = false;
            this.dtgListado.Name = "dtgListado";
            this.dtgListado.ReadOnly = true;
            this.dtgListado.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dtgListado.RowHeadersVisible = false;
            this.dtgListado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgListado.Size = new System.Drawing.Size(453, 282);
            this.dtgListado.TabIndex = 3;
            this.dtgListado.Enter += new System.EventHandler(this.dtgListado_Enter);
            this.dtgListado.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtgListado_KeyDown);
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "Id";
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            this.Id.Visible = false;
            // 
            // ColProducto
            // 
            this.ColProducto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColProducto.DataPropertyName = "Producto";
            this.ColProducto.HeaderText = "Producto";
            this.ColProducto.Name = "ColProducto";
            this.ColProducto.ReadOnly = true;
            // 
            // Cantidad
            // 
            this.Cantidad.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.Cantidad.DataPropertyName = "Cantidad";
            this.Cantidad.HeaderText = "Cant.";
            this.Cantidad.Name = "Cantidad";
            this.Cantidad.ReadOnly = true;
            this.Cantidad.Width = 68;
            // 
            // esPromo
            // 
            this.esPromo.DataPropertyName = "esPromo";
            this.esPromo.HeaderText = "esPromo";
            this.esPromo.Name = "esPromo";
            this.esPromo.ReadOnly = true;
            this.esPromo.Visible = false;
            // 
            // IdGuid
            // 
            this.IdGuid.DataPropertyName = "IdGuid";
            this.IdGuid.HeaderText = "IdGuid";
            this.IdGuid.Name = "IdGuid";
            this.IdGuid.ReadOnly = true;
            this.IdGuid.Visible = false;
            // 
            // PrecioModificado
            // 
            this.PrecioModificado.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.PrecioModificado.DataPropertyName = "PrecioModificado";
            this.PrecioModificado.HeaderText = "PrecioModificado";
            this.PrecioModificado.Name = "PrecioModificado";
            this.PrecioModificado.ReadOnly = true;
            this.PrecioModificado.Visible = false;
            // 
            // Total
            // 
            this.Total.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Total.DataPropertyName = "PrecioUnitario";
            this.Total.HeaderText = "Precio Unitario";
            this.Total.Name = "Total";
            this.Total.ReadOnly = true;
            this.Total.Width = 131;
            // 
            // Subtotal
            // 
            this.Subtotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Subtotal.DataPropertyName = "SubTotal";
            this.Subtotal.HeaderText = "SubTotal";
            this.Subtotal.Name = "Subtotal";
            this.Subtotal.ReadOnly = true;
            this.Subtotal.Width = 92;
            // 
            // btnDelivery
            // 
            this.btnDelivery.BackColor = System.Drawing.Color.White;
            this.btnDelivery.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelivery.Location = new System.Drawing.Point(4, 249);
            this.btnDelivery.Margin = new System.Windows.Forms.Padding(4);
            this.btnDelivery.Name = "btnDelivery";
            this.btnDelivery.Size = new System.Drawing.Size(119, 56);
            this.btnDelivery.TabIndex = 29;
            this.btnDelivery.TabStop = false;
            this.btnDelivery.Text = "Delivery";
            this.btnDelivery.UseVisualStyleBackColor = false;
            this.btnDelivery.Click += new System.EventHandler(this.btnDelivery_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.lblStock);
            this.groupBox5.Controls.Add(this.lblImagenAdvertencia);
            this.groupBox5.Location = new System.Drawing.Point(374, 221);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(132, 50);
            this.groupBox5.TabIndex = 54;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Stock";
            // 
            // lblStock
            // 
            this.lblStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStock.Location = new System.Drawing.Point(37, 18);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(89, 23);
            this.lblStock.TabIndex = 0;
            this.lblStock.Text = "0";
            this.lblStock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblImagenAdvertencia
            // 
            this.lblImagenAdvertencia.Image = global::VenetoDigital.UI.Iconos.alert16x16;
            this.lblImagenAdvertencia.Location = new System.Drawing.Point(6, 18);
            this.lblImagenAdvertencia.Name = "lblImagenAdvertencia";
            this.lblImagenAdvertencia.Size = new System.Drawing.Size(25, 21);
            this.lblImagenAdvertencia.TabIndex = 55;
            this.lblImagenAdvertencia.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(208, 130);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(103, 20);
            this.label8.TabIndex = 12;
            this.label8.Text = "Lista Precios:";
            // 
            // lblProducto
            // 
            this.lblProducto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProducto.ForeColor = System.Drawing.Color.Black;
            this.lblProducto.Location = new System.Drawing.Point(130, 165);
            this.lblProducto.Name = "lblProducto";
            this.lblProducto.Size = new System.Drawing.Size(376, 45);
            this.lblProducto.TabIndex = 26;
            this.lblProducto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(180, 219);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 20);
            this.label5.TabIndex = 21;
            this.label5.Text = "Codigo:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(169, 249);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 20);
            this.label7.TabIndex = 25;
            this.label7.Text = "Cantidad:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(186, 284);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 20);
            this.label6.TabIndex = 23;
            this.label6.Text = "Precio:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(3, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 20);
            this.label1.TabIndex = 7;
            this.label1.Text = "Total:";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblPrecio);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(515, 13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(453, 100);
            this.panel1.TabIndex = 22;
            // 
            // lblPrecio
            // 
            this.lblPrecio.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPrecio.BackColor = System.Drawing.Color.Black;
            this.lblPrecio.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lblPrecio.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblPrecio.Location = new System.Drawing.Point(57, 18);
            this.lblPrecio.MaxLength = 100;
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.ReadOnly = true;
            this.lblPrecio.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.lblPrecio.Size = new System.Drawing.Size(389, 55);
            this.lblPrecio.TabIndex = 8;
            this.lblPrecio.Text = "00.00";
            this.lblPrecio.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // timer1
            // 
            this.timer1.Interval = 5000;
            // 
            // backgroundWorkerPedidos
            // 
            this.backgroundWorkerPedidos.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorkerPedidos_DoWork);
            // 
            // gbFotter
            // 
            this.gbFotter.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbFotter.Controls.Add(this.dtgPedidos);
            this.gbFotter.Location = new System.Drawing.Point(12, 417);
            this.gbFotter.Name = "gbFotter";
            this.gbFotter.Size = new System.Drawing.Size(956, 129);
            this.gbFotter.TabIndex = 31;
            this.gbFotter.TabStop = false;
            this.gbFotter.Text = "Pedidos Pendientes";
            // 
            // dtgPedidos
            // 
            this.dtgPedidos.AllowUserToAddRows = false;
            this.dtgPedidos.AllowUserToDeleteRows = false;
            this.dtgPedidos.AllowUserToOrderColumns = true;
            this.dtgPedidos.AllowUserToResizeRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            this.dtgPedidos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dtgPedidos.BackgroundColor = System.Drawing.Color.White;
            this.dtgPedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgPedidos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._Id,
            this._Cliente,
            this._Telefono,
            this._Domicilio,
            this._Precio,
            this._FormaPago});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgPedidos.DefaultCellStyle = dataGridViewCellStyle4;
            this.dtgPedidos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgPedidos.Location = new System.Drawing.Point(3, 20);
            this.dtgPedidos.MultiSelect = false;
            this.dtgPedidos.Name = "dtgPedidos";
            this.dtgPedidos.ReadOnly = true;
            this.dtgPedidos.RowHeadersVisible = false;
            this.dtgPedidos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgPedidos.Size = new System.Drawing.Size(950, 106);
            this.dtgPedidos.StandardTab = true;
            this.dtgPedidos.TabIndex = 2;
            // 
            // _Id
            // 
            this._Id.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this._Id.DataPropertyName = "_Id";
            this._Id.HeaderText = "N°";
            this._Id.Name = "_Id";
            this._Id.ReadOnly = true;
            this._Id.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._Id.Width = 31;
            // 
            // _Cliente
            // 
            this._Cliente.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._Cliente.DataPropertyName = "_Cliente";
            this._Cliente.HeaderText = "Cliente";
            this._Cliente.Name = "_Cliente";
            this._Cliente.ReadOnly = true;
            this._Cliente.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // _Telefono
            // 
            this._Telefono.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this._Telefono.DataPropertyName = "_Telefono";
            this._Telefono.HeaderText = "Telefono";
            this._Telefono.Name = "_Telefono";
            this._Telefono.ReadOnly = true;
            this._Telefono.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._Telefono.Width = 72;
            // 
            // _Domicilio
            // 
            this._Domicilio.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this._Domicilio.DataPropertyName = "_Domicilio";
            this._Domicilio.HeaderText = "Domicilio";
            this._Domicilio.Name = "_Domicilio";
            this._Domicilio.ReadOnly = true;
            this._Domicilio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._Domicilio.Width = 76;
            // 
            // _Precio
            // 
            this._Precio.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this._Precio.DataPropertyName = "_Precio";
            this._Precio.HeaderText = "Precio";
            this._Precio.Name = "_Precio";
            this._Precio.ReadOnly = true;
            this._Precio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._Precio.Width = 57;
            // 
            // _FormaPago
            // 
            this._FormaPago.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this._FormaPago.DataPropertyName = "_FormaPago";
            this._FormaPago.HeaderText = "";
            this._FormaPago.Name = "_FormaPago";
            this._FormaPago.ReadOnly = true;
            this._FormaPago.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._FormaPago.Width = 5;
            // 
            // lblImpresionTicket
            // 
            this.lblImpresionTicket.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblImpresionTicket.AutoSize = true;
            this.lblImpresionTicket.BackColor = System.Drawing.Color.Transparent;
            this.lblImpresionTicket.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImpresionTicket.Location = new System.Drawing.Point(843, 549);
            this.lblImpresionTicket.Name = "lblImpresionTicket";
            this.lblImpresionTicket.Size = new System.Drawing.Size(122, 15);
            this.lblImpresionTicket.TabIndex = 57;
            this.lblImpresionTicket.Text = "Tiq. Pendientes [F12]";
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 549);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(114, 15);
            this.label3.TabIndex = 58;
            this.label3.Text = "Cancelar Ticket [F3]";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(164, 549);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 15);
            this.label4.TabIndex = 59;
            this.label4.Text = "Cerrar Ticket-[F5]";
            // 
            // lblf2
            // 
            this.lblf2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblf2.AutoSize = true;
            this.lblf2.BackColor = System.Drawing.Color.Transparent;
            this.lblf2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblf2.Location = new System.Drawing.Point(294, 549);
            this.lblf2.Name = "lblf2";
            this.lblf2.Size = new System.Drawing.Size(74, 15);
            this.lblf2.TabIndex = 60;
            this.lblf2.Text = "Delivery-[F2]";
            // 
            // label10
            // 
            this.label10.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(390, 549);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(110, 15);
            this.label10.TabIndex = 61;
            this.label10.Text = "Promociones [F11]";
            // 
            // label11
            // 
            this.label11.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(531, 549);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(121, 15);
            this.label11.TabIndex = 62;
            this.label11.Text = "Buscar Producto-[F8]";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(512, 399);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 15);
            this.label2.TabIndex = 63;
            this.label2.Text = "Borrar Item-[Supr]";
            // 
            // lblInfoDescuento
            // 
            this.lblInfoDescuento.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfoDescuento.ForeColor = System.Drawing.Color.Black;
            this.lblInfoDescuento.Location = new System.Drawing.Point(88, 341);
            this.lblInfoDescuento.Name = "lblInfoDescuento";
            this.lblInfoDescuento.Size = new System.Drawing.Size(381, 20);
            this.lblInfoDescuento.TabIndex = 64;
            this.lblInfoDescuento.Text = "Precio Original ${0} - Decuento {1}% - Ahorro ${2}";
            this.lblInfoDescuento.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblInfoDescuento.Visible = false;
            // 
            // pbDetalle
            // 
            this.pbDetalle.Image = global::VenetoDigital.UI.Iconos.detail16x16_red;
            this.pbDetalle.InitialImage = global::VenetoDigital.UI.Iconos.detail16x16;
            this.pbDetalle.Location = new System.Drawing.Point(130, 146);
            this.pbDetalle.Name = "pbDetalle";
            this.pbDetalle.Size = new System.Drawing.Size(16, 16);
            this.pbDetalle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pbDetalle.TabIndex = 65;
            this.pbDetalle.TabStop = false;
            this.pbDetalle.Visible = false;
            // 
            // ttDetalle
            // 
            this.ttDetalle.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.ttDetalle.ToolTipTitle = "Detalle Producto";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Black;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.pictureBox1);
            this.panel3.Controls.Add(this.rbtUltimasVentas);
            this.panel3.Location = new System.Drawing.Point(4, 12);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(510, 100);
            this.panel3.TabIndex = 24;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::VenetoDigital.UI.Properties.Resources._93;
            this.pictureBox1.Location = new System.Drawing.Point(3, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(20, 50);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // rbtUltimasVentas
            // 
            this.rbtUltimasVentas.BackColor = System.Drawing.Color.Black;
            this.rbtUltimasVentas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rbtUltimasVentas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.rbtUltimasVentas.Location = new System.Drawing.Point(23, 3);
            this.rbtUltimasVentas.Name = "rbtUltimasVentas";
            this.rbtUltimasVentas.ReadOnly = true;
            this.rbtUltimasVentas.Size = new System.Drawing.Size(478, 90);
            this.rbtUltimasVentas.TabIndex = 0;
            this.rbtUltimasVentas.Text = "";
            // 
            // cmbLista
            // 
            this.cmbLista.DisplayMember = "Text";
            this.cmbLista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLista.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbLista.FormattingEnabled = true;
            this.cmbLista.Location = new System.Drawing.Point(317, 129);
            this.cmbLista.Name = "cmbLista";
            this.cmbLista.Size = new System.Drawing.Size(152, 23);
            this.cmbLista.TabIndex = 12;
            this.cmbLista.TabStop = false;
            this.cmbLista.ValueMember = "Value";
            this.cmbLista.Enter += new System.EventHandler(this.cmbLista_Enter);
            // 
            // txtCantidad
            // 
            this.txtCantidad.BackColor = System.Drawing.Color.White;
            this.txtCantidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCantidad.Location = new System.Drawing.Point(249, 247);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(119, 24);
            this.txtCantidad.TabIndex = 1;
            this.txtCantidad.Enter += new System.EventHandler(this.txtCantidad_Enter);
            this.txtCantidad.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCantidad_KeyDown);
            // 
            // txtPrecio
            // 
            this.txtPrecio.BackColor = System.Drawing.Color.White;
            this.txtPrecio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrecio.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrecio.Location = new System.Drawing.Point(249, 279);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.ReadOnly = true;
            this.txtPrecio.Size = new System.Drawing.Size(119, 31);
            this.txtPrecio.TabIndex = 22;
            this.txtPrecio.TabStop = false;
            // 
            // txtCodProducto
            // 
            this.txtCodProducto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCodProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCodProducto.Location = new System.Drawing.Point(249, 217);
            this.txtCodProducto.Name = "txtCodProducto";
            this.txtCodProducto.Size = new System.Drawing.Size(119, 24);
            this.txtCodProducto.TabIndex = 0;
            this.txtCodProducto.Enter += new System.EventHandler(this.txtCodProducto_Enter);
            this.txtCodProducto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCodigo_KeyDown);
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Image = global::VenetoDigital.UI.IconosSmall._1star;
            this.label9.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label9.Location = new System.Drawing.Point(683, 546);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(99, 18);
            this.label9.TabIndex = 66;
            this.label9.Text = "Ranking-[F6]";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // frmPuntoDeVenta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(990, 571);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.pbDetalle);
            this.Controls.Add(this.lblInfoDescuento);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.lblf2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblImpresionTicket);
            this.Controls.Add(this.dtgListado);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.gbFotter);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnDelivery);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cmbLista);
            this.Controls.Add(this.btnCerrarTicket);
            this.Controls.Add(this.txtCantidad);
            this.Controls.Add(this.txtPrecio);
            this.Controls.Add(this.txtCodProducto);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblProducto);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.label5);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "frmPuntoDeVenta";
            this.Text = "Punto de Venta";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmPuntoDeVenta_Load);
            this.Enter += new System.EventHandler(this.frmPuntoDeVenta_Enter);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmPuntoDeVenta_KeyDown);
            this.Leave += new System.EventHandler(this.frmPuntoDeVenta_Leave);
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).EndInit();
            this.groupBox5.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.gbFotter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgPedidos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDetalle)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCerrarTicket;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.DataGridView dtgListado;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label5;
        private ControlesVD.TextBoxStandardOnlyNumbers txtCodProducto;
        private System.Windows.Forms.Label label6;
        private ControlesVD.TextBoxStandardDecimals txtPrecio;
        private System.Windows.Forms.Label label7;
        private ControlesVD.TextBoxStandardOnlyNumbers txtCantidad;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btnDelivery;
        private System.Windows.Forms.Label label8;
        private ControlesVD.ComboBoxListaPrecios cmbLista;
        private System.ComponentModel.BackgroundWorker backgroundWorkerPedidos;
        private System.Windows.Forms.Label lblImagenAdvertencia;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.GroupBox gbFotter;
        private System.Windows.Forms.DataGridView dtgPedidos;       
        private System.Windows.Forms.Label lblImpresionTicket;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblf2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblInfoDescuento;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn esPromo;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdGuid;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrecioModificado;
        private System.Windows.Forms.DataGridViewTextBoxColumn Total;
        private System.Windows.Forms.DataGridViewTextBoxColumn Subtotal;
        private System.Windows.Forms.PictureBox pbDetalle;
        private System.Windows.Forms.ToolTip ttDetalle;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RichTextBox rbtUltimasVentas;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Cliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Telefono;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Domicilio;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Precio;
        private System.Windows.Forms.DataGridViewTextBoxColumn _FormaPago;
        private System.Windows.Forms.TextBox lblPrecio;
    }
}