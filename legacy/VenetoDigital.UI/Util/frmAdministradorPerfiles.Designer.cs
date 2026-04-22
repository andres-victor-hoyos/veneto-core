namespace VenetoDigital.UI.Estadisticas
{
    partial class frmAdministradorPerfiles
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
            this.gbPermisos = new System.Windows.Forms.GroupBox();
            this.dtgListado = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.bntCancelar = new System.Windows.Forms.Button();
            this.Control = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cajero = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Supervisor = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Administrador = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Auditor = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.gbPermisos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbPermisos
            // 
            this.gbPermisos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbPermisos.Controls.Add(this.dtgListado);
            this.gbPermisos.Location = new System.Drawing.Point(12, 12);
            this.gbPermisos.Name = "gbPermisos";
            this.gbPermisos.Size = new System.Drawing.Size(676, 378);
            this.gbPermisos.TabIndex = 0;
            this.gbPermisos.TabStop = false;
            this.gbPermisos.Text = "Permisos";
            // 
            // dtgListado
            // 
            this.dtgListado.AllowUserToAddRows = false;
            this.dtgListado.AllowUserToDeleteRows = false;
            this.dtgListado.AllowUserToResizeRows = false;
            this.dtgListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgListado.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Control,
            this.Id,
            this.Cajero,
            this.Supervisor,
            this.Administrador,
            this.Auditor});
            this.dtgListado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgListado.Location = new System.Drawing.Point(3, 16);
            this.dtgListado.MultiSelect = false;
            this.dtgListado.Name = "dtgListado";
            this.dtgListado.ReadOnly = true;
            this.dtgListado.RowHeadersVisible = false;
            this.dtgListado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgListado.Size = new System.Drawing.Size(670, 359);
            this.dtgListado.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnAceptar);
            this.groupBox1.Controls.Add(this.bntCancelar);
            this.groupBox1.Location = new System.Drawing.Point(15, 396);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(673, 44);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(567, 15);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(75, 23);
            this.btnAceptar.TabIndex = 1;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // bntCancelar
            // 
            this.bntCancelar.Location = new System.Drawing.Point(486, 15);
            this.bntCancelar.Name = "bntCancelar";
            this.bntCancelar.Size = new System.Drawing.Size(75, 23);
            this.bntCancelar.TabIndex = 0;
            this.bntCancelar.Text = "Cancelar";
            this.bntCancelar.UseVisualStyleBackColor = true;
            this.bntCancelar.Click += new System.EventHandler(this.bntCancelar_Click);
            // 
            // Control
            // 
            this.Control.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Control.DataPropertyName = "Descripcion";
            this.Control.HeaderText = "Control";
            this.Control.Name = "Control";
            this.Control.ReadOnly = true;
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "Id";
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            this.Id.Visible = false;
            // 
            // Cajero
            // 
            this.Cajero.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.Cajero.DataPropertyName = "Cajero";
            this.Cajero.FalseValue = "false";
            this.Cajero.HeaderText = "Cajero";
            this.Cajero.Name = "Cajero";
            this.Cajero.ReadOnly = true;
            this.Cajero.TrueValue = "true";
            this.Cajero.Width = 43;
            // 
            // Supervisor
            // 
            this.Supervisor.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.Supervisor.DataPropertyName = "Supervisor";
            this.Supervisor.FalseValue = "false";
            this.Supervisor.HeaderText = "Supervisor";
            this.Supervisor.Name = "Supervisor";
            this.Supervisor.ReadOnly = true;
            this.Supervisor.TrueValue = "true";
            this.Supervisor.Width = 63;
            // 
            // Administrador
            // 
            this.Administrador.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.Administrador.DataPropertyName = "Administrador";
            this.Administrador.FalseValue = "false";
            this.Administrador.HeaderText = "Administrador";
            this.Administrador.Name = "Administrador";
            this.Administrador.ReadOnly = true;
            this.Administrador.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Administrador.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Administrador.TrueValue = "true";
            this.Administrador.Width = 95;
            // 
            // Auditor
            // 
            this.Auditor.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.Auditor.DataPropertyName = "Auditor";
            this.Auditor.FalseValue = "false";
            this.Auditor.HeaderText = "Auditor";
            this.Auditor.Name = "Auditor";
            this.Auditor.ReadOnly = true;
            this.Auditor.TrueValue = "true";
            this.Auditor.Width = 46;
            // 
            // frmAdministradorPerfiles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(703, 452);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gbPermisos);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmAdministradorPerfiles";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Perfiles";
            this.Load += new System.EventHandler(this.frmAdministradorPerfiles_Load);
            this.gbPermisos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbPermisos;
        private System.Windows.Forms.DataGridView dtgListado;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button bntCancelar;
        private System.Windows.Forms.DataGridViewTextBoxColumn Control;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Cajero;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Supervisor;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Administrador;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Auditor;
    }
}