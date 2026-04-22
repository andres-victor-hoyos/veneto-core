namespace VenetoDigital.UI
{
    partial class ABMUsuarios
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben eliminar; false en caso contrario, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label nombreLabel;
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Label label2;
            System.Windows.Forms.Label label3;
            System.Windows.Forms.Label label4;
            System.Windows.Forms.Label label5;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.botonBarraAgregar = new System.Windows.Forms.ToolStripButton();
            this.botonBarraEditar = new System.Windows.Forms.ToolStripButton();
            this.botonBarraEliminar = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.botonBarraAceptar = new System.Windows.Forms.ToolStripButton();
            this.botonBarraCancelar = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.botonBarraBuscar = new System.Windows.Forms.ToolStripButton();
            this.txtTextoBusqueda = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.panelInformacion = new System.Windows.Forms.GroupBox();
            this.dtgListado = new System.Windows.Forms.DataGridView();
            this.panelEdicion = new System.Windows.Forms.GroupBox();
            this.txtRepetir = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtContraseña = new System.Windows.Forms.TextBox();
            this.cklPerfil = new System.Windows.Forms.CheckedListBox();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.password = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ImprimirComanda = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.PerfilId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Username = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Apellido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Perfil_grid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            nombreLabel = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            this.toolStrip1.SuspendLayout();
            this.panelInformacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).BeginInit();
            this.panelEdicion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // nombreLabel
            // 
            nombreLabel.AutoSize = true;
            nombreLabel.Location = new System.Drawing.Point(67, 23);
            nombreLabel.Name = "nombreLabel";
            nombreLabel.Size = new System.Drawing.Size(46, 13);
            nombreLabel.TabIndex = 6;
            nombreLabel.Text = "Usuario:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(66, 48);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(47, 13);
            label1.TabIndex = 9;
            label1.Text = "Nombre:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(66, 74);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(47, 13);
            label2.TabIndex = 10;
            label2.Text = "Apellido:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(49, 99);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(64, 13);
            label3.TabIndex = 13;
            label3.Text = "Contraseña:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(78, 152);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(35, 13);
            label4.TabIndex = 15;
            label4.Text = "Email:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(12, 125);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(101, 13);
            label5.TabIndex = 17;
            label5.Text = "Repetir Contraseña:";
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.botonBarraAgregar,
            this.botonBarraEditar,
            this.botonBarraEliminar,
            this.toolStripSeparator1,
            this.botonBarraAceptar,
            this.botonBarraCancelar,
            this.toolStripSeparator2,
            this.botonBarraBuscar,
            this.txtTextoBusqueda,
            this.toolStripSeparator3});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(853, 25);
            this.toolStrip1.TabIndex = 1;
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
            this.txtTextoBusqueda.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTextoBusqueda.Name = "txtTextoBusqueda";
            this.txtTextoBusqueda.Size = new System.Drawing.Size(75, 25);
            this.txtTextoBusqueda.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTextoBusqueda_KeyDown);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // panelInformacion
            // 
            this.panelInformacion.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelInformacion.Controls.Add(this.dtgListado);
            this.panelInformacion.Location = new System.Drawing.Point(12, 221);
            this.panelInformacion.Name = "panelInformacion";
            this.panelInformacion.Size = new System.Drawing.Size(829, 259);
            this.panelInformacion.TabIndex = 12;
            this.panelInformacion.TabStop = false;
            // 
            // dtgListado
            // 
            this.dtgListado.AllowUserToAddRows = false;
            this.dtgListado.AllowUserToDeleteRows = false;
            this.dtgListado.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgListado.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgListado.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.password,
            this.ImprimirComanda,
            this.PerfilId,
            this.Username,
            this.Nombre,
            this.Apellido,
            this.Email,
            this.Perfil_grid});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgListado.DefaultCellStyle = dataGridViewCellStyle2;
            this.dtgListado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgListado.Location = new System.Drawing.Point(3, 16);
            this.dtgListado.MultiSelect = false;
            this.dtgListado.Name = "dtgListado";
            this.dtgListado.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgListado.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dtgListado.RowHeadersVisible = false;
            this.dtgListado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgListado.Size = new System.Drawing.Size(823, 240);
            this.dtgListado.TabIndex = 0;
            this.dtgListado.TabStop = false;
            // 
            // panelEdicion
            // 
            this.panelEdicion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelEdicion.Controls.Add(label5);
            this.panelEdicion.Controls.Add(this.txtRepetir);
            this.panelEdicion.Controls.Add(label4);
            this.panelEdicion.Controls.Add(this.txtEmail);
            this.panelEdicion.Controls.Add(label3);
            this.panelEdicion.Controls.Add(this.txtContraseña);
            this.panelEdicion.Controls.Add(this.cklPerfil);
            this.panelEdicion.Controls.Add(label2);
            this.panelEdicion.Controls.Add(label1);
            this.panelEdicion.Controls.Add(this.txtApellido);
            this.panelEdicion.Controls.Add(this.txtNombre);
            this.panelEdicion.Controls.Add(this.txtUsuario);
            this.panelEdicion.Controls.Add(nombreLabel);
            this.panelEdicion.Location = new System.Drawing.Point(12, 35);
            this.panelEdicion.Name = "panelEdicion";
            this.panelEdicion.Size = new System.Drawing.Size(820, 180);
            this.panelEdicion.TabIndex = 13;
            this.panelEdicion.TabStop = false;
            // 
            // txtRepetir
            // 
            this.txtRepetir.Location = new System.Drawing.Point(120, 121);
            this.txtRepetir.Name = "txtRepetir";
            this.txtRepetir.PasswordChar = '*';
            this.txtRepetir.Size = new System.Drawing.Size(155, 20);
            this.txtRepetir.TabIndex = 16;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(120, 148);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(155, 20);
            this.txtEmail.TabIndex = 14;
            // 
            // txtContraseña
            // 
            this.txtContraseña.Location = new System.Drawing.Point(120, 95);
            this.txtContraseña.Name = "txtContraseña";
            this.txtContraseña.PasswordChar = '*';
            this.txtContraseña.Size = new System.Drawing.Size(155, 20);
            this.txtContraseña.TabIndex = 9;
            // 
            // cklPerfil
            // 
            this.cklPerfil.CheckOnClick = true;
            this.cklPerfil.FormattingEnabled = true;
            this.cklPerfil.Location = new System.Drawing.Point(297, 12);
            this.cklPerfil.Name = "cklPerfil";
            this.cklPerfil.Size = new System.Drawing.Size(520, 124);
            this.cklPerfil.TabIndex = 10;
            this.cklPerfil.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.cklPerfil_ItemCheck);
            // 
            // txtApellido
            // 
            this.txtApellido.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtApellido.Location = new System.Drawing.Point(120, 70);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(155, 20);
            this.txtApellido.TabIndex = 8;
            // 
            // txtNombre
            // 
            this.txtNombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNombre.Location = new System.Drawing.Point(120, 44);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(155, 20);
            this.txtNombre.TabIndex = 7;
            // 
            // txtUsuario
            // 
            this.txtUsuario.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtUsuario.Location = new System.Drawing.Point(120, 19);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(155, 20);
            this.txtUsuario.TabIndex = 1;
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "Id";
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            this.Id.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Id.Visible = false;
            // 
            // password
            // 
            this.password.DataPropertyName = "password";
            this.password.HeaderText = "password";
            this.password.Name = "password";
            this.password.ReadOnly = true;
            this.password.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.password.Visible = false;
            // 
            // ImprimirComanda
            // 
            this.ImprimirComanda.DataPropertyName = "ImprimirComanda";
            this.ImprimirComanda.HeaderText = "ImprimirComanda";
            this.ImprimirComanda.Name = "ImprimirComanda";
            this.ImprimirComanda.ReadOnly = true;
            this.ImprimirComanda.Visible = false;
            // 
            // PerfilId
            // 
            this.PerfilId.DataPropertyName = "PerfilId";
            this.PerfilId.HeaderText = "PerfilId";
            this.PerfilId.Name = "PerfilId";
            this.PerfilId.ReadOnly = true;
            this.PerfilId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PerfilId.Visible = false;
            // 
            // Username
            // 
            this.Username.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Username.DataPropertyName = "Username";
            this.Username.HeaderText = "Username";
            this.Username.Name = "Username";
            this.Username.ReadOnly = true;
            this.Username.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Username.Width = 61;
            // 
            // Nombre
            // 
            this.Nombre.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Nombre.DataPropertyName = "Nombre";
            this.Nombre.FillWeight = 98.82014F;
            this.Nombre.HeaderText = "Nombre";
            this.Nombre.Name = "Nombre";
            this.Nombre.ReadOnly = true;
            this.Nombre.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Nombre.Width = 50;
            // 
            // Apellido
            // 
            this.Apellido.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Apellido.DataPropertyName = "Apellido";
            this.Apellido.FillWeight = 100.8369F;
            this.Apellido.HeaderText = "Apellido ";
            this.Apellido.Name = "Apellido";
            this.Apellido.ReadOnly = true;
            this.Apellido.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Apellido.Width = 53;
            // 
            // Email
            // 
            this.Email.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Email.DataPropertyName = "Email";
            this.Email.HeaderText = "Email";
            this.Email.Name = "Email";
            this.Email.ReadOnly = true;
            this.Email.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Email.Width = 38;
            // 
            // Perfil_grid
            // 
            this.Perfil_grid.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Perfil_grid.DataPropertyName = "Perfil";
            this.Perfil_grid.FillWeight = 98.82014F;
            this.Perfil_grid.HeaderText = "Perfil";
            this.Perfil_grid.Name = "Perfil_grid";
            this.Perfil_grid.ReadOnly = true;
            this.Perfil_grid.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ABMUsuarios
            // 
            this.ClientSize = new System.Drawing.Size(853, 492);
            this.Controls.Add(this.panelEdicion);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.panelInformacion);
            this.KeyPreview = true;
            this.Name = "ABMUsuarios";
            this.ShowIcon = false;
            this.Text = "Usuarios";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.ABMProductos_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ABMProductos_KeyDown);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.panelInformacion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).EndInit();
            this.panelEdicion.ResumeLayout(false);
            this.panelEdicion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        protected System.Windows.Forms.ToolStrip toolStrip1;
        protected System.Windows.Forms.ToolStripButton botonBarraAgregar;
        protected System.Windows.Forms.ToolStripButton botonBarraEditar;
        protected System.Windows.Forms.ToolStripButton botonBarraEliminar;
        protected System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        protected System.Windows.Forms.ToolStripButton botonBarraAceptar;
        protected System.Windows.Forms.ToolStripButton botonBarraCancelar;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton botonBarraBuscar;
        public System.Windows.Forms.ToolStripTextBox txtTextoBusqueda;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.GroupBox panelInformacion;
        private System.Windows.Forms.GroupBox panelEdicion;
        private System.Windows.Forms.DataGridView dtgListado;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtContraseña;
        private System.Windows.Forms.CheckedListBox cklPerfil;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtRepetir;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn password;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ImprimirComanda;
        private System.Windows.Forms.DataGridViewTextBoxColumn PerfilId;
        private System.Windows.Forms.DataGridViewTextBoxColumn Username;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Apellido;
        private System.Windows.Forms.DataGridViewTextBoxColumn Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn Perfil_grid;
    }
}
