using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Printing;
namespace FotoğrafRandevuSistemi
{
    public partial class RandevuOnaylama : Form
    {
        int satirIndex = 0;
        PrintPreviewDialog printPreviewDialog1 = new PrintPreviewDialog();
        PrintDocument pd = new PrintDocument();

        DataTable onaylananTable = new DataTable();
        DataTable reddedilenTable = new DataTable();

        OleDbConnection con = new OleDbConnection(
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=FotografRandevuSistemi.accdb");

        DataTable randevuTable = new DataTable();

        public RandevuOnaylama()
        {
            InitializeComponent();

            pd.PrintPage += Pd_PrintPage;

            // 🔥 ZORLA A4
            pd.DefaultPageSettings.PaperSize =
                new PaperSize("A4", 827, 1169); // 100 dpi A4

            pd.DefaultPageSettings.Margins =
                new Margins(50, 50, 50, 50);

            pd.DefaultPageSettings.Landscape = false; // DİKEY
        }
        void LoadOnaylananlar()
        {
            onaylananTable.Clear();
            new OleDbDataAdapter(
                "SELECT * FROM OnaylananRandevular",
                con
            ).Fill(onaylananTable);

            dataGridView2.DataSource = onaylananTable;

            // 🔧 KOLON İSİMLERİ
            dataGridView2.Columns["musteri_adi"].HeaderText = "Müşteri";
            dataGridView2.Columns["fotografci_adi"].HeaderText = "Fotoğrafçı";
            dataGridView2.Columns["randevu_tarihi"].HeaderText = "Randevu Tarihi";
            dataGridView2.Columns["adres"].HeaderText = "Adres";
            dataGridView2.Columns["onay"].HeaderText = "Onay Durumu";

            // İstersen ID gizle
            if (dataGridView2.Columns.Contains("id"))
                dataGridView2.Columns["id"].Visible = false;
        }

        void LoadReddedilenler()
        {
            reddedilenTable.Clear();
            new OleDbDataAdapter(
                "SELECT * FROM ReddedilenRandevular",
                con
            ).Fill(reddedilenTable);

            dataGridView3.DataSource = reddedilenTable;

            // 🔧 KOLON İSİMLERİ
            dataGridView3.Columns["musteri_adi"].HeaderText = "Müşteri";
            dataGridView3.Columns["fotografci_adi"].HeaderText = "Fotoğrafçı";
            dataGridView3.Columns["randevu_tarihi"].HeaderText = "Randevu Tarihi";
            dataGridView3.Columns["adres"].HeaderText = "Adres";
            dataGridView3.Columns["reddedildi"].HeaderText = "Red Durumu";

            // İstersen ID gizle
            if (dataGridView3.Columns.Contains("id"))
                dataGridView3.Columns["id"].Visible = false;
        }


        private void RandevuOnaylama_Load(object sender, EventArgs e)
        {
            this.BackColor = TemaYonetici.TemaGetir();
            LoadRandevular();
            LoadOnaylananlar();
            LoadReddedilenler();

            checkBox1.CheckedChanged += CheckBoxKontrol;
            checkBox2.CheckedChanged += CheckBoxKontrol;

            textBox1.ReadOnly = true;
            textBox2.ReadOnly = true;
            textBox3.ReadOnly = true;
            button1.Enabled = false;
            // 📅 Tarih seçilemesin
            dateTimePicker1.Enabled = false;
            this.Activated += RandevuOnaylama_Activated;
            // ================= DATA GRID AYARLARI =================

            // 🔹 dataGridView1 → SADECE SEÇİM
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            // 🔒 dataGridView2 → TAM KİLİTLİ
            dataGridView2.Enabled = false;

            // 🔒 dataGridView3 → TAM KİLİTLİ
            dataGridView3.Enabled = false;

            // İlk açılışta seçim olmasın
            dataGridView1.ClearSelection();

        }
        private void RandevuOnaylama_Activated(object sender, EventArgs e)
        {
            LoadRandevular();
            LoadOnaylananlar();
            LoadReddedilenler();
        }


        // 🔹 TÜM RANDEVULAR
        void LoadRandevular()
        {
            randevuTable.Clear();   // ✅ sadece temizle

            OleDbDataAdapter da =
                new OleDbDataAdapter("SELECT * FROM Randevular", con);

            da.Fill(randevuTable);

            if (dataGridView1.DataSource == null)
                dataGridView1.DataSource = randevuTable;

            // 🔒 seçim kesinlikle kalmasın
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
        }



        // 🔹 CHECKBOX TEK SEÇİM
        void CheckBoxKontrol(object sender, EventArgs e)
        {
            if (!(sender is CheckBox secilen)) return;
            if (!secilen.Checked) return;

            checkBox1.CheckedChanged -= CheckBoxKontrol;
            checkBox2.CheckedChanged -= CheckBoxKontrol;
            checkBox3.CheckedChanged -= CheckBoxKontrol;

            checkBox1.Checked = secilen == checkBox1;
            checkBox2.Checked = secilen == checkBox2;
            checkBox3.Checked = secilen == checkBox3;

            checkBox1.CheckedChanged += CheckBoxKontrol;
            checkBox2.CheckedChanged += CheckBoxKontrol;
            checkBox3.CheckedChanged += CheckBoxKontrol;
        }



        // 🔹 DATAGRID → FORM + CHECKBOX DURUMU
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            button1.Enabled = true;
            if (dataGridView1.CurrentRow == null) return;

            textBox1.Text = dataGridView1.CurrentRow.Cells["fotografci_adi"].Value.ToString();
            textBox2.Text = dataGridView1.CurrentRow.Cells["musteri_adi"].Value.ToString();
            textBox3.Text = dataGridView1.CurrentRow.Cells["adres"].Value.ToString();

            dateTimePicker1.Value =
                Convert.ToDateTime(dataGridView1.CurrentRow.Cells["randevu_tarihi"].Value);

            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;

            string durum = dataGridView1.CurrentRow.Cells["durum"].Value.ToString();

            if (durum == "Onaylandı")
                checkBox1.Checked = true;
            else if (durum == "Reddedildi")
                checkBox2.Checked = true;
            else if (durum == "Beklemede")
                checkBox3.Checked = true;
        }


