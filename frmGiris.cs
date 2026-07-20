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
    public partial class frmGiris : Form
    {
        private string emailContent = "E-mail";
        private string passwordContent = "Şifre";

        public string mail, sifre, dsifre;
        public int musteriID { get; set; }
        public string musteriEmail { get; set; }

        public frmGiris()
        {
            InitializeComponent();
        }
        
        SqlConnection baglanti = new SqlConnection(@"Data Source=LAPTOP-ER0HLLEC\SQLEXPRESS;Initial Catalog=OtelRezervasyonn;Integrated Security=True;TrustServerCertificate=True");

        private void TxtBox_girisyap_email_MouseClick(object sender, MouseEventArgs e)
        {
            if (txtMail.Text.Trim() == emailContent)
            {
                txtMail.Text = "";
            }            
        }

        private void TxtBox_girisyap_sifre_MouseClick(object sender, MouseEventArgs e)
        {
            if (txtSifre.Text.Trim() == passwordContent)
            {
                txtSifre.Text = "";
            }
        }

        private void TxtBox_girisyap_email_Leave(object sender, EventArgs e)
        {
            if (txtMail.Text == "")
            {
                txtMail.Text = emailContent;
            }
        }

        private void TxtBox_girisyap_sifre_Leave(object sender, EventArgs e)
        {
            if (txtSifre.Text == "")
            {
                txtSifre.Text = passwordContent;
            }
        }

        private void Giris_yap_Load(object sender, EventArgs e)
        {
            txtMail.Select(0, 0);
            txtSifre.Select(0, 0);
        }

        private void pictureBox_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Btn_girisyap_girisyap_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox_back_Click(object sender, EventArgs e)
        {
            frmAnaSayfa anaSayfaForm = new frmAnaSayfa();
            anaSayfaForm.Show();
            this.Hide();
        }

        private void lnkLbl_girisyap_kaydol_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmHesapOlustur hesapOlusturForm = new frmHesapOlustur();
            hesapOlusturForm.Show();
            this.Hide();
        }

        private void TxtBox_girisyap_email_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            if (txtMail.Text != "" && txtSifre.Text != "")
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("select MusteriID FROM dbo.Musteri WHERE KullaniciID= (select KullaniciID FROM dbo.Kullanici WHERE Mail=@Mail AND Sifre=@Sifre)", baglanti);
                komut.Parameters.AddWithValue("@Mail", txtMail.Text);
                komut.Parameters.AddWithValue("@Sifre", txtSifre.Text);
                SqlDataReader oku = komut.ExecuteReader();

                if (oku.Read())
                {
                    musteriID = Convert.ToInt32(oku["MusteriID"]);
                    frmMusteri frm = new frmMusteri();
                    frm.MusteriID = musteriID;
                    frm.MusteriEmail = txtMail.Text;
                    frm.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Kullanıcı Kaydı Bulunamadı");
                }
                baglanti.Close();
            }
            else
            {
                MessageBox.Show("Boş Alanları Lütfen Doldurunuz");
            }
        } 
    }
}
