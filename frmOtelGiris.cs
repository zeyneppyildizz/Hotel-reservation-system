using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Otel_Rezervasyon_Sistemii
{
    public partial class frmOtelGiris : Form
    {
        public frmOtelGiris()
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

        public string OtelID;

        private void txtOtelSifresi_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtOtelAdi.Text) && !string.IsNullOrWhiteSpace(txtOtelSifresi.Text))
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("SELECT * FROM dbo.Otel WHERE OtelAdi = @OtelAdi AND OtelSifresi = @OtelSifresi", baglanti);
                komut.Parameters.AddWithValue("@OtelAdi", txtOtelAdi.Text);
                komut.Parameters.AddWithValue("@OtelSifresi", txtOtelSifresi.Text);
                SqlDataReader oku = komut.ExecuteReader();

                if (oku.Read())
                {
                    OtelID = oku["OtelID"].ToString();

                    frmOtelYoneticisi frm = new frmOtelYoneticisi();
                    frm.OtelID = OtelID;
                    frm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Otel Kaydı Bulunamadı!");
                }

                baglanti.Close();
            }
            else
            {
                MessageBox.Show("Lütfen Boş Alanları Doldurunuz!");
            }
        }

        private void frmOtelGiris_Load(object sender, EventArgs e)
        {

        }
    }
}

