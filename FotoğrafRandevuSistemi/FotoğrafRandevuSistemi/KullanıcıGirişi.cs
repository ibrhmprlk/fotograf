using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace FotoğrafRandevuSistemi
{
    public partial class KullanıcıGirişi : Form
    {
        OleDbConnection con =
            new OleDbConnection(
                @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=FotografRandevuSistemi.accdb");

        public KullanıcıGirişi()
        {
            InitializeComponent();
        }

        // ================= FORM LOAD =================
        private void KullanıcıGirişi_Load(object sender, EventArgs e)
        {
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            this.BackColor = TemaYonetici.TemaGetir();
            comboBox1.Items.Clear();

            OleDbCommand cmd =
                new OleDbCommand("SELECT DISTINCT Rol FROM Kullanici", con);

            con.Open();
            OleDbDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                comboBox1.Items.Add(dr["Rol"].ToString());
            }

            dr.Close();
            con.Close();

            textBox2.PasswordChar = '*';
        }

        // ================= GİRİŞ =================
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Kullanıcı adı, şifre ve rol boş bırakılamaz!");
                return;
            }

            OleDbCommand cmd =
                new OleDbCommand("SELECT * FROM Kullanici WHERE KullaniciAdi=?", con);

            cmd.Parameters.AddWithValue("?", textBox1.Text);

            con.Open();
            OleDbDataReader dr = cmd.ExecuteReader();

            if (!dr.Read())
            {
                dr.Close();
                con.Close();
                MessageBox.Show("Kullanıcı adı yanlış!");
                return;
            }

            if (dr["Sifre"].ToString() != textBox2.Text)
            {
                dr.Close();
                con.Close();
                MessageBox.Show("Şifre yanlış!");
                return;
            }

            if (dr["Rol"].ToString() != comboBox1.Text)
            {
                dr.Close();
                con.Close();
                MessageBox.Show("Rol yanlış!");
                return;
            }

            // ================= YETKİLER =================


            Form1 frm = new Form1();

            frm.FotografciIslemleri =
                dr["FotografciIslemleri"] != DBNull.Value &&
                Convert.ToBoolean(dr["FotografciIslemleri"]);

            frm.MusteriIslemleri =
                dr["MusteriIslemleri"] != DBNull.Value &&
                Convert.ToBoolean(dr["MusteriIslemleri"]);

            frm.RandevuOlusturma =
                dr["RandevuOlusturma"] != DBNull.Value &&
                Convert.ToBoolean(dr["RandevuOlusturma"]);

            frm.RandevuOnaylama =
                dr["RandevuOnaylamaVeReddetmeIslemleri"] != DBNull.Value &&
                Convert.ToBoolean(dr["RandevuOnaylamaVeReddetmeIslemleri"]);

            frm.KullaniciIslemleri =
                dr["KullaniciIslemleri"] != DBNull.Value &&
                Convert.ToBoolean(dr["KullaniciIslemleri"]);

            frm.IletisimBolumu =
                dr["IletisimBolumu"] != DBNull.Value &&
                Convert.ToBoolean(dr["IletisimBolumu"]);

            frm.Ayarlar =
                dr["Ayarlar"] != DBNull.Value &&
                Convert.ToBoolean(dr["Ayarlar"]);



            dr.Close();
            con.Close();

            frm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
