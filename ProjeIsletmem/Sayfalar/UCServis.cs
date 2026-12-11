using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProjeIsletmem.isletmemItems;
using System.Data.OleDb;

namespace ProjeIsletmem.Sayfalar
{
    public partial class UCServis : UserControl
    {   
        private string aktifMekanFiltre = "Tümü";
        private string aktifKategoriFiltre = "Tümü";
        private int seciliMasaId = 0;
        private string seciliMasaAdi = "";
        private string seciliMasaMekan = "";
        private int seciliMasaKapasite = 0;
        private int aktifAdisyonId = 0;

        public UCServis()
        {
            InitializeComponent();
            OlaylariBagla();
        }

        // Sayfa ilk ekrana geldiğinde (Designer modunda değilken) verileri yükle
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!this.DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                VerileriYenile();
            }
        }

        public void VerileriYenile()
        {
            OzetKartlariGuncelle();
            MasalariYukle();
            UrunleriYukle();
            SeciliMasaAdisyonunuYukle();
        }

        private void OlaylariBagla()
        {
            // Bölge (Mekan) filtre butonları
            BtnBolgeTumu.Click += (s, e) => MekanFiltreDegistir("Tümü", BtnBolgeTumu);
            BtnBolgeIcSalon.Click += (s, e) => MekanFiltreDegistir("İç Salon", BtnBolgeIcSalon);
            BtnBolgeTeras.Click += (s, e) => MekanFiltreDegistir("Teras", BtnBolgeTeras);

            // Menü kategori filtre butonları
            BtnKategoriTumu.Click += (s, e) => KategoriFiltreDegistir("Tümü", BtnKategoriTumu);
            BtnKategoriBaslangic.Click += (s, e) => KategoriFiltreDegistir("Başlangıçlar", BtnKategoriBaslangic);
            BtnKategoriAnaYemek.Click += (s, e) => KategoriFiltreDegistir("Ana Yemekler", BtnKategoriAnaYemek);
            BtnKategoriTatli.Click += (s, e) => KategoriFiltreDegistir("Tatlılar", BtnKategoriTatli);
            BtnKategoriIcecek.Click += (s, e) => KategoriFiltreDegistir("İçecekler", BtnKategoriIcecek);

            // Menü arama kutusu yazıldıkça filtrele
            TxtMenuArama.TextChanged += (s, e) => UrunleriYukle();

            // Sağ panel adisyon işlem butonları
            BtnMutfagaGonder.Click += BtnMutfagaGonder_Click;
            BtnIndirim.Click += BtnIndirim_Click;
            BtnIkram.Click += BtnIkram_Click;
            BtnAdisyonIptal.Click += BtnAdisyonIptal_Click;
            BtnHesabiKapat.Click += BtnHesabiKapat_Click;

            // Adisyon satırlarının genişliğini pencere boyutuna göre güncel tut
            FlpAdisyonKalemleri.SizeChanged += (s, e) => AdisyonSatirGenislikleriniGuncelle();
        }

        private void KontrolleriTemizle(Control kapsayici)
        {
            if (kapsayici.Controls.Count == 0) return;

            Control[] eskiler = new Control[kapsayici.Controls.Count];
            kapsayici.Controls.CopyTo(eskiler, 0);
            kapsayici.Controls.Clear();

            Action temizle = () =>
            {
                foreach (Control c in eskiler)
                {
                    if (!c.IsDisposed)
                        c.Dispose();
                }
            };

            if (this.IsHandleCreated)
                this.BeginInvoke(temizle);
            else
                temizle();
        }

        private int AdisyonSatirGenisligiHesapla()
        {
            return Math.Max(180, FlpAdisyonKalemleri.ClientSize.Width - 20);
        }

        private void AdisyonSatirGenislikleriniGuncelle()
        {
            if (FlpAdisyonKalemleri == null || FlpAdisyonKalemleri.Controls.Count == 0)
                return;

            int yeniGenislik = AdisyonSatirGenisligiHesapla();
            FlpAdisyonKalemleri.SuspendLayout();
            foreach (Control c in FlpAdisyonKalemleri.Controls)
            {
                if (c is UCAdisyonSatir)
                    c.Width = yeniGenislik;
            }
            FlpAdisyonKalemleri.ResumeLayout();
        }

        private void TxtMenuArama_Click(object sender, EventArgs e)
        {
            TxtMenuArama.Focus();
        }

        private void PicMenuArama_Click(object sender, EventArgs e)
        {
            TxtMenuArama.Focus();
        }

        private void PnlMenuAramaKutusu_Click(object sender, EventArgs e)
        {
            TxtMenuArama.Focus();
        }

        private void TlpServisIcerik_SizeChanged(object sender, EventArgs e)
        {
            if (this.DesignMode || PnlMenuKart == null || PnlMasalarKart == null)
                return;
            float olcek = Math.Max(1F, this.CurrentAutoScaleDimensions.Width / 6F);
            int baslangicSol = (int)(292 * olcek);
            int maxSolArtis = (int)(125 * olcek);
            int baslangicMenu = (int)(351 * olcek);
            int maxMenuArtis = (int)(614 * olcek);
            int sagMin = (int)(292 * olcek);
            int scrollPay = (int)(19 * olcek);
            int icGenislik = TlpServisIcerik.ClientSize.Width - TlpServisIcerik.Padding.Horizontal;
            int ekstra = Math.Max(0, icGenislik - (baslangicSol + baslangicMenu + sagMin));
            int solArtis = Math.Min(maxSolArtis, ekstra);
            int menuArtis = Math.Min(maxMenuArtis, ekstra - solArtis);
            int yeniSolSutun = baslangicSol + solArtis;
            int yeniMenuSutun = baslangicMenu + menuArtis;
            int solFlowGenislik = yeniSolSutun - PnlMasalarKart.Margin.Horizontal - PnlMasalarKart.Padding.Horizontal;
            int menuFlowGenislik = yeniMenuSutun - PnlMenuKart.Margin.Horizontal - PnlMenuKart.Padding.Horizontal;
            int maxYukseklik = TlpServisIcerik.ClientSize.Height - TlpServisIcerik.Padding.Vertical;
            int solMaxH = Math.Max((int)(120 * olcek), maxYukseklik - (PnlMasalarBaslik.Height + PnlMasaFiltreDis.Height + PnlMasalarKart.Padding.Vertical));
            int menuMaxH = Math.Max((int)(120 * olcek), maxYukseklik - (PnlMenuBaslik.Height + PnlMenuAramaDis.Height + PnlMenuKategorilerDis.Height + PnlMenuKart.Padding.Vertical));
            TlpServisIcerik.SuspendLayout();
            TlpServisIcerik.ColumnStyles[0].Width = yeniSolSutun;
            TlpServisIcerik.ColumnStyles[1].Width = yeniMenuSutun;
            FlpMasalar.MinimumSize = new Size(0, (int)(120 * olcek));
            FlpMasalar.MaximumSize = new Size(solFlowGenislik, solMaxH);
            FlpMasalar.MinimumSize = new Size(solFlowGenislik + scrollPay, (int)(120 * olcek));
            FlpMenuUrunler.MinimumSize = new Size(0, (int)(120 * olcek));
            FlpMenuUrunler.MaximumSize = new Size(menuFlowGenislik, menuMaxH);
            FlpMenuUrunler.MinimumSize = new Size(menuFlowGenislik + scrollPay, (int)(120 * olcek));
            TlpServisIcerik.ResumeLayout(true);
        }

        private void OzetKartlariGuncelle()
        {
            DataTable dtBos = Veritabani.VeriGetir("SELECT COUNT(*) FROM Masalar WHERE Durum = 'Boş'");
            DataTable dtDolu = Veritabani.VeriGetir("SELECT COUNT(*) FROM Masalar WHERE Durum = 'Dolu'");
            DataTable dtToplam = Veritabani.VeriGetir("SELECT SUM(ToplamTutar) FROM Adisyonlar WHERE Durum = 'Açık'");

            LblBosMasaSayisi.Text = dtBos.Rows[0][0].ToString();
            LblAcikMasaSayisi.Text = dtDolu.Rows[0][0].ToString();

            decimal acikToplam = dtToplam.Rows[0][0] == DBNull.Value ? 0m : Convert.ToDecimal(dtToplam.Rows[0][0]);
            LblAcikHesapTutar.Text = $"₺{acikToplam:N2}";
        }

        private void MekanFiltreDegistir(string mekan, IsletmemButton secilenButon)
        {
            aktifMekanFiltre = mekan;

            IsletmemButton[] butonlar = { BtnBolgeTumu, BtnBolgeIcSalon, BtnBolgeTeras };
            foreach (IsletmemButton btn in butonlar)
            {
                btn.BackColor = (btn == secilenButon)
                    ? Color.FromArgb(250, 247, 243)
                    : Color.FromArgb(235, 230, 224);
            }

            MasalariYukle();
        }

        private void MasalariYukle()
        {
            FlpMasalar.SuspendLayout();
            KontrolleriTemizle(FlpMasalar);

            DataTable dt;
            if (aktifMekanFiltre == "Tümü")
            {
                dt = Veritabani.VeriGetir("SELECT * FROM Masalar ORDER BY MasaID");
            }
            else
            {
                dt = Veritabani.VeriGetir(
                    "SELECT * FROM Masalar WHERE Mekan = @p1 ORDER BY MasaID",
                    new OleDbParameter("@p1", aktifMekanFiltre));
            }

            LblToplamMasaSayisi.Text = dt.Rows.Count.ToString();

            UCMasaKart ilkKart = null;
            bool seciliBulundu = false;

            foreach (DataRow satir in dt.Rows)
            {
                UCMasaKart kart = new UCMasaKart();
                int mId = Convert.ToInt32(satir["MasaID"]);
                string mAd = satir["MasaAdi"].ToString();
                string mekan = satir["Mekan"].ToString();
                int kapasite = Convert.ToInt32(satir["Kapasite"]);
                string durum = satir["Durum"].ToString();

                kart.BilgileriDoldur(mId, mAd, mekan, kapasite, durum);
                kart.MasaTiklandi += (s, e) => MasaSec(kart);

                if (ilkKart == null) ilkKart = kart;
                if (mId == seciliMasaId)
                {
                    kart.SeciliYap(true);
                    seciliBulundu = true;
                }

                FlpMasalar.Controls.Add(kart);
            }

            FlpMasalar.ResumeLayout();

            // İlk açılışta veya filtre değiştiğinde seçili masa yoksa ilk masayı seç
            if (!seciliBulundu && ilkKart != null)
            {
                MasaSec(ilkKart);
            }
        }

        private void MasaSec(UCMasaKart tiklananKart)
        {
            seciliMasaId = tiklananKart.MasaID;
            seciliMasaAdi = tiklananKart.MasaAdi;
            seciliMasaMekan = tiklananKart.Mekan;
            seciliMasaKapasite = tiklananKart.Kapasite;

            foreach (Control c in FlpMasalar.Controls)
            {
                if (c is UCMasaKart mk)
                    mk.SeciliYap(mk.MasaID == seciliMasaId);
            }

            SeciliMasaAdisyonunuYukle();
        }

        private void KategoriFiltreDegistir(string kategori, IsletmemButton secilenButon)
        {
            aktifKategoriFiltre = kategori;

            IsletmemButton[] katButonlar = {
                BtnKategoriTumu, BtnKategoriBaslangic, BtnKategoriAnaYemek, BtnKategoriTatli, BtnKategoriIcecek
            };

            foreach (IsletmemButton btn in katButonlar)
            {
                bool aktif = (btn == secilenButon);
                btn.BackColor = aktif ? Color.FromArgb(47, 62, 51) : Color.FromArgb(235, 230, 224);
                btn.ForeColor = aktif ? Color.FromArgb(245, 239, 230) : Color.FromArgb(47, 62, 51);
            }

            UrunleriYukle();
        }

        private void UrunleriYukle()
        {
            FlpMenuUrunler.SuspendLayout();
            KontrolleriTemizle(FlpMenuUrunler);

            string sql = @"SELECT u.UrunID, u.UrunAdi, u.Aciklama, u.Kategori, u.Fiyat, s.StokDurum
                           FROM Urunler u LEFT JOIN Stoklar s ON u.StokID = s.StokID
                           WHERE 1=1";

            var prmList = new System.Collections.Generic.List<OleDbParameter>();

            if (aktifKategoriFiltre != "Tümü")
            {
                sql += " AND u.Kategori = @kat";
                prmList.Add(new OleDbParameter("@kat", aktifKategoriFiltre));
            }

            string arama = TxtMenuArama.Text.Trim();
            if (!string.IsNullOrEmpty(arama))
            {
                sql += " AND (u.UrunAdi LIKE @ara OR u.Aciklama LIKE @ara2)";
                prmList.Add(new OleDbParameter("@ara", "%" + arama + "%"));
                prmList.Add(new OleDbParameter("@ara2", "%" + arama + "%"));
            }

            sql += " ORDER BY u.UrunID";

            DataTable dt = Veritabani.VeriGetir(sql, prmList.ToArray());

            foreach (DataRow satir in dt.Rows)
            {
                UCUrunKart kart = new UCUrunKart();
                int uId = Convert.ToInt32(satir["UrunID"]);
                string uAd = satir["UrunAdi"].ToString();
                string aciklama = satir["Aciklama"].ToString();
                decimal fiyat = Convert.ToDecimal(satir["Fiyat"]);
                string stokDurum = satir["StokDurum"] == DBNull.Value ? "Var" : satir["StokDurum"].ToString();

                kart.BilgileriDoldur(uId, uAd, aciklama, fiyat, stokDurum);
                kart.UrunEkleTiklandi += (s, e) => UrunSepeteEkle(uId, fiyat);

                FlpMenuUrunler.Controls.Add(kart);
            }

            FlpMenuUrunler.ResumeLayout();
        }

        private void SeciliMasaAdisyonunuYukle()
        {
            if (seciliMasaId == 0) return;

            LblSeciliMasaAd.Text = seciliMasaAdi;
            LblSeciliMasaBolge.Text = seciliMasaMekan;
            LblSeciliMasaKapasite.Text = $"{seciliMasaKapasite} Kişilik";

            FlpAdisyonKalemleri.SuspendLayout();
            KontrolleriTemizle(FlpAdisyonKalemleri);

            DataTable dtAdisyon = Veritabani.VeriGetir(
                "SELECT * FROM Adisyonlar WHERE MasaID = @p1 AND Durum = 'Açık'",
                new OleDbParameter("@p1", seciliMasaId));

            if (dtAdisyon.Rows.Count == 0)
            {
                FlpAdisyonKalemleri.ResumeLayout();
                aktifAdisyonId = 0;
                LblAdisyonDurum.Text = "Yeni Sipariş";
                TxtSiparisNotu.Text = "";
                LblAraToplamTutar.Text = "₺0,00";
                LblGenelToplamTutar.Text = "₺0,00";
                return;
            }

            DataRow adisyon = dtAdisyon.Rows[0];
            aktifAdisyonId = Convert.ToInt32(adisyon["AdisyonID"]);
            LblAdisyonDurum.Text = "Açık Hesap";
            TxtSiparisNotu.Text = adisyon["SiparisNotu"].ToString();

            decimal araToplam = Convert.ToDecimal(adisyon["AraToplam"]);
            decimal genelToplam = Convert.ToDecimal(adisyon["ToplamTutar"]);
            LblAraToplamTutar.Text = $"₺{araToplam:N2}";
            LblGenelToplamTutar.Text = $"₺{genelToplam:N2}";

            // Bu adisyonun yemek satırlarını çek
            DataTable dtDetay = Veritabani.VeriGetir(
                @"SELECT d.DetayID, d.UrunID, u.UrunAdi, d.Adet, d.BirimFiyat
                  FROM AdisyonDetay d INNER JOIN Urunler u ON d.UrunID = u.UrunID
                  WHERE d.AdisyonID = @p1 ORDER BY d.DetayID",
                new OleDbParameter("@p1", aktifAdisyonId));

            int satirGenislik = AdisyonSatirGenisligiHesapla();

            foreach (DataRow d in dtDetay.Rows)
            {
                UCAdisyonSatir satir = new UCAdisyonSatir();
                int detayId = Convert.ToInt32(d["DetayID"]);
                int urunId = Convert.ToInt32(d["UrunID"]);
                string urunAdi = d["UrunAdi"].ToString();
                int adet = Convert.ToInt32(d["Adet"]);
                decimal birimFiyat = Convert.ToDecimal(d["BirimFiyat"]);

                satir.Width = satirGenislik;
                satir.BilgileriDoldur(detayId, urunId, urunAdi, adet, birimFiyat);
                satir.KalemSilTiklandi += (s, e) => KalemAzaltVeyaSil(detayId, adet);

                FlpAdisyonKalemleri.Controls.Add(satir);
            }

            FlpAdisyonKalemleri.ResumeLayout();
        }

        private void UrunSepeteEkle(int urunId, decimal fiyat)
        {
            if (seciliMasaId == 0)
            {
                MessageBox.Show("Lütfen önce sol taraftan bir masa seçin.", "Uyarı");
                return;
            }

            // Masada açık adisyon yoksa yeni adisyon aç ve masayı Dolu yap
            if (aktifAdisyonId == 0)
            {
                aktifAdisyonId = Veritabani.EkleVeIdGetir(
                    @"INSERT INTO Adisyonlar (MasaID, Mekan, AcilisZamani, SiparisNotu, AraToplam, IndirimTutari, OdemeTipi, Durum, ToplamTutar)
                      VALUES (@p1, @p2, @p3, @p4, 0, 0, '', 'Açık', 0)",
                    new OleDbParameter("@p1", seciliMasaId),
                    new OleDbParameter("@p2", seciliMasaMekan),
                    new OleDbParameter("@p3", DateTime.Now),
                    new OleDbParameter("@p4", TxtSiparisNotu.Text.Trim()));

                Veritabani.KomutCalistir(
                    "UPDATE Masalar SET Durum = 'Dolu' WHERE MasaID = @p1",
                    new OleDbParameter("@p1", seciliMasaId));
            }

            // Aynı ürün henüz mutfağa gönderilmemiş ('Sepette') olarak varsa adedini artır
            DataTable dtMevcut = Veritabani.VeriGetir(
                "SELECT DetayID, Adet FROM AdisyonDetay WHERE AdisyonID = @p1 AND UrunID = @p2 AND MutfakDurumu = 'Sepette'",
                new OleDbParameter("@p1", aktifAdisyonId),
                new OleDbParameter("@p2", urunId));

            if (dtMevcut.Rows.Count > 0)
            {
                int detayId = Convert.ToInt32(dtMevcut.Rows[0]["DetayID"]);
                int yeniAdet = Convert.ToInt32(dtMevcut.Rows[0]["Adet"]) + 1;
                Veritabani.KomutCalistir(
                    "UPDATE AdisyonDetay SET Adet = @p1 WHERE DetayID = @p2",
                    new OleDbParameter("@p1", yeniAdet),
                    new OleDbParameter("@p2", detayId));
            }
            else
            {
                Veritabani.KomutCalistir(
                    @"INSERT INTO AdisyonDetay (AdisyonID, UrunID, Adet, BirimFiyat, MutfakDurumu, SiparisSaati)
                      VALUES (@p1, @p2, 1, @p3, 'Sepette', @p4)",
                    new OleDbParameter("@p1", aktifAdisyonId),
                    new OleDbParameter("@p2", urunId),
                    new OleDbParameter("@p3", fiyat),
                    new OleDbParameter("@p4", DateTime.Now));
            }

            AdisyonToplamlariniGuncelle();
            MasalariYukle();
            OzetKartlariGuncelle();
            SeciliMasaAdisyonunuYukle();
        }

        private void KalemAzaltVeyaSil(int detayId, int mevcutAdet)
        {
            if (mevcutAdet > 1)
            {
                Veritabani.KomutCalistir(
                    "UPDATE AdisyonDetay SET Adet = @p1 WHERE DetayID = @p2",
                    new OleDbParameter("@p1", mevcutAdet - 1),
                    new OleDbParameter("@p2", detayId));
            }
            else
            {
                Veritabani.KomutCalistir(
                    "DELETE FROM AdisyonDetay WHERE DetayID = @p1",
                    new OleDbParameter("@p1", detayId));
            }

            AdisyonToplamlariniGuncelle();
            OzetKartlariGuncelle();
            SeciliMasaAdisyonunuYukle();
        }

        private void AdisyonToplamlariniGuncelle()
        {
            if (aktifAdisyonId == 0) return;

            DataTable dtSum = Veritabani.VeriGetir(
                "SELECT SUM(Adet * BirimFiyat) FROM AdisyonDetay WHERE AdisyonID = @p1",
                new OleDbParameter("@p1", aktifAdisyonId));

            decimal araToplam = dtSum.Rows[0][0] == DBNull.Value ? 0m : Convert.ToDecimal(dtSum.Rows[0][0]);

            DataTable dtAd = Veritabani.VeriGetir(
                "SELECT IndirimTutari FROM Adisyonlar WHERE AdisyonID = @p1",
                new OleDbParameter("@p1", aktifAdisyonId));

            decimal indirim = dtAd.Rows.Count == 0 ? 0m : Convert.ToDecimal(dtAd.Rows[0]["IndirimTutari"]);
            if (indirim > araToplam) indirim = araToplam;
            decimal genelToplam = Math.Max(0m, araToplam - indirim);

            Veritabani.KomutCalistir(
                "UPDATE Adisyonlar SET AraToplam = @p1, IndirimTutari = @p2, ToplamTutar = @p3, SiparisNotu = @p4 WHERE AdisyonID = @p5",
                new OleDbParameter("@p1", araToplam),
                new OleDbParameter("@p2", indirim),
                new OleDbParameter("@p3", genelToplam),
                new OleDbParameter("@p4", TxtSiparisNotu.Text.Trim()),
                new OleDbParameter("@p5", aktifAdisyonId));
        }

        private void BtnMutfagaGonder_Click(object sender, EventArgs e)
        {
            if (aktifAdisyonId == 0)
            {
                MessageBox.Show("Mutfağa gönderilecek aktif sipariş yok.", "Bilgi");
                return;
            }

            AdisyonToplamlariniGuncelle();

            int gonderilen = Veritabani.KomutCalistir(
                "UPDATE AdisyonDetay SET MutfakDurumu = 'Bekliyor', SiparisSaati = @p1 WHERE AdisyonID = @p2 AND MutfakDurumu = 'Sepette'",
                new OleDbParameter("@p1", DateTime.Now),
                new OleDbParameter("@p2", aktifAdisyonId));

            if (gonderilen > 0)
                MessageBox.Show($"{gonderilen} kalem ürün mutfağa gönderildi.", "Mutfağa Gönderildi");
            else
                MessageBox.Show("Sipariş notu güncellendi. (Yeni eklenen ürün bulunmuyor.)", "Bilgi");
        }

        private void BtnIndirim_Click(object sender, EventArgs e)
        {
            if (aktifAdisyonId == 0) return;

            DialogResult cevap = MessageBox.Show(
                "Hesaba %10 indirim uygulansın mı?\n(Hayır seçerseniz mevcut indirim kaldırılır.)",
                "İskonto / İndirim",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (cevap == DialogResult.Cancel) return;

            DataTable dt = Veritabani.VeriGetir(
                "SELECT AraToplam FROM Adisyonlar WHERE AdisyonID = @p1",
                new OleDbParameter("@p1", aktifAdisyonId));

            decimal araToplam = Convert.ToDecimal(dt.Rows[0]["AraToplam"]);
            decimal yeniIndirim = (cevap == DialogResult.Yes) ? Math.Round(araToplam * 0.10m, 2) : 0m;

            Veritabani.KomutCalistir(
                "UPDATE Adisyonlar SET IndirimTutari = @p1 WHERE AdisyonID = @p2",
                new OleDbParameter("@p1", yeniIndirim),
                new OleDbParameter("@p2", aktifAdisyonId));

            AdisyonToplamlariniGuncelle();
            OzetKartlariGuncelle();
            SeciliMasaAdisyonunuYukle();
        }

        private void BtnIkram_Click(object sender, EventArgs e)
        {
            if (aktifAdisyonId == 0) return;

            if (MessageBox.Show("Bu hesap İkram olarak kapatılsın mı?", "İkram Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            AdisyonToplamlariniGuncelle();

            Veritabani.KomutCalistir(
                @"UPDATE Adisyonlar
                  SET IndirimTutari = AraToplam, ToplamTutar = 0, OdemeTipi = 'İkram', Durum = 'Kapalı', KapanisZamani = @p1
                  WHERE AdisyonID = @p2",
                new OleDbParameter("@p1", DateTime.Now),
                new OleDbParameter("@p2", aktifAdisyonId));

            MasayiBosaltVeYenile();
        }

        private void BtnAdisyonIptal_Click(object sender, EventArgs e)
        {
            if (aktifAdisyonId == 0) return;

            if (MessageBox.Show("Bu adisyon tamamen iptal edilsin mi?", "İptal Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            Veritabani.KomutCalistir(
                "UPDATE Adisyonlar SET ToplamTutar = 0, OdemeTipi = 'İptal', Durum = 'İptal', KapanisZamani = @p1 WHERE AdisyonID = @p2",
                new OleDbParameter("@p1", DateTime.Now),
                new OleDbParameter("@p2", aktifAdisyonId));

            Veritabani.KomutCalistir(
                "UPDATE AdisyonDetay SET MutfakDurumu = 'İptal' WHERE AdisyonID = @p1",
                new OleDbParameter("@p1", aktifAdisyonId));

            MasayiBosaltVeYenile();
        }

        private void BtnHesabiKapat_Click(object sender, EventArgs e)
        {
            if (aktifAdisyonId == 0)
            {
                MessageBox.Show("Kapatılacak açık hesap bulunmuyor.", "Bilgi");
                return;
            }

            DialogResult odemeSecim = MessageBox.Show(
                "Ödeme yöntemini seçin:\n\n• Evet = Nakit Tahsilat\n• Hayır = Kart Tahsilat\n• İptal = Vazgeç",
                "Hesabı Kapat",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (odemeSecim == DialogResult.Cancel) return;

            string odemeTipi = (odemeSecim == DialogResult.Yes) ? "Nakit" : "Kart";

            AdisyonToplamlariniGuncelle();

            Veritabani.KomutCalistir(
                "UPDATE Adisyonlar SET OdemeTipi = @p1, Durum = 'Kapalı', KapanisZamani = @p2 WHERE AdisyonID = @p3",
                new OleDbParameter("@p1", odemeTipi),
                new OleDbParameter("@p2", DateTime.Now),
                new OleDbParameter("@p3", aktifAdisyonId));

            Veritabani.KomutCalistir(
                "UPDATE AdisyonDetay SET MutfakDurumu = 'Servis Edildi' WHERE AdisyonID = @p1",
                new OleDbParameter("@p1", aktifAdisyonId));

            MasayiBosaltVeYenile();
        }

        private void MasayiBosaltVeYenile()
        {
            Veritabani.KomutCalistir(
                "UPDATE Masalar SET Durum = 'Boş' WHERE MasaID = @p1",
                new OleDbParameter("@p1", seciliMasaId));

            aktifAdisyonId = 0;
            VerileriYenile();
        }

    }
}
