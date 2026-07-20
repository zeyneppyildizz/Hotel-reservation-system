using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Otel_Rezervasyon_Sistemii
{
    public partial class frmRezervasyonlarim : Form
    {
        public int MusteriID { get; set; }
        public frmRezervasyonlarim()
        {
            InitializeComponent();
        }

        private void frmRezervasyonlarim_Load(object sender, EventArgs e)
        {
            listView_rezervasyonlarim.Clear();
            listView_rezervasyonlarim.Columns.Add("RezervasyonID", 0);
            listView_rezervasyonlarim.Columns.Add("Ad",50);
            listView_rezervasyonlarim.Columns.Add("Soyad",70);
            listView_rezervasyonlarim.Columns.Add("Durum",50);
            listView_rezervasyonlarim.Columns.Add("OtelAdi",150);
            listView_rezervasyonlarim.Columns.Add("sehir",80);
            listView_rezervasyonlarim.Columns.Add("GirisTarihi",120);
            listView_rezervasyonlarim.Columns.Add("CikisTarihi",120);
            listView_rezervasyonlarim.Columns.Add("OdaNumarasi",80);
            listView_rezervasyonlarim.Columns.Add("Telefon",100);
            listView_rezervasyonlarim.Columns.Add("Adres",200);
            listView_rezervasyonlarim.Columns.Add("Fiyat",100);
            RezervasyonlariYukle(); 
        }

        private void RezervasyonlariYukle()
        {
            string connectionString = @"Data Source=LAPTOP-ER0HLLEC\SQLEXPRESS;Initial Catalog=OtelRezervasyonn;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlCommand komut = new SqlCommand("select rezervasyon.RezervasyonID, rezervasyon.Ad, rezervasyon.Soyad, rezervasyon.Durum, otel.OtelAdi, otel.sehir,rezervasyon.GirisTarihi,rezervasyon.CikisTarihi, rezervasyon.OdaNumarasi, rezervasyon.Telefon, otel.Adres, oda.Fiyat from oda as oda, rezervasyon as rezervasyon, otel as otel where rezervasyon.MusteriID=@MusteriID and oda.OdaID= rezervasyon.OdaID and oda.OtelID= otel.OtelID order by rezervasyon.Durum asc;", conn))
                {
                    komut.Parameters.AddWithValue("@MusteriID", MusteriID);

                    using (SqlDataReader oku = komut.ExecuteReader())
                    {
                        if (oku.HasRows)
                        {
                            while (oku.Read())
                            {
                                ListViewItem item = new ListViewItem(oku["RezervasyonID"].ToString());
                                item.SubItems.Add(oku["Ad"].ToString());
                                item.SubItems.Add(oku["Soyad"].ToString());
                                item.SubItems.Add(oku["Durum"].ToString());
                                item.SubItems.Add(oku["OtelAdi"].ToString());
                                item.SubItems.Add(oku["sehir"].ToString());
                                item.SubItems.Add(oku["GirisTarihi"].ToString());
                                item.SubItems.Add(oku["CikisTarihi"].ToString());
                                item.SubItems.Add(oku["OdaNumarasi"].ToString());
                                item.SubItems.Add(oku["Telefon"].ToString());
                                item.SubItems.Add(oku["Adres"].ToString());
                                item.SubItems.Add(oku["Fiyat"].ToString());
                                listView_rezervasyonlarim.Items.Add(item);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Girilen bilgilere uygun kayıt bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }            
        }

        private void listView_rezervasyonlarim_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            e.Graphics.FillRectangle(Brushes.LightGray, e.Bounds);
            e.DrawText();
        }

        private void ovalButton1_Click(object sender, EventArgs e)
        {
            if (listView_rezervasyonlarim.SelectedItems.Count > 0)
            {
                string secilenRezervasyon = listView_rezervasyonlarim.SelectedItems[0].Text;
            }
            else
            {
                MessageBox.Show("Lütfen bir rezervasyon seçin.", "Rezervasyon Seçimi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void listView_rezervasyonlarim_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
        {
            e.Cancel = true;
            e.NewWidth = listView_rezervasyonlarim.Columns[e.ColumnIndex].Width;
        }

        private void pictureBox_close_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
    }
}



