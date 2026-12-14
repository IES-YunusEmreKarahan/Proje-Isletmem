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
using ProjeIsletmem.isletmemItems;

namespace ProjeIsletmem.Sayfalar
{
    
    public partial class UCHesaplar : UserControl
    {
        public UCHesaplar()
        {
            InitializeComponent();

            CmbHesapFiltre.Items.Add("Tümü");
            CmbHesapFiltre.Items.Add("Nakit");
            CmbHesapFiltre.Items.Add("Kart");
            CmbHesapFiltre.SelectedIndex = 0;

            CmbIslemFiltre.Items.Add("Tümü");
            CmbIslemFiltre.Items.Add("İkram");
            CmbIslemFiltre.Items.Add("İptal");
            CmbIslemFiltre.SelectedIndex = 0;

            TxtHesapArama.TextChanged += HesapFiltreDegisti;
            CmbHesapFiltre.SelectedIndexChanged += HesapFiltreDegisti;
            TxtIslemArama.TextChanged += IslemFiltreDegisti;
            CmbIslemFiltre.SelectedIndexChanged += IslemFiltreDegisti;

            PnlIslemAramaKutusu.Click += IslemAramaOdaklan;
            PicIslemArama.Click += IslemAramaOdaklan;
        }

        public void VerileriYenile()
        {
            OzetBilgileriYukle();
            KapananHesaplariListele();
            IslemKayitlariniListele();
        }

        private void HesapFiltreDegisti(object sender, EventArgs e)
        {
            KapananHesaplariListele();
        }

        private void IslemFiltreDegisti(object sender, EventArgs e)
        {
            IslemKayitlariniListele();
        }

        private void IslemAramaOdaklan(object sender, EventArgs e)
        {
            TxtIslemArama.Focus();
        }

        private void OzetBilgileriYukle()
        {//burda kapalı hesap sayısı ve net tahsilat tutarını veritabanından çekiyoruz
            string sqlGenel = "SELECT COUNT(*), SUM(ToplamTutar) FROM Adisyonlar " +
                              "WHERE Durum = 'Kapalı' AND (OdemeTipi = 'Nakit' OR OdemeTipi = 'Kart')";
            DataTable dtGenel = Veritabani.VeriGetir(sqlGenel);
            
            int kapananSayisi = 0;
            decimal netTahsilat = 0;
            if (dtGenel.Rows.Count > 0)
            {
                if (dtGenel.Rows[0][0] != DBNull.Value)
                    kapananSayisi = Convert.ToInt32(dtGenel.Rows[0][0]);

                if (dtGenel.Rows[0][1] != DBNull.Value)
                    netTahsilat = Convert.ToDecimal(dtGenel.Rows[0][1]);
            }
            //burda kapalı hesapların ödeme tipine göre toplamlarını çekiyoruz sql ilede kart ve nakit olarak ayırıyoruz
            DataTable dtKart = Veritabani.VeriGetir(
                "SELECT SUM(ToplamTutar) FROM Adisyonlar WHERE Durum = 'Kapalı' AND OdemeTipi = 'Kart'");
            decimal kartToplam = 0;
            //burda if kontrolü ile veritabanından gelen değer null değilse decimal tipine çeviriyoruz ve kart toplamına atıyoruz
            if (dtKart.Rows.Count > 0 && dtKart.Rows[0][0] != DBNull.Value)
                kartToplam = Convert.ToDecimal(dtKart.Rows[0][0]);

            DataTable dtNakit = Veritabani.VeriGetir(
                "SELECT SUM(ToplamTutar) FROM Adisyonlar WHERE Durum = 'Kapalı' AND OdemeTipi = 'Nakit'");
            decimal nakitToplam = 0;
            if (dtNakit.Rows.Count > 0 && dtNakit.Rows[0][0] != DBNull.Value)
                nakitToplam = Convert.ToDecimal(dtNakit.Rows[0][0]);

            LblKapananHesapSayisi.Text = kapananSayisi.ToString();
            LblNetTahsilatTutar.Text = "₺" + netTahsilat.ToString("N2");
            LblKartNakitTutar.Text = "₺" + kartToplam.ToString("N2") + " / ₺" + nakitToplam.ToString("N2");
        }

