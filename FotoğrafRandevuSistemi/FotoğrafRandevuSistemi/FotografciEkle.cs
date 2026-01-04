using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace FotoğrafRandevuSistemi
{
    public partial class FotografciEkle : Form
    {
        OleDbConnection baglanti = new OleDbConnection(
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=FotografRandevuSistemi.accdb");

        OleDbCommand komut;
        OleDbDataAdapter da;
        DataTable dt;
        int secilenId = 0;

        public FotografciEkle()
        {
            InitializeComponent();
        }

        private void FotografciEkle_Load(object sender, EventArgs e)
        {
            Listele();
            this.BackColor = TemaYonetici.TemaGetir();
            // Grid sadece seçilebilir olsun
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // TextBox kısıtlamaları
            textBox1.KeyPress += textBox1_KeyPress;
            textBox2.KeyPress += textBox2_KeyPress;
            textBox2.MaxLength = 10;
            
            button2.Enabled = false;
            button3.Enabled = false;
        }

        void Listele()
        {
            baglanti.Open();
            da = new OleDbDataAdapter("SELECT * FROM FotografciBilgiler", baglanti);
            dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            baglanti.Close();
            // İSTENMEYEN SÜTUNLARI GİZLE
            if (dataGridView1.Columns.Contains("onay"))
                dataGridView1.Columns["onay"].Visible = false;

            if (dataGridView1.Columns.Contains("reddedildi"))
                dataGridView1.Columns["reddedildi"].Visible = false;

            if (dataGridView1.Columns.Contains("beklemede"))
                dataGridView1.Columns["beklemede"].Visible = false;

            // SÜTUN BAŞLIKLARINI DÜZENLE
            if (dataGridView1.Columns.Contains("fotografci_id"))
                dataGridView1.Columns["fotografci_id"].HeaderText = "ID";

            if (dataGridView1.Columns.Contains("fotografci_adi"))
                dataGridView1.Columns["fotografci_adi"].HeaderText = "Fotoğrafçı Adı";

            if (dataGridView1.Columns.Contains("fotografci_tel"))
                dataGridView1.Columns["fotografci_tel"].HeaderText = "Telefon";

        }

        // SADECE HARF
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }

        // SADECE SAYI
        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        bool TelefonVarMi(string tel, int id = 0)
        {
            baglanti.Open();
            komut = new OleDbCommand(
                "SELECT COUNT(*) FROM FotografciBilgiler WHERE fotografci_tel=@tel AND fotografci_id<>@id",
                baglanti);

            komut.Parameters.AddWithValue("@tel", tel);
            komut.Parameters.AddWithValue("@id", id);

            int sonuc = (int)komut.ExecuteScalar();
            baglanti.Close();

            return sonuc > 0;
        }

        // EKLE
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox2.Text.Length != 10)
            {
                MessageBox.Show("Telefon numarası 10 haneli olmalıdır");
                return;
            }

            if (TelefonVarMi(textBox2.Text))
            {
                MessageBox.Show("Bu telefon numarası zaten kayıtlı");
                return;
            }

            baglanti.Open();
            komut = new OleDbCommand(
                "INSERT INTO FotografciBilgiler (fotografci_adi, fotografci_tel) VALUES (@ad,@tel)",
                baglanti);

            komut.Parameters.AddWithValue("@ad", textBox1.Text);
            komut.Parameters.AddWithValue("@tel", textBox2.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Fotoğrafcı Başarılı bi şekilde eklendi");
            Listele();
            Temizle();
        }

        // GÜNCELLE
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

            if (TelefonVarMi(textBox2.Text, secilenId))
            {
                MessageBox.Show("Bu telefon numarası başka bir kayıt tarafından kullanılıyor");
                return;
            }

            baglanti.Open();
            komut = new OleDbCommand(
                "UPDATE FotografciBilgiler SET fotografci_adi=@ad, fotografci_tel=@tel WHERE fotografci_id=@id",
                baglanti);

            komut.Parameters.AddWithValue("@ad", textBox1.Text);
            komut.Parameters.AddWithValue("@tel", textBox2.Text);
            komut.Parameters.AddWithValue("@id", secilenId);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Fotoğrafcı Başarılı bi şekilde güncellendi");
            Listele();
            Temizle();
        }

        // SİL
        private void button3_Click(object sender, EventArgs e)
        {
            if (secilenId == 0)
            {
                MessageBox.Show("Silinecek kayıt seçin");
                return;
            }

            baglanti.Open();
            komut = new OleDbCommand(
                "DELETE FROM FotografciBilgiler WHERE fotografci_id=@id",
                baglanti);

            komut.Parameters.AddWithValue("@id", secilenId);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Fotoğrafcı Başarılı bi şekilde silindi");
            Listele();
            Temizle();
        }

        // GRID TIKLAMA
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            button1.Enabled = false;
            button2.Enabled = true;
            button3.Enabled = true;
            if (e.RowIndex >= 0)
            {
                secilenId = Convert.ToInt32(
                    dataGridView1.Rows[e.RowIndex].Cells["fotografci_id"].Value);

                textBox1.Text =
                    dataGridView1.Rows[e.RowIndex].Cells["fotografci_adi"].Value.ToString();

                textBox2.Text =
                    dataGridView1.Rows[e.RowIndex].Cells["fotografci_tel"].Value.ToString();
            }
        }

        void Temizle()
        {
            textBox1.Clear();
            textBox2.Clear();
            secilenId = 0;
            button1.Enabled = true;
            button2.Enabled = false;
            button3.Enabled = false;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            secilenId = 0;
            button1.Enabled = true;
            button2.Enabled = false;
            button3.Enabled = false;
            this.Hide();

            Form1 frm = Application.OpenForms["Form1"] as Form1;
            if (frm != null)
            {
                frm.WindowState = FormWindowState.Normal;
                frm.BringToFront();
                frm.Focus();
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (dt == null) return;

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                dt.DefaultView.RowFilter = ""; // hepsini getir
            }
            else
            {
                dt.DefaultView.RowFilter =
                    $"fotografci_adi LIKE '%{textBox3.Text.Replace("'", "''")}%'";
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            button1.Enabled = true;
            button2.Enabled = false;
            button3.Enabled = false;
            textBox1.Clear();
            textBox2.Clear();
            secilenId = 0;
        }
    }
}
