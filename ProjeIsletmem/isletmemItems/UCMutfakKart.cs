using System;
using System.Windows.Forms;

namespace ProjeIsletmem.isletmemItems
{
    public partial class UCMutfakKart : UserControl
    {
        public int DetayID { get; private set; }
        public string MevcutDurum { get; private set; }

        // Alttaki butona basılınca UCMutfak'ı dürtme
        public event EventHandler DurumButonTiklandi;

        public UCMutfakKart()
        {
            InitializeComponent();
            BtnDurum.Cursor = Cursors.Hand;
            BtnDurum.Click += (s, e) => DurumButonTiklandi?.Invoke(this, EventArgs.Empty);
        }

        public void BilgileriDoldur(int detayId, string masaAdi, string urunAdi, int adet, string siparisNotu, string mutfakTipi, string mutfakDurumu, DateTime siparisSaati)
        {
            DetayID = detayId;
            MevcutDurum = mutfakDurumu;

            LblMasa.Text = masaAdi;

            // Sipariş saatinden bu yana geçen dakika
            int dk = Math.Max(0, (int)(DateTime.Now - siparisSaati).TotalMinutes);
            LblSure.Text = $"{dk}dk - {mutfakDurumu}";

            LblIstasyon.Text = mutfakTipi;

            LblKalemler.Text = $"{adet} x {urunAdi}";
            if (!string.IsNullOrWhiteSpace(siparisNotu))
            {
                LblKalemler.Text += "\nNot: " + siparisNotu;
            }

            // Duruma göre butonun yazısı
            if (mutfakDurumu == "Bekliyor")
            {
                BtnDurum.Text = "Hazırlamaya Başla";
            }
            else if (mutfakDurumu == "Hazırlanıyor")
            {
                BtnDurum.Text = "Hazır";
            }
            else if (mutfakDurumu == "Hazır")
            {
                BtnDurum.Text = "Servis Edildi";
            }
        }
    }
}
