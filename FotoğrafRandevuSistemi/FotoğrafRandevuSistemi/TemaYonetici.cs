using System;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace FotoğrafRandevuSistemi
{
    public static class TemaYonetici
    {
        static OleDbConnection con =
            new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=FotografRandevuSistemi.accdb");

        // Mevcut temayı DB'den getir
        public static Color TemaGetir()
        {
            con.Open();
            OleDbCommand cmd =
                new OleDbCommand("SELECT TOP 1 TemaRenk FROM Ayarlar", con);

            object sonuc = cmd.ExecuteScalar();
            con.Close();

            if (sonuc == null || sonuc == DBNull.Value)
                return SystemColors.Control;

            return Color.FromArgb(Convert.ToInt32(sonuc));
        }

        // Açık olan TÜM formlara temayı uygula
        public static void TumFormlaraUygula(Color renk)
        {
            foreach (Form frm in Application.OpenForms)
            {
                frm.BackColor = renk;
            }
        }
    }
}
