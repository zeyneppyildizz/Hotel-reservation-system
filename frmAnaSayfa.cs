using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Otel_Rezervasyon_Sistemii
{
    public partial class frmAnaSayfa : Form
    {
        public frmAnaSayfa()
        {
            InitializeComponent();
        }

        private void pictureBox_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ovalButton_musteri_Click(object sender, EventArgs e)
        {
           frmGiris frm = new frmGiris();
           frm.Show();
           this.Hide();
            

        }

        private void ovalButton_sistemYoneticisi_Click(object sender, EventArgs e)
        {
            frmSistemGiris frm = new frmSistemGiris();
            frm.Show();
            this.Hide();

        }

        private void ovalButton_otelYoneticisi_Click(object sender, EventArgs e)
        {
            frmOtelGiris frm = new frmOtelGiris();
            frm.Show();
            this.Hide();

        }

        private void frmAnaSayfa_Load(object sender, EventArgs e)
        {

        }
    }
}
