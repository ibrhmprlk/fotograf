using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace FotoğrafRandevuSistemi
{
    public partial class Kullaniciİşlemleri : Form
    {
        OleDbConnection con =
            new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=FotografRandevuSistemi.accdb");

        DataTable dt = new DataTable();

        public Kullaniciİşlemleri()
        {
            InitializeComponent();
        }

        // ================= LOAD =================
        private void Kullaniciİşlemleri_Load(object sender, EventArgs e)
        {
            this.BackColor = TemaYonetici.TemaGetir();
            Listele();
            if (dataGridView1.Columns.Contains("Sifre"))
            {
                dataGridView1.Columns["Sifre"].DefaultCellStyle.NullValue = "*****";
                dataGridView1.Columns["Sifre"].DefaultCellStyle.Format = "Password";
            }
            button2.Enabled = false;
            button3.Enabled = false;
     
            // Grid sadece seçilebilir olsun
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            checkedListBox1.CheckOnClick = true;
        }

        // ================= LİSTELE =================
        void Listele()
        {
            dt.Clear();
            OleDbDataAdapter da = new OleDbDataAdapter("SELECT * FROM Kullanici", con);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            dataGridView1.ClearSelection();
                foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                row.Cells["Sifre"].Value = "*****";
            }
            ;

        }

        // ================= EKLE =================
        private void button1_Click(object sender, EventArgs e)
        {
            if (BosKontrol()) return;

            OleDbCommand cmd = new OleDbCommand(
                @"INSERT INTO Kullanici 
                (KullaniciAdi, Sifre, Rol,
                 FotografciIslemleri, MusteriIslemleri,
                 RandevuOlusturma, RandevuOnaylamaVeReddetmeIslemleri,
                 KullaniciIslemleri,IletisimBolumu, Ayarlar)
                 VALUES (?,?,?,?,?,?,?,?,?,?)", con);

            cmd.Parameters.AddWithValue("?", textBox1.Text);
            cmd.Parameters.AddWithValue("?", textBox2.Text);
            cmd.Parameters.AddWithValue("?", textBox3.Text);

            cmd.Parameters.AddWithValue("?", checkedListBox1.GetItemChecked(0));
            cmd.Parameters.AddWithValue("?", checkedListBox1.GetItemChecked(1));
            cmd.Parameters.AddWithValue("?", checkedListBox1.GetItemChecked(2));
            cmd.Parameters.AddWithValue("?", checkedListBox1.GetItemChecked(3));
            cmd.Parameters.AddWithValue("?", checkedListBox1.GetItemChecked(4));
            cmd.Parameters.AddWithValue("?", checkedListBox1.GetItemChecked(5));
            cmd.Parameters.AddWithValue("?", checkedListBox1.GetItemChecked(6));

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            Listele();
            Temizle();
            MessageBox.Show("Kullanıcı eklendi");
        }

        // ================= GÜNCELLE =================
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            if (BosKontrol()) return;

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);

            OleDbCommand cmd = new OleDbCommand(
                @"UPDATE Kullanici SET
                KullaniciAdi=?,
                Sifre=?,
                Rol=?,
                FotografciIslemleri=?,
                MusteriIslemleri=?,
                RandevuOlusturma=?,
                RandevuOnaylamaVeReddetmeIslemleri=?,
                KullaniciIslemleri=?,
IletisimBolumu=?,
                Ayarlar=?
                WHERE ID=?", con);

            cmd.Parameters.AddWithValue("?", textBox1.Text);
            cmd.Parameters.AddWithValue("?", textBox2.Text);
            cmd.Parameters.AddWithValue("?", textBox3.Text);

            cmd.Parameters.AddWithValue("?", checkedListBox1.GetItemChecked(0));
            cmd.Parameters.AddWithValue("?", checkedListBox1.GetItemChecked(1));
            cmd.Parameters.AddWithValue("?", checkedListBox1.GetItemChecked(2));
            cmd.Parameters.AddWithValue("?", checkedListBox1.GetItemChecked(3));
            cmd.Parameters.AddWithValue("?", checkedListBox1.GetItemChecked(4));
            cmd.Parameters.AddWithValue("?", checkedListBox1.GetItemChecked(5));
            cmd.Parameters.AddWithValue("?", checkedListBox1.GetItemChecked(6));

            cmd.Parameters.AddWithValue("?", id);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            Listele();
            Temizle();
            MessageBox.Show("Güncellendi");
        }

        // ================= SİL =================
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);

            if (MessageBox.Show("Silinsin mi?", "Onay",
                MessageBoxButtons.YesNo) == DialogResult.No) return;

            OleDbCommand cmd =
                new OleDbCommand("DELETE FROM Kullanici WHERE ID=?", con);

            cmd.Parameters.AddWithValue("?", id);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            Listele();
            Temizle();
            MessageBox.Show("Silindi");
        }

        // ================= TEMİZLE =================
        private void button4_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        void Temizle()
        {   button1.Enabled = true;
            button2.Enabled = false;
            button3.Enabled = false;
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();

            for (int i = 0; i < checkedListBox1.Items.Count; i++)
                checkedListBox1.SetItemChecked(i, false);

            dataGridView1.ClearSelection();
        }

        // ================= BOŞ KONTROL =================
        bool BosKontrol()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Kullanıcı Adı, Şifre ve Rol boş bırakılamaz!");
                return true;
            }
            return false;
        }

        // ================= BOOL GÜVENLİ OKUMA =================
        bool GetBool(object value)
        {
            if (value == DBNull.Value || value == null)
                return false;

            return Convert.ToBoolean(value);
        }

        // ================= GRID SEÇİM =================
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            button1.Enabled = false;
            button2.Enabled = true;
            button3.Enabled = true;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            textBox1.Text = row.Cells["KullaniciAdi"].Value.ToString();
            textBox2.Text = row.Cells["Sifre"].Value.ToString();
            textBox3.Text = row.Cells["Rol"].Value.ToString();

            checkedListBox1.SetItemChecked(0, GetBool(row.Cells["FotografciIslemleri"].Value));
            checkedListBox1.SetItemChecked(1, GetBool(row.Cells["MusteriIslemleri"].Value));
            checkedListBox1.SetItemChecked(2, GetBool(row.Cells["RandevuOlusturma"].Value));
            checkedListBox1.SetItemChecked(3, GetBool(row.Cells["RandevuOnaylamaVeReddetmeIslemleri"].Value));
            checkedListBox1.SetItemChecked(4, GetBool(row.Cells["KullaniciIslemleri"].Value));
            checkedListBox1.SetItemChecked(5, GetBool(row.Cells["IletisimBolumu"].Value));
            checkedListBox1.SetItemChecked(6, GetBool(row.Cells["Ayarlar"].Value));
        }


        private void button5_Click(object sender, EventArgs e)
        {
            button1.Enabled = true;
            button2.Enabled = false;
            button3.Enabled = false;
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();

            for (int i = 0; i < checkedListBox1.Items.Count; i++)
                checkedListBox1.SetItemChecked(i, false);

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

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            if (dt == null) return;

            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                dt.DefaultView.RowFilter = ""; // hepsini getir
            }
            else
            {
                dt.DefaultView.RowFilter =
                    $"KullaniciAdi LIKE '%{textBox4.Text.Replace("'", "''")}%'";
            }
        }
    }
}
