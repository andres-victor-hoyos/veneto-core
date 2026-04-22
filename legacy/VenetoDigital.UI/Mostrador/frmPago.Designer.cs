namespace VenetoDigital.UI.Mostrador
{
    partial class frmPago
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPago));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblFormadePago = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblVuelto = new System.Windows.Forms.Label();
            this.btnEfectivo = new System.Windows.Forms.Button();
            this.gbFormasPago = new System.Windows.Forms.GroupBox();
            this.btnMercadoPago = new System.Windows.Forms.Button();
            this.btnBonos = new System.Windows.Forms.Button();
            this.btnTarjeta = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblOtrosPagos = new System.Windows.Forms.Label();
            this.pnlOtrosPagos = new System.Windows.Forms.Panel();
            this.backgroundWorkerPago = new System.ComponentModel.BackgroundWorker();
            this.pnlWait = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.pbWait = new System.Windows.Forms.PictureBox();
            this.txtOtrosPagos = new VenetoDigital.UI.ControlesVD.TextBoxStandardDecimals();
            this.txtPago = new VenetoDigital.UI.ControlesVD.TextBoxStandardDecimals();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.gbFormasPago.SuspendLayout();
            this.pnlOtrosPagos.SuspendLayout();
            this.pnlWait.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWait)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblTotal);
            this.panel1.Location = new System.Drawing.Point(699, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(244, 56);
            this.panel1.TabIndex = 23;
            // 
            // lblTotal
            // 
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotal.Font = new System.Drawing.Font("Arial Black", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.White;
            this.lblTotal.Location = new System.Drawing.Point(-2, -2);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(239, 52);
            this.lblTotal.TabIndex = 8;
            this.lblTotal.Text = "0.0";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Arial Black", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(557, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(136, 52);
            this.label4.TabIndex = 33;
            this.label4.Text = "Total:";
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.Color.Black;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.lblFormadePago);
            this.panel2.Location = new System.Drawing.Point(158, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(396, 56);
            this.panel2.TabIndex = 24;
            // 
            // lblFormadePago
            // 
            this.lblFormadePago.Font = new System.Drawing.Font("Arial Black", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormadePago.ForeColor = System.Drawing.Color.White;
            this.lblFormadePago.Location = new System.Drawing.Point(3, 0);
            this.lblFormadePago.Name = "lblFormadePago";
            this.lblFormadePago.Size = new System.Drawing.Size(342, 50);
            this.lblFormadePago.TabIndex = 34;
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.BackColor = System.Drawing.Color.Black;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.txtPago);
            this.panel3.Location = new System.Drawing.Point(699, 77);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(244, 56);
            this.panel3.TabIndex = 24;
            // 
            // panel4
            // 
            this.panel4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel4.BackColor = System.Drawing.Color.Black;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel4.Controls.Add(this.lblVuelto);
            this.panel4.Location = new System.Drawing.Point(699, 217);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(244, 56);
            this.panel4.TabIndex = 25;
            // 
            // lblVuelto
            // 
            this.lblVuelto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVuelto.Font = new System.Drawing.Font("Arial Black", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVuelto.ForeColor = System.Drawing.Color.White;
            this.lblVuelto.Location = new System.Drawing.Point(3, -2);
            this.lblVuelto.Name = "lblVuelto";
            this.lblVuelto.Size = new System.Drawing.Size(234, 52);
            this.lblVuelto.TabIndex = 9;
            this.lblVuelto.Text = "0.0";
            this.lblVuelto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnEfectivo
            // 
            this.btnEfectivo.BackColor = System.Drawing.Color.White;
            this.btnEfectivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEfectivo.ForeColor = System.Drawing.Color.Black;
            this.btnEfectivo.Location = new System.Drawing.Point(10, 30);
            this.btnEfectivo.Margin = new System.Windows.Forms.Padding(4);
            this.btnEfectivo.Name = "btnEfectivo";
            this.btnEfectivo.Size = new System.Drawing.Size(119, 56);
            this.btnEfectivo.TabIndex = 28;
            this.btnEfectivo.TabStop = false;
            this.btnEfectivo.Text = "F1-Efectivo";
            this.btnEfectivo.UseVisualStyleBackColor = false;
            this.btnEfectivo.Click += new System.EventHandler(this.btnEfectivo_Click);
            // 
            // gbFormasPago
            // 
            this.gbFormasPago.BackColor = System.Drawing.Color.Transparent;
            this.gbFormasPago.Controls.Add(this.btnMercadoPago);
            this.gbFormasPago.Controls.Add(this.btnBonos);
            this.gbFormasPago.Controls.Add(this.btnTarjeta);
            this.gbFormasPago.Controls.Add(this.btnEfectivo);
            this.gbFormasPago.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbFormasPago.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.gbFormasPago.Location = new System.Drawing.Point(13, 12);
            this.gbFormasPago.Name = "gbFormasPago";
            this.gbFormasPago.Size = new System.Drawing.Size(139, 343);
            this.gbFormasPago.TabIndex = 29;
            this.gbFormasPago.TabStop = false;
            this.gbFormasPago.Text = "Formas de Pago";
            // 
            // btnMercadoPago
            // 
            this.btnMercadoPago.BackColor = System.Drawing.Color.White;
            this.btnMercadoPago.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMercadoPago.ForeColor = System.Drawing.Color.Black;
            this.btnMercadoPago.Location = new System.Drawing.Point(10, 222);
            this.btnMercadoPago.Margin = new System.Windows.Forms.Padding(4);
            this.btnMercadoPago.Name = "btnMercadoPago";
            this.btnMercadoPago.Size = new System.Drawing.Size(119, 56);
            this.btnMercadoPago.TabIndex = 31;
            this.btnMercadoPago.TabStop = false;
            this.btnMercadoPago.Text = "F4-Mercado Pago";
            this.btnMercadoPago.UseVisualStyleBackColor = false;
            this.btnMercadoPago.Click += new System.EventHandler(this.btnMercadoPago_Click);
            // 
            // btnBonos
            // 
            this.btnBonos.BackColor = System.Drawing.Color.White;
            this.btnBonos.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBonos.ForeColor = System.Drawing.Color.Black;
            this.btnBonos.Image = global::VenetoDigital.UI.Iconos.Facturar32x32;
            this.btnBonos.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnBonos.Location = new System.Drawing.Point(10, 158);
            this.btnBonos.Margin = new System.Windows.Forms.Padding(4);
            this.btnBonos.Name = "btnBonos";
            this.btnBonos.Size = new System.Drawing.Size(119, 56);
            this.btnBonos.TabIndex = 30;
            this.btnBonos.TabStop = false;
            this.btnBonos.Text = "F3-Bono";
            this.btnBonos.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnBonos.UseVisualStyleBackColor = false;
            this.btnBonos.Click += new System.EventHandler(this.btnBonos_Click);
            // 
            // btnTarjeta
            // 
            this.btnTarjeta.BackColor = System.Drawing.Color.White;
            this.btnTarjeta.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTarjeta.ForeColor = System.Drawing.Color.Black;
            this.btnTarjeta.Location = new System.Drawing.Point(10, 94);
            this.btnTarjeta.Margin = new System.Windows.Forms.Padding(4);
            this.btnTarjeta.Name = "btnTarjeta";
            this.btnTarjeta.Size = new System.Drawing.Size(119, 56);
            this.btnTarjeta.TabIndex = 29;
            this.btnTarjeta.TabStop = false;
            this.btnTarjeta.Text = "F2-Tarjeta";
            this.btnTarjeta.UseVisualStyleBackColor = false;
            this.btnTarjeta.Click += new System.EventHandler(this.btnTarjeta_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.White;
            this.btnCerrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrar.Location = new System.Drawing.Point(663, 310);
            this.btnCerrar.Margin = new System.Windows.Forms.Padding(4);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(119, 45);
            this.btnCerrar.TabIndex = 31;
            this.btnCerrar.TabStop = false;
            this.btnCerrar.Text = "<< Volver ";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnImprimir
            // 
            this.btnImprimir.BackColor = System.Drawing.Color.White;
            this.btnImprimir.Enabled = false;
            this.btnImprimir.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImprimir.Location = new System.Drawing.Point(790, 310);
            this.btnImprimir.Margin = new System.Windows.Forms.Padding(4);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(119, 45);
            this.btnImprimir.TabIndex = 32;
            this.btnImprimir.TabStop = false;
            this.btnImprimir.Text = "Imprimir >>";
            this.btnImprimir.UseVisualStyleBackColor = false;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Arial Black", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(528, 217);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(165, 52);
            this.label1.TabIndex = 30;
            this.label1.Text = "Vuelto:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Arial Black", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(494, 77);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(199, 52);
            this.label5.TabIndex = 26;
            this.label5.Text = "Efectivo:";
            // 
            // lblOtrosPagos
            // 
            this.lblOtrosPagos.BackColor = System.Drawing.Color.Transparent;
            this.lblOtrosPagos.Font = new System.Drawing.Font("Arial Black", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOtrosPagos.ForeColor = System.Drawing.Color.White;
            this.lblOtrosPagos.Location = new System.Drawing.Point(-24, 13);
            this.lblOtrosPagos.Name = "lblOtrosPagos";
            this.lblOtrosPagos.Size = new System.Drawing.Size(325, 52);
            this.lblOtrosPagos.TabIndex = 35;
            this.lblOtrosPagos.Text = "Otros Pagos:";
            this.lblOtrosPagos.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlOtrosPagos
            // 
            this.pnlOtrosPagos.Controls.Add(this.txtOtrosPagos);
            this.pnlOtrosPagos.Controls.Add(this.lblOtrosPagos);
            this.pnlOtrosPagos.Location = new System.Drawing.Point(392, 132);
            this.pnlOtrosPagos.Name = "pnlOtrosPagos";
            this.pnlOtrosPagos.Size = new System.Drawing.Size(561, 82);
            this.pnlOtrosPagos.TabIndex = 36;
            this.pnlOtrosPagos.Visible = false;
            // 
            // backgroundWorkerPago
            // 
            this.backgroundWorkerPago.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorkerPago_DoWork);
            this.backgroundWorkerPago.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorkerPago_RunWorkerCompleted);
            // 
            // pnlWait
            // 
            this.pnlWait.Controls.Add(this.label2);
            this.pnlWait.Controls.Add(this.pbWait);
            this.pnlWait.Location = new System.Drawing.Point(210, 303);
            this.pnlWait.Name = "pnlWait";
            this.pnlWait.Size = new System.Drawing.Size(261, 52);
            this.pnlWait.TabIndex = 38;
            this.pnlWait.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(146, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 16);
            this.label2.TabIndex = 38;
            this.label2.Text = "Procesando...";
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
            // txtOtrosPagos
            // 
            this.txtOtrosPagos.BackColor = System.Drawing.Color.Black;
            this.txtOtrosPagos.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtOtrosPagos.Font = new System.Drawing.Font("Arial Black", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOtrosPagos.ForeColor = System.Drawing.Color.White;
            this.txtOtrosPagos.Location = new System.Drawing.Point(307, 10);
            this.txtOtrosPagos.MaxLength = 7;
            this.txtOtrosPagos.Name = "txtOtrosPagos";
            this.txtOtrosPagos.Size = new System.Drawing.Size(244, 60);
            this.txtOtrosPagos.TabIndex = 0;
            this.txtOtrosPagos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtOtrosPagos.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtOtrosPagos_KeyDown);
            // 
            // txtPago
            // 
            this.txtPago.BackColor = System.Drawing.Color.Black;
            this.txtPago.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPago.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPago.Font = new System.Drawing.Font("Arial Black", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPago.ForeColor = System.Drawing.Color.White;
            this.txtPago.Location = new System.Drawing.Point(3, 0);
            this.txtPago.MaxLength = 7;
            this.txtPago.Name = "txtPago";
            this.txtPago.Size = new System.Drawing.Size(234, 53);
            this.txtPago.TabIndex = 0;
            this.txtPago.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPago.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPago_KeyDown);
            // 
            // frmPago
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(955, 370);
            this.ControlBox = false;
            this.Controls.Add(this.pnlWait);
            this.Controls.Add(this.pnlOtrosPagos);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.gbFormasPago);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "frmPago";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pago";
            this.Load += new System.EventHandler(this.frmPago_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmPago_KeyDown);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.gbFormasPago.ResumeLayout(false);
            this.pnlOtrosPagos.ResumeLayout(false);
            this.pnlOtrosPagos.PerformLayout();
            this.pnlWait.ResumeLayout(false);
            this.pnlWait.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWait)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btnEfectivo;
        private System.Windows.Forms.GroupBox gbFormasPago;
        private System.Windows.Forms.Button btnTarjeta;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.Label lblVuelto;
        private System.Windows.Forms.Label label4;
        private ControlesVD.TextBoxStandardDecimals txtPago;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblFormadePago;
        private System.Windows.Forms.Button btnBonos;
        private System.Windows.Forms.Label lblOtrosPagos;
        private ControlesVD.TextBoxStandardDecimals txtOtrosPagos;
        private System.Windows.Forms.Panel pnlOtrosPagos;
        private System.ComponentModel.BackgroundWorker backgroundWorkerPago;
        private System.Windows.Forms.PictureBox pbWait;
        private System.Windows.Forms.Panel pnlWait;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnMercadoPago;
    }
}