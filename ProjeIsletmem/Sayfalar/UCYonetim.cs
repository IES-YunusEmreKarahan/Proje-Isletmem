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
     * İŞLETME YÖNETİM SAYFASI (UCYonetim) — GÖREV REHBERİ
     * =========================================================================================
     * ⚠️ ÖNEMLİ NOT:
     * Kodu yazıp test ettikten sonra, ödev tesliminden önce bu açıklama yorumlarını silmeyi unutma!
     * Takıldığın herhangi bir adımı kopyalayıp yapay zekaya "Bu adımı C# WinForms'ta nasıl yaparım,
     * mantığını anlatır mısın?" şeklinde sorarak yardım alabilirsin.
     *
     * -----------------------------------------------------------------------------------------
     * 1) BU SAYFANIN AMACI NEDİR?
     * -----------------------------------------------------------------------------------------
     * İşletmenin 3 temel kaydını (Menü Ürünleri, Stok Malzemeleri ve Müşteriler) tek ekranda
     * sekmeli yapıyla listeler; yeni kayıt ekleme, düzenleme ve silme (CRUD) işlemlerini yapar.
     * Üstte 3 sekme butonu vardır:
     *   - "Menü"    (BtnMenu)    -> Başlık: "Menü ve Fiyatlar"  | Ekle Butonu: "Ürün Ekle"
     *   - "Stok"    (BtnStok)    -> Başlık: "Stok ve Malzemeler"| Ekle Butonu: "Stok Ekle"
     *   - "Müşteri" (BtnMusteri) -> Başlık: "Müşteri Kayıtları" | Ekle Butonu: "Müşteri Ekle"
     *
     * -----------------------------------------------------------------------------------------
     * 2) KULLANACAĞIN ACCESS TABLOLARI VE BİREBİR SÜTUN ADLARI (IsletmemDB.accdb)
     * -----------------------------------------------------------------------------------------
     * 1) Urunler Tablosu (Menü sekmesi için):
     *      UrunID, UrunKodu, UrunAdi, Aciklama, Kategori ("Başlangıçlar", "Ana Yemekler",
     *      "Tatlılar", "İçecekler"), Fiyat, MutfakTipi ("Mutfak" veya "Bar"), StokID (boş geçilebilir)
     *
     * 2) Stoklar Tablosu (Stok sekmesi için — Urunler.StokID ile birebir bağlı):
     *      StokID, Miktar, StokDurum ("Var", "Tükendi")
     *      (Ürünün adını göstermek için Urunler tablosuyla StokID üzerinden INNER JOIN yap!)
     *
     * 3) Musteriler Tablosu (Müşteri sekmesi için):
     *      MusteriID, MusteriAdi, Aciklama, Bakiye
     *
     * Not: Veritabanı işlemleri için projedeki ortak Veritabani sınıfını kullanacaksın.
     *
     * -----------------------------------------------------------------------------------------
     * 3) TASARIMDA YAPACAĞIN LEGO PARÇASI VE EKLEME/DÜZENLEME PENCERESİ
     * -----------------------------------------------------------------------------------------
     * A) UCYonetimSatir (isletmemItems klasörüne 1 tane ortak satır UserControl'ü):
     *    - İpucu: VS 2026'da UserControl şablonu görünmezse isletmemItems klasörüne sağ tıklayıp
     *      "Ekle -> Sınıf (Class)" seç, sınıf tanımına ": UserControl" yazıp kaydet; çift tıklayınca
     *      tasarım ekranı açılır! (Örnek için UCMasaKart.cs'ye bakabilirsin.)
     *    - UCYonetim tasarım ekranındaki örnek "PnlOrnekSatir" panelini Ctrl+C ile kopyalayıp
     *      UCYonetimSatir içine yapıştır! 3 sekmede de aynı 3 satırlık kalıbı kullanabilirsin:
     *        * Menü sekmesinde:
     *            Başlık   = UrunAdi ("Burrata")
     *            Detay    = Kategori + " - " + UrunKodu + " - ₺" + Fiyat
     *            AltBilgi = Aciklama + " (" + MutfakTipi + ")"
     *        * Stok sekmesinde:
     *            Başlık   = UrunAdi ("Ayran")
     *            Detay    = "Kod: " + UrunKodu + " - Miktar: " + Miktar
     *            AltBilgi = "Durum: " + StokDurum ("Var" / "Tükendi")
     *        * Müşteri sekmesinde:
     *            Başlık   = MusteriAdi ("Ahmet Yılmaz")
     *            Detay    = "Cari Bakiye: ₺" + Bakiye
     *            AltBilgi = Aciklama
     *    - Sağdaki "Düzenle" butonuna (istersen yanına bir de "Sil" butonu ekleyebilirsin) basınca
     *      ilgili kaydın ID'si ile düzenleme penceresini aç.
     *
     * B) Küçük Veri Giriş Formu / Formları (Yeni Form ekleyerek):
     *    - "Ürün Ekle / Düzenle", "Stok Ekle / Düzenle", "Müşteri Ekle / Düzenle" için küçük
     *      Windows Form pencereleri tasarlayıp ShowDialog() ile açabilirsin.
     *    - Dikkat: Urunler tablosuna INSERT / UPDATE yaparken bir stok seçilmediyse StokID alanına
     *      0 değil DBNull.Value gönder (ilişki hatası almamak için).
     *
     * -----------------------------------------------------------------------------------------
     * 4) BU SAYFADAKİ HAZIR KONTROL ADLARI (Designer'daki İsimler)
     * -----------------------------------------------------------------------------------------
     * - Sekme Butonları:
     *     BtnMenu          -> Menü sekmesi butonu
     *     BtnStok          -> Stok sekmesi butonu
     *     BtnMusteri       -> Müşteri sekmesi butonu
     * - Bölüm Üst Barı:
     *     LblBolumBaslik   -> Aktif sekmenin başlığı ("Menü ve Fiyatlar" vb.)
     *     BtnEkle          -> Sağ üstteki ekleme butonu ("Ürün Ekle" / "Stok Ekle" / "Müşteri Ekle")
     * - Liste Alanı:
     *     PnlListeIcerik   -> Oluşturduğun UCYonetimSatir'ların ekleneceği panel (Clear() yapıp doldur)
     *
     * -----------------------------------------------------------------------------------------
     * 5) ADIM ADIM KODLAMA PLANI
     * -----------------------------------------------------------------------------------------
     * ADIM 1: Sınıf içinde hangi sekmede olunduğunu tutan bir değişken tanımla:
     *         string aktifSekme = "Menu"; // "Menu", "Stok" veya "Musteri"
     *
     * ADIM 2: SekmeDegistir(string sekme) metodu yaz:
     *         - aktifSekme değişkenini güncelle.
     *         - Seçili sekme butonunun rengini koyu yeşil (47, 62, 51) + yazısını krem (245, 239, 230),
     *           diğer iki sekme butonunun rengini açık krem (250, 247, 243) + koyu yazı (47, 62, 51) yap.
     *         - LblBolumBaslik.Text ve BtnEkle.Text yazılarını sekmeye göre değiştir.
     *         - ListeyiYukle() metodunu çağır.
     *
     * ADIM 3: ListeyiYukle() metodu yaz:
     *         - PnlListeIcerik.Controls.Clear() ile eski satırları temizle.
     *         - aktifSekme == "Menu" ise:    SELECT * FROM Urunler ORDER BY Kategori, UrunAdi
     *         - aktifSekme == "Stok" ise:
     *             SELECT s.StokID, u.UrunAdi, u.UrunKodu, s.Miktar, s.StokDurum
     *             FROM Stoklar s INNER JOIN Urunler u ON s.StokID = u.StokID ORDER BY u.UrunAdi
     *         - aktifSekme == "Musteri" ise: SELECT * FROM Musteriler ORDER BY MusteriAdi
     *         - Her satır için new UCYonetimSatir() oluştur, Dock = DockStyle.Top yap ve
     *           PnlListeIcerik.Controls.Add(satir) ile ekle.
     *
     * ADIM 4: BtnEkle_Click olayında aktifSekme'ye göre ilgili ekleme formunu ShowDialog() ile aç;
     *         form kapandığında DialogResult == DialogResult.OK ise ListeyiYukle() ile listeyi yenile!
     *         (Yeni ürün eklendiğinde sol menüden Servis'e geçilince FormMain otomatik VerileriYenile çağırır.)
     *
     * ADIM 5: Aşağıdaki VerileriYenile() metodunun içinden ListeyiYukle() metodunu çağır.
     * ========================================================================================= */
    public partial class UCYonetim : UserControl
    {
        public UCYonetim()
        {
            InitializeComponent();
        }

        public void VerileriYenile()
        {
            // TODO: ListeyiYukle() metodunu burada çağır.
        }
    }
}
