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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Otel_Rezervasyon_Sistemii
{
    public partial class frmOtelYoneticisi : Form
    {
        public frmOtelYoneticisi()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=LAPTOP-ER0HLLEC\SQLEXPRESS;Initial Catalog=OtelRezervasyonn;Integrated Security=True;TrustServerCertificate=True");

        public string OtelID;

        private void frmOtelYoneticisi_Load(object sender, EventArgs e)
        {
            comboOdaTipi.Items.Add("Standart");
            comboOdaTipi.Items.Add("Deluxe");
            comboOdaTipi.Items.Add("Suit");
            ComboDurum.Items.Add("Boş");
            ComboDurum.Items.Add("Dolu");
            ComboDurum.Items.Add("Bakımda");

            OdalariGoruntule();
            DoluOdalariGoruntule();
        }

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

        private void btnOdaEkle_Click(object sender, EventArgs e)
        {
            string OdaNumarasi = txtOdaNo.Text;
            string Tipi = comboOdaTipi.Text;
            string Fiyat = txtFiyat.Text;

            bool Klima = cbKlima.Checked;
            bool Balkon = cbBalkon.Checked;
            bool SigaraIcilebilirMi = cbSigara.Checked;

            if (!string.IsNullOrWhiteSpace(OdaNumarasi) && !string.IsNullOrWhiteSpace(Tipi) && !string.IsNullOrWhiteSpace(Fiyat))
            {
                baglanti.Open();

                SqlCommand komut = new SqlCommand("INSERT INTO Oda (OdaNumarasi, Tipi, Fiyat, Klima, Balkon, SigaraIcilebilirMi, OtelID, UygunMu) " +
                    "VALUES (@OdaNumarasi, @Tipi, @Fiyat, @Klima, @Balkon, @SigaraIcilebilirMi, @OtelID, 1)", baglanti);

                komut.Parameters.AddWithValue("@OdaNumarasi", OdaNumarasi);
                komut.Parameters.AddWithValue("@Tipi", Tipi);
                komut.Parameters.AddWithValue("@Fiyat", Fiyat);
                komut.Parameters.AddWithValue("@Klima", Klima);
                komut.Parameters.AddWithValue("@Balkon", Balkon);
                komut.Parameters.AddWithValue("@SigaraIcilebilirMi", SigaraIcilebilirMi);
                komut.Parameters.AddWithValue("@OtelID", OtelID);

                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Oda Eklenmiştir.");

                txtOdaNo.Text = "";
                comboOdaTipi.Text = "";
                txtFiyat.Text = "";
                cbKlima.Checked = false;
                cbBalkon.Checked = false;
                cbSigara.Checked = false;
                OdalariGoruntule();
            }
            else
            {
                MessageBox.Show("Lütfen Boş Alanları Doldurunuz!");
            }
        }

        private void btnDurumGuncelleme_Click(object sender, EventArgs e)
        {
            string OdaNumarasi = txtOdaSeç.Text;
            string Durum = ComboDurum.Text;
            bool UygunMu = false;

            if (Durum == "Boş") UygunMu = true;
            else if (Durum == "Dolu" || Durum == "Bakımda") UygunMu = false;
            else
            {
                MessageBox.Show("Lütfen geçerli bir durum seçin (Boş, Dolu, Bakımda).");
                return;
            }

            if (!string.IsNullOrWhiteSpace(OdaNumarasi) && !string.IsNullOrWhiteSpace(Durum))
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("UPDATE Oda SET UygunMu = @UygunMu WHERE OdaNumarasi = @OdaNumarasi", baglanti);
                komut.Parameters.AddWithValue("@UygunMu", UygunMu);
                komut.Parameters.AddWithValue("@OdaNumarasi", OdaNumarasi);
                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Oda Durumu Güncellenmiştir.");
                txtOdaSeç.Text = "";
                ComboDurum.Text = "";
                OdalariGoruntule();
                DoluOdalariGoruntule();
            }
            else
            {
                MessageBox.Show("Lütfen Oda Numarası ve Durum seçin.");
            }
        }

        private void OdalariGoruntule()
        {
            baglanti.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT OdaNumarasi, Tipi, Fiyat, Klima, Balkon, SigaraIcilebilirMi, UygunMu FROM Oda WHERE OtelID = @OtelID", baglanti);
            da.SelectCommand.Parameters.AddWithValue("@OtelID", OtelID);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            baglanti.Close();
        }

        private void DoluOdalariGoruntule()
        {
            baglanti.Open();
            SqlDataAdapter da = new SqlDataAdapter(@"SELECT r.OdaNumarasi, m.Ad, m.Soyad 
                                                    FROM Rezervasyon r 
                                                    INNER JOIN Musteri m ON r.MusteriID = m.MusteriID
                                                    WHERE r.Durum = 'Aktif' AND r.OtelID = @OtelID", baglanti);
            da.SelectCommand.Parameters.AddWithValue("@OtelID", OtelID);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView2.DataSource = dt;
            baglanti.Close();
        }
    }
}


