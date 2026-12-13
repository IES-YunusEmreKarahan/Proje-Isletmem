using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace ProjeIsletmem.Formlar
{
    public partial class FormStokDuzenle : Form
    {
        // 0 ise yeni stok ekleniyor, değilse düzenlenen stoğun ID'si
        int stokId = 0;

        public FormStokDuzenle(int gelenStokId)
        {
            InitializeComponent();
            stokId = gelenStokId;

            BtnKaydet.Cursor = Cursors.Hand;
            BtnIptal.Cursor = Cursors.Hand;
            this.Load += FormStokDuzenle_Load;
            BtnKaydet.Click += BtnKaydet_Click;
        }

        private void FormStokDuzenle_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable dt;

                if (stokId == 0)
                {
                    this.Text = "Stok Ekle";
                    LblBaslik.Text = "Stok Ekle";

                    // Sadece stok kaydı olmayan ürünler listelensin
                    dt = Veritabani.VeriGetir("SELECT UrunID, UrunAdi FROM Urunler WHERE StokID IS NULL ORDER BY UrunAdi");

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Stok kaydı olmayan ürün yok. Önce Menü sekmesinden yeni ürün ekleyin.", "Uyarı");
                        this.Close();
                        return;
                    }
                }
                else
                {
                    this.Text = "Stok Düzenle";
                    LblBaslik.Text = "Stok Düzenle";

                    dt = Veritabani.VeriGetir(
                        @"SELECT u.UrunID, u.UrunAdi, s.Miktar
                          FROM Stoklar s INNER JOIN Urunler u ON s.StokID = u.StokID
                          WHERE s.StokID = @p1",
                        new OleDbParameter("@p1", stokId));

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Stok kaydı bulunamadı.", "Hata");
                        this.Close();
                        return;
                    }

                    TxtMiktar.Text = dt.Rows[0]["Miktar"].ToString();

                    // Düzenlerken ürün değiştirilmesin, sadece miktar değişsin
                    CmbUrun.Enabled = false;
                }

                CmbUrun.DisplayMember = "UrunAdi";
                CmbUrun.ValueMember = "UrunID";
                CmbUrun.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stok bilgileri yüklenemedi: " + ex.Message, "Hata");
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            int miktar;

            if (CmbUrun.SelectedIndex == -1)
            {
                MessageBox.Show("Bir ürün seçin.", "Uyarı");
                return;
            }

            if (!int.TryParse(TxtMiktar.Text.Trim(), out miktar) || miktar < 0)
            {
                MessageBox.Show("Miktar 0 veya daha büyük bir tam sayı olmalı.", "Uyarı");
                TxtMiktar.Focus();
                return;
            }

            // Miktar 0 ise ürün tükendi sayılır
            string stokDurum = "Var";
            if (miktar == 0)
            {
                stokDurum = "Tükendi";
            }

            try
            {
                if (stokId == 0)
                {
                    int urunId = Convert.ToInt32(CmbUrun.SelectedValue);

                    // Önce stok kaydını ekle, oluşan StokID'yi ürüne bağla
                    int yeniStokId = Veritabani.EkleVeIdGetir(
                        "INSERT INTO Stoklar (Miktar, StokDurum) VALUES (@p1, @p2)",
                        new OleDbParameter("@p1", miktar),
                        new OleDbParameter("@p2", stokDurum));

                    Veritabani.KomutCalistir(
                        "UPDATE Urunler SET StokID = @p1 WHERE UrunID = @p2",
                        new OleDbParameter("@p1", yeniStokId),
                        new OleDbParameter("@p2", urunId));
                }
                else
                {
                    Veritabani.KomutCalistir(
                        "UPDATE Stoklar SET Miktar = @p1, StokDurum = @p2 WHERE StokID = @p3",
                        new OleDbParameter("@p1", miktar),
                        new OleDbParameter("@p2", stokDurum),
                        new OleDbParameter("@p3", stokId));
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stok kaydedilemedi: " + ex.Message, "Hata");
            }
        }
    }
}