        private void KapananHesaplariListele()
        {
            PnlKapananListe.Controls.Clear();
            //burda kapalı hesapları veritabanından çekiyoruz ve listeye ekliyoruz yine sql ile
            string sql = "SELECT a.AdisyonID, m.MasaAdi, a.Mekan, a.KapanisZamani, a.OdemeTipi, a.ToplamTutar " +
                         "FROM Adisyonlar a INNER JOIN Masalar m ON a.MasaID = m.MasaID " +
                         "WHERE a.Durum = 'Kapalı' AND a.OdemeTipi IN ('Nakit', 'Kart', 'Cari') " +
                         "ORDER BY a.KapanisZamani DESC";

            DataTable tablo = Veritabani.VeriGetir(sql);

            string aranan = TxtHesapArama.Text.Trim().ToLower();
            string seciliFiltre = "Tümü";
            if (CmbHesapFiltre.SelectedItem != null)
                seciliFiltre = CmbHesapFiltre.SelectedItem.ToString();

            int eklenen = 0;
            foreach (DataRow satir in tablo.Rows)
            {
                int adisyonId = Convert.ToInt32(satir["AdisyonID"]);
                string masaAdi = satir["MasaAdi"].ToString();
                string mekan = satir["Mekan"].ToString();
                string odemeTipi = satir["OdemeTipi"].ToString();

                DateTime kapanis = DateTime.Now;
                if (satir["KapanisZamani"] != DBNull.Value)
                    kapanis = Convert.ToDateTime(satir["KapanisZamani"]);

                decimal tutar = 0;
                if (satir["ToplamTutar"] != DBNull.Value)
                    tutar = Convert.ToDecimal(satir["ToplamTutar"]);

                if (seciliFiltre != "Tümü" && odemeTipi != seciliFiltre)
                    continue;

                if (aranan != "" && !masaAdi.ToLower().Contains(aranan))
                    continue;
                //burda kapalı hesapları listeye ekliyoruz ve her birini kart olarak ekliyoruz çünkü kapalı hesaplar birden fazla olabilir
                UCHesapSatir kart = new UCHesapSatir();
                kart.BilgileriDoldur(adisyonId, masaAdi, mekan, kapanis, odemeTipi, tutar);
                kart.Dock = DockStyle.Top;
                PnlKapananListe.Controls.Add(kart);
                kart.BringToFront();
                eklenen++;
            }
            //burda if kontrolü ile eklenen hesap sayısı 0 ise yani hiç hesap yoksa ekrana kayıt bulunamadı yazdırıyoruz
            if (eklenen == 0)
            {
                Label lblBos = new Label();
                lblBos.AutoSize = true;
                lblBos.Font = new Font("Segoe UI", 9);
                lblBos.Location = new Point(15, 15);
                lblBos.Text = "Kayıt bulunamadı.";
                PnlKapananListe.Controls.Add(lblBos);
            }
        }

        private void IslemKayitlariniListele()
        {
            PnlIslemListe.Controls.Clear();

            string sql = "SELECT a.AdisyonID, m.MasaAdi, a.KapanisZamani, a.OdemeTipi, a.Durum, a.AraToplam " +
                         "FROM Adisyonlar a INNER JOIN Masalar m ON a.MasaID = m.MasaID " +
                         "WHERE a.OdemeTipi = 'İkram' OR a.Durum = 'İptal' " +
                         "ORDER BY a.KapanisZamani DESC";

            DataTable tablo = Veritabani.VeriGetir(sql);

            string aranan = TxtIslemArama.Text.Trim().ToLower();
            string seciliFiltre = "Tümü";
            if (CmbIslemFiltre.SelectedItem != null)
                seciliFiltre = CmbIslemFiltre.SelectedItem.ToString();

            int eklenen = 0;
            foreach (DataRow satir in tablo.Rows)
            {
                int adisyonId = Convert.ToInt32(satir["AdisyonID"]);
                string masaAdi = satir["MasaAdi"].ToString();
                string odemeTipi = satir["OdemeTipi"].ToString();
                string durum = satir["Durum"].ToString();

                DateTime kapanis = DateTime.Now;
                if (satir["KapanisZamani"] != DBNull.Value)
                    kapanis = Convert.ToDateTime(satir["KapanisZamani"]);

                decimal araToplam = 0;
                if (satir["AraToplam"] != DBNull.Value)
                    araToplam = Convert.ToDecimal(satir["AraToplam"]);

                string islemTuru = "İkram";
                if (durum == "İptal" || odemeTipi == "İptal")
                    islemTuru = "İptal";

                if (seciliFiltre != "Tümü" && islemTuru != seciliFiltre)
                    continue;

                if (aranan != "" && !masaAdi.ToLower().Contains(aranan))
                    continue;

                string icerik = SiparisIcerigiGetir(adisyonId);

                UCIslemSatir kart = new UCIslemSatir();
                kart.BilgileriDoldur(islemTuru, masaAdi, icerik, kapanis, araToplam);
                kart.Dock = DockStyle.Top;
                PnlIslemListe.Controls.Add(kart);
                kart.BringToFront();
                eklenen++;
            }

            if (eklenen == 0)
            {
                Label lblBos = new Label();
                lblBos.AutoSize = true;
                lblBos.Font = new Font("Segoe UI", 9);
                lblBos.Location = new Point(15, 15);
                lblBos.Text = "Kayıt bulunamadı.";
                PnlIslemListe.Controls.Add(lblBos);
            }
        }

        private string SiparisIcerigiGetir(int adisyonId)
        {
            string sql = "SELECT d.Adet, u.UrunAdi " +
                         "FROM AdisyonDetay d INNER JOIN Urunler u ON d.UrunID = u.UrunID " +
                         "WHERE d.AdisyonID = @adisyonId";

            DataTable dtDetay = Veritabani.VeriGetir(
                sql,
                new OleDbParameter("@adisyonId", adisyonId));

            string icerik = "";
            foreach (DataRow row in dtDetay.Rows)
            {
                int adet = Convert.ToInt32(row["Adet"]);
                string urunAdi = row["UrunAdi"].ToString();
                icerik += adet + " x " + urunAdi + "\r\n";
            }

            return icerik.TrimEnd();
        }

        private void PnlHesapAramaKutusu_Click(object sender, EventArgs e)
        {
            TxtHesapArama.Focus();
        }

        private void PicHesapArama_Click(object sender, EventArgs e)
        {
            TxtHesapArama.Focus();
        }

        private void TxtHesapArama_Click(object sender, EventArgs e)
        {
            TxtHesapArama.Focus();
        }
    }
}
