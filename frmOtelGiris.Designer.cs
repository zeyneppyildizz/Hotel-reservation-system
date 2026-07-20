namespace Otel_Rezervasyon_Sistemii
{
    partial class frmOtelGiris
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmOtelGiris));
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnGirisYap = new Otel_Rezervasyon_Sistemii.OvalButton();
            this.pictureBox_close = new System.Windows.Forms.PictureBox();
            this.pictureBox_back = new System.Windows.Forms.PictureBox();
            this.pictureBox_sifre = new System.Windows.Forms.PictureBox();
            this.txtOtelSifresi = new System.Windows.Forms.TextBox();
            this.txtOtelAdi = new System.Windows.Forms.TextBox();
            this.label_login = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox_email = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_close)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_back)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_sifre)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_email)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(81, 261);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 20);
            this.label2.TabIndex = 35;
            this.label2.Text = "Şifre";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(82, 179);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 20);
            this.label1.TabIndex = 34;
            this.label1.Text = "Otelinizin Adı";
            // 
            // btnGirisYap
            // 
            this.btnGirisYap.BackColor = System.Drawing.Color.DarkSalmon;
            this.btnGirisYap.FlatAppearance.BorderSize = 0;
            this.btnGirisYap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGirisYap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGirisYap.ForeColor = System.Drawing.Color.White;
            this.btnGirisYap.Location = new System.Drawing.Point(80, 347);
            this.btnGirisYap.Name = "btnGirisYap";
            this.btnGirisYap.Size = new System.Drawing.Size(332, 46);
            this.btnGirisYap.TabIndex = 32;
            this.btnGirisYap.Text = "Giriş Yap";
            this.btnGirisYap.UseVisualStyleBackColor = false;
            this.btnGirisYap.Click += new System.EventHandler(this.btnGirisYap_Click);
            // 
            // pictureBox_close
            // 
            this.pictureBox_close.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_close.Image")));
            this.pictureBox_close.Location = new System.Drawing.Point(467, 12);
            this.pictureBox_close.Name = "pictureBox_close";
            this.pictureBox_close.Size = new System.Drawing.Size(17, 17);
            this.pictureBox_close.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_close.TabIndex = 31;
            this.pictureBox_close.TabStop = false;
            this.pictureBox_close.Click += new System.EventHandler(this.pictureBox_close_Click);
            // 
            // pictureBox_back
            // 
            this.pictureBox_back.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_back.Image")));
            this.pictureBox_back.Location = new System.Drawing.Point(12, 12);
            this.pictureBox_back.Name = "pictureBox_back";
            this.pictureBox_back.Size = new System.Drawing.Size(20, 20);
            this.pictureBox_back.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_back.TabIndex = 30;
            this.pictureBox_back.TabStop = false;
            this.pictureBox_back.Click += new System.EventHandler(this.pictureBox_back_Click);
            // 
            // pictureBox_sifre
            // 
            this.pictureBox_sifre.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_sifre.Image")));
            this.pictureBox_sifre.Location = new System.Drawing.Point(49, 283);
            this.pictureBox_sifre.Name = "pictureBox_sifre";
            this.pictureBox_sifre.Size = new System.Drawing.Size(25, 25);
            this.pictureBox_sifre.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_sifre.TabIndex = 29;
            this.pictureBox_sifre.TabStop = false;
            // 
            // txtOtelSifresi
            // 
            this.txtOtelSifresi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtOtelSifresi.ForeColor = System.Drawing.Color.DimGray;
            this.txtOtelSifresi.Location = new System.Drawing.Point(80, 282);
            this.txtOtelSifresi.MaxLength = 150;
            this.txtOtelSifresi.Name = "txtOtelSifresi";
            this.txtOtelSifresi.Size = new System.Drawing.Size(332, 27);
            this.txtOtelSifresi.TabIndex = 26;
            this.txtOtelSifresi.UseSystemPasswordChar = true;
            this.txtOtelSifresi.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtOtelSifresi_KeyPress);
            // 
            // txtOtelAdi
            // 
            this.txtOtelAdi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtOtelAdi.ForeColor = System.Drawing.Color.DimGray;
            this.txtOtelAdi.Location = new System.Drawing.Point(80, 201);
            this.txtOtelAdi.Margin = new System.Windows.Forms.Padding(5);
            this.txtOtelAdi.MaxLength = 150;
            this.txtOtelAdi.Name = "txtOtelAdi";
            this.txtOtelAdi.Size = new System.Drawing.Size(332, 27);
            this.txtOtelAdi.TabIndex = 25;
            // 
            // label_login
            // 
            this.label_login.AutoSize = true;
            this.label_login.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_login.Location = new System.Drawing.Point(163, 66);
            this.label_login.Margin = new System.Windows.Forms.Padding(3);
            this.label_login.Name = "label_login";
            this.label_login.Size = new System.Drawing.Size(175, 29);
            this.label_login.TabIndex = 24;
            this.label_login.Text = "Otel Yöneticisi\r\n";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(193, 105);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 29);
            this.label3.TabIndex = 36;
            this.label3.Text = "Giriş Yap";
            // 
            // pictureBox_email
            // 
            this.pictureBox_email.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_email.Image")));
            this.pictureBox_email.Location = new System.Drawing.Point(49, 205);
            this.pictureBox_email.Name = "pictureBox_email";
            this.pictureBox_email.Size = new System.Drawing.Size(23, 23);
            this.pictureBox_email.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_email.TabIndex = 33;
            this.pictureBox_email.TabStop = false;
            // 
            // frmOtelGiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(496, 488);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox_email);
            this.Controls.Add(this.btnGirisYap);
            this.Controls.Add(this.pictureBox_close);
            this.Controls.Add(this.pictureBox_back);
            this.Controls.Add(this.pictureBox_sifre);
            this.Controls.Add(this.txtOtelSifresi);
            this.Controls.Add(this.txtOtelAdi);
            this.Controls.Add(this.label_login);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmOtelGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmOtelGiris";
            this.Load += new System.EventHandler(this.frmOtelGiris_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_close)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_back)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_sifre)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_email)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private OvalButton btnGirisYap;
        private System.Windows.Forms.PictureBox pictureBox_close;
        private System.Windows.Forms.PictureBox pictureBox_back;
        private System.Windows.Forms.PictureBox pictureBox_sifre;
        private System.Windows.Forms.TextBox txtOtelSifresi;
        private System.Windows.Forms.TextBox txtOtelAdi;
        private System.Windows.Forms.Label label_login;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox_email;
    }
}