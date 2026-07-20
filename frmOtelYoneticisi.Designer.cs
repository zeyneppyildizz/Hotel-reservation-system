namespace Otel_Rezervasyon_Sistemii
{
    partial class frmOtelYoneticisi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmOtelYoneticisi));
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.pictureBox_close = new System.Windows.Forms.PictureBox();
            this.pictureBox_back = new System.Windows.Forms.PictureBox();
            this.cbSigara = new System.Windows.Forms.CheckBox();
            this.cbBalkon = new System.Windows.Forms.CheckBox();
            this.cbKlima = new System.Windows.Forms.CheckBox();
            this.comboOdaTipi = new System.Windows.Forms.ComboBox();
            this.txtFiyat = new System.Windows.Forms.TextBox();
            this.txtOdaNo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.odaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.otelRezervasyonnDataSet = new Otel_Rezervasyon_Sistemii.OtelRezervasyonnDataSet();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnOdaEkle = new Otel_Rezervasyon_Sistemii.OvalButton();
            this.panel3 = new System.Windows.Forms.Panel();
            this.txtOdaSeç = new System.Windows.Forms.TextBox();
            this.btnDurumGüncelleme = new Otel_Rezervasyon_Sistemii.OvalButton();
            this.ComboDurum = new System.Windows.Forms.ComboBox();
            this.odaTableAdapter = new Otel_Rezervasyon_Sistemii.OtelRezervasyonnDataSetTableAdapters.OdaTableAdapter();
            this.fKRezervasyOdaID49C3F6B7BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.rezervasyonTableAdapter = new Otel_Rezervasyon_Sistemii.OtelRezervasyonnDataSetTableAdapters.RezervasyonTableAdapter();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_close)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_back)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.odaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.otelRezervasyonnDataSet)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fKRezervasyOdaID49C3F6B7BindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.dataGridView2);
            this.groupBox4.Location = new System.Drawing.Point(55, 506);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(890, 282);
            this.groupBox4.TabIndex = 4;
            this.groupBox4.TabStop = false;
            // 
            // dataGridView2
            // 
            this.dataGridView2.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridView2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView2.Location = new System.Drawing.Point(3, 18);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(884, 261);
            this.dataGridView2.TabIndex = 0;
            // 
            // pictureBox_close
            // 
            this.pictureBox_close.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_close.Image")));
            this.pictureBox_close.Location = new System.Drawing.Point(977, 12);
            this.pictureBox_close.Name = "pictureBox_close";
            this.pictureBox_close.Size = new System.Drawing.Size(17, 17);
            this.pictureBox_close.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_close.TabIndex = 13;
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
            this.pictureBox_back.TabIndex = 14;
            this.pictureBox_back.TabStop = false;
            this.pictureBox_back.Click += new System.EventHandler(this.pictureBox_back_Click);
            // 
            // cbSigara
            // 
            this.cbSigara.AutoSize = true;
            this.cbSigara.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cbSigara.Location = new System.Drawing.Point(22, 309);
            this.cbSigara.Name = "cbSigara";
            this.cbSigara.Size = new System.Drawing.Size(173, 24);
            this.cbSigara.TabIndex = 23;
            this.cbSigara.Text = "Sigara içilebilir mi?";
            this.cbSigara.UseVisualStyleBackColor = true;
            // 
            // cbBalkon
            // 
            this.cbBalkon.AutoSize = true;
            this.cbBalkon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cbBalkon.Location = new System.Drawing.Point(22, 283);
            this.cbBalkon.Name = "cbBalkon";
            this.cbBalkon.Size = new System.Drawing.Size(82, 24);
            this.cbBalkon.TabIndex = 22;
            this.cbBalkon.Text = "Balkon";
            this.cbBalkon.UseVisualStyleBackColor = true;
            // 
            // cbKlima
            // 
            this.cbKlima.AutoSize = true;
            this.cbKlima.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cbKlima.Location = new System.Drawing.Point(22, 255);
            this.cbKlima.Name = "cbKlima";
            this.cbKlima.Size = new System.Drawing.Size(73, 24);
            this.cbKlima.TabIndex = 21;
            this.cbKlima.Text = "Klima";
            this.cbKlima.UseVisualStyleBackColor = true;
            // 
            // comboOdaTipi
            // 
            this.comboOdaTipi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.comboOdaTipi.FormattingEnabled = true;
            this.comboOdaTipi.Items.AddRange(new object[] {
            "Tek Kişilik",
            "Çift Kişilik"});
            this.comboOdaTipi.Location = new System.Drawing.Point(174, 118);
            this.comboOdaTipi.Name = "comboOdaTipi";
            this.comboOdaTipi.Size = new System.Drawing.Size(238, 28);
            this.comboOdaTipi.TabIndex = 20;
            // 
            // txtFiyat
            // 
            this.txtFiyat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtFiyat.Location = new System.Drawing.Point(174, 165);
            this.txtFiyat.Name = "txtFiyat";
            this.txtFiyat.Size = new System.Drawing.Size(238, 27);
            this.txtFiyat.TabIndex = 19;
            // 
            // txtOdaNo
            // 
            this.txtOdaNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtOdaNo.Location = new System.Drawing.Point(174, 70);
            this.txtOdaNo.Name = "txtOdaNo";
            this.txtOdaNo.Size = new System.Drawing.Size(238, 27);
            this.txtOdaNo.TabIndex = 18;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(18, 168);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 20);
            this.label3.TabIndex = 17;
            this.label3.Text = "Fiyat";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(18, 121);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 20);
            this.label2.TabIndex = 16;
            this.label2.Text = "Oda Tipi";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(18, 73);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 20);
            this.label1.TabIndex = 15;
            this.label1.Text = "Oda Numarası";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label14.Location = new System.Drawing.Point(17, 23);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(117, 29);
            this.label14.TabIndex = 25;
            this.label14.Text = "Oda Ekle";
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(21, 224);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(390, 215);
            this.dataGridView1.TabIndex = 48;
            // 
            // odaBindingSource
            // 
            this.odaBindingSource.DataMember = "Oda";
            this.odaBindingSource.DataSource = this.otelRezervasyonnDataSet;
            // 
            // otelRezervasyonnDataSet
            // 
            this.otelRezervasyonnDataSet.DataSetName = "OtelRezervasyonnDataSet";
            this.otelRezervasyonnDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label13.Location = new System.Drawing.Point(18, 121);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(97, 20);
            this.label13.TabIndex = 44;
            this.label13.Text = "Yeni Durum";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label12.Location = new System.Drawing.Point(18, 73);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(74, 20);
            this.label12.TabIndex = 43;
            this.label12.Text = "Oda Seç";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label15.Location = new System.Drawing.Point(16, 23);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(157, 29);
            this.label15.TabIndex = 49;
            this.label15.Text = "Oda Durumu";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label14);
            this.panel1.Controls.Add(this.btnOdaEkle);
            this.panel1.Controls.Add(this.cbSigara);
            this.panel1.Controls.Add(this.cbBalkon);
            this.panel1.Controls.Add(this.cbKlima);
            this.panel1.Controls.Add(this.comboOdaTipi);
            this.panel1.Controls.Add(this.txtFiyat);
            this.panel1.Controls.Add(this.txtOdaNo);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(55, 34);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(429, 461);
            this.panel1.TabIndex = 52;
            // 
            // btnOdaEkle
            // 
            this.btnOdaEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(137)))), ((int)(((byte)(16)))));
            this.btnOdaEkle.FlatAppearance.BorderSize = 0;
            this.btnOdaEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdaEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOdaEkle.ForeColor = System.Drawing.Color.White;
            this.btnOdaEkle.Location = new System.Drawing.Point(22, 375);
            this.btnOdaEkle.Name = "btnOdaEkle";
            this.btnOdaEkle.Size = new System.Drawing.Size(390, 54);
            this.btnOdaEkle.TabIndex = 24;
            this.btnOdaEkle.Text = "Odayı Ekle";
            this.btnOdaEkle.UseVisualStyleBackColor = false;
            this.btnOdaEkle.Click += new System.EventHandler(this.btnOdaEkle_Click);
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.txtOdaSeç);
            this.panel3.Controls.Add(this.btnDurumGüncelleme);
            this.panel3.Controls.Add(this.label15);
            this.panel3.Controls.Add(this.dataGridView1);
            this.panel3.Controls.Add(this.ComboDurum);
            this.panel3.Controls.Add(this.label13);
            this.panel3.Controls.Add(this.label12);
            this.panel3.Location = new System.Drawing.Point(505, 36);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(440, 459);
            this.panel3.TabIndex = 54;
            // 
            // txtOdaSeç
            // 
            this.txtOdaSeç.Location = new System.Drawing.Point(162, 68);
            this.txtOdaSeç.Name = "txtOdaSeç";
            this.txtOdaSeç.Size = new System.Drawing.Size(249, 22);
            this.txtOdaSeç.TabIndex = 51;
            // 
            // btnDurumGüncelleme
            // 
            this.btnDurumGüncelleme.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(137)))), ((int)(((byte)(16)))));
            this.btnDurumGüncelleme.FlatAppearance.BorderSize = 0;
            this.btnDurumGüncelleme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDurumGüncelleme.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDurumGüncelleme.ForeColor = System.Drawing.Color.White;
            this.btnDurumGüncelleme.Location = new System.Drawing.Point(22, 160);
            this.btnDurumGüncelleme.Name = "btnDurumGüncelleme";
            this.btnDurumGüncelleme.Size = new System.Drawing.Size(389, 51);
            this.btnDurumGüncelleme.TabIndex = 50;
            this.btnDurumGüncelleme.Text = "Durumu Güncelle";
            this.btnDurumGüncelleme.UseVisualStyleBackColor = false;
            // 
            // ComboDurum
            // 
            this.ComboDurum.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ComboDurum.FormattingEnabled = true;
            this.ComboDurum.Items.AddRange(new object[] {
            "Temiz ",
            "Kirli",
            "Bakımda"});
            this.ComboDurum.Location = new System.Drawing.Point(162, 116);
            this.ComboDurum.Name = "ComboDurum";
            this.ComboDurum.Size = new System.Drawing.Size(249, 28);
            this.ComboDurum.TabIndex = 47;
            // 
            // odaTableAdapter
            // 
            this.odaTableAdapter.ClearBeforeFill = true;
            // 
            // fKRezervasyOdaID49C3F6B7BindingSource
            // 
            this.fKRezervasyOdaID49C3F6B7BindingSource.DataMember = "FK__Rezervasy__OdaID__49C3F6B7";
            this.fKRezervasyOdaID49C3F6B7BindingSource.DataSource = this.odaBindingSource;
            // 
            // rezervasyonTableAdapter
            // 
            this.rezervasyonTableAdapter.ClearBeforeFill = true;
            // 
            // frmOtelYoneticisi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1006, 818);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pictureBox_back);
            this.Controls.Add(this.pictureBox_close);
            this.Controls.Add(this.groupBox4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmOtelYoneticisi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Otel_yoneticisi";
            this.Load += new System.EventHandler(this.frmOtelYoneticisi_Load);
            this.groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_close)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_back)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.odaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.otelRezervasyonnDataSet)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fKRezervasyOdaID49C3F6B7BindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.PictureBox pictureBox_close;
        private System.Windows.Forms.PictureBox pictureBox_back;
        private OvalButton btnOdaEkle;
        private System.Windows.Forms.CheckBox cbSigara;
        private System.Windows.Forms.CheckBox cbBalkon;
        private System.Windows.Forms.CheckBox cbKlima;
        private System.Windows.Forms.ComboBox comboOdaTipi;
        private System.Windows.Forms.TextBox txtFiyat;
        private System.Windows.Forms.TextBox txtOdaNo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label15;
        private OvalButton btnDurumGüncelleme;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private OtelRezervasyonnDataSet otelRezervasyonnDataSet;
        private System.Windows.Forms.BindingSource odaBindingSource;
        private OtelRezervasyonnDataSetTableAdapters.OdaTableAdapter odaTableAdapter;
        private System.Windows.Forms.BindingSource fKRezervasyOdaID49C3F6B7BindingSource;
        private OtelRezervasyonnDataSetTableAdapters.RezervasyonTableAdapter rezervasyonTableAdapter;
        private System.Windows.Forms.TextBox txtOdaSeç;
        private System.Windows.Forms.ComboBox ComboDurum;
    }
}