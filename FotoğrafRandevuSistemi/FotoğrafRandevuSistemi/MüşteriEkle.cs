using System;
using System.Data;
using System.Data.OleDb;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace FotoğrafRandevuSistemi
{
    public partial class MüşteriEkle : Form
    {
        OleDbConnection baglanti = new OleDbConnection(
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=FotografRandevuSistemi.accdb");

        OleDbCommand komut;
        OleDbDataAdapter da;
        DataTable dt;
        int secilenId = 0;

        public MüşteriEkle()
        {
            InitializeComponent();
        }

        // 🔹 EKLE
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox2.Text.Length != 10)
            {
                MessageBox.Show("Telefon numarası 10 haneli olmalıdır");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("E-posta zorunludur");
                return;
            }

            if (!MailGecerliMi(textBox3.Text))
            {
                MessageBox.Show("Geçersiz e-posta formatı");
                return;
            }

            if (TelefonVarMi(textBox2.Text))
            {
                MessageBox.Show("Bu telefon numarası zaten kayıtlı");
                return;
            }

            if (EpostaVarMi(textBox3.Text))
            {
                MessageBox.Show("Bu e-posta zaten kayıtlı");
                return;
            }

            baglanti.Open();
            komut = new OleDbCommand(
                "INSERT INTO MusteriBilgiler (musteri_adi, musteri_tel, eposta) VALUES (@ad,@tel,@mail)",
                baglanti);

            komut.Parameters.AddWithValue("@ad", textBox1.Text);
            komut.Parameters.AddWithValue("@tel", textBox2.Text);
            komut.Parameters.AddWithValue("@mail", textBox3.Text);


            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Müşteri Başarılı bi şekilde eklendi");
            Listele();
            Temizle();
        }

        // 🔹 GÜNCELLE
        private void button2_Click(object sender, EventArgs e)
        {
            if (secilenId == 0)
            {
                MessageBox.Show("Güncellenecek kayıt seçin");
                return;
            }

            if (textBox2.Text.Length != 10)
            {
                MessageBox.Show("Telefon numarası 10 haneli olmalıdır");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("E-posta zorunludur");
                return;
            }

            if (!MailGecerliMi(textBox3.Text))
            {
                MessageBox.Show("Geçersiz e-posta formatı");
                return;
            }

            if (TelefonVarMi(textBox2.Text, secilenId))
            {
                MessageBox.Show("Bu telefon numarası başka bir kayıt tarafından kullanılıyor");
                return;
            }

            if (EpostaVarMi(textBox3.Text, secilenId))
            {
                MessageBox.Show("Bu e-posta başka bir kayıt tarafından kullanılıyor");
                return;
            }

            baglanti.Open();
            komut = new OleDbCommand(
                "UPDATE MusteriBilgiler SET musteri_adi=@ad, musteri_tel=@tel, eposta=@mail WHERE musteri_id=@id",
                baglanti);

            komut.Parameters.AddWithValue("@ad", textBox1.Text);
            komut.Parameters.AddWithValue("@tel", textBox2.Text);
            komut.Parameters.AddWithValue("@mail", textBox3.Text);
            komut.Parameters.AddWithValue("@id", secilenId);

            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Müşteri Başarılı bi şekilde güncellendi");
            Listele();
            Temizle();
        }

        // 🔹 SİL
        private void button3_Click(object sender, EventArgs e)
        {
            if (secilenId == 0)
            {
                MessageBox.Show("Silinecek kayıt seçin");
                return;
            }

            baglanti.Open();
            komut = new OleDbCommand(
                "DELETE FROM MusteriBilgiler WHERE musteri_id=@id",
                baglanti);

            komut.Parameters.AddWithValue("@id", secilenId);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Müşteri Başarılı bi şekilde silindi");
            Listele();
            Temizle();
        }

        // 🔹 GRID TIKLA
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            button1.Enabled = false;
            button2.Enabled = true;
            button3.Enabled = true;
            if (e.RowIndex >= 0)
            {
                secilenId = Convert.ToInt32(
                    dataGridView1.Rows[e.RowIndex].Cells["musteri_id"].Value);

                textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["musteri_adi"].Value.ToString();
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["musteri_tel"].Value.ToString();
                textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells["eposta"].Value.ToString();
            }
        }

        void Temizle()
        {
            button1.Enabled = true;
            button2.Enabled = false;
            button3.Enabled = false;
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            secilenId = 0;
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }

        // 🔹 TELEFON UNIQUE
        bool TelefonVarMi(string tel, int id = 0)
        {
            baglanti.Open();
            komut = new OleDbCommand(
                "SELECT COUNT(*) FROM MusteriBilgiler WHERE musteri_tel=@tel AND musteri_id<>@id",
                baglanti);

            komut.Parameters.AddWithValue("@tel", tel);
            komut.Parameters.AddWithValue("@id", id);

            int sonuc = (int)komut.ExecuteScalar();
            baglanti.Close();

            return sonuc > 0;
        }

        // 🔹 E-POSTA UNIQUE
        bool EpostaVarMi(string mail, int id = 0)
        {
            baglanti.Open();
            komut = new OleDbCommand(
                "SELECT COUNT(*) FROM MusteriBilgiler WHERE eposta=@mail AND musteri_id<>@id",
                baglanti);

            komut.Parameters.AddWithValue("@mail", mail);
            komut.Parameters.AddWithValue("@id", id);

            int sonuc = (int)komut.ExecuteScalar();
            baglanti.Close();

            return sonuc > 0;
        }

        bool MailGecerliMi(string mail)
        {
            return Regex.IsMatch(mail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        // 🔹 SADECE SAYI
        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        void Listele()
        {
            baglanti.Open();
            da = new OleDbDataAdapter("SELECT * FROM MusteriBilgiler", baglanti);
            dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            baglanti.Close();

            // 🔹 SÜTUN İSİMLERİNİ DÜZENLE (GİZLEME YOK)
            dataGridView1.Columns["musteri_id"].HeaderText = "ID";
            dataGridView1.Columns["musteri_adi"].HeaderText = "Müşteri Adı";
            dataGridView1.Columns["musteri_tel"].HeaderText = "Telefon";
            dataGridView1.Columns["eposta"].HeaderText = "E-Posta";
        }

        private void MüşteriEkle_Load(object sender, EventArgs e)
        {
            Listele();
            this.BackColor = TemaYonetici.TemaGetir();

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            textBox1.KeyPress += textBox1_KeyPress;
            textBox2.KeyPress += textBox2_KeyPress;
            textBox2.MaxLength = 10;
            button3.Enabled = false;
            button2.Enabled = false;
        }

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

        private void button5_Click(object sender, EventArgs e)
        {
            button1.Enabled = true;
            button2.Enabled = false;
            button3.Enabled = false;
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            secilenId = 0;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            button1.Enabled = true;
            button2.Enabled = false;
            button3.Enabled = false;
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            secilenId = 0;

            this.Hide();

            Form1 frm = Application.OpenForms["Form1"] as Form1;
            if (frm != null)
            {
                frm.WindowState = FormWindowState.Normal;
                frm.BringToFront();
                frm.Focus();
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
