namespace App_time_lucha_V1
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.Caja_min = new System.Windows.Forms.TextBox();
            this.Caja_seg = new System.Windows.Forms.TextBox();
            this.Boton_incio = new System.Windows.Forms.Button();
            this.Boton_pausa = new System.Windows.Forms.Button();
            this.Boton_reinicio = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Caja_min
            // 
            this.Caja_min.Font = new System.Drawing.Font("Microsoft Sans Serif", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Caja_min.Location = new System.Drawing.Point(520, 191);
            this.Caja_min.Multiline = true;
            this.Caja_min.Name = "Caja_min";
            this.Caja_min.Size = new System.Drawing.Size(167, 141);
            this.Caja_min.TabIndex = 0;
            this.Caja_min.Text = "00";
            this.Caja_min.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.Caja_min.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // Caja_seg
            // 
            this.Caja_seg.Font = new System.Drawing.Font("Microsoft Sans Serif", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Caja_seg.Location = new System.Drawing.Point(783, 191);
            this.Caja_seg.Multiline = true;
            this.Caja_seg.Name = "Caja_seg";
            this.Caja_seg.Size = new System.Drawing.Size(145, 141);
            this.Caja_seg.TabIndex = 1;
            this.Caja_seg.Text = "00";
            this.Caja_seg.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Boton_incio
            // 
            this.Boton_incio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Boton_incio.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Boton_incio.Location = new System.Drawing.Point(646, 443);
            this.Boton_incio.Name = "Boton_incio";
            this.Boton_incio.Size = new System.Drawing.Size(195, 98);
            this.Boton_incio.TabIndex = 2;
            this.Boton_incio.Text = "STAR";
            this.Boton_incio.UseVisualStyleBackColor = true;
            this.Boton_incio.Click += new System.EventHandler(this.Boton_incio_Click_1);
            // 
            // Boton_pausa
            // 
            this.Boton_pausa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Boton_pausa.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Boton_pausa.Location = new System.Drawing.Point(924, 443);
            this.Boton_pausa.Name = "Boton_pausa";
            this.Boton_pausa.Size = new System.Drawing.Size(145, 98);
            this.Boton_pausa.TabIndex = 3;
            this.Boton_pausa.Text = "STOP";
            this.Boton_pausa.UseVisualStyleBackColor = true;
            this.Boton_pausa.Click += new System.EventHandler(this.Boton_pausa_Click);
            // 
            // Boton_reinicio
            // 
            this.Boton_reinicio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Boton_reinicio.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Boton_reinicio.Location = new System.Drawing.Point(384, 451);
            this.Boton_reinicio.Name = "Boton_reinicio";
            this.Boton_reinicio.Size = new System.Drawing.Size(180, 83);
            this.Boton_reinicio.TabIndex = 4;
            this.Boton_reinicio.Text = "RESTART";
            this.Boton_reinicio.UseVisualStyleBackColor = true;
            this.Boton_reinicio.Click += new System.EventHandler(this.Boton_reinicio_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1475, 717);
            this.Controls.Add(this.Boton_reinicio);
            this.Controls.Add(this.Boton_pausa);
            this.Controls.Add(this.Boton_incio);
            this.Controls.Add(this.Caja_seg);
            this.Controls.Add(this.Caja_min);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button Bt_inicio;
        private System.Windows.Forms.Button Bt_reinicio;
        private System.Windows.Forms.Button Bt_pausa;
        private System.Windows.Forms.TextBox Box_min;
        private System.Windows.Forms.TextBox Box_seg;
        private System.Windows.Forms.TextBox Caja_min;
        private System.Windows.Forms.TextBox Caja_seg;
        private System.Windows.Forms.Button Boton_incio;
        private System.Windows.Forms.Button Boton_pausa;
        private System.Windows.Forms.Button Boton_reinicio;
    }
}

