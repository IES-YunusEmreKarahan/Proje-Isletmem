using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace ProjeIsletmem
{
    public static class Veritabani
    {
        // IsletmemDB.accdb bağlantısı
        private static string BaglantiCumlesi
        {
            get
            {
                string yol = Path.Combine(Application.StartupPath, "IsletmemDB.accdb");
                return $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={yol};Persist Security Info=False;";
            }
        }

        // Parametrelerde DateTime varsa Access'in hata vermemesi için tipini düzeltme
        private static void ParametreleriHazirla(OleDbCommand komut, OleDbParameter[] parametreler)
        {
            if (parametreler == null) return;

            foreach (OleDbParameter p in parametreler)
            {
                if (p.Value == null)
                {
                    p.Value = DBNull.Value;
                }
                else if (p.Value is DateTime dt)
                {
                    // Tarih/Saat alanından gelen milisaniyeyi saniyeye yuvarlama
                    p.OleDbType = OleDbType.Date;
                    p.Value = new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, dt.Second);
                }
                komut.Parameters.Add(p);
            }
        }

        // Verileri DataTable olarak getirme
        public static DataTable VeriGetir(string sql, params OleDbParameter[] parametreler)
        {
            DataTable tablo = new DataTable();
            using (OleDbConnection baglanti = new OleDbConnection(BaglantiCumlesi))
            using (OleDbCommand komut = new OleDbCommand(sql, baglanti))
            {
                ParametreleriHazirla(komut, parametreler);
                using (OleDbDataAdapter adaptor = new OleDbDataAdapter(komut))
                {
                    adaptor.Fill(tablo);
                }
            }
            return tablo;
        }

        // SQL komutları çağırma
        public static int KomutCalistir(string sql, params OleDbParameter[] parametreler)
        {
            using (OleDbConnection baglanti = new OleDbConnection(BaglantiCumlesi))
            using (OleDbCommand komut = new OleDbCommand(sql, baglanti))
            {
                ParametreleriHazirla(komut, parametreler);
                baglanti.Open();
                return komut.ExecuteNonQuery();
            }
        }

        // 3) Yeni kayıt ekleyip oluşan ID değerini döndürme (Yeni Adisyon açarken lazım)
        public static int EkleVeIdGetir(string insertSql, params OleDbParameter[] parametreler)
        {
            using (OleDbConnection baglanti = new OleDbConnection(BaglantiCumlesi))
            {
                baglanti.Open();
                using (OleDbCommand komut = new OleDbCommand(insertSql, baglanti))
                {
                    ParametreleriHazirla(komut, parametreler);
                    komut.ExecuteNonQuery();
                }
                using (OleDbCommand idKomut = new OleDbCommand("SELECT @@IDENTITY", baglanti))
                {
                    return Convert.ToInt32(idKomut.ExecuteScalar());
                }
            }
        }
    }
}