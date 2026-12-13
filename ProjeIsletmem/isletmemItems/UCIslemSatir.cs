using System;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace ProjeIsletmem.isletmemItems
{
    public partial class UCIslemSatir : UserControl
    {
        public UCIslemSatir()
        {
            InitializeComponent();
        }

        public void BilgileriDoldur(string islemTuru, string masaAdi, string siparisIcerigi, DateTime kapanisZamani, decimal tutar)
        {
            LblIslemTur.Text = islemTuru;
            LblMasaAd.Text = masaAdi;
            if (siparisIcerigi == "")
                LblIcerik.Text = "Ürün yok";
            else
                LblIcerik.Text = siparisIcerigi;
            LblZaman.Text = kapanisZamani.ToString("dd.MM.yyyy - HH:mm");
            LblTutar.Text = "₺" + tutar.ToString("N2");

            if (islemTuru == "İptal")
                PicIslemTur.IconChar = IconChar.Ban;
            else
                PicIslemTur.IconChar = IconChar.Gift;
        }
    }
}
