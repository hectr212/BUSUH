namespace BUSUH_Client
{
    partial class Form1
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
            this.txtMensaje = new System.Windows.Forms.TextBox();
            this.btnEnviar = new System.Windows.Forms.Button();
            this.lstMensajes = new System.Windows.Forms.ListBox();
            this.btnCargarViajes = new System.Windows.Forms.Button();
            this.dgvViajes = new System.Windows.Forms.DataGridView();
            this.trmActualizar = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvViajes)).BeginInit();
            this.SuspendLayout();
            // 
            // txtMensaje
            // 
            this.txtMensaje.Location = new System.Drawing.Point(284, 236);
            this.txtMensaje.Name = "txtMensaje";
            this.txtMensaje.Size = new System.Drawing.Size(184, 20);
            this.txtMensaje.TabIndex = 0;
            this.txtMensaje.Text = "Vacío";
            // 
            // btnEnviar
            // 
            this.btnEnviar.Location = new System.Drawing.Point(284, 305);
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Size = new System.Drawing.Size(75, 23);
            this.btnEnviar.TabIndex = 1;
            this.btnEnviar.Text = "Enviar";
            this.btnEnviar.UseVisualStyleBackColor = true;
            this.btnEnviar.Click += new System.EventHandler(this.btnEnviar_Click);
            // 
            // lstMensajes
            // 
            this.lstMensajes.FormattingEnabled = true;
            this.lstMensajes.Location = new System.Drawing.Point(214, 57);
            this.lstMensajes.Name = "lstMensajes";
            this.lstMensajes.Size = new System.Drawing.Size(217, 95);
            this.lstMensajes.TabIndex = 2;
            // 
            // btnCargarViajes
            // 
            this.btnCargarViajes.Location = new System.Drawing.Point(393, 305);
            this.btnCargarViajes.Name = "btnCargarViajes";
            this.btnCargarViajes.Size = new System.Drawing.Size(75, 23);
            this.btnCargarViajes.TabIndex = 3;
            this.btnCargarViajes.Text = "Cargar viajes";
            this.btnCargarViajes.UseVisualStyleBackColor = true;
            this.btnCargarViajes.Click += new System.EventHandler(this.btnCargarViajes_Click);
            // 
            // dgvViajes
            // 
            this.dgvViajes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvViajes.Location = new System.Drawing.Point(532, 38);
            this.dgvViajes.Name = "dgvViajes";
            this.dgvViajes.Size = new System.Drawing.Size(240, 150);
            this.dgvViajes.TabIndex = 4;
            this.dgvViajes.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvViajes_CellDoubleClick);
            // 
            // trmActualizar
            // 
            this.trmActualizar.Enabled = true;
            this.trmActualizar.Interval = 5000;
            this.trmActualizar.Tick += new System.EventHandler(this.trmActualizar_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvViajes);
            this.Controls.Add(this.btnCargarViajes);
            this.Controls.Add(this.lstMensajes);
            this.Controls.Add(this.btnEnviar);
            this.Controls.Add(this.txtMensaje);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvViajes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtMensaje;
        private System.Windows.Forms.Button btnEnviar;
        private System.Windows.Forms.ListBox lstMensajes;
        private System.Windows.Forms.Button btnCargarViajes;
        private System.Windows.Forms.DataGridView dgvViajes;
        private System.Windows.Forms.Timer trmActualizar;
    }
}

