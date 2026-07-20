using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Otel_Rezervasyon_Sistemii
{
    public partial class frmOdemeYap : Form
    {
        public string OtelAdi { get; set; }
        public int MusteriID { get; set; }

        public frmOdemeYap()
        {
            InitializeComponent();
        }
        private void pictureBox_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmOdemeYap_Load(object sender, EventArgs e)
        {
            for (int ay = 1; ay <= 12; ay++)
                cmbBox_odemeyap_ay.Items.Add(ay.ToString());

            for (int yil = DateTime.Now.Year; yil <= DateTime.Now.Year + 10; yil++)
                cmbBox_odemeyap_yil.Items.Add(yil.ToString());
        }

        private void lnkLbl_odemeyap_iptal_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Ödeme iptal edildi.", "İptal İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void ovalButton1_Click(object sender, EventArgs e)
        {
            string adSoyad = TxtBox_odemeyap_adsoyad.Text;
            string kartNumarasi = TxtBox_odemeyap_kartnum.Text;
            string ay = cmbBox_odemeyap_ay.SelectedItem?.ToString();
            string yil = cmbBox_odemeyap_yil.SelectedItem?.ToString();
            string cvv = TxtBox_odemeyap_cvv.Text;

            if (string.IsNullOrEmpty(adSoyad) || string.IsNullOrEmpty(kartNumarasi) ||
                string.IsNullOrEmpty(ay) || string.IsNullOrEmpty(yil) || string.IsNullOrEmpty(cvv))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (kartNumarasi.Length != 16)
            {
                MessageBox.Show("Geçersiz kart numarası. Kart numarası 16 haneli olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cvv.Length != 3)
            {
                MessageBox.Show("Geçersiz CVV. CVV 3 haneli olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            MessageBox.Show("Ödeme başarıyla gerçekleştirildi!", "Ödeme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);


            frmRezervasyonlarim rezervasyonForm = new frmRezervasyonlarim();
            rezervasyonForm.MusteriID = this.MusteriID; 
            rezervasyonForm.Show();
            this.Hide();
        }

        private void pictureBox_close_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}



