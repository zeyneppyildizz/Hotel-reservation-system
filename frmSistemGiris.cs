using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Otel_Rezervasyon_Sistemii
{
    public partial class frmSistemGiris : Form
    {
        public frmSistemGiris()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=LAPTOP-ER0HLLEC\SQLEXPRESS;Initial Catalog=OtelRezervasyonn;Integrated Security=True;TrustServerCertificate=True");

        private void pictureBox_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox_back_Click(object sender, EventArgs e)
        {
            frmAnaSayfa frmAnaSayfa = new frmAnaSayfa();
            frmAnaSayfa.Show();
            this.Close();
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtSistemMail.Text.Trim();
            string sifre = txtSistemSifre.Text.Trim();

            if (kullaniciAdi != "" && sifre != "")
            {
                baglanti.Open();

                SqlCommand komut = new SqlCommand("SELECT SistemYoneticiID FROM SistemYonetici WHERE KullaniciAdi = @kullaniciAdi AND Sifre = @sifre", baglanti);
                komut.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                komut.Parameters.AddWithValue("@sifre", sifre);

                SqlDataReader dr = komut.ExecuteReader();

                if (dr.Read())
                {
                    int sistemYoneticiID = dr.GetInt32(0);

                    frmSistemYoneticisi frm = new frmSistemYoneticisi();
                    frm.sistemYoneticiID = sistemYoneticiID; // ID'yi geçir
                    frm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Hatalı kullanıcı adı veya şifre!");
                }

                baglanti.Close();
            }
            else
            {
                MessageBox.Show("Lütfen boş alanları doldurunuz.");
            }
        }

        private void frmSistemGiris_Load(object sender, EventArgs e)
        {

        }
    }
}

