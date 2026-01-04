using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace FotoğrafRandevuSistemi
{
    public partial class RandevuOluşturma : Form
    {
        OleDbConnection con = new OleDbConnection(
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=FotografRandevuSistemi.accdb");

        DataTable randevuTable = new DataTable();

        public RandevuOluşturma()
        {
            InitializeComponent();
        }
        private void RandevuOluşturma_Activated(object sender, EventArgs e)
        {
            FotografcilariGetir();
            MusterileriGetir();
            RandevulariGetir();

            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
        }

        private void RandevuOluşturma_Load(object sender, EventArgs e)
        {
            this.BackColor = TemaYonetici.TemaGetir();
            FotografcilariGetir();
            MusterileriGetir();
            RandevulariGetir();
            this.Activated += RandevuOluşturma_Activated;

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;

            buttonGuncelle.Enabled = false;
            buttonSil.Enabled = false;
        
            // 🔥 EN SON
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
        }
        // 🔹 FOTOĞRAFÇILAR
        void FotografcilariGetir()
        {
            DataTable dt = new DataTable();

            OleDbDataAdapter da = new OleDbDataAdapter(
                "SELECT fotografci_adi FROM FotografciBilgiler",
                con); // ← filtresiz, %100 gelir

            da.Fill(dt);

            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = "fotografci_adi";
            comboBox1.ValueMember = "fotografci_adi";
            comboBox1.SelectedIndex = -1;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
        }


        // 🔹 MÜŞTERİLER
        void MusterileriGetir()
        {
            DataTable dt = new DataTable();
            new OleDbDataAdapter(
                "SELECT musteri_adi FROM MusteriBilgiler", con).Fill(dt);

            comboBox2.DataSource = dt;
            comboBox2.DisplayMember = "musteri_adi";
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        // 🔹 RANDEVULAR
        void RandevulariGetir()
        {
            randevuTable.Clear();

            new OleDbDataAdapter(
                "SELECT * FROM Randevular", con
            ).Fill(randevuTable);

            if (dataGridView1.DataSource == null)
                dataGridView1.DataSource = randevuTable;

            // 🔹 kolon başlıkları
            dataGridView1.Columns["randevu_id"].HeaderText = "Randevu ID";
            dataGridView1.Columns["musteri_adi"].HeaderText = "Müşteri";
            dataGridView1.Columns["fotografci_adi"].HeaderText = "Fotoğrafçı";
            dataGridView1.Columns["randevu_tarihi"].HeaderText = "Randevu Tarihi";
            dataGridView1.Columns["adres"].HeaderText = "Adres";
            dataGridView1.Columns["durum"].HeaderText = "Durum";

            dataGridView1.Columns["randevu_id"].Visible = false;

            // 🔒 otomatik seçim olmasın
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
        }


        void Temizle()
        {
            // 🔘 Butonlar
            buttonKaydet.Enabled = true;
            buttonGuncelle.Enabled = false;
            buttonSil.Enabled = false;

            // 🔹 DATAGRID SEÇİMİ KALDIR
            dataGridView1.ClearSelection();

            // 🔹 TEXTBOXLAR TEMİZLENSİN
            textBox1.Clear();


            // 🔹 COMBOBOXLAR ESKİ HALİNE DÖNSÜN
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;

            // 🔹 TARİH BUGÜN OLSUN (veya istersen kaldırabilirsin)
            dateTimePicker1.Value = DateTime.Now;

        }

        // 🔹 DATAGRID → FORM DOLDUR
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 🔒 geçersiz tıklamalar
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            if (row == null || row.IsNewRow) return;

            // 🔘 buton durumları
            buttonKaydet.Enabled = false;
            buttonGuncelle.Enabled = true;
            buttonSil.Enabled = true;

            // 🧠 NULL-safe atamalar
            comboBox2.Text = row.Cells["musteri_adi"]?.Value?.ToString() ?? "";
            comboBox1.Text = row.Cells["fotografci_adi"]?.Value?.ToString() ?? "";
            textBox1.Text = row.Cells["adres"]?.Value?.ToString() ?? "";

            if (row.Cells["randevu_tarihi"]?.Value != null)
                dateTimePicker1.Value =
                    Convert.ToDateTime(row.Cells["randevu_tarihi"].Value);
        }


        // 🔹 KAYDET
        private void buttonKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Adres boş olamaz");
                return;
            }

            DateTime tarih = dateTimePicker1.Value.Date;

            foreach (DataRow row in randevuTable.Rows)
            {
                bool ayniFotografci =
                    row["fotografci_adi"].ToString() == comboBox1.Text;

                bool ayniMusteri =
                    row["musteri_adi"].ToString() == comboBox2.Text;

                bool ayniTarih =
                    Convert.ToDateTime(row["randevu_tarihi"]).Date == tarih;

                string durum = row["durum"].ToString();

                // 1️⃣ ONAYLANMIŞ → KESİN ENGEL
                if (ayniFotografci && ayniTarih && durum == "Onaylandı")
                {
                    MessageBox.Show(
                        "Bu fotoğrafçının bu tarihte ONAYLANMIŞ bir randevusu var!",
                        "Dolu",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // 2️⃣ AYNI MÜŞTERİ + FOTOĞRAFÇI + TARİH
                if (ayniFotografci && ayniMusteri && ayniTarih)
                {
                    if (durum == "Reddedildi")
                    {
                        MessageBox.Show(
                            "Bu müşterinin aynı tarihli randevusu REDDEDİLMİŞ.\n" +
                            "İsterseniz bu randevuyu onaylayabilirsiniz.",
                            "Bilgi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        return;
                    }

                    if (durum == "Beklemede")
                    {
                        MessageBox.Show(
                            "Bu müşterinin aynı tarihli randevusu zaten BEKLEMEDE.",
                            "Bilgi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        return;
                    }
                }
            }

            // ✅ EKLEME
            OleDbCommand cmd = new OleDbCommand(
                "INSERT INTO Randevular (musteri_adi, fotografci_adi, randevu_tarihi, adres, durum) " +
                "VALUES (@m,@f,@t,@a,'Beklemede')", con);

            cmd.Parameters.AddWithValue("@m", comboBox2.Text);
            cmd.Parameters.AddWithValue("@f", comboBox1.Text);
            cmd.Parameters.AddWithValue("@t", tarih);
            cmd.Parameters.AddWithValue("@a", textBox1.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Randevu eklendi");
            RandevulariGetir();
            Temizle();
        }


        // 🔹 GÜNCELLE
        // 🔹 GÜNCELLE
        private void buttonGuncelle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Güncellenecek randevuyu seç!");
                return;
            }

            int randevuId = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["randevu_id"].Value);

            // 🔴 DOĞRU DURUM KONTROLÜ (ID İLE)
            OleDbCommand durumKontrol = new OleDbCommand(
                "SELECT durum FROM Randevular WHERE randevu_id=@id",
                con);

            durumKontrol.Parameters.AddWithValue("@id", randevuId);

            con.Open();
            object sonuc = durumKontrol.ExecuteScalar();
            con.Close();

            if (sonuc != null)
            {
                string durum = sonuc.ToString();

                if (durum == "Onaylandı")
                {
                    MessageBox.Show(
                        "❌ Onaylanmış randevu değiştirilemez!",
                        "Uyarı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                if (durum == "Reddedildi")
                {
                    MessageBox.Show(
                        "❌ Reddedilmiş randevu değiştirilemez!",
                        "Uyarı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    Temizle();
                    return;
                }
            }

            // ✅ GÜNCELLE
            OleDbCommand cmd = new OleDbCommand(
                "UPDATE Randevular SET randevu_tarihi=@t, adres=@a " +
                "WHERE randevu_id=@id", con);

            cmd.Parameters.AddWithValue("@t", dateTimePicker1.Value.Date);
            cmd.Parameters.AddWithValue("@a", textBox1.Text);
            cmd.Parameters.AddWithValue("@id", randevuId);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Randevu Güncellendi");
            RandevulariGetir();
            Temizle();
        }



        // 🔹 SİL
        private void buttonSil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Silinecek randevuyu seç!");
                return;
            }

            string durum =
                dataGridView1.CurrentRow.Cells["durum"].Value.ToString();

            if (durum == "Onaylandı" || durum == "Reddedildi")
            {
                MessageBox.Show(
                    "Bu randevu karara bağlanmış.\n" +
                    "Onaylanan veya reddedilen randevular silinemez.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                     
                );
                Temizle();
                return;
            }

            int randevuId =
                Convert.ToInt32(dataGridView1.CurrentRow.Cells["randevu_id"].Value);

            OleDbCommand cmd = new OleDbCommand(
                "DELETE FROM Randevular WHERE randevu_id=?", con);

            cmd.Parameters.AddWithValue("?", randevuId);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Randevu silindi");
            RandevulariGetir();
            Temizle();
        }




        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (randevuTable == null) return;

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                randevuTable.DefaultView.RowFilter = "";
            }
            else
            {
                string aranacak = textBox3.Text.Replace("'", "''");

                randevuTable.DefaultView.RowFilter =
                    $"fotografci_adi LIKE '%{aranacak}%' OR musteri_adi LIKE '%{aranacak}%'";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 🔘 Butonlar
            buttonKaydet.Enabled = true;
            buttonGuncelle.Enabled = false;
            buttonSil.Enabled = false;

            // 🔹 DATAGRID SEÇİMİ KALDIR
            dataGridView1.ClearSelection();

            // 🔹 TEXTBOXLAR TEMİZLENSİN
            textBox1.Clear();


            // 🔹 COMBOBOXLAR ESKİ HALİNE DÖNSÜN
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;

            // 🔹 TARİH BUGÜN OLSUN (veya istersen kaldırabilirsin)
            dateTimePicker1.Value = DateTime.Now;


        }
        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].IsNewRow) return;

            string durum = dataGridView1.Rows[e.RowIndex]
                .Cells["durum"].Value?.ToString();

            if (durum == "Beklemede")
            {
                dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                    Color.FromArgb(160, 190, 255); // koyu mavi
                dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor =
                    Color.Black;
            }
            else if (durum == "Onaylandı")
            {
                dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                    Color.FromArgb(160, 230, 160); // koyu yeşil
                dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor =
                    Color.Black;
            }
            else if (durum == "Reddedildi")
            {
                dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                    Color.FromArgb(240, 160, 160); // koyu kırmızı
                dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor =
                    Color.Black;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            buttonKaydet.Enabled = true;
            buttonGuncelle.Enabled = false;
            buttonSil.Enabled = false;

            // 🔹 DATAGRID SEÇİMİ KALDIR
            dataGridView1.ClearSelection();

            // 🔹 TEXTBOXLAR TEMİZLENSİN
            textBox1.Clear();


            // 🔹 COMBOBOXLAR ESKİ HALİNE DÖNSÜN
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;

            // 🔹 TARİH BUGÜN OLSUN (veya istersen kaldırabilirsin)
            dateTimePicker1.Value = DateTime.Now;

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
