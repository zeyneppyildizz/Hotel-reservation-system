namespace Otel_Rezervasyon_Sistemii
{
    partial class frmAnaSayfa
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAnaSayfa));
            this.label_kullaniciTuru = new System.Windows.Forms.Label();
            this.pictureBox_close = new System.Windows.Forms.PictureBox();
            this.pictureBox_user = new System.Windows.Forms.PictureBox();
            this.ovalButton_musteri = new Otel_Rezervasyon_Sistemii.OvalButton();
            this.ovalButton_sistemYoneticisi = new Otel_Rezervasyon_Sistemii.OvalButton();
            this.ovalButton_otelYoneticisi = new Otel_Rezervasyon_Sistemii.OvalButton();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_close)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_user)).BeginInit();
            this.SuspendLayout();
            // 
            // label_kullaniciTuru
            // 
            this.label_kullaniciTuru.AutoSize = true;
            this.label_kullaniciTuru.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_kullaniciTuru.Location = new System.Drawing.Point(227, 200);
            this.label_kullaniciTuru.Name = "label_kullaniciTuru";
            this.label_kullaniciTuru.Size = new System.Drawing.Size(362, 29);
            this.label_kullaniciTuru.TabIndex = 0;
            this.label_kullaniciTuru.Text = "Lütfen Kullanıcı Türünü Seçiniz";
            // 
            // pictureBox_close
            // 
            this.pictureBox_close.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_close.Image")));
            this.pictureBox_close.Location = new System.Drawing.Point(691, 12);
            this.pictureBox_close.Name = "pictureBox_close";
            this.pictureBox_close.Size = new System.Drawing.Size(19, 17);
            this.pictureBox_close.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_close.TabIndex = 13;
            this.pictureBox_close.TabStop = false;
            this.pictureBox_close.Click += new System.EventHandler(this.pictureBox_close_Click);
            // 
            // pictureBox_user
            // 
            this.pictureBox_user.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_user.Image")));
            this.pictureBox_user.Location = new System.Drawing.Point(319, 79);
            this.pictureBox_user.Name = "pictureBox_user";
            this.pictureBox_user.Size = new System.Drawing.Size(106, 100);
            this.pictureBox_user.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_user.TabIndex = 14;
            this.pictureBox_user.TabStop = false;
            // 
            // ovalButton_musteri
            // 
            this.ovalButton_musteri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(74)))), ((int)(((byte)(0)))));
            this.ovalButton_musteri.FlatAppearance.BorderSize = 0;
            this.ovalButton_musteri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ovalButton_musteri.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ovalButton_musteri.ForeColor = System.Drawing.Color.White;
            this.ovalButton_musteri.Location = new System.Drawing.Point(108, 258);
            this.ovalButton_musteri.Name = "ovalButton_musteri";
            this.ovalButton_musteri.Size = new System.Drawing.Size(515, 53);
            this.ovalButton_musteri.TabIndex = 15;
            this.ovalButton_musteri.Text = "Müşteri";
            this.ovalButton_musteri.UseVisualStyleBackColor = false;
            this.ovalButton_musteri.Click += new System.EventHandler(this.ovalButton_musteri_Click);
            // 
            // ovalButton_sistemYoneticisi
            // 
            this.ovalButton_sistemYoneticisi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.ovalButton_sistemYoneticisi.FlatAppearance.BorderSize = 0;
            this.ovalButton_sistemYoneticisi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ovalButton_sistemYoneticisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ovalButton_sistemYoneticisi.ForeColor = System.Drawing.Color.White;
            this.ovalButton_sistemYoneticisi.Location = new System.Drawing.Point(108, 317);
            this.ovalButton_sistemYoneticisi.Name = "ovalButton_sistemYoneticisi";
            this.ovalButton_sistemYoneticisi.Size = new System.Drawing.Size(515, 53);
            this.ovalButton_sistemYoneticisi.TabIndex = 16;
            this.ovalButton_sistemYoneticisi.Text = "Sistem Yöneticisi";
            this.ovalButton_sistemYoneticisi.UseVisualStyleBackColor = false;
            this.ovalButton_sistemYoneticisi.Click += new System.EventHandler(this.ovalButton_sistemYoneticisi_Click);
            // 
            // ovalButton_otelYoneticisi
            // 
            this.ovalButton_otelYoneticisi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(172)))), ((int)(((byte)(13)))));
            this.ovalButton_otelYoneticisi.FlatAppearance.BorderSize = 0;
            this.ovalButton_otelYoneticisi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ovalButton_otelYoneticisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ovalButton_otelYoneticisi.Location = new System.Drawing.Point(108, 376);
            this.ovalButton_otelYoneticisi.Name = "ovalButton_otelYoneticisi";
            this.ovalButton_otelYoneticisi.Size = new System.Drawing.Size(515, 53);
            this.ovalButton_otelYoneticisi.TabIndex = 17;
            this.ovalButton_otelYoneticisi.Text = "Otel Yöneticisi";
            this.ovalButton_otelYoneticisi.UseVisualStyleBackColor = false;
            this.ovalButton_otelYoneticisi.Click += new System.EventHandler(this.ovalButton_otelYoneticisi_Click);
            // 
            // frmAnaSayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(723, 516);
            this.Controls.Add(this.ovalButton_otelYoneticisi);
            this.Controls.Add(this.ovalButton_sistemYoneticisi);
            this.Controls.Add(this.ovalButton_musteri);
            this.Controls.Add(this.pictureBox_user);
            this.Controls.Add(this.pictureBox_close);
            this.Controls.Add(this.label_kullaniciTuru);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmAnaSayfa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ana Sayfa";
            this.Load += new System.EventHandler(this.frmAnaSayfa_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_close)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_user)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label_kullaniciTuru;
        private System.Windows.Forms.PictureBox pictureBox_close;
        private System.Windows.Forms.PictureBox pictureBox_user;
        private OvalButton ovalButton_musteri;
        private OvalButton ovalButton_sistemYoneticisi;
        private OvalButton ovalButton_otelYoneticisi;
    }
}

