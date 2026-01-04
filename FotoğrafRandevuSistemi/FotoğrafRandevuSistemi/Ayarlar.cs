using System;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace FotoğrafRandevuSistemi
{
    public partial class Ayarlar : Form
    {
        OleDbConnection con =
            new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=FotografRandevuSistemi.accdb");

        public Ayarlar()
        {
            InitializeComponent();
        }

        // FORM LOAD → KAYITLI TEMAYI UYGULA
        private void Ayarlar_Load(object sender, EventArgs e)
        {
            TemaUygula();
        }

        // BUTON → RENK SEÇ + KAYDET
        private void button1_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();

            if (cd.ShowDialog() == DialogResult.OK)
            {
                int renk = cd.Color.ToArgb();

                // DB'ye kaydet
                TemaKaydet(renk);

                // Ayarlar formuna uygula
                this.BackColor = cd.Color;

                // 🔥 AÇIK OLAN TÜM FORMLARA ANINDA UYGULA
                TemaYonetici.TumFormlaraUygula(cd.Color);
            }
        }


        // ================= TEMA KAYDET =================
        void TemaKaydet(int renk)
        {
            con.Open();

            OleDbCommand kontrol =
                new OleDbCommand("SELECT COUNT(*) FROM Ayarlar", con);

            int kayitVarMi = (int)kontrol.ExecuteScalar();

            OleDbCommand cmd;

            if (kayitVarMi == 0)
            {
                cmd = new OleDbCommand(
                    "INSERT INTO Ayarlar (TemaRenk) VALUES (?)", con);
                cmd.Parameters.AddWithValue("?", renk);
            }
            else
            {
                cmd = new OleDbCommand(
                    "UPDATE Ayarlar SET TemaRenk=?", con);
                cmd.Parameters.AddWithValue("?", renk);
            }

            cmd.ExecuteNonQuery();
            con.Close();
        }

        // ================= TEMA OKU =================
        void TemaUygula()
        {
            con.Open();

            OleDbCommand cmd =
                new OleDbCommand("SELECT TOP 1 TemaRenk FROM Ayarlar", con);

            object sonuc = cmd.ExecuteScalar();
            con.Close();

            if (sonuc != null && sonuc != DBNull.Value)
            {
                this.BackColor = Color.FromArgb(Convert.ToInt32(sonuc));
            }
        }
    }
}
