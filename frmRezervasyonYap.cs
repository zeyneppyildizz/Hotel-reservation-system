using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Otel_Rezervasyon_Sistemii
{
    public partial class frmRezervasyonYap : Form
    {
        private string otelAdi;

        private const string connectionString = @"Data Source=LAPTOP-ER0HLLEC\SQLEXPRESS;Initial Catalog=OtelRezervasyonn;Integrated Security=True;TrustServerCertificate=True";
        public int MusteriID { get; set; }
        public string musteriEmail { get; set; }
        public string otelTelefonNo { get; set; }

        private int odaID;
        private int odaNumarasi;
        private string durum;
        public frmRezervasyonYap(string otelAdi)
        {
            InitializeComponent();
            this.otelAdi = otelAdi;
        }

        private void frmRezervasyonYap_Load(object sender, EventArgs e)
        {           
            dateTime_rezervasyonyap_giristarihi.MinDate = DateTime.Today;
            dateTime_rezervasyonyap_cikistarihi.MinDate = DateTime.Today; 
        }

        private void ovalButton1_Click(object sender, EventArgs e) 
        {
            string ad = Txt_rezervasyonyap_ad.Text;
            string soyad = Txt_rezervasyonyap_soyad.Text;
            int yatakSayisi = (int)numUpDown_rezervasyonyap_yataksayisi.Value;
            int yetiskinSayisi = (int)numUpDown_rezervasyonyap_yetiskinsayisi.Value;
            int cocukSayisi = (int)numUpDown_rezervasyonyap_cocuksayisi.Value;
            bool klima = chkBox_rezervasyonyap_klima.Checked;
            bool balkon = chkBox_rezervasyonyap_balkon.Checked;
            bool sigara = chkBox_rezervasyonyap_sigara.Checked;
            DateTime girisTarihi = dateTime_rezervasyonyap_giristarihi.Value;
            DateTime cikisTarihi = dateTime_rezervasyonyap_cikistarihi.Value;
           
            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad))
            {
                MessageBox.Show("Ad ve Soyad alanları zorunludur.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }
            if (girisTarihi >= cikisTarihi)
            {
                MessageBox.Show("Giriş tarihi çıkış tarihinden önce olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    baglanti.Open();
                    
                    string odaSorgu = "SELECT TOP 1 * FROM Oda " +
                                      "WHERE YatakSayisi = @YatakSayisi AND YetiskinKapasitesi = @YetiskinSayisi " +
                                      "AND Klima = @Klima AND Balkon = @Balkon AND SigaraIcilebilirMi = @Sigara " +
                                      "AND UygunMu = 1";

                    SqlCommand odaKomut = new SqlCommand(odaSorgu, baglanti);
                    odaKomut.Parameters.AddWithValue("@YatakSayisi", yatakSayisi);
                    odaKomut.Parameters.AddWithValue("@YetiskinSayisi", yetiskinSayisi);
                    odaKomut.Parameters.AddWithValue("@Klima", klima);
                    odaKomut.Parameters.AddWithValue("@Balkon", balkon);
                    odaKomut.Parameters.AddWithValue("@Sigara", sigara);

                    SqlDataReader oku = odaKomut.ExecuteReader();

                    if (oku.HasRows)
                    {
                        while (oku.Read())
                        {
                            odaID = Convert.ToInt32(oku["OdaID"]);
                            odaNumarasi = Convert.ToInt32(oku["OdaNumarasi"]);
                            durum = "Aktif";
                        }
                        oku.Close();
                        
                        string rezervasyonSorgu = "INSERT INTO Rezervasyon (Ad, Soyad, GirisTarihi, CikisTarihi, OdaID, MusteriID, Durum, Mail, Telefon, OdaNumarasi) " +
                                           "VALUES (@Ad, @Soyad, @GirisTarihi, @CikisTarihi, @OdaID, @MusteriID, @Durum, @Mail, @Telefon, @OdaNumarasi)";

                        SqlCommand rezervasyonKomut = new SqlCommand(rezervasyonSorgu, baglanti);
                        rezervasyonKomut.Parameters.AddWithValue("@Ad", ad);
                        rezervasyonKomut.Parameters.AddWithValue("@Soyad", soyad);
                        rezervasyonKomut.Parameters.AddWithValue("@GirisTarihi", girisTarihi);
                        rezervasyonKomut.Parameters.AddWithValue("@CikisTarihi", cikisTarihi);
                        rezervasyonKomut.Parameters.AddWithValue("@OdaID", odaID);
                        rezervasyonKomut.Parameters.AddWithValue("@MusteriID", this.MusteriID);
                        rezervasyonKomut.Parameters.AddWithValue("@Durum", durum);
                        rezervasyonKomut.Parameters.AddWithValue("@Mail", this.musteriEmail);                        
                        rezervasyonKomut.Parameters.AddWithValue("@Telefon", this.otelTelefonNo);
                        rezervasyonKomut.Parameters.AddWithValue("@OdaNumarasi", odaNumarasi);

                        rezervasyonKomut.ExecuteNonQuery();

                        string guncelleSorgu = "UPDATE Oda SET UygunMu = 0 WHERE OdaID = @OdaID";
                        SqlCommand guncelleKomut = new SqlCommand(guncelleSorgu, baglanti);
                        guncelleKomut.Parameters.AddWithValue("@OdaID", odaID);
                        guncelleKomut.ExecuteNonQuery();

                        MessageBox.Show("Rezervasyon başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Uygun oda bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            frmOdemeYap odemeForm = new frmOdemeYap();
            odemeForm.MusteriID = this.MusteriID;
            odemeForm.Show();
            this.Hide();
        }

        private void pictureBox_back_Click(object sender, EventArgs e)
        {
            frmOtelDetay otelDetay = new frmOtelDetay(string.Empty);
            otelDetay.Show();
            this.Close();
        }

        private void pictureBox_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}