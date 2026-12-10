using System;
using System.Windows.Forms;

namespace ProjeIsletmem.isletmemItems
{
    public partial class UCAdisyonSatir : UserControl
    {
        public int DetayID { get; private set; }
        public int UrunID { get; private set; }
        public int Adet { get; private set; }
        public decimal BirimFiyat { get; private set; }

        // Sağdaki çöp kutusu butonuna basılınca UCServis'i dürtme
        public event EventHandler KalemSilTiklandi;

        public UCAdisyonSatir()
        {
            InitializeComponent();
            BtnKalemSil.Cursor = Cursors.Hand;
            BtnKalemSil.Click += (s, e) => KalemSilTiklandi?.Invoke(this, EventArgs.Empty);
        }

        public void BilgileriDoldur(int detayId, int urunId, string urunAdi, int adet, decimal birimFiyat)
        {
            DetayID = detayId;
            UrunID = urunId;
            Adet = adet;
            BirimFiyat = birimFiyat;

            LblKalemAd.Text = $"{adet}x {urunAdi}";
            LblKalemTutar.Text = $"₺{(adet * birimFiyat):N2}";
        }
    }
}