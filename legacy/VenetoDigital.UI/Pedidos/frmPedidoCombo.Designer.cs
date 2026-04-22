namespace VenetoDigital.UI.Pedidos
{
    partial class frmPedidoCombo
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
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.clbColumna1 = new System.Windows.Forms.CheckedListBox();
            this.clbColumna2 = new System.Windows.Forms.CheckedListBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.scColumnas = new System.Windows.Forms.SplitContainer();
            this.gbGustos1 = new System.Windows.Forms.GroupBox();
            this.dtgGustos = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.NombreGusto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbGustos2 = new System.Windows.Forms.GroupBox();
            this.dtgGustos2 = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.scColumnas)).BeginInit();
            this.scColumnas.Panel1.SuspendLayout();
            this.scColumnas.Panel2.SuspendLayout();
            this.scColumnas.SuspendLayout();
            this.gbGustos1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgGustos)).BeginInit();
            this.gbGustos2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgGustos2)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCancelar
            // 
            this.btnCancelar.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.Location = new System.Drawing.Point(381, 482);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(108, 23);
            this.btnCancelar.TabIndex = 17;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnAceptar
            // 
            this.btnAceptar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAceptar.Location = new System.Drawing.Point(495, 482);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(156, 23);
            this.btnAceptar.TabIndex = 16;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // clbColumna1
            // 
            this.clbColumna1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.clbColumna1.CheckOnClick = true;
            this.clbColumna1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clbColumna1.FormattingEnabled = true;
            this.clbColumna1.Location = new System.Drawing.Point(3, 10);
            this.clbColumna1.Name = "clbColumna1";
            this.clbColumna1.Size = new System.Drawing.Size(291, 270);
            this.clbColumna1.TabIndex = 18;
            this.clbColumna1.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbColumna1_ItemCheck);
            // 
            // clbColumna2
            // 
            this.clbColumna2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.clbColumna2.CheckOnClick = true;
            this.clbColumna2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clbColumna2.FormattingEnabled = true;
            this.clbColumna2.Location = new System.Drawing.Point(3, 8);
            this.clbColumna2.Name = "clbColumna2";
            this.clbColumna2.Size = new System.Drawing.Size(330, 270);
            this.clbColumna2.TabIndex = 19;
            this.clbColumna2.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbColumna2_ItemCheck);
            // 
            // lblNombre
            // 
            this.lblNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(15, 11);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(633, 26);
            this.lblNombre.TabIndex = 20;
            this.lblNombre.Text = "Nombre combo";
            // 
            // scColumnas
            // 
            this.scColumnas.Location = new System.Drawing.Point(12, 40);
            this.scColumnas.Name = "scColumnas";
            // 
            // scColumnas.Panel1
            // 
            this.scColumnas.Panel1.Controls.Add(this.gbGustos1);
            this.scColumnas.Panel1.Controls.Add(this.clbColumna1);
            // 
            // scColumnas.Panel2
            // 
            this.scColumnas.Panel2.Controls.Add(this.gbGustos2);
            this.scColumnas.Panel2.Controls.Add(this.clbColumna2);
            this.scColumnas.Size = new System.Drawing.Size(639, 436);
            this.scColumnas.SplitterDistance = 298;
            this.scColumnas.TabIndex = 21;
            // 
            // gbGustos1
            // 
            this.gbGustos1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbGustos1.Controls.Add(this.dtgGustos);
            this.gbGustos1.Location = new System.Drawing.Point(4, 286);
            this.gbGustos1.Name = "gbGustos1";
            this.gbGustos1.Size = new System.Drawing.Size(290, 147);
            this.gbGustos1.TabIndex = 41;
            this.gbGustos1.TabStop = false;
            this.gbGustos1.Text = "Gustos";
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
            this.NombreGusto});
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
            this.dtgGustos.Size = new System.Drawing.Size(284, 128);
            this.dtgGustos.TabIndex = 0;
            // 
            // NombreGusto
            // 
            this.NombreGusto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.NombreGusto.DataPropertyName = "Nombre";
            this.NombreGusto.HeaderText = "Gusto";
            this.NombreGusto.Name = "NombreGusto";
            this.NombreGusto.ReadOnly = true;
            // 
            // gbGustos2
            // 
            this.gbGustos2.Controls.Add(this.dtgGustos2);
            this.gbGustos2.Location = new System.Drawing.Point(7, 286);
            this.gbGustos2.Name = "gbGustos2";
            this.gbGustos2.Size = new System.Drawing.Size(323, 144);
            this.gbGustos2.TabIndex = 42;
            this.gbGustos2.TabStop = false;
            this.gbGustos2.Text = "Gustos";
            // 
            // dtgGustos2
            // 
            this.dtgGustos2.AllowUserToAddRows = false;
            this.dtgGustos2.AllowUserToDeleteRows = false;
            this.dtgGustos2.AllowUserToResizeRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dtgGustos2.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dtgGustos2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dtgGustos2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgGustos2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgGustos2.DefaultCellStyle = dataGridViewCellStyle4;
            this.dtgGustos2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgGustos2.Location = new System.Drawing.Point(3, 16);
            this.dtgGustos2.MultiSelect = false;
            this.dtgGustos2.Name = "dtgGustos2";
            this.dtgGustos2.ReadOnly = true;
            this.dtgGustos2.RowHeadersVisible = false;
            this.dtgGustos2.RowTemplate.Height = 20;
            this.dtgGustos2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgGustos2.Size = new System.Drawing.Size(317, 125);
            this.dtgGustos2.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Nombre";
            this.dataGridViewTextBoxColumn1.HeaderText = "Gusto";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // mockups1
            // 
            // 
            // frmPedidoCombo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(656, 511);
            this.ControlBox = false;
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.scColumnas);
            this.Controls.Add(this.lblNombre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.KeyPreview = true;
            this.Name = "frmPedidoCombo";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Combos";
            this.Load += new System.EventHandler(this.frmPedidoCombo_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmPedidoCombo_KeyDown);
            this.scColumnas.Panel1.ResumeLayout(false);
            this.scColumnas.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.scColumnas)).EndInit();
            this.scColumnas.ResumeLayout(false);
            this.gbGustos1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgGustos)).EndInit();
            this.gbGustos2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgGustos2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.CheckedListBox clbColumna1;
        private System.Windows.Forms.CheckedListBox clbColumna2;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.SplitContainer scColumnas;
        private System.Windows.Forms.GroupBox gbGustos1;
        private ControlesVD.GrillaStandard dtgGustos;
        private System.Windows.Forms.DataGridViewTextBoxColumn NombreGusto;        
        private System.Windows.Forms.GroupBox gbGustos2;
        private ControlesVD.GrillaStandard dtgGustos2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
    }
}