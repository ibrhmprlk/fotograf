using System;
using System.Linq;
using System.Windows.Forms;

namespace FotoğrafRandevuSistemi
{
    public partial class Form1 : Form
    {
        // ================= YETKİLER =================
        public bool FotografciIslemleri { get; set; }
        public bool MusteriIslemleri { get; set; }
        public bool RandevuOlusturma { get; set; }
        public bool RandevuOnaylama { get; set; }
        public bool KullaniciIslemleri { get; set; }
        public bool Ayarlar { get; set; }
        public bool IletisimBolumu { get; set; }



        public Form1()
        {
            InitializeComponent();
        }

        // ================= LOAD =================


        // ================= TEK FORM AÇMA =================
        void FormAc(Form frm)
        {
            var acikForm = Application.OpenForms
                .Cast<Form>()
                .FirstOrDefault(f => f.GetType() == frm.GetType());

            if (acikForm != null)
            {
                if (!acikForm.Visible)
                    acikForm.Show();

                acikForm.WindowState = FormWindowState.Normal;
                acikForm.BringToFront();
                acikForm.Focus();
            }
            else
            {
                frm.Show();
            }
        }


        // ================= BUTONLAR =================
        private void button1_Click(object sender, EventArgs e)
        {
            FormAc(new FotografciEkle());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormAc(new MüşteriEkle());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormAc(new RandevuOluşturma());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FormAc(new RandevuOnaylama());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            FormAc(new Kullaniciİşlemleri());
        }

        private void button6_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ayarlar yetkisi aktif", "Bilgi");
            // Ayarlar formun yoksa şimdilik böyle kalsın
        }

        // ================= UYGULAMAYI KAPAT =================
        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.BackColor = TemaYonetici.TemaGetir();
            button1.Enabled = FotografciIslemleri;   // Fotoğrafçı
            button2.Enabled = MusteriIslemleri;      // Müşteri
            button3.Enabled = RandevuOlusturma;      // Randevu Oluştur
            button4.Enabled = RandevuOnaylama;       // Onay / Red
            button5.Enabled = KullaniciIslemleri;    // Kullanıcı
            button7.Enabled = Ayarlar;               // Ayarlar
            button8.Enabled = IletisimBolumu;        // İletişim
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            FormAc(new Ayarlar());
        }

        private void button8_Click(object sender, EventArgs e)
        {
            FormAc(new İletişimBölümü());

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
           Application.Exit();
        }
    }
}
