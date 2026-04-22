namespace VenetoDigital.UI
{
    partial class frmImpotarActualizacion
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmImpotarActualizacion));
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.pbWait = new System.Windows.Forms.PictureBox();
            this.btnImportar = new System.Windows.Forms.Button();
            this.bwImportar = new System.ComponentModel.BackgroundWorker();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnSel = new System.Windows.Forms.Button();
            this.lblPath = new System.Windows.Forms.Label();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWait)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblPath);
            this.groupBox2.Controls.Add(this.btnSel);
            this.groupBox2.Controls.Add(this.btnCerrar);
            this.groupBox2.Controls.Add(this.pbWait);
            this.groupBox2.Controls.Add(this.btnImportar);
            this.groupBox2.Location = new System.Drawing.Point(12, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(375, 127);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Seleccione Archivo Local:";
            // 
            // pbWait
            // 
            this.pbWait.Image = global::VenetoDigital.UI.Properties.Resources.Wait_frmPago3;
            this.pbWait.Location = new System.Drawing.Point(6, 88);
            this.pbWait.Name = "pbWait";
            this.pbWait.Size = new System.Drawing.Size(148, 22);
            this.pbWait.TabIndex = 3;
            this.pbWait.TabStop = false;
            this.pbWait.Visible = false;
            // 
            // btnImportar
            // 
            this.btnImportar.Location = new System.Drawing.Point(193, 88);
            this.btnImportar.Name = "btnImportar";
            this.btnImportar.Size = new System.Drawing.Size(90, 33);
            this.btnImportar.TabIndex = 2;
            this.btnImportar.Text = "Importar";
            this.btnImportar.UseVisualStyleBackColor = true;
            this.btnImportar.Click += new System.EventHandler(this.btnExportar_Click);
            // 
            // bwImportar
            // 
            this.bwImportar.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bwImportar_DoWork);
            this.bwImportar.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bwImportar_RunWorkerCompleted);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(299, 88);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(70, 33);
            this.btnCerrar.TabIndex = 4;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnSel
            // 
            this.btnSel.Location = new System.Drawing.Point(6, 33);
            this.btnSel.Name = "btnSel";
            this.btnSel.Size = new System.Drawing.Size(135, 33);
            this.btnSel.TabIndex = 5;
            this.btnSel.Text = "Seleccionar Archivo...";
            this.btnSel.UseVisualStyleBackColor = true;
            this.btnSel.Click += new System.EventHandler(this.btnSel_Click);
            // 
            // lblPath
            // 
            this.lblPath.Location = new System.Drawing.Point(167, 33);
            this.lblPath.Name = "lblPath";
            this.lblPath.Size = new System.Drawing.Size(194, 33);
            this.lblPath.TabIndex = 6;
            // 
            // frmImpotarActualizacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(403, 151);
            this.Controls.Add(this.groupBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmImpotarActualizacion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Importar";
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbWait)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnImportar;
        private System.ComponentModel.BackgroundWorker bwImportar;
        private System.Windows.Forms.PictureBox pbWait;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Label lblPath;
        private System.Windows.Forms.Button btnSel;
    }
}