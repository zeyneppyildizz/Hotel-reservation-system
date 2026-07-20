namespace Otel_Rezervasyon_Sistemii
{
    partial class frmMusteri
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMusteri));
            this.checkBox_kahvalti = new System.Windows.Forms.CheckBox();
            this.textBox_otelAdiSehir = new System.Windows.Forms.TextBox();
            this.checkBox_ucretsizOtopark = new System.Windows.Forms.CheckBox();
            this.checkBox_ucretsizWifi = new System.Windows.Forms.CheckBox();
            this.checkBox_havuz = new System.Windows.Forms.CheckBox();
            this.checkBox_sauna = new System.Windows.Forms.CheckBox();
            this.label_otelAdiSehir = new System.Windows.Forms.Label();
            this.pictureBox_close = new System.Windows.Forms.PictureBox();
            this.pictureBox_back = new System.Windows.Forms.PictureBox();
            this.label_otelAra = new System.Windows.Forms.Label();
            this.pictureBox_wifi = new System.Windows.Forms.PictureBox();
            this.pictureBox_sauna = new System.Windows.Forms.PictureBox();
            this.pictureBox_havuz = new System.Windows.Forms.PictureBox();
            this.pictureBox_kahvalti = new System.Windows.Forms.PictureBox();
            this.pictureBox_park = new System.Windows.Forms.PictureBox();
            this.numUpDown_sisyon_yildiz = new System.Windows.Forms.NumericUpDown();
            this.label_yildizSayisi = new System.Windows.Forms.Label();
            this.listView_otelListe = new System.Windows.Forms.ListView();
            this.ovalButton_otelAra = new Otel_Rezervasyon_Sistemii.OvalButton();
            this.ovalButton_sec = new Otel_Rezervasyon_Sistemii.OvalButton();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_close)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_back)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_wifi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_sauna)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_havuz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_kahvalti)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_park)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUpDown_sisyon_yildiz)).BeginInit();
            this.SuspendLayout();
            // 
            // checkBox_kahvalti
            // 
            this.checkBox_kahvalti.AutoSize = true;
            this.checkBox_kahvalti.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.checkBox_kahvalti.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.checkBox_kahvalti.ForeColor = System.Drawing.Color.Black;
            this.checkBox_kahvalti.Location = new System.Drawing.Point(82, 324);
            this.checkBox_kahvalti.Name = "checkBox_kahvalti";
            this.checkBox_kahvalti.Size = new System.Drawing.Size(215, 25);
            this.checkBox_kahvalti.TabIndex = 9;
            this.checkBox_kahvalti.Text = "Kahvaltı/Akşam Yemeği";
            this.checkBox_kahvalti.UseVisualStyleBackColor = true;
            // 
            // textBox_otelAdiSehir
            // 
            this.textBox_otelAdiSehir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBox_otelAdiSehir.Location = new System.Drawing.Point(179, 104);
            this.textBox_otelAdiSehir.MaxLength = 300;
            this.textBox_otelAdiSehir.Multiline = true;
            this.textBox_otelAdiSehir.Name = "textBox_otelAdiSehir";
            this.textBox_otelAdiSehir.Size = new System.Drawing.Size(329, 40);
            this.textBox_otelAdiSehir.TabIndex = 5;
            // 
            // checkBox_ucretsizOtopark
            // 
            this.checkBox_ucretsizOtopark.AutoSize = true;
            this.checkBox_ucretsizOtopark.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.checkBox_ucretsizOtopark.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.checkBox_ucretsizOtopark.ForeColor = System.Drawing.Color.Black;
            this.checkBox_ucretsizOtopark.Location = new System.Drawing.Point(82, 355);
            this.checkBox_ucretsizOtopark.Name = "checkBox_ucretsizOtopark";
            this.checkBox_ucretsizOtopark.Size = new System.Drawing.Size(167, 25);
            this.checkBox_ucretsizOtopark.TabIndex = 4;
            this.checkBox_ucretsizOtopark.Text = "Ücretsiz Otopark";
            this.checkBox_ucretsizOtopark.UseVisualStyleBackColor = true;
            // 
            // checkBox_ucretsizWifi
            // 
            this.checkBox_ucretsizWifi.AutoSize = true;
            this.checkBox_ucretsizWifi.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.checkBox_ucretsizWifi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.checkBox_ucretsizWifi.ForeColor = System.Drawing.Color.Black;
            this.checkBox_ucretsizWifi.Location = new System.Drawing.Point(82, 295);
            this.checkBox_ucretsizWifi.Name = "checkBox_ucretsizWifi";
            this.checkBox_ucretsizWifi.Size = new System.Drawing.Size(148, 25);
            this.checkBox_ucretsizWifi.TabIndex = 3;
            this.checkBox_ucretsizWifi.Text = "Ücretsiz Wi-Fi";
            this.checkBox_ucretsizWifi.UseVisualStyleBackColor = true;
            // 
            // checkBox_havuz
            // 
            this.checkBox_havuz.AutoSize = true;
            this.checkBox_havuz.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.checkBox_havuz.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.checkBox_havuz.ForeColor = System.Drawing.Color.Black;
            this.checkBox_havuz.Location = new System.Drawing.Point(82, 266);
            this.checkBox_havuz.Name = "checkBox_havuz";
            this.checkBox_havuz.Size = new System.Drawing.Size(88, 25);
            this.checkBox_havuz.TabIndex = 2;
            this.checkBox_havuz.Text = "Havuz";
            this.checkBox_havuz.UseVisualStyleBackColor = true;
            // 
            // checkBox_sauna
            // 
            this.checkBox_sauna.AutoSize = true;
            this.checkBox_sauna.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.checkBox_sauna.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.checkBox_sauna.ForeColor = System.Drawing.Color.Black;
            this.checkBox_sauna.Location = new System.Drawing.Point(82, 239);
            this.checkBox_sauna.Name = "checkBox_sauna";
            this.checkBox_sauna.Size = new System.Drawing.Size(87, 25);
            this.checkBox_sauna.TabIndex = 1;
            this.checkBox_sauna.Text = "Sauna";
            this.checkBox_sauna.UseVisualStyleBackColor = true;
            // 
            // label_otelAdiSehir
            // 
            this.label_otelAdiSehir.AutoSize = true;
            this.label_otelAdiSehir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_otelAdiSehir.ForeColor = System.Drawing.Color.Black;
            this.label_otelAdiSehir.Location = new System.Drawing.Point(45, 116);
            this.label_otelAdiSehir.Name = "label_otelAdiSehir";
            this.label_otelAdiSehir.Size = new System.Drawing.Size(113, 20);
            this.label_otelAdiSehir.TabIndex = 0;
            this.label_otelAdiSehir.Text = "Otel Adı/Şehir";
            // 
            // pictureBox_close
            // 
            this.pictureBox_close.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_close.Image")));
            this.pictureBox_close.Location = new System.Drawing.Point(1137, 12);
            this.pictureBox_close.Name = "pictureBox_close";
            this.pictureBox_close.Size = new System.Drawing.Size(19, 17);
            this.pictureBox_close.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_close.TabIndex = 12;
            this.pictureBox_close.TabStop = false;
            this.pictureBox_close.Click += new System.EventHandler(this.pictureBox_close_Click);
            // 
            // pictureBox_back
            // 
            this.pictureBox_back.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_back.Image")));
            this.pictureBox_back.Location = new System.Drawing.Point(14, 14);
            this.pictureBox_back.Name = "pictureBox_back";
            this.pictureBox_back.Size = new System.Drawing.Size(22, 20);
            this.pictureBox_back.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_back.TabIndex = 13;
            this.pictureBox_back.TabStop = false;
            this.pictureBox_back.Click += new System.EventHandler(this.pictureBox_back_Click);
            // 
            // label_otelAra
            // 
            this.label_otelAra.AutoSize = true;
            this.label_otelAra.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_otelAra.Location = new System.Drawing.Point(44, 51);
            this.label_otelAra.Name = "label_otelAra";
            this.label_otelAra.Size = new System.Drawing.Size(105, 29);
            this.label_otelAra.TabIndex = 14;
            this.label_otelAra.Text = "Otel Ara";
            // 
            // pictureBox_wifi
            // 
            this.pictureBox_wifi.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_wifi.Image")));
            this.pictureBox_wifi.Location = new System.Drawing.Point(50, 295);
            this.pictureBox_wifi.Name = "pictureBox_wifi";
            this.pictureBox_wifi.Size = new System.Drawing.Size(26, 23);
            this.pictureBox_wifi.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_wifi.TabIndex = 47;
            this.pictureBox_wifi.TabStop = false;
            // 
            // pictureBox_sauna
            // 
            this.pictureBox_sauna.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_sauna.Image")));
            this.pictureBox_sauna.Location = new System.Drawing.Point(50, 237);
            this.pictureBox_sauna.Name = "pictureBox_sauna";
            this.pictureBox_sauna.Size = new System.Drawing.Size(26, 23);
            this.pictureBox_sauna.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_sauna.TabIndex = 48;
            this.pictureBox_sauna.TabStop = false;
            // 
            // pictureBox_havuz
            // 
            this.pictureBox_havuz.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_havuz.Image")));
            this.pictureBox_havuz.Location = new System.Drawing.Point(50, 266);
            this.pictureBox_havuz.Name = "pictureBox_havuz";
            this.pictureBox_havuz.Size = new System.Drawing.Size(26, 23);
            this.pictureBox_havuz.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_havuz.TabIndex = 49;
            this.pictureBox_havuz.TabStop = false;
            // 
            // pictureBox_kahvalti
            // 
            this.pictureBox_kahvalti.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_kahvalti.Image")));
            this.pictureBox_kahvalti.Location = new System.Drawing.Point(50, 324);
            this.pictureBox_kahvalti.Name = "pictureBox_kahvalti";
            this.pictureBox_kahvalti.Size = new System.Drawing.Size(26, 23);
            this.pictureBox_kahvalti.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_kahvalti.TabIndex = 50;
            this.pictureBox_kahvalti.TabStop = false;
            // 
            // pictureBox_park
            // 
            this.pictureBox_park.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_park.Image")));
            this.pictureBox_park.Location = new System.Drawing.Point(50, 353);
            this.pictureBox_park.Name = "pictureBox_park";
            this.pictureBox_park.Size = new System.Drawing.Size(26, 23);
            this.pictureBox_park.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_park.TabIndex = 51;
            this.pictureBox_park.TabStop = false;
            // 
            // numUpDown_sisyon_yildiz
            // 
            this.numUpDown_sisyon_yildiz.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.numUpDown_sisyon_yildiz.Location = new System.Drawing.Point(179, 176);
            this.numUpDown_sisyon_yildiz.Name = "numUpDown_sisyon_yildiz";
            this.numUpDown_sisyon_yildiz.Size = new System.Drawing.Size(45, 26);
            this.numUpDown_sisyon_yildiz.TabIndex = 52;
            // 
            // label_yildizSayisi
            // 
            this.label_yildizSayisi.AutoSize = true;
            this.label_yildizSayisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label_yildizSayisi.ForeColor = System.Drawing.Color.Black;
            this.label_yildizSayisi.Location = new System.Drawing.Point(46, 179);
            this.label_yildizSayisi.Name = "label_yildizSayisi";
            this.label_yildizSayisi.Size = new System.Drawing.Size(99, 20);
            this.label_yildizSayisi.TabIndex = 53;
            this.label_yildizSayisi.Text = "Yıldız Sayısı";
            // 
            // listView_otelListe
            // 
            this.listView_otelListe.HideSelection = false;
            this.listView_otelListe.Location = new System.Drawing.Point(589, 104);
            this.listView_otelListe.Name = "listView_otelListe";
            this.listView_otelListe.Size = new System.Drawing.Size(524, 367);
            this.listView_otelListe.TabIndex = 54;
            this.listView_otelListe.UseCompatibleStateImageBehavior = false;
            this.listView_otelListe.View = System.Windows.Forms.View.Details;
            this.listView_otelListe.ColumnWidthChanging += new System.Windows.Forms.ColumnWidthChangingEventHandler(this.listView_otelListe_ColumnWidthChanging);
            this.listView_otelListe.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.listView_otelListe_DrawColumnHeader);
            this.listView_otelListe.SelectedIndexChanged += new System.EventHandler(this.listView_otelListe_SelectedIndexChanged);
            // 
            // ovalButton_otelAra
            // 
            this.ovalButton_otelAra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(137)))), ((int)(((byte)(16)))));
            this.ovalButton_otelAra.FlatAppearance.BorderSize = 0;
            this.ovalButton_otelAra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ovalButton_otelAra.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ovalButton_otelAra.ForeColor = System.Drawing.Color.White;
            this.ovalButton_otelAra.Location = new System.Drawing.Point(50, 423);
            this.ovalButton_otelAra.Name = "ovalButton_otelAra";
            this.ovalButton_otelAra.Size = new System.Drawing.Size(459, 48);
            this.ovalButton_otelAra.TabIndex = 12;
            this.ovalButton_otelAra.Text = "Otel Ara";
            this.ovalButton_otelAra.UseVisualStyleBackColor = false;
            this.ovalButton_otelAra.Click += new System.EventHandler(this.ovalButton_otelAra_Click);
            // 
            // ovalButton_sec
            // 
            this.ovalButton_sec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(137)))), ((int)(((byte)(16)))));
            this.ovalButton_sec.FlatAppearance.BorderSize = 0;
            this.ovalButton_sec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ovalButton_sec.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ovalButton_sec.ForeColor = System.Drawing.Color.White;
            this.ovalButton_sec.Location = new System.Drawing.Point(1023, 477);
            this.ovalButton_sec.Name = "ovalButton_sec";
            this.ovalButton_sec.Size = new System.Drawing.Size(90, 35);
            this.ovalButton_sec.TabIndex = 0;
            this.ovalButton_sec.Text = "Seç";
            this.ovalButton_sec.UseVisualStyleBackColor = false;
            this.ovalButton_sec.Click += new System.EventHandler(this.ovalButton_sec_Click);
            // 
            // frmMusteri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1163, 564);
            this.Controls.Add(this.listView_otelListe);
            this.Controls.Add(this.label_yildizSayisi);
            this.Controls.Add(this.numUpDown_sisyon_yildiz);
            this.Controls.Add(this.pictureBox_park);
            this.Controls.Add(this.pictureBox_kahvalti);
            this.Controls.Add(this.pictureBox_havuz);
            this.Controls.Add(this.pictureBox_sauna);
            this.Controls.Add(this.pictureBox_wifi);
            this.Controls.Add(this.label_otelAra);
            this.Controls.Add(this.ovalButton_otelAra);
            this.Controls.Add(this.ovalButton_sec);
            this.Controls.Add(this.checkBox_kahvalti);
            this.Controls.Add(this.pictureBox_back);
            this.Controls.Add(this.textBox_otelAdiSehir);
            this.Controls.Add(this.pictureBox_close);
            this.Controls.Add(this.checkBox_ucretsizOtopark);
            this.Controls.Add(this.checkBox_ucretsizWifi);
            this.Controls.Add(this.checkBox_havuz);
            this.Controls.Add(this.label_otelAdiSehir);
            this.Controls.Add(this.checkBox_sauna);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmMusteri";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Musteri";
            this.Load += new System.EventHandler(this.frmMusteri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_close)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_back)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_wifi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_sauna)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_havuz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_kahvalti)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_park)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUpDown_sisyon_yildiz)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox textBox_otelAdiSehir;
        private System.Windows.Forms.CheckBox checkBox_ucretsizOtopark;
        private System.Windows.Forms.CheckBox checkBox_ucretsizWifi;
        private System.Windows.Forms.CheckBox checkBox_havuz;
        private System.Windows.Forms.CheckBox checkBox_sauna;
        private System.Windows.Forms.Label label_otelAdiSehir;
        private System.Windows.Forms.CheckBox checkBox_kahvalti;
        private System.Windows.Forms.PictureBox pictureBox_close;
        private System.Windows.Forms.PictureBox pictureBox_back;
        private OvalButton ovalButton_otelAra;
        private OvalButton ovalButton_sec;
        private System.Windows.Forms.Label label_otelAra;
        private System.Windows.Forms.PictureBox pictureBox_wifi;
        private System.Windows.Forms.PictureBox pictureBox_sauna;
        private System.Windows.Forms.PictureBox pictureBox_havuz;
        private System.Windows.Forms.PictureBox pictureBox_kahvalti;
        private System.Windows.Forms.PictureBox pictureBox_park;
        private System.Windows.Forms.NumericUpDown numUpDown_sisyon_yildiz;
        private System.Windows.Forms.Label label_yildizSayisi;
        private System.Windows.Forms.ListView listView_otelListe;
    }
}