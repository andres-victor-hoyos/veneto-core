namespace VenetoDigital.UI.Pedidos
{
    partial class frmPedidoRetiros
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPedidoRetiros));
            this.txtConcepto = new System.Windows.Forms.TextBox();
            this.gbAutorizo = new System.Windows.Forms.GroupBox();
            this.txtAutorizaNombre = new System.Windows.Forms.TextBox();
            this.txtAutoriza = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnGrabar = new System.Windows.Forms.Button();
            this.gbPedido = new System.Windows.Forms.GroupBox();
            this.lblRetira = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtApellido = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.gbAutorizo.SuspendLayout();
            this.gbPedido.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtConcepto
            // 
            this.txtConcepto.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtConcepto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConcepto.Location = new System.Drawing.Point(8, 105);
            this.txtConcepto.Multiline = true;
            this.txtConcepto.Name = "txtConcepto";
            this.txtConcepto.Size = new System.Drawing.Size(611, 115);
            this.txtConcepto.TabIndex = 1;
            this.txtConcepto.Text = "AGREGAR TEXTO OPCIONAL....";
            // 
            // gbAutorizo
            // 
            this.gbAutorizo.Controls.Add(this.txtAutorizaNombre);
            this.gbAutorizo.Controls.Add(this.txtAutoriza);
            this.gbAutorizo.Controls.Add(this.label4);
            this.gbAutorizo.Location = new System.Drawing.Point(8, 228);
            this.gbAutorizo.Name = "gbAutorizo";
            this.gbAutorizo.Size = new System.Drawing.Size(611, 87);
            this.gbAutorizo.TabIndex = 19;
            this.gbAutorizo.TabStop = false;
            this.gbAutorizo.Text = "Autorizo:";
            // 
            // txtAutorizaNombre
            // 
            this.txtAutorizaNombre.BackColor = System.Drawing.Color.LightGray;
            this.txtAutorizaNombre.Location = new System.Drawing.Point(200, 19);
            this.txtAutorizaNombre.Multiline = true;
            this.txtAutorizaNombre.Name = "txtAutorizaNombre";
            this.txtAutorizaNombre.ReadOnly = true;
            this.txtAutorizaNombre.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtAutorizaNombre.Size = new System.Drawing.Size(405, 62);
            this.txtAutorizaNombre.TabIndex = 6;
            this.txtAutorizaNombre.TabStop = false;
            // 
            // txtAutoriza
            // 
            this.txtAutoriza.Location = new System.Drawing.Point(94, 38);
            this.txtAutoriza.Name = "txtAutoriza";
            this.txtAutoriza.Size = new System.Drawing.Size(100, 22);
            this.txtAutoriza.TabIndex = 2;
            this.txtAutoriza.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox3_KeyDown);
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(14, 29);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 41);
            this.label4.TabIndex = 0;
            this.label4.Text = "Nombre Usuario";
            // 
            // btnGrabar
            // 
            this.btnGrabar.Enabled = false;
            this.btnGrabar.Location = new System.Drawing.Point(526, 349);
            this.btnGrabar.Name = "btnGrabar";
            this.btnGrabar.Size = new System.Drawing.Size(119, 23);
            this.btnGrabar.TabIndex = 4;
            this.btnGrabar.Text = "Aceptar";
            this.btnGrabar.UseVisualStyleBackColor = true;
            this.btnGrabar.Click += new System.EventHandler(this.btnGrabar_Click);
            // 
            // gbPedido
            // 
            this.gbPedido.Controls.Add(this.label2);
            this.gbPedido.Controls.Add(this.txtApellido);
            this.gbPedido.Controls.Add(this.lblRetira);
            this.gbPedido.Controls.Add(this.label1);
            this.gbPedido.Controls.Add(this.txtConcepto);
            this.gbPedido.Controls.Add(this.gbAutorizo);
            this.gbPedido.Controls.Add(this.label3);
            this.gbPedido.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbPedido.Location = new System.Drawing.Point(12, 12);
            this.gbPedido.Name = "gbPedido";
            this.gbPedido.Size = new System.Drawing.Size(628, 331);
            this.gbPedido.TabIndex = 15;
            this.gbPedido.TabStop = false;
            // 
            // lblRetira
            // 
            this.lblRetira.Location = new System.Drawing.Point(128, 22);
            this.lblRetira.Name = "lblRetira";
            this.lblRetira.Size = new System.Drawing.Size(247, 54);
            this.lblRetira.TabIndex = 7;
            this.lblRetira.Text = "Nombre Usuario";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.label1.Location = new System.Drawing.Point(15, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 23);
            this.label1.TabIndex = 7;
            this.label1.Text = "Retiro a nombre de:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtApellido
            // 
            this.txtApellido.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtApellido.Location = new System.Drawing.Point(433, 34);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(177, 22);
            this.txtApellido.TabIndex = 0;
            this.txtApellido.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtApellido_KeyDown);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(433, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(180, 12);
            this.label2.TabIndex = 21;
            this.label2.Text = "Cambiar cliente al que se le asigna el retiro.";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(503, 59);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 12);
            this.label3.TabIndex = 22;
            this.label3.Text = "Buscar por Tel. o Apellido";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmPedidoRetiros
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(652, 382);
            this.ControlBox = false;
            this.Controls.Add(this.gbPedido);
            this.Controls.Add(this.btnGrabar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPedidoRetiros";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Retiros";
            this.Load += new System.EventHandler(this.frmPedidoRetiros_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmRetiros_KeyDown);
            this.gbAutorizo.ResumeLayout(false);
            this.gbAutorizo.PerformLayout();
            this.gbPedido.ResumeLayout(false);
            this.gbPedido.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtConcepto;
        private System.Windows.Forms.GroupBox gbAutorizo;
        private System.Windows.Forms.TextBox txtAutoriza;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtAutorizaNombre;
        private System.Windows.Forms.Button btnGrabar;
        private System.Windows.Forms.GroupBox gbPedido;
        private System.Windows.Forms.Label lblRetira;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private ControlesVD.TextBoxStandard txtApellido;
        private System.Windows.Forms.Label label3;
    }
}