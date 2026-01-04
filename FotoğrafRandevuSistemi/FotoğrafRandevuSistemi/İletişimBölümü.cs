using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using System.Net;
using System.Net.Mail;
using System.Diagnostics;
namespace FotoğrafRandevuSistemi
{
    public partial class İletişimBölümü : Form
    {
        OleDbConnection con =
            new OleDbConnection(
                @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=FotografRandevuSistemi.accdb");

        DataTable dt = new DataTable();

        public İletişimBölümü()
        {
            InitializeComponent();
        }

        // ================= FORM LOAD =================
        private void İletişimBölümü_Load(object sender, EventArgs e)
        {
            MusterileriYukle();
            this.BackColor = TemaYonetici.TemaGetir();
            textBox1.ReadOnly = true; // Kime
            // Grid sadece seçilebilir olsun
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            dataGridView1.ClearSelection();
        }

        // ================= MÜŞTERİLERİ ÇEK =================
        void MusterileriYukle()
        {
            dt.Clear();

            OleDbDataAdapter da = new OleDbDataAdapter(
                @"SELECT 
            r.randevu_id,
            r.musteri_adi,
            r.fotografci_adi,
            r.randevu_tarihi,
            r.durum,
            r.adres,
            m.eposta
          FROM Randevular r
          INNER JOIN MusteriBilgiler m 
              ON r.musteri_adi = m.musteri_adi",
                con);

            da.Fill(dt);
            dataGridView1.DataSource = dt;

            // Görünüm ayarları
            dataGridView1.Columns["randevu_id"].Visible = false;

            dataGridView1.Columns["musteri_adi"].HeaderText = "Müşteri";
            dataGridView1.Columns["fotografci_adi"].HeaderText = "Fotoğrafçı";
            dataGridView1.Columns["randevu_tarihi"].HeaderText = "Randevu Tarihi";
            dataGridView1.Columns["durum"].HeaderText = "Durum";
            dataGridView1.Columns["adres"].HeaderText = "Adres";
            dataGridView1.Columns["eposta"].HeaderText = "E-Posta";
        }


        // ================= GRID SEÇİM =================
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            // 👉 E-posta → Kime (textBox1)
            textBox1.Text = row.Cells["eposta"].Value.ToString();
        }

        // ================= ARAMA =================
        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            if (dt == null) return;

            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                dt.DefaultView.RowFilter = "";
            }
            else
            {
                string aranacak = textBox4.Text.Replace("'", "''");

                dt.DefaultView.RowFilter =
                    $"musteri_adi LIKE '%{aranacak}%'";
            }
        }

        // ================= TEMİZLE =================
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear(); // Kime
            textBox2.Clear(); // Konu
            textBox3.Clear(); // Mesaj
            dataGridView1.ClearSelection();
        }

        // ================= KAPAT =================
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Kime, Konu ve Mesaj boş olamaz!");
                return;
            }

            string kime = Uri.EscapeDataString(textBox1.Text);
            string konu = Uri.EscapeDataString(textBox2.Text);
            string mesaj = Uri.EscapeDataString(textBox3.Text);

            string gmailUrl =
                $"https://mail.google.com/mail/?view=cm&fs=1&to={kime}&su={konu}&body={mesaj}";

            Process.Start(new ProcessStartInfo
            {
                FileName = gmailUrl,
                UseShellExecute = true
            });
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear(); // Kime
            textBox2.Clear(); // Konu
            textBox3.Clear(); // Mesaj
            dataGridView1.ClearSelection();
            this.Hide();

            Form1 frm = Application.OpenForms["Form1"] as Form1;
            if (frm != null)
            {
                frm.WindowState = FormWindowState.Normal;
                frm.BringToFront();
                frm.Focus();
            }
        }
    }
}
