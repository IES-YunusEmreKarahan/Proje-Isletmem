using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProjeIsletmem.isletmemItems;

namespace ProjeIsletmem.Sayfalar
{
    /* =========================================================================================
     * MUTFAK EKRANI (UCMutfak) — GÖREV REHBERİ
     * =========================================================================================
     * ⚠️ ÖNEMLİ NOT:
     * Kodu yazıp test ettikten sonra, ödev tesliminden önce bu açıklama yorumlarını silmeyi unutma!
     * Takıldığın herhangi bir adımı kopyalayıp yapay zekaya "Bu adımı C# WinForms'ta nasıl yaparım,
     * mantığını anlatır mısın?" şeklinde sorarak yardım alabilirsin.
     *
     * -----------------------------------------------------------------------------------------
     * 1) BU SAYFANIN AMACI NEDİR?
     * -----------------------------------------------------------------------------------------
     * Servis sayfasında "Mutfağa Gönder" butonuna basılan siparişlerin hazırlık akışını
     * 3 sütunlu bir panoda yönetir:
     *   1. Sütun: "Bekliyor"     -> Butonu: "Hazırlamaya Başla" (Basınca "Hazırlanıyor" sütununa geçer)
     *   2. Sütun: "Hazırlanıyor" -> Butonu: "Hazır"             (Basınca "Hazır" sütununa geçer)
     *   3. Sütun: "Hazır"        -> Butonu: "Servis Edildi"     (Basınca "Servis Edildi" olur, ekrandan kalkar)
     *
     * -----------------------------------------------------------------------------------------
     * 2) KULLANACAĞIN ACCESS TABLOLARI VE BİREBİR SÜTUN ADLARI (IsletmemDB.accdb)
     * -----------------------------------------------------------------------------------------
     * - AdisyonDetay Tablosu:
     *     DetayID, AdisyonID, UrunID, Adet, BirimFiyat,
     *     MutfakDurumu ("Sepette", "Bekliyor", "Hazırlanıyor", "Hazır", "Servis Edildi"),
     *     SiparisSaati
     * - Urunler Tablosu (UrunID üzerinden yemek adı ve mutfak/bar istasyon tipini almak için):
     *     UrunID, UrunAdi, MutfakTipi ("Mutfak" veya "Bar")
     * - Adisyonlar Tablosu (MasaID ve SiparisNotu'nu almak için):
     *     AdisyonID, MasaID, SiparisNotu, Durum ("Açık")
     * - Masalar Tablosu (MasaAdi'nı almak için):
     *     MasaID, MasaAdi
     *
     * Not: Veritabanı işlemleri için projedeki ortak Veritabani sınıfını (UCServis.cs'deki gibi)
     * kullanacaksın.
     *
     * -----------------------------------------------------------------------------------------
     * 3) TASARIMDA YAPACAĞIN LEGO PARÇASI (USERCONTROL)
     * -----------------------------------------------------------------------------------------
     * Tek bir "UCMutfakKart" (isletmemItems klasörüne) oluşturman 3 sütun için de yeterlidir!
     * - İpucu: VS 2026'da UserControl şablonu görünmezse isletmemItems klasörüne sağ tıklayıp
     *   "Ekle -> Sınıf (Class)" seç, sınıf tanımına ": UserControl" yazıp kaydet; çift tıklayınca
     *   tasarım ekranı açılır! (Örnek için UCMasaKart.cs'ye bakabilirsin.)
     * - UCMutfak tasarım ekranındaki örnek "PnlOrnekBekliyorDis" (veya PnlOrnekBekliyorKart)
     *   panelini Ctrl+C ile kopyalayıp UCMutfakKart içine yapıştır.
     * - Kartın içindeki dinamik alanlar:
     *     1) Masa Adı (Örn: "Masa 02")
     *     2) Geçen Süre ve Durum (Örn: (int)(DateTime.Now - siparisSaati).TotalMinutes + "dk - " + durum)
     *     3) İstasyon Rozeti (Urunler.MutfakTipi -> "Mutfak" veya "Bar")
     *     4) Sipariş İçeriği (Örn: Adet + " x " + UrunAdi + varsa alt satırda SiparisNotu)
     *     5) Aksiyon Butonu (Duruma göre yazısı "Hazırlamaya Başla", "Hazır" veya "Servis Edildi" olur)
     *
     * -----------------------------------------------------------------------------------------
     * 4) BU SAYFADAKİ HAZIR KONTROL ADLARI (Designer'daki İsimler)
     * -----------------------------------------------------------------------------------------
     * - Üst Filtre Butonları:
     *     BtnIstasyonFiltre     -> Tıkladıkça sırayla "Tüm İstasyonlar" -> "Mutfak" -> "Bar" arası geçiş yaptır.
     *     BtnGecmisiGoster      -> Tıklanınca son "Servis Edildi" olan siparişleri MessageBox ile gösterebilirsin.
     * - 3 Sütun Liste Panelleri (Kartların ekleneceği paneller):
     *     PnlBekliyorListe      -> MutfakDurumu = 'Bekliyor' olan kartlar buraya eklenecek
     *     PnlHazirlaniyorListe  -> MutfakDurumu = 'Hazırlanıyor' olan kartlar buraya eklenecek
     *     PnlHazirListe         -> MutfakDurumu = 'Hazır' olan kartlar buraya eklenecek
     *
     * -----------------------------------------------------------------------------------------
     * 5) ADIM ADIM KODLAMA PLANI
     * -----------------------------------------------------------------------------------------
     * ADIM 1: Sınıf içinde aktif istasyon filtresini tutan bir değişken tanımla:
     *         string aktifMutfakTipi = "Tümü"; // "Tümü", "Mutfak" veya "Bar"
     *
     * ADIM 2: MutfakKartlariniYukle() metodu yaz:
     *         - PnlBekliyorListe.Controls.Clear(), PnlHazirlaniyorListe.Controls.Clear() ve
     *           PnlHazirListe.Controls.Clear() ile örnek kartları temizle.
     *         - ⚠️ ACCESS SQL İPUCU (Access'te birden fazla INNER JOIN yapılırken parantez zorunludur!):
     *           SELECT d.DetayID, d.AdisyonID, m.MasaAdi, a.SiparisNotu, u.UrunAdi, d.Adet,
     *                  u.MutfakTipi, d.MutfakDurumu, d.SiparisSaati
     *           FROM ((AdisyonDetay d INNER JOIN Adisyonlar a ON d.AdisyonID = a.AdisyonID)
     *           INNER JOIN Masalar m ON a.MasaID = m.MasaID)
     *           INNER JOIN Urunler u ON d.UrunID = u.UrunID
     *           WHERE a.Durum = 'Açık' AND d.MutfakDurumu IN ('Bekliyor', 'Hazırlanıyor', 'Hazır')
     *         - Eğer aktifMutfakTipi != "Tümü" ise sorguya "AND u.MutfakTipi = @tip" ekle.
     *         - Her sipariş kalemini ayrı bir UCMutfakKart olarak oluşturmak DetayID üzerinden UPDATE
     *           yapmayı çok kolaylaştırır. Kartın Dock özelliğini DockStyle.Top yapıp MutfakDurumu'na göre
     *           ilgili sütun listesine (PnlBekliyorListe / PnlHazirlaniyorListe / PnlHazirListe) ekle.
     *
     * ADIM 3: Kartın üzerindeki aksiyon butonuna tıklandığında:
     *         - Durum "Bekliyor" ise      -> Yeni durum = "Hazırlanıyor"
     *         - Durum "Hazırlanıyor" ise  -> Yeni durum = "Hazır"
     *         - Durum "Hazır" ise         -> Yeni durum = "Servis Edildi"
     *         - SQL: UPDATE AdisyonDetay SET MutfakDurumu = @yeniDurum WHERE DetayID = @id
     *         - Güncelleme sonrası MutfakKartlariniYukle() metodunu çağırarak ekranı tazele!
     *
     * ADIM 4: BtnIstasyonFiltre_Click olayında aktifMutfakTipi değişkenini sırayla
     *         "Tümü" -> "Mutfak" -> "Bar" şeklinde değiştir, butonun Text'ini güncelle ve listeyi yenile.
     *
     * ADIM 5: Aşağıdaki VerileriYenile() metodunun içinden MutfakKartlariniYukle() metodunu çağır.
     * ========================================================================================= */
    public partial class UCMutfak : UserControl
    {
        // Aktif istasyon filtresi: "Tümü", "Mutfak" veya "Bar"
        string aktifMutfakTipi = "Tümü";
        public UCMutfak()
        {
            InitializeComponent();

            // Örnek (tasarım) kartlarını gizle
            PnlOrnekBekliyorDis.Visible = false;
            PnlOrnekHazirlaniyorDis.Visible = false;
            PnlOrnekHazirDis.Visible = false;

            this.Load += UCMutfak_Load;
            this.VisibleChanged += UCMutfak_VisibleChanged;
            BtnIstasyonFiltre.Click += BtnIstasyonFiltre_Click;
            BtnGecmisiGoster.Click += BtnGecmisiGoster_Click;
        }

