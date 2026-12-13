using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace ProjeIsletmem.Formlar
{
    public partial class FormMenuDuzenle : Form
    {
        // 0 ise yeni ürün ekleniyor, değilse düzenlenen ürünün ID'si
        int urunId = 0;

        public FormMenuDuzenle(int gelenUrunId)
        {
            InitializeComponent();
            urunId = gelenUrunId;

            BtnKaydet.Cursor = Cursors.Hand;
            BtnIptal.Cursor = Cursors.Hand;
            this.Load += FormMenuDuzenle_Load;
            BtnKaydet.Click += BtnKaydet_Click;
        }

        private void FormMenuDuzenle_Load(object sender, EventArgs e)
        {
            try
            {
                if (urunId == 0)
                {
                    this.Text = "Ürün Ekle";
                    LblBaslik.Text = "Ürün Ekle";
                    CmbKategori.SelectedIndex = 0;
                    CmbMutfakTipi.SelectedIndex = 0;

                    // Yeni ürünün kodu sıradaki numara olsun (UR-6 gibi)
                    DataTable dt = Veritabani.VeriGetir("SELECT MAX(UrunID) FROM Urunler");
                    int sonId = 0;
                    if (dt.Rows[0][0] != DBNull.Value)
                    {
                        sonId = Convert.ToInt32(dt.Rows[0][0]);
                    }
                    TxtUrunKodu.Text = "UR-" + (sonId + 1);
                }
                else
                {
                    this.Text = "Ürün Düzenle";
                    LblBaslik.Text = "Ürün Düzenle";

                    DataTable dt = Veritabani.VeriGetir(
                        "SELECT * FROM Urunler WHERE UrunID = @p1",
                        new OleDbParameter("@p1", urunId));

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Ürün bulunamadı.", "Hata");
                        this.Close();
                        return;
                    }

                    DataRow satir = dt.Rows[0];
                    TxtUrunKodu.Text = satir["UrunKodu"].ToString();
                    TxtUrunAdi.Text = satir["UrunAdi"].ToString();
                    TxtAciklama.Text = satir["Aciklama"].ToString();
                    CmbKategori.SelectedItem = satir["Kategori"].ToString();
                    CmbMutfakTipi.SelectedItem = satir["MutfakTipi"].ToString();

                    if (satir["Fiyat"] != DBNull.Value)
                    {
                        TxtFiyat.Text = Convert.ToDecimal(satir["Fiyat"]).ToString("0.00");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün bilgileri yüklenemedi: " + ex.Message, "Hata");
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            string urunKodu = TxtUrunKodu.Text.Trim();
            string urunAdi = TxtUrunAdi.Text.Trim();
            string aciklama = TxtAciklama.Text.Trim();
            decimal fiyat;

            if (urunAdi == "")
            {
                MessageBox.Show("Ürün adı boş olamaz.", "Uyarı");
                TxtUrunAdi.Focus();
                return;
            }

            if (urunKodu == "")
            {
                MessageBox.Show("Ürün kodu boş olamaz.", "Uyarı");
                TxtUrunKodu.Focus();
                return;
            }

            if (CmbKategori.SelectedIndex == -1 || CmbMutfakTipi.SelectedIndex == -1)
            {
                MessageBox.Show("Kategori ve hazırlandığı yer seçilmelidir.", "Uyarı");
                return;
            }

            // Nokta ile yazılırsa da kabul etsin diye virgüle çeviriyoruz
            if (!decimal.TryParse(TxtFiyat.Text.Trim().Replace(".", ","), out fiyat) || fiyat <= 0)
            {
                MessageBox.Show("Geçerli bir fiyat girin (0'dan büyük olmalı).", "Uyarı");
                TxtFiyat.Focus();
                return;
            }

            // Access'te Fiyat alanı Para Birimi, tipini Currency vermezsek kuruşlar kayıyor (27,75 -> 2775)
            OleDbParameter fiyatParametre = new OleDbParameter("@p5", OleDbType.Currency);
            fiyatParametre.Value = fiyat;

            try
            {
                if (urunId == 0)
                {
                    // Yeni ürünün stoğu yok, StokID boş (NULL) gidiyor
                    Veritabani.KomutCalistir(
                        @"INSERT INTO Urunler (UrunKodu, UrunAdi, Aciklama, Kategori, Fiyat, MutfakTipi, StokID)
                          VALUES (@p1, @p2, @p3, @p4, @p5, @p6, @p7)",
                        new OleDbParameter("@p1", urunKodu),
                        new OleDbParameter("@p2", urunAdi),
                        new OleDbParameter("@p3", aciklama),
                        new OleDbParameter("@p4", CmbKategori.SelectedItem.ToString()),
                        fiyatParametre,
                        new OleDbParameter("@p6", CmbMutfakTipi.SelectedItem.ToString()),
                        new OleDbParameter("@p7", DBNull.Value));
                }
                else
                {
                    Veritabani.KomutCalistir(
                        @"UPDATE Urunler SET UrunKodu = @p1, UrunAdi = @p2, Aciklama = @p3,
                          Kategori = @p4, Fiyat = @p5, MutfakTipi = @p6 WHERE UrunID = @p7",
                        new OleDbParameter("@p1", urunKodu),
                        new OleDbParameter("@p2", urunAdi),
                        new OleDbParameter("@p3", aciklama),
                        new OleDbParameter("@p4", CmbKategori.SelectedItem.ToString()),
                        fiyatParametre,
                        new OleDbParameter("@p6", CmbMutfakTipi.SelectedItem.ToString()),
                        new OleDbParameter("@p7", urunId));
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün kaydedilemedi: " + ex.Message, "Hata");
            }
        }
    }
}
