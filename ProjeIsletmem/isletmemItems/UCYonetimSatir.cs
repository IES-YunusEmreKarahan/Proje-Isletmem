using System;
using System.Windows.Forms;

namespace ProjeIsletmem.isletmemItems
{
    public partial class UCYonetimSatir : UserControl
    {
        public int KayitID { get; private set; }
        public string Baslik { get; private set; }

        // Düzenle ve Sil butonlarına basılınca UCYonetim'i dürtme
        public event EventHandler DuzenleTiklandi;
        public event EventHandler SilTiklandi;

        public UCYonetimSatir()
        {
            InitializeComponent();
            BtnDuzenle.Cursor = Cursors.Hand;
            BtnSil.Cursor = Cursors.Hand;
            BtnDuzenle.Click += BtnDuzenle_Click;
            BtnSil.Click += BtnSil_Click;
        }

        private void BtnDuzenle_Click(object sender, EventArgs e)
        {
            if (DuzenleTiklandi != null)
            {
                DuzenleTiklandi(this, EventArgs.Empty);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (SilTiklandi != null)
            {
                SilTiklandi(this, EventArgs.Empty);
            }
        }

        // 3 sekmede de aynı satır kullanılıyor, yazıları dışarıdan veriyoruz
        public void BilgileriDoldur(int kayitId, string baslik, string detay, string altBilgi)
        {
            KayitID = kayitId;
            Baslik = baslik;

            LblBaslik.Text = baslik;
            LblDetay.Text = detay;
            LblAltBilgi.Text = altBilgi;
        }
    }
}
