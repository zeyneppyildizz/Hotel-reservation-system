namespace Otel_Rezervasyon_Sistemii
{
    partial class frmRezervasyonlarim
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRezervasyonlarim));
            this.pictureBox_close = new System.Windows.Forms.PictureBox();
            this.pictureBox_back = new System.Windows.Forms.PictureBox();
            this.ovalButton1 = new Otel_Rezervasyon_Sistemii.OvalButton();
            this.otelRezervasyonnDataSet = new Otel_Rezervasyon_Sistemii.OtelRezervasyonnDataSet();
            this.otelRezervasyonnDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.listView_rezervasyonlarim = new System.Windows.Forms.ListView();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_close)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_back)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.otelRezervasyonnDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.otelRezervasyonnDataSetBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox_close
            // 
            this.pictureBox_close.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_close.Image")));
            this.pictureBox_close.Location = new System.Drawing.Point(1260, 12);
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
            // 
            // ovalButton1
            // 
            this.ovalButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(137)))), ((int)(((byte)(16)))));
            this.ovalButton1.FlatAppearance.BorderSize = 0;
            this.ovalButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ovalButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ovalButton1.ForeColor = System.Drawing.Color.White;
            this.ovalButton1.Location = new System.Drawing.Point(1016, 508);
            this.ovalButton1.Name = "ovalButton1";
            this.ovalButton1.Size = new System.Drawing.Size(186, 40);
            this.ovalButton1.TabIndex = 24;
            this.ovalButton1.Text = "Rezervasyonu İptal Et";
            this.ovalButton1.UseVisualStyleBackColor = false;
            this.ovalButton1.Click += new System.EventHandler(this.ovalButton1_Click);
            // 
            // otelRezervasyonnDataSet
            // 
            this.otelRezervasyonnDataSet.DataSetName = "OtelRezervasyonnDataSet";
            this.otelRezervasyonnDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // otelRezervasyonnDataSetBindingSource
            // 
            this.otelRezervasyonnDataSetBindingSource.DataSource = this.otelRezervasyonnDataSet;
            this.otelRezervasyonnDataSetBindingSource.Position = 0;
            // 
            // listView_rezervasyonlarim
            // 
            this.listView_rezervasyonlarim.HideSelection = false;
            this.listView_rezervasyonlarim.Location = new System.Drawing.Point(80, 56);
            this.listView_rezervasyonlarim.Name = "listView_rezervasyonlarim";
            this.listView_rezervasyonlarim.Size = new System.Drawing.Size(1122, 446);
            this.listView_rezervasyonlarim.TabIndex = 25;
            this.listView_rezervasyonlarim.UseCompatibleStateImageBehavior = false;
            this.listView_rezervasyonlarim.View = System.Windows.Forms.View.Details;
            this.listView_rezervasyonlarim.ColumnWidthChanging += new System.Windows.Forms.ColumnWidthChangingEventHandler(this.listView_rezervasyonlarim_ColumnWidthChanging);
            this.listView_rezervasyonlarim.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.listView_rezervasyonlarim_DrawColumnHeader);
            // 
            // frmRezervasyonlarim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1289, 578);
            this.Controls.Add(this.listView_rezervasyonlarim);
            this.Controls.Add(this.ovalButton1);
            this.Controls.Add(this.pictureBox_back);
            this.Controls.Add(this.pictureBox_close);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmRezervasyonlarim";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rezervasyonlarım";
            this.Load += new System.EventHandler(this.frmRezervasyonlarim_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_close)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_back)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.otelRezervasyonnDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.otelRezervasyonnDataSetBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox_close;
        private System.Windows.Forms.PictureBox pictureBox_back;
        private OvalButton ovalButton1;
        private System.Windows.Forms.BindingSource otelRezervasyonnDataSetBindingSource;
        private OtelRezervasyonnDataSet otelRezervasyonnDataSet;
        private System.Windows.Forms.ListView listView_rezervasyonlarim;
    }
}