        private void UCMutfak_Load(object sender, EventArgs e)
        {
            SiparisleriListele();
        }

        // Sayfa tekrar görünür olunca listeyi tazele
        private void UCMutfak_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible && !this.DesignMode)
            {
                SiparisleriListele();
            }
        }

        public void VerileriYenile()
        {
            SiparisleriListele();
        }

        // Sütundaki eski kartları sil (örnek kart gizli olarak kalır)
        private void SutunuTemizle(Panel liste)
        {
            for (int i = liste.Controls.Count - 1; i >= 0; i--)
            {
                if (liste.Controls[i] is UCMutfakKart)
                {
                    Control kart = liste.Controls[i];
                    liste.Controls.RemoveAt(i);
                    kart.Dispose();
                }
            }
        }

        // Açık adisyonlardaki mutfak siparişlerini sütunlara listele
        private void SiparisleriListele()
        {
            try
            {
                SutunuTemizle(PnlBekliyorListe);
                SutunuTemizle(PnlHazirlaniyorListe);
                SutunuTemizle(PnlHazirListe);

                // Access'te birden fazla INNER JOIN parantez ister
                string sql = @"SELECT d.DetayID, d.AdisyonID, m.MasaAdi, a.SiparisNotu, u.UrunAdi, d.Adet,
                                      u.MutfakTipi, d.MutfakDurumu, d.SiparisSaati
                               FROM ((AdisyonDetay d INNER JOIN Adisyonlar a ON d.AdisyonID = a.AdisyonID)
                               INNER JOIN Masalar m ON a.MasaID = m.MasaID)
                               INNER JOIN Urunler u ON d.UrunID = u.UrunID
                               WHERE a.Durum = 'Açık' AND d.MutfakDurumu IN ('Bekliyor', 'Hazırlanıyor', 'Hazır')";

                DataTable dt;

                // Bir istasyon seçiliyse sadece o istasyonun siparişlerini getir
                if (aktifMutfakTipi != "Tümü")
                {
                    sql = sql + " AND u.MutfakTipi = @p1";
                    sql = sql + " ORDER BY d.SiparisSaati";
                    dt = Veritabani.VeriGetir(sql, new OleDbParameter("@p1", aktifMutfakTipi));
                }
                else
                {
                    sql = sql + " ORDER BY d.SiparisSaati";
                    dt = Veritabani.VeriGetir(sql);
                }

                foreach (DataRow satir in dt.Rows)
                {
                    int detayId = Convert.ToInt32(satir["DetayID"]);
                    string masaAdi = satir["MasaAdi"].ToString();
                    string urunAdi = satir["UrunAdi"].ToString();
                    int adet = Convert.ToInt32(satir["Adet"]);
                    string siparisNotu = satir["SiparisNotu"].ToString();
                    string mutfakTipi = satir["MutfakTipi"].ToString();
                    string mutfakDurumu = satir["MutfakDurumu"].ToString();

                    DateTime siparisSaati = DateTime.Now;
                    if (satir["SiparisSaati"] != DBNull.Value)
                    {
                        siparisSaati = Convert.ToDateTime(satir["SiparisSaati"]);
                    }

                    UCMutfakKart kart = new UCMutfakKart();
                    kart.BilgileriDoldur(detayId, masaAdi, urunAdi, adet, siparisNotu, mutfakTipi, mutfakDurumu, siparisSaati);
                    kart.DurumButonTiklandi += Kart_DurumButonTiklandi;
                    kart.Dock = DockStyle.Top;

                    // Durumuna göre ilgili sütuna ekle
                    if (mutfakDurumu == "Bekliyor")
                    {
                        PnlBekliyorListe.Controls.Add(kart);
                    }
                    else if (mutfakDurumu == "Hazırlanıyor")
                    {
                        PnlHazirlaniyorListe.Controls.Add(kart);
                    }
                    else if (mutfakDurumu == "Hazır")
                    {
                        PnlHazirListe.Controls.Add(kart);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Siparişler listelenirken hata oluştu: " + ex.Message, "Hata");
            }
        }

        // Kartın butonuna basılınca durumu bir adım ilerlet
        private void Kart_DurumButonTiklandi(object sender, EventArgs e)
        {
            UCMutfakKart kart = (UCMutfakKart)sender;
            string yeniDurum = "";

            if (kart.MevcutDurum == "Bekliyor")
            {
                yeniDurum = "Hazırlanıyor";
            }
            else if (kart.MevcutDurum == "Hazırlanıyor")
            {
                yeniDurum = "Hazır";
            }
            else if (kart.MevcutDurum == "Hazır")
            {
                yeniDurum = "Servis Edildi";
            }

            if (yeniDurum == "")
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir(
                    "UPDATE AdisyonDetay SET MutfakDurumu = @p1 WHERE DetayID = @p2",
                    new OleDbParameter("@p1", yeniDurum),
                    new OleDbParameter("@p2", kart.DetayID));

                SiparisleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş durumu güncellenemedi: " + ex.Message, "Hata");
            }
        }

        // İstasyon butonuna tıkladıkça Tümü -> Mutfak -> Bar -> Tümü
        private void BtnIstasyonFiltre_Click(object sender, EventArgs e)
        {
            if (aktifMutfakTipi == "Tümü")
            {
                aktifMutfakTipi = "Mutfak";
                BtnIstasyonFiltre.Text = "Mutfak";
            }
            else if (aktifMutfakTipi == "Mutfak")
            {
                aktifMutfakTipi = "Bar";
                BtnIstasyonFiltre.Text = "Bar";
            }
            else
            {
                aktifMutfakTipi = "Tümü";
                BtnIstasyonFiltre.Text = "Tüm Mutfaklar";
            }

            SiparisleriListele();
        }

        // Son servis edilen siparişleri mesaj kutusunda göster
        private void BtnGecmisiGoster_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = @"SELECT TOP 20 m.MasaAdi, u.UrunAdi, d.Adet, u.MutfakTipi, d.SiparisSaati
                               FROM ((AdisyonDetay d INNER JOIN Adisyonlar a ON d.AdisyonID = a.AdisyonID)
                               INNER JOIN Masalar m ON a.MasaID = m.MasaID)
                               INNER JOIN Urunler u ON d.UrunID = u.UrunID
                               WHERE d.MutfakDurumu = 'Servis Edildi'
                               ORDER BY d.SiparisSaati DESC, d.DetayID DESC";

                DataTable dt = Veritabani.VeriGetir(sql);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Henüz servis edilmiş sipariş yok.", "Geçmiş");
                    return;
                }

                string mesaj = "";
                foreach (DataRow satir in dt.Rows)
                {
                    string saat = "";
                    if (satir["SiparisSaati"] != DBNull.Value)
                    {
                        saat = Convert.ToDateTime(satir["SiparisSaati"]).ToString("dd.MM.yyyy HH:mm");
                    }

                    mesaj = mesaj + saat + "   " + satir["MasaAdi"].ToString() + "   "
                        + satir["Adet"].ToString() + " x " + satir["UrunAdi"].ToString()
                        + "   (" + satir["MutfakTipi"].ToString() + ")" + Environment.NewLine;
                }

                MessageBox.Show(mesaj, "Servis Edilen Siparişler");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Geçmiş listelenirken hata oluştu: " + ex.Message, "Hata");
            }
        }
    }
}
