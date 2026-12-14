using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using System.Windows.Forms;

namespace ProjeIsletmem.Sayfalar
{
   
    public partial class UCRaporlar : UserControl
    {
        public UCRaporlar()
        {
            InitializeComponent();

            LblIadeBaslik.Text = "İptal";
            DtpBaslangic.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DtpBitis.Value = DateTime.Today;
            BtnTarihUygula.Click += BtnTarihUygula_Click;
        }

        public void VerileriYenile()
        {
            if (DtpBaslangic.Value.Date > DtpBitis.Value.Date)
            {
                MessageBox.Show("Başlangıç tarihi bitiş tarihinden büyük olamaz.");
                return;
            }

            OzetVeTahsilatHesapla();
            UrunSatislariniListele();
            KasaHareketleriniListele();
        }

        private void BtnTarihUygula_Click(object sender, EventArgs e)
        {
            VerileriYenile();
        }

        private void OzetVeTahsilatHesapla()
        {
            DateTime baslangic = DtpBaslangic.Value.Date;
            DateTime bitis = DtpBitis.Value.Date.AddDays(1).AddSeconds(-1);
            //Bana lazım olan 5 sütunu istiyorum
            string sql = "SELECT AraToplam, IndirimTutari, ToplamTutar, OdemeTipi, Durum " +
                         "FROM Adisyonlar " +
                         "WHERE KapanisZamani BETWEEN @bas AND @bit";

            //Veritabanı.veriGetir metodu ile sorguyu çalıştır ve sınıfı acces e bağlar
            DataTable tablo = Veritabani.VeriGetir(
                sql,
                new OleDbParameter("@bas", baslangic),
                new OleDbParameter("@bit", bitis));
            //Burda decimal ve int tipinde değişkenler tanımladım
            decimal netSatis = 0;
            int kapananHesap = 0;
            decimal iptalTutari = 0;
            decimal indirimIkram = 0;
            decimal nakit = 0;
            decimal kart = 0;
            decimal cari = 0;
            //Burda DataRow ve Rows u kütüphane ile çağırdım ve foreach ile tablo.Rows u döndürdüm
            foreach (DataRow satir in tablo.Rows)
            {
                string durum = satir["Durum"].ToString();
                string odemeTipi = satir["OdemeTipi"].ToString();

                decimal araToplam = 0;
                if (satir["AraToplam"] != DBNull.Value)
                    araToplam = Convert.ToDecimal(satir["AraToplam"]);

                decimal indirim = 0;
                if (satir["IndirimTutari"] != DBNull.Value)
                    indirim = Convert.ToDecimal(satir["IndirimTutari"]);

                decimal toplam = 0;
                if (satir["ToplamTutar"] != DBNull.Value)
                    toplam = Convert.ToDecimal(satir["ToplamTutar"]);

                //İf ile durum ve ödeme tipine göre hesaplamalar yaptım
                if (durum == "İptal" || odemeTipi == "İptal")
                {
                    iptalTutari += araToplam;
                }
                else if (durum == "Kapalı")
                {
                    if (odemeTipi == "İkram")
                    {
                        indirimIkram += araToplam;
                    }
                    else
                    {
                        netSatis += toplam;
                        kapananHesap++;
                        indirimIkram += indirim;

                        if (odemeTipi == "Nakit") nakit += toplam;
                        else if (odemeTipi == "Kart") kart += toplam;
                        else if (odemeTipi == "Cari") cari += toplam;
                    }
                }
            }
            //Ortalama hesaplaması yaptım
            decimal ortalama = 0;
            if (kapananHesap > 0)
                ortalama = netSatis / kapananHesap;

            LblNetSatis.Text = "₺" + netSatis.ToString("N2");
            LblKapananHesap.Text = kapananHesap.ToString();
            LblIade.Text = "₺" + iptalTutari.ToString("N2");
            LblIndirimIkram.Text = "₺" + indirimIkram.ToString("N2");
            LblOrtalamaHesap.Text = "₺" + ortalama.ToString("N2");

            LblTahsilatNakitTutar.Text = "₺" + nakit.ToString("N2");
            LblTahsilatKartTutar.Text = "₺" + kart.ToString("N2");
            LblTahsilatCariTutar.Text = "₺" + cari.ToString("N2");
        }

