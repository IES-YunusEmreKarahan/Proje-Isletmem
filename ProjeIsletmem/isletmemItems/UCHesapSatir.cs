using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace ProjeIsletmem.isletmemItems
{
    public partial class UCHesapSatir : UserControl
    {
        public int AdisyonID { get; private set; }
        private string masaAdi = "";

        public UCHesapSatir()
        {
            InitializeComponent();
            PicDetayOk.Click += PicDetayOk_Click;
        }

        public void BilgileriDoldur(int adisyonId, string masaAdi, string mekan, DateTime kapanisZamani, string odemeTipi, decimal toplamTutar)
        {
            AdisyonID = adisyonId;
            this.masaAdi = masaAdi;

            LblMasaAd.Text = masaAdi;
            LblNoBolge.Text = "#" + adisyonId.ToString("D4") + " - " + mekan;
            LblSaat.Text = kapanisZamani.ToString("HH:mm");
            LblTarih.Text = kapanisZamani.ToString("dd.MM.yyyy");
            LblOdemeTipi.Text = odemeTipi;
            LblTutar.Text = "₺" + toplamTutar.ToString("N2");

            if (odemeTipi == "Kart")
                PicOdeme.IconChar = IconChar.CreditCard;
            else if (odemeTipi == "Cari")
                PicOdeme.IconChar = IconChar.User;
            else
                PicOdeme.IconChar = IconChar.MoneyBill;
        }

        private void PicDetayOk_Click(object sender, EventArgs e)
        {
            string sql = "SELECT d.Adet, d.BirimFiyat, u.UrunAdi " +
                         "FROM AdisyonDetay d INNER JOIN Urunler u ON d.UrunID = u.UrunID " +
                         "WHERE d.AdisyonID = @adisyonId";

            DataTable tablo = Veritabani.VeriGetir(
                sql,
                new OleDbParameter("@adisyonId", AdisyonID));

            if (tablo.Rows.Count == 0)
            {
                MessageBox.Show("Bu adisyonda ürün kaydı bulunamadı.", "Fiş Detayı");
                return;
            }

            string detay = masaAdi + " (#" + AdisyonID.ToString("D4") + ")\n\n";
            decimal toplam = 0;

            foreach (DataRow satir in tablo.Rows)
            {
                int adet = Convert.ToInt32(satir["Adet"]);
                decimal fiyat = Convert.ToDecimal(satir["BirimFiyat"]);
                string urunAdi = satir["UrunAdi"].ToString();

                decimal satirTutar = adet * fiyat;
                toplam += satirTutar;
                detay += adet + " x " + urunAdi + "  -  ₺" + satirTutar.ToString("N2") + "\n";
            }

            detay += "\nToplam: ₺" + toplam.ToString("N2");
            MessageBox.Show(detay, "Fiş Detayı");
        }
    }
}
