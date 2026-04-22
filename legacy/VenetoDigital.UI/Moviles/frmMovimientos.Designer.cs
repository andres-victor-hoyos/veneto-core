namespace VenetoDigital.UI.Moviles
{
    partial class frmMovimientos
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
            this.tabMovimientos = new System.Windows.Forms.TabControl();
            this.tabEM = new System.Windows.Forms.TabPage();
            this.txtMovilaEmpresa = new VenetoDigital.UI.ControlesVD.TextBoxStandardDecimals();
            this.label1 = new System.Windows.Forms.Label();
            this.tabRM = new System.Windows.Forms.TabPage();
            this.txtEmpresaaMovil = new VenetoDigital.UI.ControlesVD.TextBoxStandardDecimals();
            this.label2 = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabMovimientos.SuspendLayout();
            this.tabEM.SuspendLayout();
            this.tabRM.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // tabMovimientos
            // 
            this.tabMovimientos.Controls.Add(this.tabEM);
            this.tabMovimientos.Controls.Add(this.tabRM);
            this.tabMovimientos.Location = new System.Drawing.Point(12, 12);
            this.tabMovimientos.Name = "tabMovimientos";
            this.tabMovimientos.SelectedIndex = 0;
            this.tabMovimientos.Size = new System.Drawing.Size(278, 135);
            this.tabMovimientos.TabIndex = 0;
            this.tabMovimientos.TabStop = false;
            this.tabMovimientos.SelectedIndexChanged += new System.EventHandler(this.tabRM_SelectedIndexChanged);
            // 
            // tabEM
            // 
            this.tabEM.Controls.Add(this.txtMovilaEmpresa);
            this.tabEM.Controls.Add(this.label1);
            this.tabEM.Location = new System.Drawing.Point(4, 22);
            this.tabEM.Name = "tabEM";
            this.tabEM.Padding = new System.Windows.Forms.Padding(3);
            this.tabEM.Size = new System.Drawing.Size(270, 109);
            this.tabEM.TabIndex = 0;
            this.tabEM.Text = "Entrega Móvil";
            this.tabEM.UseVisualStyleBackColor = true;
            // 
            // txtMovilaEmpresa
            // 
            this.txtMovilaEmpresa.Location = new System.Drawing.Point(151, 36);
            this.txtMovilaEmpresa.MaxLength = 6;
            this.txtMovilaEmpresa.Name = "txtMovilaEmpresa";
            this.txtMovilaEmpresa.Size = new System.Drawing.Size(100, 20);
            this.txtMovilaEmpresa.TabIndex = 0;
            this.txtMovilaEmpresa.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMovilaEmpresa_KeyDown);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 56);
            this.label1.TabIndex = 0;
            this.label1.Text = "Movil Entrega a Caja";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabRM
            // 
            this.tabRM.Controls.Add(this.txtEmpresaaMovil);
            this.tabRM.Controls.Add(this.label2);
            this.tabRM.Location = new System.Drawing.Point(4, 22);
            this.tabRM.Name = "tabRM";
            this.tabRM.Padding = new System.Windows.Forms.Padding(3);
            this.tabRM.Size = new System.Drawing.Size(270, 109);
            this.tabRM.TabIndex = 1;
            this.tabRM.Text = "Recibe Móvil";
            this.tabRM.UseVisualStyleBackColor = true;
            // 
            // txtEmpresaaMovil
            // 
            this.txtEmpresaaMovil.Location = new System.Drawing.Point(148, 35);
            this.txtEmpresaaMovil.MaxLength = 6;
            this.txtEmpresaaMovil.Name = "txtEmpresaaMovil";
            this.txtEmpresaaMovil.Size = new System.Drawing.Size(100, 20);
            this.txtEmpresaaMovil.TabIndex = 1;
            this.txtEmpresaaMovil.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtEmpresaaMovil_KeyDown);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(18, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 52);
            this.label2.TabIndex = 2;
            this.label2.Text = "Caja Entrega a Móvil";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(211, 153);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 23);
            this.btnCancelar.TabIndex = 2;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // frmMovimientos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(305, 187);
            this.ControlBox = false;
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.tabMovimientos);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmMovimientos";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Movimientos";
            this.Load += new System.EventHandler(this.frmMovimientos_Load);
            this.tabMovimientos.ResumeLayout(false);
            this.tabEM.ResumeLayout(false);
            this.tabEM.PerformLayout();
            this.tabRM.ResumeLayout(false);
            this.tabRM.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabMovimientos;
        private System.Windows.Forms.TabPage tabEM;
        private ControlesVD.TextBoxStandardDecimals txtMovilaEmpresa;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabRM;
        private ControlesVD.TextBoxStandardDecimals txtEmpresaaMovil;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}