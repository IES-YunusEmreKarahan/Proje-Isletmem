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
using ProjeIsletmem.Formlar;
using ProjeIsletmem.isletmemItems;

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
        // Hangi sekmede olduğumuzu tutar: "Menu", "Stok" veya "Musteri"
        string aktifSekme = "Menu";

        public UCYonetim()
        {
            InitializeComponent();

            // Örnek (tasarım) satırını gizle
            PnlOrnekSatir.Visible = false;

            // Satırlar sığmazsa kaydırma çubuğu çıksın
            PnlIcerik.AutoScroll = true;

            this.Load += UCYonetim_Load;
            this.VisibleChanged += UCYonetim_VisibleChanged;
            BtnMenu.Click += BtnMenu_Click;
            BtnStok.Click += BtnStok_Click;
            BtnMusteri.Click += BtnMusteri_Click;
            BtnEkle.Click += BtnEkle_Click;
        }

        private void UCYonetim_Load(object sender, EventArgs e)
        {
            if (!this.DesignMode)
            {
                SekmeDegistir(aktifSekme);
            }
        }

        // Sayfa tekrar görünür olunca listeyi tazele
        private void UCYonetim_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible && !this.DesignMode)
            {
                ListeyiYukle();
            }
        }

        public void VerileriYenile()
        {
            ListeyiYukle();
        }

        private void BtnMenu_Click(object sender, EventArgs e)
        {
            SekmeDegistir("Menu");
        }

        private void BtnStok_Click(object sender, EventArgs e)
        {
            SekmeDegistir("Stok");
        }

        private void BtnMusteri_Click(object sender, EventArgs e)
        {
            SekmeDegistir("Musteri");
        }

        // Sekmeyi değiştir, butonları boya, başlığı güncelle ve listeyi yükle
        private void SekmeDegistir(string sekme)
        {
            aktifSekme = sekme;

            SekmeButonuBoya(BtnMenu, sekme == "Menu");
            SekmeButonuBoya(BtnStok, sekme == "Stok");
            SekmeButonuBoya(BtnMusteri, sekme == "Musteri");

            if (sekme == "Menu")
            {
                LblBolumBaslik.Text = "Menü ve Fiyatlar";
                BtnEkle.Text = "Ürün Ekle";
            }
            else if (sekme == "Stok")
            {
                LblBolumBaslik.Text = "Stok ve Malzemeler";
                BtnEkle.Text = "Stok Ekle";
            }
            else
            {
                LblBolumBaslik.Text = "Müşteri Kayıtları";
                BtnEkle.Text = "Müşteri Ekle";
            }

            ListeyiYukle();
        }

        // Seçili sekme koyu yeşil, diğerleri açık krem olsun
        private void SekmeButonuBoya(IsletmemButton buton, bool secili)
        {
            if (secili)
            {
                buton.BackColor = Color.FromArgb(47, 62, 51);
                buton.ForeColor = Color.FromArgb(245, 239, 230);
            }
            else
            {
                buton.BackColor = Color.FromArgb(250, 247, 243);
                buton.ForeColor = Color.FromArgb(47, 62, 51);
            }
        }

        // Eski satırları sil (örnek satır gizli olarak kalır)
        private void SatirlariTemizle()
        {
            for (int i = PnlListeIcerik.Controls.Count - 1; i >= 0; i--)
            {
                if (PnlListeIcerik.Controls[i] is UCYonetimSatir)
                {
                    Control satir = PnlListeIcerik.Controls[i];
                    PnlListeIcerik.Controls.RemoveAt(i);
                    satir.Dispose();
                }
            }
        }

        // Aktif sekmenin kayıtlarını satır satır listele
        private void ListeyiYukle()
        {
            try
            {
                SatirlariTemizle();

                DataTable dt;

                if (aktifSekme == "Menu")
                {
                    dt = Veritabani.VeriGetir("SELECT * FROM Urunler ORDER BY Kategori, UrunAdi");
                }
                else if (aktifSekme == "Stok")
                {
                    dt = Veritabani.VeriGetir(
                        @"SELECT s.StokID, u.UrunAdi, u.UrunKodu, s.Miktar, s.StokDurum
                          FROM Stoklar s INNER JOIN Urunler u ON s.StokID = u.StokID
                          ORDER BY u.UrunAdi");
                }
                else
                {
                    dt = Veritabani.VeriGetir("SELECT * FROM Musteriler ORDER BY MusteriAdi");
                }

                // Dock Top'ta son eklenen en üstte durur, o yüzden sondan başa doğru ekliyoruz
                for (int i = dt.Rows.Count - 1; i >= 0; i--)
                {
                    DataRow satir = dt.Rows[i];
                    int kayitId = 0;
                    string baslik = "";
                    string detay = "";
                    string altBilgi = "";

                    if (aktifSekme == "Menu")
                    {
                        decimal fiyat = 0;
                        if (satir["Fiyat"] != DBNull.Value)
                        {
                            fiyat = Convert.ToDecimal(satir["Fiyat"]);
                        }

                        kayitId = Convert.ToInt32(satir["UrunID"]);
                        baslik = satir["UrunAdi"].ToString();
                        detay = satir["Kategori"].ToString() + " - " + satir["UrunKodu"].ToString() + " - ₺" + fiyat.ToString("N2");
                        altBilgi = satir["Aciklama"].ToString() + " (" + satir["MutfakTipi"].ToString() + ")";
                    }
                    else if (aktifSekme == "Stok")
                    {
                        kayitId = Convert.ToInt32(satir["StokID"]);
                        baslik = satir["UrunAdi"].ToString();
                        detay = "Kod: " + satir["UrunKodu"].ToString() + " - Miktar: " + satir["Miktar"].ToString();
                        altBilgi = "Durum: " + satir["StokDurum"].ToString();
                    }
                    else
                    {
                        decimal bakiye = 0;
                        if (satir["Bakiye"] != DBNull.Value)
                        {
                            bakiye = Convert.ToDecimal(satir["Bakiye"]);
                        }

                        kayitId = Convert.ToInt32(satir["MusteriID"]);
                        baslik = satir["MusteriAdi"].ToString();
                        detay = "Cari Bakiye: ₺" + bakiye.ToString("N2");
                        altBilgi = satir["Aciklama"].ToString();
                    }

                    UCYonetimSatir yonetimSatir = new UCYonetimSatir();
                    yonetimSatir.BilgileriDoldur(kayitId, baslik, detay, altBilgi);
                    yonetimSatir.DuzenleTiklandi += Satir_DuzenleTiklandi;
                    yonetimSatir.SilTiklandi += Satir_SilTiklandi;
                    yonetimSatir.Dock = DockStyle.Top;
                    PnlListeIcerik.Controls.Add(yonetimSatir);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste yüklenirken hata oluştu: " + ex.Message, "Hata");
            }
        }

        // Satırdaki Sil butonuna basılınca önce sor, sonra sil
        private void Satir_SilTiklandi(object sender, EventArgs e)
        {
            UCYonetimSatir satir = (UCYonetimSatir)sender;

            DialogResult cevap = MessageBox.Show(
                "\"" + satir.Baslik + "\" kaydını silmek istediğinize emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (aktifSekme == "Menu")
                {
                    // Siparişlerde kullanılan ürün silinirse ilişki hatası olur, önce kontrol et
                    DataTable dt = Veritabani.VeriGetir(
                        "SELECT COUNT(*) FROM AdisyonDetay WHERE UrunID = @p1",
                        new OleDbParameter("@p1", satir.KayitID));

                    if (Convert.ToInt32(dt.Rows[0][0]) > 0)
                    {
                        MessageBox.Show("Bu ürün siparişlerde kullanıldığı için silinemez.", "Uyarı");
                        return;
                    }

                    Veritabani.KomutCalistir(
                        "DELETE FROM Urunler WHERE UrunID = @p1",
                        new OleDbParameter("@p1", satir.KayitID));
                }
                else if (aktifSekme == "Stok")
                {
                    // Ürün stok kaydına bağlı, önce ürünün StokID alanını boşalt
                    Veritabani.KomutCalistir(
                        "UPDATE Urunler SET StokID = NULL WHERE StokID = @p1",
                        new OleDbParameter("@p1", satir.KayitID));

                    Veritabani.KomutCalistir(
                        "DELETE FROM Stoklar WHERE StokID = @p1",
                        new OleDbParameter("@p1", satir.KayitID));
                }
                else
                {
                    // Adisyonu olan müşteri silinirse ilişki hatası olur, önce kontrol et
                    DataTable dt = Veritabani.VeriGetir(
                        "SELECT COUNT(*) FROM Adisyonlar WHERE MusteriID = @p1",
                        new OleDbParameter("@p1", satir.KayitID));

                    if (Convert.ToInt32(dt.Rows[0][0]) > 0)
                    {
                        MessageBox.Show("Bu müşterinin adisyon kaydı olduğu için silinemez.", "Uyarı");
                        return;
                    }

                    Veritabani.KomutCalistir(
                        "DELETE FROM Musteriler WHERE MusteriID = @p1",
                        new OleDbParameter("@p1", satir.KayitID));
                }

                ListeyiYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt silinemedi, başka kayıtlarda kullanılıyor olabilir: " + ex.Message, "Hata");
            }
        }

        // Ekle butonu: kayıt ID'si 0 gönderilince form yeni kayıt modunda açılır
        private void BtnEkle_Click(object sender, EventArgs e)
        {
            FormuAc(0);
        }

        // Satırdaki Düzenle butonu: o satırın ID'si ile form düzenleme modunda açılır
        private void Satir_DuzenleTiklandi(object sender, EventArgs e)
        {
            UCYonetimSatir satir = (UCYonetimSatir)sender;
            FormuAc(satir.KayitID);
        }

        // Aktif sekmeye göre doğru formu aç, kaydedilirse listeyi yenile
        private void FormuAc(int kayitId)
        {
            Form form;

            if (aktifSekme == "Menu")
            {
                form = new FormMenuDuzenle(kayitId);
            }
            else if (aktifSekme == "Stok")
            {
                form = new FormStokDuzenle(kayitId);
            }
            else
            {
                form = new FormMusteriDuzenle(kayitId);
            }

            if (form.ShowDialog() == DialogResult.OK)
            {
                ListeyiYukle();
            }

            form.Dispose();
        }
    }
}
