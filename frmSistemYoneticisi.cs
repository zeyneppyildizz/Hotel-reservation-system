using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;



namespace Otel_Rezervasyon_Sistemii
{

    public partial class frmSistemYoneticisi : Form
    {
        public frmSistemYoneticisi()
        {
            InitializeComponent();
        }
        public int sistemYoneticiID;

        SqlConnection baglanti = new SqlConnection(@"Data Source=LAPTOP-ER0HLLEC\SQLEXPRESS;Initial Catalog=OtelRezervasyonn;Integrated Security=True;TrustServerCertificate=True");

        private void pictureBox_back_Click(object sender, EventArgs e)
        {
            frmAnaSayfa frm = new frmAnaSayfa();
            frm.Show();
            this.Close();
        }

        private void pictureBox_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtTelefon_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void ovalButton1_Click(object sender, EventArgs e)
        {
            string OtelAdi = txtOtelAd.Text;
            string Sehir = txtSehir.Text;
            string Adres = txtAdres.Text;
            string Telefon = txtTelefon.Text;
            int YildizSayisi = (int)numericUpDown1.Value;

            bool Sauna = cbSauna.Checked;
            bool Havuz = cbHavuz.Checked;
            bool UcretsizWifi = cbWifi.Checked;
            bool Kahvalti_AksamYemegi = cbYemek.Checked;
            bool UcretsizOtopark = cbOtopark.Checked;

            if (OtelAdi != "" && Adres != "" && Sehir != "" && Telefon != "")
            {
                try
                {
                    baglanti.Open();

                    SqlCommand komut = new SqlCommand(@"INSERT INTO dbo.Otel 
                    (OtelAdi, Adres, Telefon, Sehir, YildizSayisi, Sauna, Havuz, UcretsizWifi, Kahvalti_AksamYemegi, UcretsizOtopark, SistemYoneticiID) 
                    VALUES 
                    (@OtelAdi, @Adres, @Telefon, @Sehir, @YildizSayisi, @Sauna, @Havuz, @UcretsizWifi, @KahvaltiAksamYemegi, @UcretsizOtopark, @SistemYoneticiID)", baglanti);

                    komut.Parameters.AddWithValue("@OtelAdi", OtelAdi);
                    komut.Parameters.AddWithValue("@Adres", Adres);
                    komut.Parameters.AddWithValue("@Telefon", Telefon);
                    komut.Parameters.AddWithValue("@Sehir", Sehir);
                    komut.Parameters.AddWithValue("@YildizSayisi", YildizSayisi);
                    komut.Parameters.AddWithValue("@Sauna", Sauna);
                    komut.Parameters.AddWithValue("@Havuz", Havuz);
                    komut.Parameters.AddWithValue("@UcretsizWifi", UcretsizWifi);
                    komut.Parameters.AddWithValue("@KahvaltiAksamYemegi", Kahvalti_AksamYemegi);
                    komut.Parameters.AddWithValue("@UcretsizOtopark", UcretsizOtopark);
                    komut.Parameters.AddWithValue("@SistemYoneticiID", sistemYoneticiID);

                    komut.ExecuteNonQuery();
                    MessageBox.Show("Kayıt başarıyla oluşturuldu.");

                    txtOtelAd.Text = "";
                    txtAdres.Text = "";
                    txtSehir.Text = "";
                    txtTelefon.Text = "";
                    txtAcıklama.Text = "";
                    numericUpDown1.Value = 1;
                    cbSauna.Checked = false;
                    cbHavuz.Checked = false;
                    cbWifi.Checked = false;
                    cbYemek.Checked = false;
                    cbOtopark.Checked = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata oluştu: " + ex.Message);
                }
                finally
                {
                    baglanti.Close();
                }
            }
            else
            {
                MessageBox.Show("Lütfen gerekli alanları doldurunuz.");
            }
        }

        private void frmSistemYoneticisi_Load(object sender, EventArgs e)
        {

        }
    }
}


