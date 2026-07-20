using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Otel_Rezervasyon_Sistemii
{
    public partial class frmHesapOlustur : Form
    {
        private string emailContent = "E-mail";
        private string passwordContent = "Şifre";
        private string passwordVerifyContent = "Şifreyi Doğrula";

        SqlConnection baglanti = new SqlConnection(@"Data Source=LAPTOP-ER0HLLEC\SQLEXPRESS;Initial Catalog=OtelRezervasyonn;Integrated Security=True;TrustServerCertificate=True");

        public frmHesapOlustur()
        {
            InitializeComponent();
        }

        private void lnkLbl_hesapolustur_girisyap_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmGiris girisYapForm = new frmGiris();
            girisYapForm.Show();
            this.Hide();
        }

        private void pictureBox_back_Click(object sender, EventArgs e)
        {
            frmGiris girisYapForm = new frmGiris();
            girisYapForm.Show();
            this.Hide();
        }

        private void TxtBox_girisyap_email_Leave(object sender, EventArgs e)
        {
            if (txtKayitMail.Text == "")
            {
                txtKayitMail.Text = emailContent;
            }
        }

        private void TxtBox_girisyap_sifre_Leave(object sender, EventArgs e)
        {
            if (txtKayitSifre.Text == "")
            {
                txtKayitSifre.Text = passwordContent;
            }
        }

        private void TxtBox_girisyap_sifreDogrula_Leave(object sender, EventArgs e)
        {
            if (txtKayitSifreDogrula.Text == "")
            {
                txtKayitSifreDogrula.Text = passwordVerifyContent;
            }
        }

        private void TxtBox_girisyap_email_MouseClick(object sender, MouseEventArgs e)
        {
            if (txtKayitMail.Text.Trim() == emailContent)
            {
                txtKayitMail.Text = "";
            }
        }

        private void TxtBox_girisyap_sifre_MouseClick(object sender, MouseEventArgs e)
        {
            if (txtKayitSifre.Text.Trim() == passwordContent)
            {
                txtKayitSifre.Text = "";
            }
        }

        private void TxtBox_girisyap_sifreDogrula_MouseClick(object sender, MouseEventArgs e)
        {
            if (txtKayitSifreDogrula.Text.Trim() == passwordVerifyContent)
            {
                txtKayitSifreDogrula.Text = "";
            }
        }

        private void TxtBox_girisyap_sifreDogrula_TextChanged(object sender, EventArgs e)
        {

        }

        public string mail, sifre, dsifre;

        private void frmHesapOlustur_Load(object sender, EventArgs e)
        {

        }

        private void ovalButton_hesapOlustur_Click(object sender, EventArgs e)
        {   

            if (txtKayitSifre.Text != txtKayitSifreDogrula.Text)
            {
                MessageBox.Show("Lütfen Şifrenizi Doğrulayınız!");

            }

            else
            {
                if (txtKayitMail.Text != "" && txtKayitSifre.Text != "" && txtKayitSifreDogrula.Text != "")
                {
                    mail = txtKayitMail.Text;
                    sifre = txtKayitSifre.Text;
                    dsifre = txtKayitSifreDogrula.Text;

                    MessageBox.Show("Kaydınız başarıyla oluşturuldu");
                    frmGiris frm = new frmGiris();
                    frm.mail = mail;
                    frm.sifre = sifre;
                    frm.Show();
                    this.Close();

                }
                else
                {
                    MessageBox.Show("Boş Alanları Lütfen Doldurunuz!");
                }

                baglanti.Open();
                SqlCommand komut = new SqlCommand("INSERT INTO dbo.kullanici (mail, sifre) VALUES (@Mail, @Sifre)", baglanti);
                komut.Parameters.AddWithValue("@Mail", mail);
                komut.Parameters.AddWithValue("@Sifre", sifre);
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Kaydınız Başarıyla Oluşturuldu");
            }
        }

        private void pictureBox_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
