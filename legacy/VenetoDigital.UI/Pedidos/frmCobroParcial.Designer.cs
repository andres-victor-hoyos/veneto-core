namespace VenetoDigital.UI.Pedidos
{
    partial class frmCobroParcial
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCobroParcial));
            this.btnAceptar = new System.Windows.Forms.Button();
            this.lblImportePedido = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnFechaHoraCobro = new System.Windows.Forms.Button();
            this.txtPagos = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.txtEntregaCliente = new VenetoDigital.UI.ControlesVD.TextBoxStandardDecimals();
            this.btnCancelar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(298, 199);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(121, 23);
            this.btnAceptar.TabIndex = 1;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // lblImportePedido
            // 
            this.lblImportePedido.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblImportePedido.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImportePedido.Location = new System.Drawing.Point(12, 9);
            this.lblImportePedido.Name = "lblImportePedido";
            this.lblImportePedido.Size = new System.Drawing.Size(407, 27);
            this.lblImportePedido.TabIndex = 18;
            this.lblImportePedido.Text = "Importe Pedido:";
            // 
            // label2
            // 
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(407, 27);
            this.label2.TabIndex = 19;
            this.label2.Text = "Abona Cliente:";
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // btnFechaHoraCobro
            // 
            this.btnFechaHoraCobro.Location = new System.Drawing.Point(12, 199);
            this.btnFechaHoraCobro.Name = "btnFechaHoraCobro";
            this.btnFechaHoraCobro.Size = new System.Drawing.Size(127, 23);
            this.btnFechaHoraCobro.TabIndex = 21;
            this.btnFechaHoraCobro.Text = "Fecha/Hora Cobro";
            this.btnFechaHoraCobro.UseVisualStyleBackColor = true;
            this.btnFechaHoraCobro.Click += new System.EventHandler(this.btnFechaHoraCobro_Click);
            // 
            // txtPagos
            // 
            this.txtPagos.BackColor = System.Drawing.Color.White;
            this.txtPagos.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPagos.Location = new System.Drawing.Point(12, 82);
            this.txtPagos.Multiline = true;
            this.txtPagos.Name = "txtPagos";
            this.txtPagos.ReadOnly = true;
            this.txtPagos.Size = new System.Drawing.Size(407, 111);
            this.txtPagos.TabIndex = 20;
            // 
            // txtEntregaCliente
            // 
            this.txtEntregaCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEntregaCliente.Location = new System.Drawing.Point(298, 50);
            this.txtEntregaCliente.Name = "txtEntregaCliente";
            this.txtEntregaCliente.Size = new System.Drawing.Size(121, 26);
            this.txtEntregaCliente.TabIndex = 0;
            this.txtEntregaCliente.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtEntregaCliente_KeyDown);
            this.txtEntregaCliente.Validating += new System.ComponentModel.CancelEventHandler(this.txtEntregaCliente_Validating);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(209, 199);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(83, 23);
            this.btnCancelar.TabIndex = 22;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click_1);
            // 
            // frmCobroParcial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(431, 239);
            this.ControlBox = false;
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnFechaHoraCobro);
            this.Controls.Add(this.txtPagos);
            this.Controls.Add(this.lblImportePedido);
            this.Controls.Add(this.txtEntregaCliente);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "frmCobroParcial";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cobro Parcial del Pedido";
            this.Load += new System.EventHandler(this.frmCobroParcial_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmCobroParcial_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAceptar;
        private ControlesVD.TextBoxStandardDecimals txtEntregaCliente;
        private System.Windows.Forms.Label lblImportePedido;
        private System.Windows.Forms.Label label2;
        private ControlesVD.TextBoxStandard txtPagos;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.Button btnFechaHoraCobro;
        private System.Windows.Forms.Button btnCancelar;
    }
}