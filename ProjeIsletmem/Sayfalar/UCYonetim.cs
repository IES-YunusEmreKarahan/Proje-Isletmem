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
     * 2) KULLANACAĞIN ACCESS TABLOLARI VE SÜTUNLARI
     * -----------------------------------------------------------------------------------------
     * 1) Urunler Tablosu (Menü sekmesi için):
     *      UrunID, UrunKodu, UrunAdi, Aciklama, Kategori ("Başlangıçlar", "Ana Yemekler",
     *      "Tatlılar", "İçecekler"), Fiyat, Istasyon ("Mutfak" / "Bar"), StokID (opsiyonel), Aktif (Evet/Hayır)
     *
     * 2) Stoklar Tablosu (Stok sekmesi için):
     *      StokID, MalzemeAdi, Kategori, Miktar, Birim ("Kg", "Litre", "Adet"), KritikSeviye
     *
     * 3) Musteriler Tablosu (Müşteri sekmesi için):
     *      MusteriID, AdSoyad, Telefon, NotBilgisi, CariBakiye
     *
     * Not: Veritabanı işlemleri için projedeki ortak Veritabani sınıfını kullanacaksın.
     *
     * -----------------------------------------------------------------------------------------
     * 3) TASARIMDA YAPACAĞIN LEGO PARÇASI VE EKLEME/DÜZENLEME PENCERESİ
     * -----------------------------------------------------------------------------------------
     * A) UCYonetimSatir (isletmemItems klasörüne 1 tane ortak satır UserControl'ü):
     *    - UCYonetim tasarım ekranındaki örnek "PnlOrnekSatir" panelini Ctrl+C ile kopyalayıp
     *      UCYonetimSatir içine yapıştır! 3 sekmede de aynı satır kalıbını kullanabilirsin:
     *        * Menü sekmesinde:
     *            Başlık   = UrunAdi ("Burrata")
     *            Detay    = Kategori + " - " + UrunKodu + " - ₺" + Fiyat
     *            AltBilgi = Aciklama + " (" + Istasyon + ")"
     *        * Stok sekmesinde:
     *            Başlık   = MalzemeAdi ("Zeytinyağı")
     *            Detay    = Kategori + " - Miktar: " + Miktar + " " + Birim
     *            AltBilgi = Miktar <= KritikSeviye ? "⚠️ Kritik Stok Seviyesi!" : "Stok Yeterli"
     *        * Müşteri sekmesinde:
     *            Başlık   = AdSoyad ("Ahmet Yılmaz")
     *            Detay    = "Tel: " + Telefon + " - Cari: ₺" + CariBakiye
     *            AltBilgi = NotBilgisi
     *    - Sağdaki "Düzenle" butonuna (istersen yanına bir de "Sil" butonu ekleyebilirsin) basınca
     *      ilgili kaydın ID'si ile düzenleme penceresini aç.
     *
     * B) Küçük Veri Giriş Formu / Formları (Yeni Form ekleyerek):
     *    - "Ürün Ekle / Düzenle", "Stok Ekle / Düzenle", "Müşteri Ekle / Düzenle" için küçük
     *      birer Windows Form (Örn: FormUrunKayit, FormStokKayit, FormMusteriKayit) tasarlayıp
     *      ShowDialog() ile açabilirsin. Formda Kaydet (INSERT / UPDATE) ve Sil (DELETE veya
     *      Urunler için Aktif = False) butonları yer alır.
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
     *           diğer iki sekme butonunun rengini açık krem (250, 247, 243) + koyu yazı yap.
     *         - LblBolumBaslik.Text ve BtnEkle.Text yazılarını sekmeye göre değiştir.
     *         - ListeyiYukle() metodunu çağır.
     *
     * ADIM 3: ListeyiYukle() metodu yaz:
     *         - PnlListeIcerik.Controls.Clear() ile eski satırları temizle.
     *         - aktifSekme == "Menu" ise:    SELECT * FROM Urunler WHERE Aktif = True ORDER BY Kategori, UrunAdi
     *         - aktifSekme == "Stok" ise:    SELECT * FROM Stoklar ORDER BY MalzemeAdi
     *         - aktifSekme == "Musteri" ise: SELECT * FROM Musteriler ORDER BY AdSoyad
     *         - Her satır için new UCYonetimSatir() oluştur, Dock = DockStyle.Top yap ve
     *           PnlListeIcerik.Controls.Add(satir) ile ekle.
     *
     * ADIM 4: BtnEkle_Click olayında aktifSekme'ye göre ilgili ekleme formunu ShowDialog() ile aç;
     *         form kapandığında DialogResult == DialogResult.OK ise ListeyiYukle() ile listeyi yenile!
     *         (Not: Yeni ürün eklendiğinde Servis sayfasına geçince UCServis otomatik yenilenecek.)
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
