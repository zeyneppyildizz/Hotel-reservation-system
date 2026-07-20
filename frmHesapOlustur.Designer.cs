namespace Otel_Rezervasyon_Sistemii
{
    partial class frmHesapOlustur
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHesapOlustur));
            this.lnkLbl_hesapolustur_girisyap = new System.Windows.Forms.LinkLabel();
            this.label_hesabinizZatenVarMi = new System.Windows.Forms.Label();
            this.label_hesapOlustur = new System.Windows.Forms.Label();
            this.pictureBox_close = new System.Windows.Forms.PictureBox();
            this.txtKayitSifre = new System.Windows.Forms.TextBox();
            this.txtKayitMail = new System.Windows.Forms.TextBox();
            this.txtKayitSifreDogrula = new System.Windows.Forms.TextBox();
            this.pictureBox_email = new System.Windows.Forms.PictureBox();
            this.pictureBox_back = new System.Windows.Forms.PictureBox();
            this.ovalButton_hesapOlustur = new Otel_Rezervasyon_Sistemii.OvalButton();
            this.pictureBox_sifreDogrula = new System.Windows.Forms.PictureBox();
            this.pictureBox_sifre = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_close)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_email)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_back)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_sifreDogrula)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_sifre)).BeginInit();
            this.SuspendLayout();
            // 
            // lnkLbl_hesapolustur_girisyap
            // 
            this.lnkLbl_hesapolustur_girisyap.AutoSize = true;
            this.lnkLbl_hesapolustur_girisyap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lnkLbl_hesapolustur_girisyap.Location = new System.Drawing.Point(260, 493);
            this.lnkLbl_hesapolustur_girisyap.Name = "lnkLbl_hesapolustur_girisyap";
            this.lnkLbl_hesapolustur_girisyap.Size = new System.Drawing.Size(78, 20);
            this.lnkLbl_hesapolustur_girisyap.TabIndex = 8;
            this.lnkLbl_hesapolustur_girisyap.TabStop = true;
            this.lnkLbl_hesapolustur_girisyap.Text = "Giriş Yap";
            this.lnkLbl_hesapolustur_girisyap.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkLbl_hesapolustur_girisyap_LinkClicked);
            // 
            // label_hesabinizZatenVarMi
            // 
            this.label_hesabinizZatenVarMi.AutoSize = true;
            this.label_hesabinizZatenVarMi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_hesabinizZatenVarMi.Location = new System.Drawing.Point(89, 493);
            this.label_hesabinizZatenVarMi.Name = "label_hesabinizZatenVarMi";
            this.label_hesabinizZatenVarMi.Size = new System.Drawing.Size(190, 20);
            this.label_hesabinizZatenVarMi.TabIndex = 7;
            this.label_hesabinizZatenVarMi.Text = "Hesabınız zaten var mı?";
            // 
            // label_hesapOlustur
            // 
            this.label_hesapOlustur.AutoSize = true;
            this.label_hesapOlustur.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_hesapOlustur.Location = new System.Drawing.Point(140, 76);
            this.label_hesapOlustur.Margin = new System.Windows.Forms.Padding(3);
            this.label_hesapOlustur.Name = "label_hesapOlustur";
            this.label_hesapOlustur.Size = new System.Drawing.Size(174, 29);
            this.label_hesapOlustur.TabIndex = 1;
            this.label_hesapOlustur.Text = "Hesap Oluştur";
            // 
            // pictureBox_close
            // 
            this.pictureBox_close.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_close.Image")));
            this.pictureBox_close.Location = new System.Drawing.Point(423, 12);
            this.pictureBox_close.Name = "pictureBox_close";
            this.pictureBox_close.Size = new System.Drawing.Size(19, 17);
            this.pictureBox_close.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_close.TabIndex = 12;
            this.pictureBox_close.TabStop = false;
            this.pictureBox_close.Click += new System.EventHandler(this.pictureBox_close_Click);
            // 
            // txtKayitSifre
            // 
            this.txtKayitSifre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtKayitSifre.ForeColor = System.Drawing.Color.DimGray;
            this.txtKayitSifre.Location = new System.Drawing.Point(66, 255);
            this.txtKayitSifre.MaxLength = 150;
            this.txtKayitSifre.Name = "txtKayitSifre";
            this.txtKayitSifre.Size = new System.Drawing.Size(332, 27);
            this.txtKayitSifre.TabIndex = 14;
            this.txtKayitSifre.UseSystemPasswordChar = true;
            this.txtKayitSifre.MouseClick += new System.Windows.Forms.MouseEventHandler(this.TxtBox_girisyap_sifre_MouseClick);
            this.txtKayitSifre.Leave += new System.EventHandler(this.TxtBox_girisyap_sifre_Leave);
            // 
            // txtKayitMail
            // 
            this.txtKayitMail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtKayitMail.ForeColor = System.Drawing.Color.DimGray;
            this.txtKayitMail.Location = new System.Drawing.Point(65, 164);
            this.txtKayitMail.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.txtKayitMail.MaxLength = 150;
            this.txtKayitMail.Name = "txtKayitMail";
            this.txtKayitMail.Size = new System.Drawing.Size(332, 27);
            this.txtKayitMail.TabIndex = 13;
            this.txtKayitMail.MouseClick += new System.Windows.Forms.MouseEventHandler(this.TxtBox_girisyap_email_MouseClick);
            this.txtKayitMail.Leave += new System.EventHandler(this.TxtBox_girisyap_email_Leave);
            // 
            // txtKayitSifreDogrula
            // 
            this.txtKayitSifreDogrula.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtKayitSifreDogrula.ForeColor = System.Drawing.Color.DimGray;
            this.txtKayitSifreDogrula.Location = new System.Drawing.Point(65, 348);
            this.txtKayitSifreDogrula.MaxLength = 150;
            this.txtKayitSifreDogrula.Name = "txtKayitSifreDogrula";
            this.txtKayitSifreDogrula.Size = new System.Drawing.Size(332, 27);
            this.txtKayitSifreDogrula.TabIndex = 15;
            this.txtKayitSifreDogrula.UseSystemPasswordChar = true;
            this.txtKayitSifreDogrula.MouseClick += new System.Windows.Forms.MouseEventHandler(this.TxtBox_girisyap_sifreDogrula_MouseClick);
            this.txtKayitSifreDogrula.TextChanged += new System.EventHandler(this.TxtBox_girisyap_sifreDogrula_TextChanged);
            this.txtKayitSifreDogrula.Leave += new System.EventHandler(this.TxtBox_girisyap_sifreDogrula_Leave);
            // 
            // pictureBox_email
            // 
            this.pictureBox_email.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_email.Image")));
            this.pictureBox_email.Location = new System.Drawing.Point(34, 170);
            this.pictureBox_email.Name = "pictureBox_email";
            this.pictureBox_email.Size = new System.Drawing.Size(22, 22);
            this.pictureBox_email.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_email.TabIndex = 20;
            this.pictureBox_email.TabStop = false;
            // 
            // pictureBox_back
            // 
            this.pictureBox_back.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_back.Image")));
            this.pictureBox_back.Location = new System.Drawing.Point(12, 12);
            this.pictureBox_back.Name = "pictureBox_back";
            this.pictureBox_back.Size = new System.Drawing.Size(20, 20);
            this.pictureBox_back.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_back.TabIndex = 21;
            this.pictureBox_back.TabStop = false;
            this.pictureBox_back.Click += new System.EventHandler(this.pictureBox_back_Click);
            // 
            // ovalButton_hesapOlustur
            // 
            this.ovalButton_hesapOlustur.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(132)))), ((int)(((byte)(73)))));
            this.ovalButton_hesapOlustur.FlatAppearance.BorderSize = 0;
            this.ovalButton_hesapOlustur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ovalButton_hesapOlustur.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ovalButton_hesapOlustur.ForeColor = System.Drawing.Color.White;
            this.ovalButton_hesapOlustur.Location = new System.Drawing.Point(66, 414);
            this.ovalButton_hesapOlustur.Name = "ovalButton_hesapOlustur";
            this.ovalButton_hesapOlustur.Size = new System.Drawing.Size(332, 46);
            this.ovalButton_hesapOlustur.TabIndex = 22;
            this.ovalButton_hesapOlustur.Text = "Hesap Oluştur";
            this.ovalButton_hesapOlustur.UseVisualStyleBackColor = false;
            this.ovalButton_hesapOlustur.Click += new System.EventHandler(this.ovalButton_hesapOlustur_Click);
            // 
            // pictureBox_sifreDogrula
            // 
            this.pictureBox_sifreDogrula.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_sifreDogrula.Image")));
            this.pictureBox_sifreDogrula.Location = new System.Drawing.Point(33, 349);
            this.pictureBox_sifreDogrula.Name = "pictureBox_sifreDogrula";
            this.pictureBox_sifreDogrula.Size = new System.Drawing.Size(25, 25);
            this.pictureBox_sifreDogrula.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_sifreDogrula.TabIndex = 25;
            this.pictureBox_sifreDogrula.TabStop = false;
            // 
            // pictureBox_sifre
            // 
            this.pictureBox_sifre.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_sifre.Image")));
            this.pictureBox_sifre.Location = new System.Drawing.Point(33, 256);
            this.pictureBox_sifre.Name = "pictureBox_sifre";
            this.pictureBox_sifre.Size = new System.Drawing.Size(25, 25);
            this.pictureBox_sifre.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_sifre.TabIndex = 26;
            this.pictureBox_sifre.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(66, 142);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 20);
            this.label1.TabIndex = 27;
            this.label1.Text = "E - mail";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(69, 232);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 20);
            this.label2.TabIndex = 28;
            this.label2.Text = "Şifre";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(69, 325);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 20);
            this.label3.TabIndex = 29;
            this.label3.Text = "Şifreyi Doğrula";
            // 
            // frmHesapOlustur
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(243)))), ((int)(((byte)(244)))));
            this.ClientSize = new System.Drawing.Size(454, 579);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox_sifre);
            this.Controls.Add(this.pictureBox_sifreDogrula);
            this.Controls.Add(this.ovalButton_hesapOlustur);
            this.Controls.Add(this.pictureBox_back);
            this.Controls.Add(this.pictureBox_email);
            this.Controls.Add(this.txtKayitSifreDogrula);
            this.Controls.Add(this.txtKayitSifre);
            this.Controls.Add(this.txtKayitMail);
            this.Controls.Add(this.lnkLbl_hesapolustur_girisyap);
            this.Controls.Add(this.pictureBox_close);
            this.Controls.Add(this.label_hesabinizZatenVarMi);
            this.Controls.Add(this.label_hesapOlustur);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmHesapOlustur";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hesap_olustur";
            this.Load += new System.EventHandler(this.frmHesapOlustur_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_close)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_email)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_back)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_sifreDogrula)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_sifre)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.LinkLabel lnkLbl_hesapolustur_girisyap;
        private System.Windows.Forms.Label label_hesabinizZatenVarMi;
        private System.Windows.Forms.Label label_hesapOlustur;
        private System.Windows.Forms.PictureBox pictureBox_close;
        private System.Windows.Forms.TextBox txtKayitSifre;
        private System.Windows.Forms.TextBox txtKayitMail;
        private System.Windows.Forms.TextBox txtKayitSifreDogrula;
        private System.Windows.Forms.PictureBox pictureBox_email;
        private System.Windows.Forms.PictureBox pictureBox_back;
        private OvalButton ovalButton_hesapOlustur;
        private System.Windows.Forms.PictureBox pictureBox_sifreDogrula;
        private System.Windows.Forms.PictureBox pictureBox_sifre;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}