using System;
using System.Windows.Forms;

namespace ProjeIsletmem.isletmemItems
{
    public partial class UCUrunKart : UserControl
    {
        public int UrunID { get; private set; }
        public string UrunAdi { get; private set; }
        public decimal Fiyat { get; private set; }

        // Sağ alttaki artı butonuna basılınca UCServis i dürtme
        public event EventHandler UrunEkleTiklandi;

        public UCUrunKart()
        {
            InitializeComponent();
            BtnUrunEkle.Cursor = Cursors.Hand;
            BtnUrunEkle.Click += (s, e) => UrunEkleTiklandi?.Invoke(this, EventArgs.Empty);
        }

        public void BilgileriDoldur(int urunId, string urunAdi, string aciklama, decimal fiyat, string stokDurum)
        {
            UrunID = urunId;
            UrunAdi = urunAdi;
            Fiyat = fiyat;

            LblUrunAd.Text = urunAdi;
            LblOrnekUrunAciklama.Text = aciklama;

            bool tukendi = string.Equals(stokDurum, "Tükendi", StringComparison.OrdinalIgnoreCase);
            LblOrnekUrunFiyat.Text = tukendi ? $"₺{fiyat:N2} (Tükendi)" : $"₺{fiyat:N2}";
            BtnUrunEkle.Enabled = !tukendi;
        }
    }
}