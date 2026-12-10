using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProjeIsletmem.isletmemItems
{
    public partial class UCMasaKart : UserControl
    {
        public int MasaID { get; private set; }
        public string MasaAdi { get; private set; }
        public string Mekan { get; private set; }
        public int Kapasite { get; private set; }
        public string Durum { get; private set; }

        // Karta tıklandığında UCServis sayfasına iletilcek eylem
        public event EventHandler MasaTiklandi;

        public UCMasaKart()
        {
            InitializeComponent();
            TiklamaOlayiniBagla(this);
        }

        // Kartın her tarafını tıklanabilir yapma
        private void TiklamaOlayiniBagla(Control kontrol)
        {
            kontrol.Cursor = Cursors.Hand;
            kontrol.Click += (s, e) => MasaTiklandi?.Invoke(this, EventArgs.Empty);
            foreach (Control altKontrol in kontrol.Controls)
            {
                TiklamaOlayiniBagla(altKontrol);
            }
        }

        public void BilgileriDoldur(int masaId, string masaAdi, string mekan, int kapasite, string durum)
        {
            MasaID = masaId;
            MasaAdi = masaAdi;
            Mekan = mekan;
            Kapasite = kapasite;
            Durum = durum;

            LblMasaAd.Text = masaAdi;
            LblMasaKapasite.Text = $"{kapasite} kişi";
            LblMasaDurum.Text = durum.ToUpper();
        }

        // Seçili masanın seiçldiğini belli etme
        public void SeciliYap(bool secili)
        {
            PnlOrnekMasaKart.BorderSize = secili ? 3 : 2;
            PnlOrnekMasaKart.BorderColor = secili
                ? Color.FromArgb(47, 62, 51)
                : Color.FromArgb(235, 230, 224);
        }
    }
}