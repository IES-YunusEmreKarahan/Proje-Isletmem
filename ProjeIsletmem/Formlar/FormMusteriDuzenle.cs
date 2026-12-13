using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace ProjeIsletmem.Formlar
{
    public partial class FormMusteriDuzenle : Form
    {
        // 0 ise yeni müşteri ekleniyor, değilse düzenlenen müşterinin ID'si
        int musteriId = 0;

        public FormMusteriDuzenle(int gelenMusteriId)
        {
            InitializeComponent();
            musteriId = gelenMusteriId;

            BtnKaydet.Cursor = Cursors.Hand;
            BtnIptal.Cursor = Cursors.Hand;
            this.Load += FormMusteriDuzenle_Load;
            BtnKaydet.Click += BtnKaydet_Click;
        }

        private void FormMusteriDuzenle_Load(object sender, EventArgs e)
        {
            if (musteriId == 0)
            {
                this.Text = "Müşteri Ekle";
                LblBaslik.Text = "Müşteri Ekle";
                TxtBakiye.Text = "0";
                return;
            }

            this.Text = "Müşteri Düzenle";
            LblBaslik.Text = "Müşteri Düzenle";

            try
            {
                DataTable dt = Veritabani.VeriGetir(
                    "SELECT * FROM Musteriler WHERE MusteriID = @p1",
                    new OleDbParameter("@p1", musteriId));

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Müşteri bulunamadı.", "Hata");
                    this.Close();
                    return;
                }

                DataRow satir = dt.Rows[0];
                TxtMusteriAdi.Text = satir["MusteriAdi"].ToString();
                TxtAciklama.Text = satir["Aciklama"].ToString();

                decimal bakiye = 0;
                if (satir["Bakiye"] != DBNull.Value)
                {
                    bakiye = Convert.ToDecimal(satir["Bakiye"]);
                }
                TxtBakiye.Text = bakiye.ToString("0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteri bilgileri yüklenemedi: " + ex.Message, "Hata");
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            string musteriAdi = TxtMusteriAdi.Text.Trim();
            string aciklama = TxtAciklama.Text.Trim();
            decimal bakiye = 0;

            if (musteriAdi == "")
            {
                MessageBox.Show("Müşteri adı boş olamaz.", "Uyarı");
                TxtMusteriAdi.Focus();
                return;
            }

            // Bakiye boş bırakılırsa 0 sayılır
            if (TxtBakiye.Text.Trim() != "")
            {
                if (!decimal.TryParse(TxtBakiye.Text.Trim().Replace(".", ","), out bakiye) || bakiye < 0)
                {
                    MessageBox.Show("Geçerli bir bakiye girin (negatif olamaz).", "Uyarı");
                    TxtBakiye.Focus();
                    return;
                }
            }

            // Bakiye alanı Para Birimi, tipini Currency vermezsek kuruşlar kayıyor
            OleDbParameter bakiyeParametre = new OleDbParameter("@p3", OleDbType.Currency);
            bakiyeParametre.Value = bakiye;

            try
            {
                if (musteriId == 0)
                {
                    Veritabani.KomutCalistir(
                        "INSERT INTO Musteriler (MusteriAdi, Aciklama, Bakiye) VALUES (@p1, @p2, @p3)",
                        new OleDbParameter("@p1", musteriAdi),
                        new OleDbParameter("@p2", aciklama),
                        new OleDbParameter("@p3", bakiye));
                }
                else
                {
                    Veritabani.KomutCalistir(
                        "UPDATE Musteriler SET MusteriAdi = @p1, Aciklama = @p2, Bakiye = @p3 WHERE MusteriID = @p4",
                        new OleDbParameter("@p1", musteriAdi),
                        new OleDbParameter("@p2", aciklama),
                        bakiyeParametre,
                        new OleDbParameter("@p4", musteriId));
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteri kaydedilemedi: " + ex.Message, "Hata");
            }
        }
    }
}
