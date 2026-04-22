namespace VenetoDigital.UI.Deposito
{
    partial class frmRetiros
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
            this.txtConcepto = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.btnArmar = new System.Windows.Forms.Button();
            this.gbAutorizo = new System.Windows.Forms.GroupBox();
            this.btnUsuario = new System.Windows.Forms.Button();
            this.txtAutorizaNombre = new System.Windows.Forms.TextBox();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnGrabar = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.txtbuscar = new System.Windows.Forms.TextBox();
            this.txtDatosBusqueda = new System.Windows.Forms.TextBox();
            this.rbMovil = new System.Windows.Forms.RadioButton();
            this.rbUsuario = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.rbCliente = new System.Windows.Forms.RadioButton();
            this.gbPedido = new System.Windows.Forms.GroupBox();
            this.txtItemsPedido = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.bgwImprimirComanda = new System.ComponentModel.BackgroundWorker();
            this.backgroundWorkerPedidos = new System.ComponentModel.BackgroundWorker();
            this.gbAutorizo.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.gbPedido.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtConcepto
            // 
            this.txtConcepto.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtConcepto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConcepto.Location = new System.Drawing.Point(142, 21);
            this.txtConcepto.Multiline = true;
            this.txtConcepto.Name = "txtConcepto";
            this.txtConcepto.Size = new System.Drawing.Size(477, 49);
            this.txtConcepto.TabIndex = 1;
            // 
            // textBox2
            // 
            this.textBox2.BackColor = System.Drawing.Color.White;
            this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.Location = new System.Drawing.Point(18, 21);
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new System.Drawing.Size(118, 20);
            this.textBox2.TabIndex = 4;
            this.textBox2.TabStop = false;
            this.textBox2.Text = "Concepto:";
            // 
            // btnArmar
            // 
            this.btnArmar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnArmar.Location = new System.Drawing.Point(18, 47);
            this.btnArmar.Name = "btnArmar";
            this.btnArmar.Size = new System.Drawing.Size(119, 23);
            this.btnArmar.TabIndex = 2;
            this.btnArmar.Text = "Armar Pedido...";
            this.btnArmar.UseVisualStyleBackColor = true;
            this.btnArmar.Click += new System.EventHandler(this.btnArmar_Click);
            // 
            // gbAutorizo
            // 
            this.gbAutorizo.Controls.Add(this.btnUsuario);
            this.gbAutorizo.Controls.Add(this.txtAutorizaNombre);
            this.gbAutorizo.Enabled = false;
            this.gbAutorizo.Location = new System.Drawing.Point(7, 390);
            this.gbAutorizo.Name = "gbAutorizo";
            this.gbAutorizo.Size = new System.Drawing.Size(633, 87);
            this.gbAutorizo.TabIndex = 19;
            this.gbAutorizo.TabStop = false;
            this.gbAutorizo.Text = "Usuario Carga:";
            // 
            // btnUsuario
            // 
            this.btnUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUsuario.Image = global::VenetoDigital.UI.Iconos.BuscarPersonaSmall;
            this.btnUsuario.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnUsuario.Location = new System.Drawing.Point(51, 25);
            this.btnUsuario.Name = "btnUsuario";
            this.btnUsuario.Size = new System.Drawing.Size(136, 50);
            this.btnUsuario.TabIndex = 7;
            this.btnUsuario.Text = "Seleccionar Usuario";
            this.btnUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUsuario.UseVisualStyleBackColor = true;
            this.btnUsuario.Click += new System.EventHandler(this.btnUsuario_Click);
            // 
            // txtAutorizaNombre
            // 
            this.txtAutorizaNombre.BackColor = System.Drawing.Color.LightGray;
            this.txtAutorizaNombre.Location = new System.Drawing.Point(229, 19);
            this.txtAutorizaNombre.Multiline = true;
            this.txtAutorizaNombre.Name = "txtAutorizaNombre";
            this.txtAutorizaNombre.ReadOnly = true;
            this.txtAutorizaNombre.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtAutorizaNombre.Size = new System.Drawing.Size(395, 62);
            this.txtAutorizaNombre.TabIndex = 6;
            this.txtAutorizaNombre.TabStop = false;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(7, 483);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(119, 23);
            this.btnCancelar.TabIndex = 20;
            this.btnCancelar.TabStop = false;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnGrabar
            // 
            this.btnGrabar.Enabled = false;
            this.btnGrabar.Location = new System.Drawing.Point(132, 483);
            this.btnGrabar.Name = "btnGrabar";
            this.btnGrabar.Size = new System.Drawing.Size(119, 23);
            this.btnGrabar.TabIndex = 4;
            this.btnGrabar.Text = "Grabar";
            this.btnGrabar.UseVisualStyleBackColor = true;
            this.btnGrabar.Click += new System.EventHandler(this.btnGrabar_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.lblCodigo);
            this.groupBox4.Controls.Add(this.txtbuscar);
            this.groupBox4.Controls.Add(this.txtDatosBusqueda);
            this.groupBox4.Controls.Add(this.rbMovil);
            this.groupBox4.Controls.Add(this.rbUsuario);
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.rbCliente);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(12, 12);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(628, 148);
            this.groupBox4.TabIndex = 8;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Seleccionar Persona que Retira";
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodigo.Location = new System.Drawing.Point(118, 58);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(47, 13);
            this.lblCodigo.TabIndex = 14;
            this.lblCodigo.Text = "Nombre:";
            // 
            // txtbuscar
            // 
            this.txtbuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbuscar.Location = new System.Drawing.Point(176, 54);
            this.txtbuscar.Name = "txtbuscar";
            this.txtbuscar.Size = new System.Drawing.Size(112, 20);
            this.txtbuscar.TabIndex = 0;
            this.txtbuscar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtbuscar_KeyDown);
            // 
            // txtDatosBusqueda
            // 
            this.txtDatosBusqueda.BackColor = System.Drawing.Color.LightGray;
            this.txtDatosBusqueda.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDatosBusqueda.Location = new System.Drawing.Point(294, 14);
            this.txtDatosBusqueda.Multiline = true;
            this.txtDatosBusqueda.Name = "txtDatosBusqueda";
            this.txtDatosBusqueda.ReadOnly = true;
            this.txtDatosBusqueda.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtDatosBusqueda.Size = new System.Drawing.Size(325, 128);
            this.txtDatosBusqueda.TabIndex = 13;
            this.txtDatosBusqueda.TabStop = false;
            // 
            // rbMovil
            // 
            this.rbMovil.AutoSize = true;
            this.rbMovil.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbMovil.Location = new System.Drawing.Point(23, 77);
            this.rbMovil.Name = "rbMovil";
            this.rbMovil.Size = new System.Drawing.Size(50, 17);
            this.rbMovil.TabIndex = 3;
            this.rbMovil.Text = "Movil";
            this.rbMovil.UseVisualStyleBackColor = true;
            this.rbMovil.CheckedChanged += new System.EventHandler(this.rbMovil_CheckedChanged);
            // 
            // rbUsuario
            // 
            this.rbUsuario.AutoSize = true;
            this.rbUsuario.Checked = true;
            this.rbUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbUsuario.Location = new System.Drawing.Point(23, 54);
            this.rbUsuario.Name = "rbUsuario";
            this.rbUsuario.Size = new System.Drawing.Size(61, 17);
            this.rbUsuario.TabIndex = 2;
            this.rbUsuario.TabStop = true;
            this.rbUsuario.Text = "Usuario";
            this.rbUsuario.UseVisualStyleBackColor = true;
            this.rbUsuario.CheckedChanged += new System.EventHandler(this.rbUsuario_CheckedChanged);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Purple;
            this.label2.Location = new System.Drawing.Point(4, 112);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 23);
            this.label2.TabIndex = 11;
            this.label2.Text = "F8- Buscar";
            // 
            // rbCliente
            // 
            this.rbCliente.AutoSize = true;
            this.rbCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbCliente.Location = new System.Drawing.Point(23, 31);
            this.rbCliente.Name = "rbCliente";
            this.rbCliente.Size = new System.Drawing.Size(57, 17);
            this.rbCliente.TabIndex = 1;
            this.rbCliente.Text = "Cliente";
            this.rbCliente.UseVisualStyleBackColor = true;
            this.rbCliente.CheckedChanged += new System.EventHandler(this.rbCliente_CheckedChanged);
            // 
            // gbPedido
            // 
            this.gbPedido.Controls.Add(this.txtConcepto);
            this.gbPedido.Controls.Add(this.txtItemsPedido);
            this.gbPedido.Controls.Add(this.textBox2);
            this.gbPedido.Controls.Add(this.btnArmar);
            this.gbPedido.Enabled = false;
            this.gbPedido.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbPedido.Location = new System.Drawing.Point(12, 166);
            this.gbPedido.Name = "gbPedido";
            this.gbPedido.Size = new System.Drawing.Size(628, 218);
            this.gbPedido.TabIndex = 15;
            this.gbPedido.TabStop = false;
            this.gbPedido.Text = "Pedido";
            // 
            // txtItemsPedido
            // 
            this.txtItemsPedido.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtItemsPedido.BackColor = System.Drawing.Color.White;
            this.txtItemsPedido.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtItemsPedido.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemsPedido.Location = new System.Drawing.Point(12, 76);
            this.txtItemsPedido.Multiline = true;
            this.txtItemsPedido.Name = "txtItemsPedido";
            this.txtItemsPedido.ReadOnly = true;
            this.txtItemsPedido.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtItemsPedido.Size = new System.Drawing.Size(607, 136);
            this.txtItemsPedido.TabIndex = 22;
            this.txtItemsPedido.TabStop = false;
            // 
            // bgwImprimirComanda
            // 
            this.bgwImprimirComanda.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgwImprimirComanda_DoWork);
            // 
            // backgroundWorkerPedidos
            // 
            this.backgroundWorkerPedidos.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorkerPedidos_DoWork);
            // 
            // frmRetiros
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(652, 515);
            this.ControlBox = false;
            this.Controls.Add(this.gbPedido);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.btnGrabar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.gbAutorizo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmRetiros";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Retiros";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmRetiros_KeyDown);
            this.gbAutorizo.ResumeLayout(false);
            this.gbAutorizo.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.gbPedido.ResumeLayout(false);
            this.gbPedido.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtConcepto;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button btnArmar;
        private System.Windows.Forms.GroupBox gbAutorizo;
        private System.Windows.Forms.TextBox txtAutorizaNombre;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnGrabar;
        private ControlesVD.TextBoxStandard txtItemsPedido;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtbuscar;
        private System.Windows.Forms.TextBox txtDatosBusqueda;
        private System.Windows.Forms.RadioButton rbMovil;
        private System.Windows.Forms.RadioButton rbUsuario;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton rbCliente;
        private System.Windows.Forms.GroupBox gbPedido;
        private System.ComponentModel.BackgroundWorker bgwImprimirComanda;
        private System.Windows.Forms.Button btnUsuario;
        private System.ComponentModel.BackgroundWorker backgroundWorkerPedidos;
    }
}