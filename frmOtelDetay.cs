using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Data.SqlClient;

namespace Otel_Rezervasyon_Sistemii
{
    public partial class frmOtelDetay : Form
    {
        public string OtelAdi;
        private string ConnectionString = @"Data Source=LAPTOP-ER0HLLEC\SQLEXPRESS;Initial Catalog=OtelRezervasyonn;Integrated Security=True;TrustServerCertificate=True";
        public int MusteriID { get; set; }
        public string musteriEmail { get; set; }

        public string otelTelefonNo;
        public frmOtelDetay(string OtelAdi)
        {
            InitializeComponent();
            this.OtelAdi = OtelAdi;
        }

        private void frmOtelDetay_Load(object sender, EventArgs e)
        {
            VerileriGetirVeDoldur();
        }

        private void VerileriGetirVeDoldur()
        {
            try
            {
                int OtelID = 1;

                using (SqlConnection baglanti = new SqlConnection(ConnectionString))
                {
                    baglanti.Open();
                    string otelSorgu = "SELECT OtelID, OtelAdi, YildizSayisi, Telefon FROM Otel WHERE OtelAdi = @OtelAdi";
                    SqlCommand otelKomut = new SqlCommand(otelSorgu, baglanti);
                    otelKomut.Parameters.AddWithValue("@OtelAdi", OtelAdi);

                    SqlDataReader otelOkuyucu = otelKomut.ExecuteReader();
                    if (otelOkuyucu.Read())
                    {
                        OtelID = Convert.ToInt32(otelOkuyucu["OtelID"]);
                        textBox_otelAdi.Text = otelOkuyucu["OtelAdi"].ToString();
                        label12.Text = otelOkuyucu["YildizSayisi"].ToString();
                        otelTelefonNo = otelOkuyucu["Telefon"].ToString();
                        label_iletisimDeger.Text = otelTelefonNo;
                    }
                    else
                    {
                        MessageBox.Show("Otel bilgisi bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Close();
                        return;
                    }
                    otelOkuyucu.Close();
                }

                using (SqlConnection baglanti = new SqlConnection(ConnectionString))
                {
                    baglanti.Open();
                    string tanimSorgu = "SELECT Aciklama, Kategori FROM OtelTanimi WHERE OtelID = @OtelID";
                    SqlCommand tanimKomut = new SqlCommand(tanimSorgu, baglanti);
                    tanimKomut.Parameters.AddWithValue("@OtelID", OtelID);

                    SqlDataReader tanimOkuyucu = tanimKomut.ExecuteReader();
                    if (tanimOkuyucu.Read())
                    {
                        richTextBox_aciklama.Text = tanimOkuyucu["Aciklama"].ToString();
                        richTextBox_ozellikler.Text = tanimOkuyucu["Kategori"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Otel tanımı bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Close();
                        return;
                    }
                    tanimOkuyucu.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void pictureBox_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ovalButton_rezervasyonYap_Click(object sender, EventArgs e)
        {
            frmRezervasyonYap rezervasyonYapForm = new frmRezervasyonYap(this.OtelAdi);
            rezervasyonYapForm.MusteriID = this.MusteriID;
            rezervasyonYapForm.otelTelefonNo = otelTelefonNo;
            rezervasyonYapForm.musteriEmail = this.musteriEmail;
            rezervasyonYapForm.Show();
            this.Hide();
        }
    }
}







