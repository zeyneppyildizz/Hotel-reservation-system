using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Otel_Rezervasyon_Sistemii
{
    public partial class frmMusteri : Form
    {
        private const string ConnectionString = @"Data Source=LAPTOP-ER0HLLEC\SQLEXPRESS;Initial Catalog=OtelRezervasyonn;Integrated Security=True;TrustServerCertificate=True";
        public int MusteriID { get; set; }
        public string MusteriEmail { get; set; }
        public frmMusteri()
        {
            InitializeComponent();
        }

        private void frmMusteri_Load(object sender, EventArgs e)
        {
            listView_otelListe.Clear();
            listView_otelListe.Columns.Add("Otel Adı",261);
            listView_otelListe.Columns.Add("Şehir",261);
            ovalButton_sec.Enabled = false;
        }

        private void pictureBox_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox_back_Click(object sender, EventArgs e)
        {
            frmGiris frm = new frmGiris();
            frm.Show();
            this.Hide();
        }

        private void ovalButton_otelAra_Click(object sender, EventArgs e)
        {
            listView_otelListe.Items.Clear();

            try
            {
                using (SqlConnection baglanti = new SqlConnection(ConnectionString))
                {
                    baglanti.Open();

                    string sql = "SELECT OtelAdi, Sehir FROM Otel WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(textBox_otelAdiSehir.Text))
                    {
                        sql += " AND (OtelAdi LIKE @arama OR Sehir LIKE @arama)";
                    }

                    if (checkBox_sauna.Checked)
                        sql += " AND Sauna = 1";

                    if (checkBox_havuz.Checked)
                        sql += " AND Havuz = 1";

                    if (checkBox_ucretsizWifi.Checked)
                        sql += " AND UcretsizWifi = 1";

                    if (checkBox_ucretsizOtopark.Checked)
                        sql += " AND UcretsizOtopark = 1";

                    if (checkBox_kahvalti.Checked)
                        sql += " AND Kahvalti_AksamYemegi = 1";

                    if (numUpDown_sisyon_yildiz.Value > 0)
                        sql += " AND YildizSayisi = @yildiz";

                    using (SqlCommand komut = new SqlCommand(sql, baglanti))
                    {
                        if (!string.IsNullOrWhiteSpace(textBox_otelAdiSehir.Text))
                        {
                            komut.Parameters.AddWithValue("@arama", "%" + textBox_otelAdiSehir.Text + "%");
                        }

                        if (numUpDown_sisyon_yildiz.Value > 0)
                        {
                            komut.Parameters.AddWithValue("@yildiz", numUpDown_sisyon_yildiz.Value);
                        }

                        using (SqlDataReader oku = komut.ExecuteReader())
                        {
                            if (oku.HasRows)
                            {
                                while (oku.Read())
                                {
                                    ListViewItem item = new ListViewItem(oku["OtelAdi"].ToString());
                                    //item.SubItems.Add(oku["OtelAdi"].ToString());
                                    item.SubItems.Add(oku["Sehir"].ToString());
                                    listView_otelListe.Items.Add(item);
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
            catch (Exception ex)
            {
                MessageBox.Show("Veriler alınırken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listView_otelListe_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView_otelListe.SelectedItems.Count > 0)
            {
                ovalButton_sec.Enabled = true;
            }
            else
            {
                ovalButton_sec.Enabled = false;
            }
        }

        private void listView_otelListe_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            e.Graphics.FillRectangle(Brushes.LightGray, e.Bounds);
            e.DrawText();
        }

        private void listView_otelListe_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
        {
            e.Cancel = true;
            e.NewWidth = listView_otelListe.Columns[e.ColumnIndex].Width;
        }
 
        private void ovalButton_sec_Click(object sender, EventArgs e)
        {
            if (listView_otelListe.SelectedItems.Count > 0)
            {
                string secilenOtelAdi = listView_otelListe.SelectedItems[0].Text;

                frmOtelDetay otelDetayForm = new frmOtelDetay(secilenOtelAdi);
                otelDetayForm.MusteriID = this.MusteriID;
                otelDetayForm.musteriEmail = this.MusteriEmail;
                otelDetayForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Lütfen bir otel seçin.", "Otel Seçimi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}


