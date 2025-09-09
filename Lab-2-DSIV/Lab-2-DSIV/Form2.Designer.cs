namespace Lab_2_DSIV
{
    partial class FormResultados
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormResultados));
            this.lblTituloRes = new System.Windows.Forms.Label();
            this.lblEmpleadoCaption = new System.Windows.Forms.Label();
            this.lblCedulaCaption = new System.Windows.Forms.Label();
            this.lblSSCaption = new System.Windows.Forms.Label();
            this.lblSECaption = new System.Windows.Forms.Label();
            this.lblISRCaption = new System.Windows.Forms.Label();
            this.lblNetoCaption = new System.Windows.Forms.Label();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.SuspendLayout();
            // 
            // lblTituloRes
            // 
            this.lblTituloRes.AutoSize = true;
            this.lblTituloRes.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloRes.Location = new System.Drawing.Point(50, 30);
            this.lblTituloRes.Name = "lblTituloRes";
            this.lblTituloRes.Size = new System.Drawing.Size(362, 45);
            this.lblTituloRes.TabIndex = 0;
            this.lblTituloRes.Text = "Resultados del cálculo";
            // 
            // lblEmpleadoCaption
            // 
            this.lblEmpleadoCaption.AutoSize = true;
            this.lblEmpleadoCaption.Font = new System.Drawing.Font("Segoe UI Light", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpleadoCaption.Location = new System.Drawing.Point(50, 100);
            this.lblEmpleadoCaption.Name = "lblEmpleadoCaption";
            this.lblEmpleadoCaption.Size = new System.Drawing.Size(20, 28);
            this.lblEmpleadoCaption.TabIndex = 1;
            this.lblEmpleadoCaption.Text = "-";
            // 
            // lblCedulaCaption
            // 
            this.lblCedulaCaption.AutoSize = true;
            this.lblCedulaCaption.Font = new System.Drawing.Font("Segoe UI Light", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCedulaCaption.Location = new System.Drawing.Point(50, 150);
            this.lblCedulaCaption.Name = "lblCedulaCaption";
            this.lblCedulaCaption.Size = new System.Drawing.Size(20, 28);
            this.lblCedulaCaption.TabIndex = 2;
            this.lblCedulaCaption.Text = "-";
            // 
            // lblSSCaption
            // 
            this.lblSSCaption.AutoSize = true;
            this.lblSSCaption.Font = new System.Drawing.Font("Segoe UI Light", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSSCaption.Location = new System.Drawing.Point(50, 200);
            this.lblSSCaption.Name = "lblSSCaption";
            this.lblSSCaption.Size = new System.Drawing.Size(20, 28);
            this.lblSSCaption.TabIndex = 3;
            this.lblSSCaption.Text = "-";
            // 
            // lblSECaption
            // 
            this.lblSECaption.AutoSize = true;
            this.lblSECaption.Font = new System.Drawing.Font("Segoe UI Light", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSECaption.Location = new System.Drawing.Point(50, 250);
            this.lblSECaption.Name = "lblSECaption";
            this.lblSECaption.Size = new System.Drawing.Size(20, 28);
            this.lblSECaption.TabIndex = 4;
            this.lblSECaption.Text = "-";
            this.lblSECaption.Click += new System.EventHandler(this.lblSECaption_Click);
            // 
            // lblISRCaption
            // 
            this.lblISRCaption.AutoSize = true;
            this.lblISRCaption.Font = new System.Drawing.Font("Segoe UI Light", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblISRCaption.Location = new System.Drawing.Point(50, 300);
            this.lblISRCaption.Name = "lblISRCaption";
            this.lblISRCaption.Size = new System.Drawing.Size(20, 28);
            this.lblISRCaption.TabIndex = 5;
            this.lblISRCaption.Text = "-";
            // 
            // lblNetoCaption
            // 
            this.lblNetoCaption.AutoSize = true;
            this.lblNetoCaption.Font = new System.Drawing.Font("Segoe UI Light", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNetoCaption.Location = new System.Drawing.Point(50, 350);
            this.lblNetoCaption.Name = "lblNetoCaption";
            this.lblNetoCaption.Size = new System.Drawing.Size(20, 28);
            this.lblNetoCaption.TabIndex = 6;
            this.lblNetoCaption.Text = "-";
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "LOGO DE LA UTP XD.png");
            // 
            // FormResultados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblNetoCaption);
            this.Controls.Add(this.lblISRCaption);
            this.Controls.Add(this.lblSECaption);
            this.Controls.Add(this.lblSSCaption);
            this.Controls.Add(this.lblCedulaCaption);
            this.Controls.Add(this.lblEmpleadoCaption);
            this.Controls.Add(this.lblTituloRes);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormResultados";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ISR Panamá – Resultados";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTituloRes;
        private System.Windows.Forms.Label lblEmpleadoCaption;
        private System.Windows.Forms.Label lblCedulaCaption;
        private System.Windows.Forms.Label lblSSCaption;
        private System.Windows.Forms.Label lblSECaption;
        private System.Windows.Forms.Label lblISRCaption;
        private System.Windows.Forms.Label lblNetoCaption;
        private System.Windows.Forms.ImageList imageList1;
    }
}