        // 🔹 ONAY / RED
        // 🔹 ONAY / RED
        private void button1_Click(object sender, EventArgs e)
        {
            // 🔴 CHECKBOX SEÇİM KONTROLÜ
            if (!checkBox1.Checked && !checkBox2.Checked && !checkBox3.Checked)
            {
                MessageBox.Show("Onay, Red veya Beklemede seçmelisin!");
                return;
            }

            // 🔴 RANDEVU SEÇİM KONTROLÜ
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Randevu seç!");
                return;
            }

            int randevuId = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["randevu_id"].Value);

            string fotografciAdi =
                dataGridView1.CurrentRow.Cells["fotografci_adi"].Value.ToString();

            string musteriAdi =
                dataGridView1.CurrentRow.Cells["musteri_adi"].Value.ToString();

            string adres =
                dataGridView1.CurrentRow.Cells["adres"].Value.ToString();

            DateTime tarih = Convert.ToDateTime(
                dataGridView1.CurrentRow.Cells["randevu_tarihi"].Value).Date;

            string mevcutDurum =
                dataGridView1.CurrentRow.Cells["durum"].Value.ToString();

            // 🔴 AYNI DURUM TEKRAR SEÇİLMESİN
            if (checkBox1.Checked && mevcutDurum == "Onaylandı")
            {
                MessageBox.Show(
                    "⚠️ Bu randevu zaten ONAYLANMIŞ.\nTekrar onaylanamaz.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            if (checkBox2.Checked && mevcutDurum == "Reddedildi")
            {
                MessageBox.Show(
                    "⚠️ Bu randevu zaten REDDEDİLMİŞ.\nTekrar reddedilemez.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            // 🔴 AYNI GÜN AYNI FOTOĞRAFÇI (SADECE ONAYDA)
            if (checkBox1.Checked)
            {
                OleDbCommand kontrol = new OleDbCommand(
                    "SELECT COUNT(*) FROM Randevular " +
                    "WHERE fotografci_adi=? " +
                    "AND DateValue(randevu_tarihi)=DateValue(?) " +
                    "AND durum='Onaylandı' " +
                    "AND randevu_id<>?",
                    con);

                kontrol.Parameters.AddWithValue("?", fotografciAdi);
                kontrol.Parameters.AddWithValue("?", tarih);
                kontrol.Parameters.AddWithValue("?", randevuId);

                con.Open();
                int doluMu = Convert.ToInt32(kontrol.ExecuteScalar());
                con.Close();

                if (doluMu > 0)
                {
                    MessageBox.Show(
                        "❌ Bu fotoğrafçının bu tarihte zaten ONAYLI bir randevusu var!",
                        "Çakışma",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
            }

            // 🔹 YENİ DURUM
            string yeniDurum =
                checkBox1.Checked ? "Onaylandı" :
                checkBox2.Checked ? "Reddedildi" :
                "Beklemede";

            con.Open();

            // 1️⃣ ANA RANDEVU DURUM GÜNCELLE
            OleDbCommand guncelle = new OleDbCommand(
                "UPDATE Randevular SET durum=? WHERE randevu_id=?", con);

            guncelle.Parameters.AddWithValue("?", yeniDurum);
            guncelle.Parameters.AddWithValue("?", randevuId);
            guncelle.ExecuteNonQuery();

            // 2️⃣ ESKİ KAYITLARI TEMİZLE (ONAY + RED)
            OleDbCommand silOnay = new OleDbCommand(
                "DELETE FROM OnaylananRandevular WHERE musteri_adi=? AND fotografci_adi=? AND DateValue(randevu_tarihi)=DateValue(?)",
                con);

            silOnay.Parameters.AddWithValue("?", musteriAdi);
            silOnay.Parameters.AddWithValue("?", fotografciAdi);
            silOnay.Parameters.AddWithValue("?", tarih);
            silOnay.ExecuteNonQuery();

            OleDbCommand silRed = new OleDbCommand(
                "DELETE FROM ReddedilenRandevular WHERE musteri_adi=? AND fotografci_adi=? AND DateValue(randevu_tarihi)=DateValue(?)",
                con);

            silRed.Parameters.AddWithValue("?", musteriAdi);
            silRed.Parameters.AddWithValue("?", fotografciAdi);
            silRed.Parameters.AddWithValue("?", tarih);
            silRed.ExecuteNonQuery();

            // 3️⃣ DURUMA GÖRE İŞLEM
            if (yeniDurum == "Onaylandı")
            {
                OleDbCommand ekle = new OleDbCommand(
                    "INSERT INTO OnaylananRandevular (musteri_adi, fotografci_adi, randevu_tarihi, adres, onay) " +
                    "VALUES (?,?, DateValue(?), ?,?)", con);

                ekle.Parameters.AddWithValue("?", musteriAdi);
                ekle.Parameters.AddWithValue("?", fotografciAdi);
                ekle.Parameters.AddWithValue("?", tarih);
                ekle.Parameters.AddWithValue("?", adres);
                ekle.Parameters.AddWithValue("?", true);
                ekle.ExecuteNonQuery();

                OleDbCommand fotografciGuncelle = new OleDbCommand(
                    "UPDATE FotografciBilgiler SET onay=?, reddedildi=?, beklemede=? WHERE fotografci_adi=?", con);

                fotografciGuncelle.Parameters.Add("?", OleDbType.Boolean).Value = true;
                fotografciGuncelle.Parameters.Add("?", OleDbType.Boolean).Value = false;
                fotografciGuncelle.Parameters.Add("?", OleDbType.Boolean).Value = false;
                fotografciGuncelle.Parameters.Add("?", OleDbType.VarWChar).Value = fotografciAdi;
                fotografciGuncelle.ExecuteNonQuery();
            }
            else if (yeniDurum == "Beklemede")
            {
                OleDbCommand fotografciGuncelle = new OleDbCommand(
                    "UPDATE FotografciBilgiler SET onay=?, reddedildi=?, beklemede=? WHERE fotografci_adi=?", con);

                fotografciGuncelle.Parameters.Add("?", OleDbType.Boolean).Value = false;
                fotografciGuncelle.Parameters.Add("?", OleDbType.Boolean).Value = false;
                fotografciGuncelle.Parameters.Add("?", OleDbType.Boolean).Value = true;
                fotografciGuncelle.Parameters.Add("?", OleDbType.VarWChar).Value = fotografciAdi;
                fotografciGuncelle.ExecuteNonQuery();
            }
            else // 🔴 REDDEDİLDİ
            {
                OleDbCommand ekle = new OleDbCommand(
                    "INSERT INTO ReddedilenRandevular (musteri_adi, fotografci_adi, randevu_tarihi, adres, reddedildi) " +
                    "VALUES (?,?, DateValue(?), ?,?)", con);

                ekle.Parameters.AddWithValue("?", musteriAdi);
                ekle.Parameters.AddWithValue("?", fotografciAdi);
                ekle.Parameters.AddWithValue("?", tarih);
                ekle.Parameters.AddWithValue("?", adres);
                ekle.Parameters.AddWithValue("?", true);
                ekle.ExecuteNonQuery();

                OleDbCommand fotografciGuncelle = new OleDbCommand(
                    "UPDATE FotografciBilgiler SET onay=?, reddedildi=?, beklemede=? WHERE fotografci_adi=?", con);

                fotografciGuncelle.Parameters.Add("?", OleDbType.Boolean).Value = false;
                fotografciGuncelle.Parameters.Add("?", OleDbType.Boolean).Value = true;
                fotografciGuncelle.Parameters.Add("?", OleDbType.Boolean).Value = false;
                fotografciGuncelle.Parameters.Add("?", OleDbType.VarWChar).Value = fotografciAdi;
                fotografciGuncelle.ExecuteNonQuery();
            }

            con.Close();

            MessageBox.Show(
                "Randevu durumu güncellendi: " + yeniDurum,
                "Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            LoadRandevular();
            LoadOnaylananlar();
            LoadReddedilenler();
            Temizle();
        }


        void Temizle()
        {
            // 🧹 TextBox'lar
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";

            // 📅 Tarih → ilk haline dönsün
            dateTimePicker1.Value = DateTime.Now;

            // 📊 DataGridView seçim temizle
            dataGridView1.ClearSelection();
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;

            button1.Enabled = false;
        }


        // 🔹 FİLTRE
        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            if (randevuTable == null) return;

            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                randevuTable.DefaultView.RowFilter = "";
            }
            else
            {
                string aranacak = textBox4.Text.Replace("'", "''");

                randevuTable.DefaultView.RowFilter =
                    $"fotografci_adi LIKE '%{aranacak}%' OR musteri_adi LIKE '%{aranacak}%'";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";

            // 📅 Tarih → ilk haline dönsün
            dateTimePicker1.Value = DateTime.Now;

            // 📊 DataGridView seçim temizle
            dataGridView1.ClearSelection();
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            button1.Enabled = false;
            this.Hide();

            Form1 frm = Application.OpenForms["Form1"] as Form1;
            if (frm != null)
            {
                frm.WindowState = FormWindowState.Normal;
                frm.BringToFront();
                frm.Focus();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            // 🧹 TextBox'lar
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";

            // 📅 Tarih → ilk haline dönsün
            dateTimePicker1.Value = DateTime.Now;

            // 📊 DataGridView seçim temizle
            dataGridView1.ClearSelection();
            checkBox1.Checked = false;
            checkBox2.Checked = false;

        }
        private void Pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            // 🧾 A4 ölçüler
            int leftMargin = 50;
            int topMargin = 50;
            int rightMargin = e.MarginBounds.Right;
            int bottomMargin = e.MarginBounds.Bottom;

            Font baslikFont = new Font("Arial", 16, FontStyle.Bold);
            Font font = new Font("Arial", 10);

            int y = topMargin;

            // 🔹 BAŞLIK
            e.Graphics.DrawString(
                "ONAYLANAN RANDEVULAR",
                baslikFont,
                Brushes.Black,
                leftMargin,
                y
            );

            y += 40;

            // 🔹 KOLON BAŞLIKLARI
            e.Graphics.DrawString("Müşteri", font, Brushes.Black, leftMargin, y);
            e.Graphics.DrawString("Fotoğrafçı", font, Brushes.Black, leftMargin + 150, y);
            e.Graphics.DrawString("Tarih", font, Brushes.Black, leftMargin + 300, y);
            e.Graphics.DrawString("Adres", font, Brushes.Black, leftMargin + 400, y);

            y += 25;
            e.Graphics.DrawLine(Pens.Black, leftMargin, y, rightMargin, y);
            y += 10;

            // 🔁 SATIRLAR
            while (satirIndex < dataGridView2.Rows.Count)
            {
                DataGridViewRow row = dataGridView2.Rows[satirIndex];
                if (row.IsNewRow)
                {
                    satirIndex++;
                    continue;
                }

                string musteri = row.Cells["musteri_adi"].Value.ToString();
                string fotografci = row.Cells["fotografci_adi"].Value.ToString();
                string tarih = Convert.ToDateTime(row.Cells["randevu_tarihi"].Value).ToShortDateString();
                string adres = row.Cells["adres"].Value.ToString();

                // 📄 Sayfa dolduysa
                if (y + 25 > bottomMargin)
                {
                    e.HasMorePages = true;
                    return;
                }

                e.Graphics.DrawString(musteri, font, Brushes.Black, leftMargin, y);
                e.Graphics.DrawString(fotografci, font, Brushes.Black, leftMargin + 150, y);
                e.Graphics.DrawString(tarih, font, Brushes.Black, leftMargin + 300, y);
                e.Graphics.DrawString(adres, font, Brushes.Black, leftMargin + 400, y);

                y += 25;
                satirIndex++;
            }

            // 🔚 Bitti
            satirIndex = 0;
            e.HasMorePages = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            PrintPreviewDialog ppd = new PrintPreviewDialog();
            ppd.Document = pd;

            // 🧩 NORMAL pencere boyutu
            ppd.StartPosition = FormStartPosition.CenterScreen;
            ppd.Width = 450;
            ppd.Height = 450;

            ppd.ShowDialog();
        }

    }
}
