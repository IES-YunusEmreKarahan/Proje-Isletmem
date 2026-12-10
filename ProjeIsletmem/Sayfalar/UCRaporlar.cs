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
     * RAPORLAR & KASA SAYFASI (UCRaporlar) — GÖREV REHBERİ
     * =========================================================================================
     * ⚠️ ÖNEMLİ NOT:
     * Kodu yazıp test ettikten sonra, ödev tesliminden önce bu açıklama yorumlarını silmeyi unutma!
     * Takıldığın herhangi bir adımı kopyalayıp yapay zekaya "Bu adımı C# WinForms'ta nasıl yaparım,
     * mantığını anlatır mısın?" şeklinde sorarak yardım alabilirsin.
     *
     * -----------------------------------------------------------------------------------------
     * 1) BU SAYFANIN AMACI NEDİR?
     * -----------------------------------------------------------------------------------------
     * Seçilen Başlangıç ve Bitiş tarihleri arasındaki işletme cirosunu, kapanan hesap sayısını,
     * indirim/ikram tutarını, ödeme türlerine göre tahsilat dağılımını, en çok satılan ürünleri
     * ve son kasa hareketlerini özetler.
     *
     * -----------------------------------------------------------------------------------------
     * 2) KULLANACAĞIN ACCESS TABLOLARI VE BİREBİR SÜTUN ADLARI (IsletmemDB.accdb)
     * -----------------------------------------------------------------------------------------
     * - Adisyonlar Tablosu:
     *     AdisyonID, MasaID, MusteriID, Mekan, AcilisZamani, KapanisZamani, SiparisNotu,
     *     AraToplam, IndirimTutari, OdemeTipi ("Nakit", "Kart", "Cari", "İkram", "İptal"),
     *     Durum ("Açık", "Kapalı", "İptal"), ToplamTutar
     * - Masalar Tablosu (MasaID üzerinden MasaAdi almak için):
     *     MasaID, MasaAdi
     * - AdisyonDetay Tablosu (Ürün satış adetleri ve tutarları için):
     *     DetayID, AdisyonID, UrunID, Adet, BirimFiyat
     * - Urunler Tablosu (UrunID üzerinden UrunAdi almak için):
     *     UrunID, UrunAdi
     *
     * -----------------------------------------------------------------------------------------
     * 3) TASARIMDA YAPACAĞIN DÜZENLEMELER VE LEGO PARÇALARI
     * -----------------------------------------------------------------------------------------
     * A) Tarih Seçicileri (DateTimePicker) Ekleme:
     *    - UCRaporlar tasarım ekranında PnlBaslangicTarih içindeki "LblBaslangicTarihYerTutucu"
     *      etiketini sil; yerine Toolbox'tan DateTimePicker koy -> Adı: DtpBaslangic,
     *      Format = Short, Dock = Fill yap.
     *    - Aynı şekilde PnlBitisTarih içindeki "LblBitisTarihYerTutucu" etiketini sil; yerine
     *      DateTimePicker koy -> Adı: DtpBitis, Format = Short, Dock = Fill yap.
     *
     * B) İsteğe Bağlı Küçük Satır UserControl'leri (veya basit Panel/Label üretimi):
     *    - Ürün Satışları listesi (PnlUrunSatisListe) içinde örnek duran "PnlOrnekUrunSatir1"
     *      yapısına benzer küçük bir UCRaporUrunSatir (Ürün Adı + "X adet · ₺Y" detayı)
     *      oluşturabilirsin.
     *    - Kasa & Gün Sonu listesi (PnlKasaListe) içinde örnek duran "PnlOrnekKasaSatir1"
     *      yapısına benzer küçük bir UCKasaSatir ("Nakit tahsilat", "₺1.400 · Tarih", "Masa 02")
     *      oluşturabilirsin.
     *    (İpucu: VS 2026'da UserControl eklemek için isletmemItems'a Sınıf ekleyip ": UserControl"
     *     mirası vererek tasarım ekranını açabilirsin; UCMasaKart.cs örneğine bakabilirsin.)
     *
     * -----------------------------------------------------------------------------------------
     * 4) BU SAYFADAKİ HAZIR KONTROL ADLARI (Designer'daki İsimler)
     * -----------------------------------------------------------------------------------------
     * - Tarih Filtresi:
     *     PnlBaslangicTarih      -> İçine DtpBaslangic koyacağın panel
     *     PnlBitisTarih          -> İçine DtpBitis koyacağın panel
     *     BtnTarihUygula         -> "Uygula" butonu (Click olayında raporu tarih aralığına göre yenile)
     * - 5 Özet Kart Etiketi:
     *     LblNetSatis            -> Net satış tutarı (Nakit + Kart + Cari kapanan toplamı)
     *     LblKapananHesap        -> Kapanan hesap sayısı
     *     LblIade                -> İptal edilen adisyonların AraToplam tutarı (LblIadeBaslik.Text = "İptal" yapabilirsin)
     *     LblIndirimIkram        -> Toplam IndirimTutari + İkram edilen adisyonların AraToplam'ı
     *     LblOrtalamaHesap       -> Net Satış / Kapanan Hesap Sayısı (Sıfıra bölünme kontrolü yap!)
     * - Tahsilat Kırılımı Etiketleri (Hazır sabit etiketler, sadece .Text değişecek):
     *     LblTahsilatNakitTutar  -> Nakit tahsilat toplamı
     *     LblTahsilatKartTutar   -> Kart tahsilat toplamı
     *     LblTahsilatCariTutar   -> Cari tahsilat toplamı
     * - Dinamik Listeler:
     *     PnlUrunSatisListe      -> Ürün satış satırlarının ekleneceği panel
     *     PnlKasaListe           -> Kasa tahsilat hareketlerinin ekleneceği panel
     *
     * -----------------------------------------------------------------------------------------
     * 5) ADIM ADIM KODLAMA PLANI
     * -----------------------------------------------------------------------------------------
     * ADIM 1: Tarih aralığını alırken başlangıç tarihini DtpBaslangic.Value.Date (günün 00:00'ı),
     *         bitiş tarihini DtpBitis.Value.Date.AddDays(1).AddSeconds(-1) (günün 23:59:59'u) al
     *         ve OleDb parametresi olarak gönder.
     *
     * ADIM 2: OzetVeTahsilatHesapla() metodu yaz:
     *         - Seçili tarih aralığındaki (KapanisZamani BETWEEN @bas AND @bit) Adisyonlar kayıtlarını çek.
     *         - Nakit, Kart, Cari toplamlarını hesaplayıp LblTahsilatNakitTutar, LblTahsilatKartTutar,
     *           LblTahsilatCariTutar etiketlerine yazdır.
     *         - Net satış, Kapanan hesap adedi, İptal tutarı, İndirim/İkram toplamı ve Ortalama hesap
     *           değerlerini üstteki 5 özet etiketine yazdır (kapananAdet > 0 ise netSatis / kapananAdet).
     *
     * ADIM 3: UrunSatislariniListele() metodu yaz:
     *         - PnlUrunSatisListe.Controls.Clear() yap.
     *         - ⚠️ ACCESS SQL İPUCU (Access'te 3 tablo INNER JOIN yapılırken ilk JOIN parantez içine alınmalıdır!):
     *           SELECT u.UrunAdi, SUM(d.Adet) AS ToplamAdet, SUM(d.Adet * d.BirimFiyat) AS ToplamTutar
     *           FROM (AdisyonDetay d INNER JOIN Adisyonlar a ON d.AdisyonID = a.AdisyonID)
     *           INNER JOIN Urunler u ON d.UrunID = u.UrunID
     *           WHERE a.Durum = 'Kapalı' AND a.KapanisZamani BETWEEN @bas AND @bit
     *           GROUP BY u.UrunAdi ORDER BY SUM(d.Adet) DESC
     *         - Gelen her ürün için satır oluşturup PnlUrunSatisListe'ye ekle.
     *
     * ADIM 4: KasaHareketleriniListele() metodu yaz:
     *         - PnlKasaListe.Controls.Clear() yap.
     *         - SQL:
     *           SELECT a.OdemeTipi, a.ToplamTutar, a.KapanisZamani, m.MasaAdi
     *           FROM Adisyonlar a INNER JOIN Masalar m ON a.MasaID = m.MasaID
     *           WHERE a.Durum = 'Kapalı' AND a.OdemeTipi IN ('Nakit', 'Kart')
     *             AND a.KapanisZamani BETWEEN @bas AND @bit
     *           ORDER BY a.KapanisZamani DESC
     *         - Gelen her kaydı PnlKasaListe'ye satır olarak ekle.
     *
     * ADIM 5: BtnTarihUygula_Click olayında ve aşağıdaki VerileriYenile() metodunda bu 3 metodu çağır.
     * ========================================================================================= */
    public partial class UCRaporlar : UserControl
    {
        public UCRaporlar()
        {
            InitializeComponent();
        }

        public void VerileriYenile()
        {
            // TODO: OzetVeTahsilatHesapla(), UrunSatislariniListele() ve KasaHareketleriniListele() metotlarını burada çağır.
        }
    }
}