        private void UrunSatislariniListele()
        {
            PnlUrunSatisListe.Controls.Clear();

            DateTime baslangic = DtpBaslangic.Value.Date;
            DateTime bitis = DtpBitis.Value.Date.AddDays(1).AddSeconds(-1);
            //Burda sql sorgusu ile ürün satışlarını listeledim ve toplam adet ve toplam tutarı hesapladım
            string sql = "SELECT u.UrunAdi, SUM(d.Adet) AS ToplamAdet, SUM(d.Adet * d.BirimFiyat) AS ToplamTutar " +
                         "FROM (AdisyonDetay d INNER JOIN Adisyonlar a ON d.AdisyonID = a.AdisyonID) " +
                         "INNER JOIN Urunler u ON d.UrunID = u.UrunID " +
                         "WHERE a.Durum = 'Kapalı' AND a.KapanisZamani BETWEEN @bas AND @bit " +
                         "GROUP BY u.UrunAdi " +
                         "ORDER BY SUM(d.Adet) DESC";
            //Veritabanı.veriGetir metodu ile sorguyu çalıştır ve sınıfı acces e bağlar
            DataTable tablo = Veritabani.VeriGetir(
                sql,
                new OleDbParameter("@bas", baslangic),
                new OleDbParameter("@bit", bitis));
            //Burda tablo.Rows.Count ile tablo boş ise "Kayıt bulunamadı." yazdırdım
            if (tablo.Rows.Count == 0)
            {
                Label lblBos = new Label();
                lblBos.AutoSize = true;
                lblBos.Font = new Font("Segoe UI", 8);
                lblBos.Location = new Point(15, 10);
                lblBos.Text = "Kayıt bulunamadı.";
                PnlUrunSatisListe.Controls.Add(lblBos);
                return;
            }
            //Burda DataRow ve Rows u kütüphane ile çağırdım ve foreach ile tablo.Rows u döndürdüm
            foreach (DataRow satir in tablo.Rows)
            {
                string urunAdi = satir["UrunAdi"].ToString();

                int adet = 0;
                if (satir["ToplamAdet"] != DBNull.Value)
                    adet = Convert.ToInt32(satir["ToplamAdet"]);

                decimal tutar = 0;
                if (satir["ToplamTutar"] != DBNull.Value)
                    tutar = Convert.ToDecimal(satir["ToplamTutar"]);

                //Burda panel ve label oluşturdum ve ürün adı, adet ve tutarı yazdırdım
                Panel pnl = new Panel();
                pnl.Dock = DockStyle.Top;
                pnl.Height = 48;

                Label lblAd = new Label();
                lblAd.AutoSize = true;
                lblAd.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblAd.Location = new Point(15, 6);
                lblAd.Text = urunAdi;

                Label lblDetay = new Label();
                lblDetay.AutoSize = true;
                lblDetay.Font = new Font("Segoe UI", 8);
                lblDetay.Location = new Point(15, 25);
                lblDetay.Text = adet + " adet - ₺" + tutar.ToString("N2");
                //Burda panel ve label ekledim ve PnlUrunSatisListe ye ekledim
                pnl.Controls.Add(lblAd);
                pnl.Controls.Add(lblDetay);
                PnlUrunSatisListe.Controls.Add(pnl);
                pnl.BringToFront();
            }
        }

        private void KasaHareketleriniListele()
        {
            PnlKasaListe.Controls.Clear();
            //Burda başlangıç ve bitiş tarihlerini aldım ve sql sorgusu ile kasa hareketlerini listeledim bunun butonlarını zatem araç kutusundan eklemiştim
            DateTime baslangic = DtpBaslangic.Value.Date;
            DateTime bitis = DtpBitis.Value.Date.AddDays(1).AddSeconds(-1);

            string sql = "SELECT a.OdemeTipi, a.ToplamTutar, a.KapanisZamani, m.MasaAdi " +
                         "FROM Adisyonlar a INNER JOIN Masalar m ON a.MasaID = m.MasaID " +
                         "WHERE a.Durum = 'Kapalı' AND a.OdemeTipi IN ('Nakit', 'Kart') " +
                         "AND a.KapanisZamani BETWEEN @bas AND @bit " +
                         "ORDER BY a.KapanisZamani DESC";
            //Veritabanı.veriGetir metodu ile sorguyu çalıştır ve sınıfı acces e bağlar
            DataTable tablo = Veritabani.VeriGetir(
                sql,
                new OleDbParameter("@bas", baslangic),
                new OleDbParameter("@bit", bitis));
            //Burda tablo.Rows.Count ile tablo boş ise Kayıt Bulunamadı yazdırdım
            if (tablo.Rows.Count == 0)
            {
                Label lblBos = new Label();
                lblBos.AutoSize = true;
                lblBos.Font = new Font("Segoe UI", 8);
                lblBos.Location = new Point(15, 10);
                lblBos.Text = "Kayıt bulunamadı.";
                PnlKasaListe.Controls.Add(lblBos);
                return;
            }
            //Burda DataRow ve Rows u kütüphane ile çağırdım ve foreach ile tablo.Rows u döndürdüm string odemeTipi, decimal tutar, string tarih ve string masaAdi değişkenlerini tanımladım ve panel ve label oluşturdum ve PnlKasaListe ye ekledim
            foreach (DataRow satir in tablo.Rows)
            {
                string odemeTipi = satir["OdemeTipi"].ToString();
                string masaAdi = satir["MasaAdi"].ToString();

                decimal tutar = 0;
                if (satir["ToplamTutar"] != DBNull.Value)
                    tutar = Convert.ToDecimal(satir["ToplamTutar"]);

                string tarih = "";
                if (satir["KapanisZamani"] != DBNull.Value)
                    tarih = Convert.ToDateTime(satir["KapanisZamani"]).ToString("dd.MM.yyyy HH:mm");

                Panel pnl = new Panel();
                pnl.Dock = DockStyle.Top;
                pnl.Height = 68;
                //Burda panel ve label oluşturdum ve ödeme tipi, tutar, tarih ve masa adını yazdırdım
                Label lblBaslik = new Label();
                lblBaslik.AutoSize = true;
                lblBaslik.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblBaslik.Location = new Point(15, 8);
                lblBaslik.Text = odemeTipi + " tahsilat";

                Label lblDetay = new Label();
                lblDetay.AutoSize = true;
                lblDetay.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                lblDetay.Location = new Point(15, 29);
                lblDetay.Text = "₺" + tutar.ToString("N2") + " - " + tarih;
                //Burda panel ve label ekledim ve PnlKasaListe ye ekledim burası zordu 
                Label lblMasa = new Label();
                lblMasa.AutoSize = true;
                lblMasa.Font = new Font("Segoe UI", 8);
                lblMasa.Location = new Point(15, 45);
                lblMasa.Text = masaAdi;
                
                pnl.Controls.Add(lblBaslik);
                pnl.Controls.Add(lblDetay);
                pnl.Controls.Add(lblMasa);
                PnlKasaListe.Controls.Add(pnl);
                pnl.BringToFront();
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
