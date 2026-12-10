using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjeIsletmem.Sayfalar
{
    /* =========================================================================================
     * HESAPLAR VE İŞLEMLER SAYFASI (UCHesaplar) — GÖREV REHBERİ
     * =========================================================================================
     * ⚠️ ÖNEMLİ NOT:
     * Kodu yazıp test ettikten sonra, ödev tesliminden önce bu açıklama yorumlarını silmeyi unutma!
     * Takıldığın herhangi bir adımı kopyalayıp yapay zekaya "Bu adımı C# WinForms'ta nasıl yaparım,
     * mantığını anlatır mısın?" şeklinde sorarak yardım alabilirsin.
     *
     * -----------------------------------------------------------------------------------------
     * 1) BU SAYFANIN AMACI NEDİR?
     * -----------------------------------------------------------------------------------------
     * Servis sayfasında kapatılan veya ikram/iptal edilen hesapların geçmişini gösterir.
     * Sayfa 3 ana bölümden oluşur:
     *   A) Üstteki koyu yeşil özet barı (Kapanan Hesap Sayısı, Net Tahsilat, Net Kart / Nakit).
     *   B) Ortadaki "Kapanan Hesaplar" listesi (Ödemesi Nakit veya Kart ile alınıp kapananlar).
     *   C) Alttaki "İşlem Kayıtları" listesi (İkram edilen veya İptal edilen adisyonlar).
     *
     * -----------------------------------------------------------------------------------------
     * 2) KULLANACAĞIN ACCESS TABLOLARI VE SÜTUNLARI
     * -----------------------------------------------------------------------------------------
     * - Adisyonlar Tablosu:
     *     AdisyonID, MasaID, MasaAdi, Bolge, AcilisZamani, KapanisZamani,
     *     AraToplam, IndirimTutari, ToplamTutar, OdemeTipi ("Nakit", "Kart", "İkram", "İptal"),
     *     Durum ("Açık", "Kapalı", "İptal")
     * - AdisyonDetay Tablosu (Satıra tıklayınca o masada ne yenildiğini göstermek için):
     *     DetayID, AdisyonID, UrunAdi, Adet, BirimFiyat
     *
     * Not: Veritabanı sorguları için projedeki ortak Veritabani sınıfını (UCServis.cs'deki gibi)
     * kullanacaksın. Yeni bağlantı adresi yazmana gerek yok.
     *
     * -----------------------------------------------------------------------------------------
     * 3) TASARIMDA YAPACAĞIN LEGO PARÇALARI (USERCONTROL)
     * -----------------------------------------------------------------------------------------
     * İpucu: Visual Studio 2026'da "Kullanıcı Denetimi" şablonu görünmezse isletmemItems klasörüne
     * sağ tıklayıp "Ekle -> Sınıf (Class)" seç, sınıfın yanına ": UserControl" yazıp kaydet;
     * çift tıkladığında tasarım ekranı (Designer) açılır! (Örnek için UCMasaKart.cs'ye bakabilirsin.)
     *
     * A) UCHesapSatir (isletmemItems klasörüne oluştur):
     *    - UCHesaplar tasarım ekranındaki örnek "PnlOrnekHesapSatir" panelini Ctrl+C ile kopyala,
     *      UCHesapSatir içine Ctrl+V ile yapıştır ve Dock = Top (veya Fill) yap.
     *    - İçindeki dinamik etiketler: Masa Adı, "#0001 · İç Salon" (AdisyonID ve Bolge),
     *      Saat ve Tarih (KapanisZamani), Ödeme Tipi ("Nakit" / "Kart"), Tutar (ToplamTutar).
     *    - Sağdaki ok ikonuna (PicOrnekHesapDetayOk) tıklanınca AdisyonDetay tablosundan o
     *      AdisyonID'ye ait yemekleri çekip MessageBox.Show(...) ile fiş detayı olarak göster!
     *
     * B) UCIslemSatir (isletmemItems klasörüne oluştur):
     *    - UCHesaplar tasarım ekranındaki örnek "PnlOrnekIslemSatir" panelini Ctrl+C ile kopyala,
     *      UCIslemSatir içine yapıştır.
     *    - İçindeki dinamik etiketler: İşlem Türü ("İkram" veya "İptal"), Masa Adı,
     *      Sipariş İçeriği (AdisyonDetay'dan "1 x Cappuccino\n2 x Dana Bonfile" şeklinde birleştir),
     *      Tarih-Saat ve Tutar.
     *
     * -----------------------------------------------------------------------------------------
     * 4) BU SAYFADAKİ HAZIR KONTROL ADLARI (Designer'daki İsimler)
     * -----------------------------------------------------------------------------------------
     * - Üst Özet Etiketleri:
     *     LblKapananHesapSayisi  -> Kapanan toplam hesap adedi (Örn: "5")
     *     LblNetTahsilatTutar    -> Nakit + Kart toplam tahsilat (Örn: "₺14.340,00")
     *     LblKartNakitTutar      -> Kart ve Nakit ayrı toplamlar (Örn: "₺8.480,00 / ₺5.860,00")
     * - Kapanan Hesaplar Bölümü:
     *     TxtHesapArama          -> Masa adına göre arama kutusu (TextChanged olayını kullan)
     *     CmbHesapFiltre         -> Ödeme tipi filtresi ("Tümü", "Nakit", "Kart" seçeneklerini ekle)
     *     PnlKapananListe        -> UCHesapSatir kartlarının ekleneceği liste paneli
     * - İşlem Kayıtları Bölümü:
     *     TxtIslemArama          -> Masa veya ürün adına göre arama kutusu
     *     CmbIslemFiltre         -> İşlem türü filtresi ("Tümü", "İkram", "İptal" seçeneklerini ekle)
     *     PnlIslemListe          -> UCIslemSatir kartlarının ekleneceği liste paneli
     *
     * -----------------------------------------------------------------------------------------
     * 5) ADIM ADIM KODLAMA PLANI
     * -----------------------------------------------------------------------------------------
     * ADIM 1: Constructor (UCHesaplar()) içinde CmbHesapFiltre.Items'a ("Tümü", "Nakit", "Kart")
     *         ve CmbIslemFiltre.Items'a ("Tümü", "İkram", "İptal") ekleyip SelectedIndex = 0 yap.
     *
     * ADIM 2: OzetBilgileriYukle() metodu yaz:
     *         - SQL: SELECT COUNT(*), SUM(ToplamTutar) FROM Adisyonlar WHERE Durum = 'Kapalı'
     *                AND (OdemeTipi = 'Nakit' OR OdemeTipi = 'Kart')
     *         - Nakit ve Kart toplamlarını ayrı çekip LblKapananHesapSayisi, LblNetTahsilatTutar
     *           ve LblKartNakitTutar.Text değerlerini "₺" formatıyla (ToString("C2")) yazdır.
     *         - Dikkat: Tablo boşsa DBNull.Value gelebilir, Convert yapmadan önce kontrol et!
     *
     * ADIM 3: KapananHesaplariListele() metodu yaz:
     *         - Önce PnlKapananListe.Controls.Clear() ile eski/örnek satırları temizle.
     *         - SQL ile Durum = 'Kapalı' ve OdemeTipi IN ('Nakit', 'Kart') olanları KapanisZamani DESC
     *           sırasıyla çek. TxtHesapArama.Text doluysa "AND MasaAdi LIKE '%...%'" ekle,
     *           CmbHesapFiltre "Tümü" değilse "AND OdemeTipi = '...'" filtresi ekle.
     *         - Gelen her satır için new UCHesapSatir() oluştur, Dock = DockStyle.Top yap ve
     *           PnlKapananListe.Controls.Add(satir) ile panele ekle.
     *
     * ADIM 4: IslemKayitlariniListele() metodu yaz:
     *         - Önce PnlIslemListe.Controls.Clear() ile temizle.
     *         - SQL ile OdemeTipi = 'İkram' VEYA Durum = 'İptal' olan kayıtları çek.
     *         - TxtIslemArama ve CmbIslemFiltre değerlerine göre filtrele.
     *         - Her kayıt için AdisyonDetay tablosundan ürünleri çekip metin olarak birleştir,
     *           new UCIslemSatir() oluşturup Dock = DockStyle.Top ile PnlIslemListe'ye ekle.
     *
     * ADIM 5: Aşağıdaki VerileriYenile() metodunun içinden ADIM 2, 3 ve 4'teki metotları çağır.
     *         (Sol menüden Hesaplar sekmesine her tıklandığında FormMain bu metodu çağıracak.)
     * ========================================================================================= */
    public partial class UCHesaplar : UserControl
    {
        public UCHesaplar()
        {
            InitializeComponent();
        }

        public void VerileriYenile()
        {
            // TODO: OzetBilgileriYukle(), KapananHesaplariListele() ve IslemKayitlariniListele() metotlarını burada çağır.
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
