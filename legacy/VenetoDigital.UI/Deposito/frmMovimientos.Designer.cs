namespace VenetoDigital.UI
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMovimientos));
            this.btnCancelar = new System.Windows.Forms.Button();
            this.txtNumero = new System.Windows.Forms.MaskedTextBox();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnImportar = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.abrirArchivoDialogo = new System.Windows.Forms.OpenFileDialog();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.pnlWait = new System.Windows.Forms.Panel();
            this.pbWait = new System.Windows.Forms.PictureBox();
            this.rbRemito = new System.Windows.Forms.RadioButton();
            this.rbDesdeNota = new System.Windows.Forms.RadioButton();
            this.pnlWait.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWait)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(321, 218);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(68, 24);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "Salir";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // txtNumero
            // 
            this.txtNumero.Location = new System.Drawing.Point(237, 105);
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.Size = new System.Drawing.Size(128, 20);
            this.txtNumero.TabIndex = 3;
            // 
            // dtpFecha
            // 
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(49, 105);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(128, 20);
            this.dtpFecha.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 109);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Fecha";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(187, 109);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Numero";
            // 
            // btnImportar
            // 
            this.btnImportar.Location = new System.Drawing.Point(9, 163);
            this.btnImportar.Name = "btnImportar";
            this.btnImportar.Size = new System.Drawing.Size(106, 21);
            this.btnImportar.TabIndex = 1;
            this.btnImportar.Text = "Importar";
            this.btnImportar.UseVisualStyleBackColor = true;
            this.btnImportar.Click += new System.EventHandler(this.btnCargar_Click);
            // 
            // lblTitulo
            // 
            this.lblTitulo.BackColor = System.Drawing.Color.Gray;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(9, 5);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(385, 33);
            this.lblTitulo.TabIndex = 5;
            this.lblTitulo.Text = "Actualización Stock";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerReportsProgress = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            // 
            // pnlWait
            // 
            this.pnlWait.Controls.Add(this.pbWait);
            this.pnlWait.Location = new System.Drawing.Point(125, 143);
            this.pnlWait.Name = "pnlWait";
            this.pnlWait.Size = new System.Drawing.Size(156, 44);
            this.pnlWait.TabIndex = 39;
            this.pnlWait.Visible = false;
            // 
            // pbWait
            // 
            this.pbWait.Image = global::VenetoDigital.UI.Properties.Resources.Wait_frmPago3;
            this.pbWait.Location = new System.Drawing.Point(3, 20);
            this.pbWait.Name = "pbWait";
            this.pbWait.Size = new System.Drawing.Size(137, 21);
            this.pbWait.TabIndex = 37;
            this.pbWait.TabStop = false;
            // 
            // rbRemito
            // 
            this.rbRemito.AutoSize = true;
            this.rbRemito.Checked = true;
            this.rbRemito.Location = new System.Drawing.Point(59, 41);
            this.rbRemito.Name = "rbRemito";
            this.rbRemito.Size = new System.Drawing.Size(257, 17);
            this.rbRemito.TabIndex = 40;
            this.rbRemito.TabStop = true;
            this.rbRemito.Text = "Desde Remito (Sumará la cantidad a la existente)";
            this.rbRemito.UseVisualStyleBackColor = true;
            this.rbRemito.CheckedChanged += new System.EventHandler(this.rbRemito_CheckedChanged);
            // 
            // rbDesdeNota
            // 
            this.rbDesdeNota.AutoSize = true;
            this.rbDesdeNota.Location = new System.Drawing.Point(59, 64);
            this.rbDesdeNota.Name = "rbDesdeNota";
            this.rbDesdeNota.Size = new System.Drawing.Size(279, 17);
            this.rbDesdeNota.TabIndex = 41;
            this.rbDesdeNota.Text = "Desde Nota de Pedido (Seteará la cantidad existente)";
            this.rbDesdeNota.UseVisualStyleBackColor = true;
            this.rbDesdeNota.CheckedChanged += new System.EventHandler(this.rbDesdeNota_CheckedChanged);
            // 
            // frmMovimientos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(401, 254);
            this.Controls.Add(this.rbDesdeNota);
            this.Controls.Add(this.rbRemito);
            this.Controls.Add(this.txtNumero);
            this.Controls.Add(this.dtpFecha);
            this.Controls.Add(this.pnlWait);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnImportar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.btnCancelar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(421, 297);
            this.MinimumSize = new System.Drawing.Size(421, 297);
            this.Name = "frmMovimientos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "";
            this.Load += new System.EventHandler(this.frmMovimientos_Load);
            this.pnlWait.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbWait)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.MaskedTextBox txtNumero;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnImportar;
        private System.Windows.Forms.OpenFileDialog abrirArchivoDialogo;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Panel pnlWait;
        private System.Windows.Forms.PictureBox pbWait;
        private System.Windows.Forms.RadioButton rbRemito;
        private System.Windows.Forms.RadioButton rbDesdeNota;
    }
}