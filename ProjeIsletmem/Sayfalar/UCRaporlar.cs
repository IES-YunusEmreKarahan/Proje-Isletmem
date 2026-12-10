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
     * 2) KULLANACAĞIN ACCESS TABLOLARI VE SÜTUNLARI
     * -----------------------------------------------------------------------------------------
     * - Adisyonlar Tablosu:
     *     AdisyonID, MasaAdi, KapanisZamani, AraToplam, IndirimTutari, ToplamTutar,
     *     OdemeTipi ("Nakit", "Kart", "Cari", "İkram", "İptal"), Durum ("Kapalı", "İptal")
     * - AdisyonDetay Tablosu (Ürün satış adetleri ve tutarları için):
     *     AdisyonID, UrunAdi, Adet, BirimFiyat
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
     *     LblIade                -> İptal edilen adisyonların toplam tutarı (İstersen LblIadeBaslik.Text = "İptal" yap)
     *     LblIndirimIkram        -> Toplam İndirimTutari + İkram edilen adisyonların AraToplam'ı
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
     *         - Seçili tarih aralığındaki Adisyonlar kayıtlarını çek.
     *         - Nakit, Kart, Cari toplamlarını hesaplayıp LblTahsilatNakitTutar, LblTahsilatKartTutar,
     *           LblTahsilatCariTutar etiketlerine yazdır.
     *         - Net satış, Kapanan hesap adedi, İptal tutarı, İndirim/İkram toplamı ve Ortalama hesap
     *           değerlerini üstteki 5 özet etiketine yazdır (kapananAdet > 0 ise netSatis / kapananAdet).
     *
     * ADIM 3: UrunSatislariniListele() metodu yaz:
     *         - PnlUrunSatisListe.Controls.Clear() yap.
     *         - SQL İpucu:
     *           SELECT d.UrunAdi, SUM(d.Adet) AS ToplamAdet, SUM(d.Adet * d.BirimFiyat) AS ToplamTutar
     *           FROM AdisyonDetay d INNER JOIN Adisyonlar a ON d.AdisyonID = a.AdisyonID
     *           WHERE a.Durum = 'Kapalı' AND a.KapanisZamani BETWEEN @bas AND @bit
     *           GROUP BY d.UrunAdi ORDER BY SUM(d.Adet) DESC
     *         - Gelen her ürün için satır oluşturup PnlUrunSatisListe'ye ekle.
     *
     * ADIM 4: KasaHareketleriniListele() metodu yaz:
     *         - PnlKasaListe.Controls.Clear() yap.
     *         - Seçili tarih aralığında Durum = 'Kapalı' ve OdemeTipi IN ('Nakit', 'Kart') olan
     *           adisyonları KapanisZamani DESC sırasıyla çekip PnlKasaListe'ye satır olarak ekle.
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
