namespace VenetoDigital.UI.Pedidos
{
    partial class frmGustos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGustos));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtgListadoGustos = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Codigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.lblImagenAdvertencia = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.lblCantidadGustos = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.pbDetalle = new System.Windows.Forms.PictureBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dtgListadoSeleccionados = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.Idsel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CodigoSel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NombreSel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.lblProducto = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblTextoPrecioMostrador = new System.Windows.Forms.Label();
            this.lblPrecioMostrador = new System.Windows.Forms.Label();
            this.lblTextoPrecioDelivery = new System.Windows.Forms.Label();
            this.lblPrecioDelivery = new System.Windows.Forms.Label();
            this.lblDomicilio = new System.Windows.Forms.Label();
            this.ttDetalle = new System.Windows.Forms.ToolTip(this.components);
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgListadoGustos)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbDetalle)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgListadoSeleccionados)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dtgListadoGustos);
            this.groupBox1.Location = new System.Drawing.Point(12, 45);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(661, 183);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Gustos";
            // 
            // dtgListadoGustos
            // 
            this.dtgListadoGustos.AllowUserToAddRows = false;
            this.dtgListadoGustos.AllowUserToDeleteRows = false;
            this.dtgListadoGustos.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dtgListadoGustos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgListadoGustos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgListadoGustos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgListadoGustos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.Codigo,
            this.Nombre});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgListadoGustos.DefaultCellStyle = dataGridViewCellStyle2;
            this.dtgListadoGustos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgListadoGustos.Location = new System.Drawing.Point(3, 16);
            this.dtgListadoGustos.MultiSelect = false;
            this.dtgListadoGustos.Name = "dtgListadoGustos";
            this.dtgListadoGustos.ReadOnly = true;
            this.dtgListadoGustos.RowHeadersVisible = false;
            this.dtgListadoGustos.RowTemplate.Height = 20;
            this.dtgListadoGustos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgListadoGustos.Size = new System.Drawing.Size(655, 164);
            this.dtgListadoGustos.StandardTab = true;
            this.dtgListadoGustos.TabIndex = 4;
            this.dtgListadoGustos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgListadoGustos_CellDoubleClick);
            this.dtgListadoGustos.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtgListadoGustos_KeyDown);
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "Id";
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            this.Id.Visible = false;
            // 
            // Codigo
            // 
            this.Codigo.DataPropertyName = "Codigo";
            this.Codigo.FillWeight = 27.29522F;
            this.Codigo.HeaderText = "Codigo";
            this.Codigo.Name = "Codigo";
            this.Codigo.ReadOnly = true;
            // 
            // Nombre
            // 
            this.Nombre.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Nombre.DataPropertyName = "Nombre";
            this.Nombre.FillWeight = 151.9434F;
            this.Nombre.HeaderText = "Nombre";
            this.Nombre.Name = "Nombre";
            this.Nombre.ReadOnly = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.groupBox5);
            this.groupBox2.Controls.Add(this.lblCantidad);
            this.groupBox2.Controls.Add(this.lblCantidadGustos);
            this.groupBox2.Controls.Add(this.txtCodigo);
            this.groupBox2.Location = new System.Drawing.Point(15, 238);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(655, 51);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Buscar por Código o Nombre:";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.lblImagenAdvertencia);
            this.groupBox5.Controls.Add(this.lblStock);
            this.groupBox5.Location = new System.Drawing.Point(178, 12);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(225, 37);
            this.groupBox5.TabIndex = 53;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Stock.";
            // 
            // lblImagenAdvertencia
            // 
            this.lblImagenAdvertencia.Image = global::VenetoDigital.UI.Iconos.alert16x16;
            this.lblImagenAdvertencia.Location = new System.Drawing.Point(6, 12);
            this.lblImagenAdvertencia.Name = "lblImagenAdvertencia";
            this.lblImagenAdvertencia.Size = new System.Drawing.Size(20, 23);
            this.lblImagenAdvertencia.TabIndex = 52;
            this.lblImagenAdvertencia.Visible = false;
            // 
            // lblStock
            // 
            this.lblStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStock.Location = new System.Drawing.Point(29, 15);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(190, 17);
            this.lblStock.TabIndex = 0;
            this.lblStock.Text = "0";
            this.lblStock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidad.Location = new System.Drawing.Point(599, 23);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(14, 15);
            this.lblCantidad.TabIndex = 3;
            this.lblCantidad.Text = "0";
            // 
            // lblCantidadGustos
            // 
            this.lblCantidadGustos.AutoSize = true;
            this.lblCantidadGustos.Location = new System.Drawing.Point(482, 24);
            this.lblCantidadGustos.Name = "lblCantidadGustos";
            this.lblCantidadGustos.Size = new System.Drawing.Size(105, 13);
            this.lblCantidadGustos.TabIndex = 2;
            this.lblCantidadGustos.Text = "Gustos encontrados:";
            // 
            // txtCodigo
            // 
            this.txtCodigo.Location = new System.Drawing.Point(6, 20);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(154, 20);
            this.txtCodigo.TabIndex = 1;
            this.txtCodigo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCodigo_KeyDown);
            // 
            // pbDetalle
            // 
            this.pbDetalle.Image = global::VenetoDigital.UI.Iconos.detail16x16_red;
            this.pbDetalle.InitialImage = global::VenetoDigital.UI.Iconos.detail16x16;
            this.pbDetalle.Location = new System.Drawing.Point(2, 7);
            this.pbDetalle.Name = "pbDetalle";
            this.pbDetalle.Size = new System.Drawing.Size(16, 16);
            this.pbDetalle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pbDetalle.TabIndex = 62;
            this.pbDetalle.TabStop = false;
            this.pbDetalle.Visible = false;
            this.pbDetalle.MouseHover += new System.EventHandler(this.pbDetalle_MouseHover);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dtgListadoSeleccionados);
            this.groupBox3.Location = new System.Drawing.Point(15, 294);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(658, 173);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Gustos";
            // 
            // dtgListadoSeleccionados
            // 
            this.dtgListadoSeleccionados.AllowUserToAddRows = false;
            this.dtgListadoSeleccionados.AllowUserToDeleteRows = false;
            this.dtgListadoSeleccionados.AllowUserToResizeRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dtgListadoSeleccionados.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dtgListadoSeleccionados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgListadoSeleccionados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgListadoSeleccionados.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Idsel,
            this.CodigoSel,
            this.NombreSel});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgListadoSeleccionados.DefaultCellStyle = dataGridViewCellStyle4;
            this.dtgListadoSeleccionados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgListadoSeleccionados.Location = new System.Drawing.Point(3, 16);
            this.dtgListadoSeleccionados.MultiSelect = false;
            this.dtgListadoSeleccionados.Name = "dtgListadoSeleccionados";
            this.dtgListadoSeleccionados.ReadOnly = true;
            this.dtgListadoSeleccionados.RowHeadersVisible = false;
            this.dtgListadoSeleccionados.RowTemplate.Height = 20;
            this.dtgListadoSeleccionados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgListadoSeleccionados.Size = new System.Drawing.Size(652, 154);
            this.dtgListadoSeleccionados.StandardTab = true;
            this.dtgListadoSeleccionados.TabIndex = 2;
            this.dtgListadoSeleccionados.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtgListadoSeleccionados_KeyDown);
            // 
            // Idsel
            // 
            this.Idsel.DataPropertyName = "Id";
            this.Idsel.HeaderText = "Id";
            this.Idsel.Name = "Idsel";
            this.Idsel.ReadOnly = true;
            this.Idsel.Visible = false;
            // 
            // CodigoSel
            // 
            this.CodigoSel.DataPropertyName = "Codigo";
            this.CodigoSel.FillWeight = 27.29522F;
            this.CodigoSel.HeaderText = "Codigo";
            this.CodigoSel.Name = "CodigoSel";
            this.CodigoSel.ReadOnly = true;
            // 
            // NombreSel
            // 
            this.NombreSel.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.NombreSel.DataPropertyName = "Nombre";
            this.NombreSel.FillWeight = 110.203F;
            this.NombreSel.HeaderText = "Nombre";
            this.NombreSel.Name = "NombreSel";
            this.NombreSel.ReadOnly = true;
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(561, 477);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(118, 39);
            this.btnAceptar.TabIndex = 3;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // lblProducto
            // 
            this.lblProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProducto.Location = new System.Drawing.Point(15, 9);
            this.lblProducto.Name = "lblProducto";
            this.lblProducto.Size = new System.Drawing.Size(178, 30);
            this.lblProducto.TabIndex = 5;
            this.lblProducto.Text = "Producto";
            // 
            // lblInfo
            // 
            this.lblInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfo.ForeColor = System.Drawing.Color.Red;
            this.lblInfo.Location = new System.Drawing.Point(15, 488);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(197, 23);
            this.lblInfo.TabIndex = 6;
            this.lblInfo.Text = "Boton Suprimir/Delete para borrar.";
            this.lblInfo.Visible = false;
            // 
            // lblTextoPrecioMostrador
            // 
            this.lblTextoPrecioMostrador.AutoSize = true;
            this.lblTextoPrecioMostrador.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTextoPrecioMostrador.Location = new System.Drawing.Point(451, 12);
            this.lblTextoPrecioMostrador.Name = "lblTextoPrecioMostrador";
            this.lblTextoPrecioMostrador.Size = new System.Drawing.Size(71, 13);
            this.lblTextoPrecioMostrador.TabIndex = 8;
            this.lblTextoPrecioMostrador.Text = "Mostrador :";
            // 
            // lblPrecioMostrador
            // 
            this.lblPrecioMostrador.AutoSize = true;
            this.lblPrecioMostrador.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioMostrador.Location = new System.Drawing.Point(523, 12);
            this.lblPrecioMostrador.Name = "lblPrecioMostrador";
            this.lblPrecioMostrador.Size = new System.Drawing.Size(0, 13);
            this.lblPrecioMostrador.TabIndex = 9;
            this.lblPrecioMostrador.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTextoPrecioDelivery
            // 
            this.lblTextoPrecioDelivery.AutoSize = true;
            this.lblTextoPrecioDelivery.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTextoPrecioDelivery.Location = new System.Drawing.Point(462, 30);
            this.lblTextoPrecioDelivery.Name = "lblTextoPrecioDelivery";
            this.lblTextoPrecioDelivery.Size = new System.Drawing.Size(61, 13);
            this.lblTextoPrecioDelivery.TabIndex = 10;
            this.lblTextoPrecioDelivery.Text = "Delivery :";
            // 
            // lblPrecioDelivery
            // 
            this.lblPrecioDelivery.AutoSize = true;
            this.lblPrecioDelivery.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioDelivery.Location = new System.Drawing.Point(523, 30);
            this.lblPrecioDelivery.Name = "lblPrecioDelivery";
            this.lblPrecioDelivery.Size = new System.Drawing.Size(0, 13);
            this.lblPrecioDelivery.TabIndex = 11;
            this.lblPrecioDelivery.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDomicilio
            // 
            this.lblDomicilio.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDomicilio.Location = new System.Drawing.Point(202, 7);
            this.lblDomicilio.Name = "lblDomicilio";
            this.lblDomicilio.Size = new System.Drawing.Size(216, 32);
            this.lblDomicilio.TabIndex = 12;
            // 
            // ttDetalle
            // 
            this.ttDetalle.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.ttDetalle.ToolTipTitle = "Detalle Producto";
            // 
            // frmGustos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 523);
            this.ControlBox = false;
            this.Controls.Add(this.pbDetalle);
            this.Controls.Add(this.lblDomicilio);
            this.Controls.Add(this.lblPrecioDelivery);
            this.Controls.Add(this.lblTextoPrecioDelivery);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.lblTextoPrecioMostrador);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.lblPrecioMostrador);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblProducto);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "frmGustos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Seleccionar Gustos:";
            this.Load += new System.EventHandler(this.frmGustos_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmGustos_KeyDown);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgListadoGustos)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbDetalle)).EndInit();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgListadoSeleccionados)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnAceptar;
        private ControlesVD.GrillaStandard dtgListadoGustos;
        private ControlesVD.GrillaStandard dtgListadoSeleccionados;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Codigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Idsel;
        private System.Windows.Forms.DataGridViewTextBoxColumn CodigoSel;
        private System.Windows.Forms.DataGridViewTextBoxColumn NombreSel;
        private System.Windows.Forms.Label lblCantidadGustos;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblImagenAdvertencia;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblTextoPrecioMostrador;
        private System.Windows.Forms.Label lblPrecioMostrador;
        private System.Windows.Forms.Label lblTextoPrecioDelivery;
        private System.Windows.Forms.Label lblPrecioDelivery;
        private System.Windows.Forms.Label lblDomicilio;
        private System.Windows.Forms.PictureBox pbDetalle;
        private System.Windows.Forms.ToolTip ttDetalle;
    }
}