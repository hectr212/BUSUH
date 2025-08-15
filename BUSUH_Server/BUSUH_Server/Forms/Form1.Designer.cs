namespace BUSUH_Server
{
    partial class frmMain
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
            this.btnTerminales = new System.Windows.Forms.Button();
            this.btnViajes = new System.Windows.Forms.Button();
            this.btnSocket = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnTerminales
            // 
            this.btnTerminales.Location = new System.Drawing.Point(136, 163);
            this.btnTerminales.Name = "btnTerminales";
            this.btnTerminales.Size = new System.Drawing.Size(194, 57);
            this.btnTerminales.TabIndex = 0;
            this.btnTerminales.Text = "Mantenimiento de terminales";
            this.btnTerminales.UseVisualStyleBackColor = true;
            this.btnTerminales.Click += new System.EventHandler(this.btnTerminales_Click);
            // 
            // btnViajes
            // 
            this.btnViajes.Location = new System.Drawing.Point(136, 239);
            this.btnViajes.Name = "btnViajes";
            this.btnViajes.Size = new System.Drawing.Size(194, 57);
            this.btnViajes.TabIndex = 1;
            this.btnViajes.Text = "Mantenimiento de viajes";
            this.btnViajes.UseVisualStyleBackColor = true;
            this.btnViajes.Click += new System.EventHandler(this.btnViajes_Click);
            // 
            // btnSocket
            // 
            this.btnSocket.Location = new System.Drawing.Point(136, 317);
            this.btnSocket.Name = "btnSocket";
            this.btnSocket.Size = new System.Drawing.Size(194, 57);
            this.btnSocket.TabIndex = 2;
            this.btnSocket.Text = "Socket de comunicación";
            this.btnSocket.UseVisualStyleBackColor = true;
            this.btnSocket.Click += new System.EventHandler(this.btnSocket_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(190, 99);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Menú Principal";
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(476, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSocket);
            this.Controls.Add(this.btnViajes);
            this.Controls.Add(this.btnTerminales);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bus UH";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnTerminales;
        private System.Windows.Forms.Button btnViajes;
        private System.Windows.Forms.Button btnSocket;
        private System.Windows.Forms.Label label1;
    }
}

