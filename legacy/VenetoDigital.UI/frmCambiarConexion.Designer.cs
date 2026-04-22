namespace VenetoDigital.UI
{
    partial class frmCambiarConexion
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
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.txtServer = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnTest = new System.Windows.Forms.Button();
            this.lblMensajes = new System.Windows.Forms.Label();
            this.pnlWait = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.pbWait = new System.Windows.Forms.PictureBox();
            this.backgroundWorkerPago = new System.ComponentModel.BackgroundWorker();
            this.txtDbName = new System.Windows.Forms.TextBox();
            this.lblDbName = new System.Windows.Forms.Label();
            this.pnlWait.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWait)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(109, 178);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(87, 30);
            this.btnCancelar.TabIndex = 0;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(202, 178);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(91, 30);
            this.btnAceptar.TabIndex = 1;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // txtServer
            // 
            this.txtServer.Location = new System.Drawing.Point(17, 28);
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(179, 20);
            this.txtServer.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(44, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "SERVIDOR\\INSTANCIA";
            // 
            // btnTest
            // 
            this.btnTest.Location = new System.Drawing.Point(213, 26);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(49, 23);
            this.btnTest.TabIndex = 4;
            this.btnTest.Text = "TEST";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // 
            // lblMensajes
            // 
            this.lblMensajes.BackColor = System.Drawing.Color.Transparent;
            this.lblMensajes.ForeColor = System.Drawing.Color.Red;
            this.lblMensajes.Location = new System.Drawing.Point(16, 108);
            this.lblMensajes.Name = "lblMensajes";
            this.lblMensajes.Size = new System.Drawing.Size(248, 61);
            this.lblMensajes.TabIndex = 8;
            // 
            // pnlWait
            // 
            this.pnlWait.Controls.Add(this.label2);
            this.pnlWait.Controls.Add(this.pbWait);
            this.pnlWait.Location = new System.Drawing.Point(12, 106);
            this.pnlWait.Name = "pnlWait";
            this.pnlWait.Size = new System.Drawing.Size(261, 52);
            this.pnlWait.TabIndex = 39;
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
            // backgroundWorkerPago
            // 
            this.backgroundWorkerPago.WorkerReportsProgress = true;
            this.backgroundWorkerPago.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorkerPago_DoWork);
            this.backgroundWorkerPago.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorkerPago_ProgressChanged);
            this.backgroundWorkerPago.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorkerPago_RunWorkerCompleted);
            // 
            // txtDbName
            // 
            this.txtDbName.Location = new System.Drawing.Point(17, 67);
            this.txtDbName.Name = "txtDbName";
            this.txtDbName.Size = new System.Drawing.Size(179, 20);
            this.txtDbName.TabIndex = 40;
            this.txtDbName.Visible = false;
            // 
            // lblDbName
            // 
            this.lblDbName.AutoSize = true;
            this.lblDbName.Location = new System.Drawing.Point(44, 51);
            this.lblDbName.Name = "lblDbName";
            this.lblDbName.Size = new System.Drawing.Size(143, 13);
            this.lblDbName.TabIndex = 41;
            this.lblDbName.Text = "Nombre de la Base de Datos";
            this.lblDbName.Visible = false;
            // 
            // frmCambiarConexion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(296, 220);
            this.ControlBox = false;
            this.Controls.Add(this.lblDbName);
            this.Controls.Add(this.txtDbName);
            this.Controls.Add(this.pnlWait);
            this.Controls.Add(this.lblMensajes);
            this.Controls.Add(this.btnTest);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtServer);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.btnCancelar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.KeyPreview = true;
            this.Name = "frmCambiarConexion";
            this.Text = "Servidor Alternativo";
            this.Load += new System.EventHandler(this.frmCambiarConexion_Load);
            this.pnlWait.ResumeLayout(false);
            this.pnlWait.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWait)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Label lblMensajes;
        private System.Windows.Forms.Panel pnlWait;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pbWait;
        private System.ComponentModel.BackgroundWorker backgroundWorkerPago;
        private System.Windows.Forms.TextBox txtDbName;
        private System.Windows.Forms.Label lblDbName;
    }
}