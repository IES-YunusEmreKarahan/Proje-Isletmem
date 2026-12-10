using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjeIsletmem.Sayfalar
{
    public partial class UCServis : UserControl
    {
        public UCServis()
        {
            InitializeComponent();
        }

        private void TxtMenuArama_Click(object sender, EventArgs e)
        {
            TxtMenuArama.Focus();
        }

        private void PicMenuArama_Click(object sender, EventArgs e)
        {
            TxtMenuArama.Focus();
        }

        private void PnlMenuAramaKutusu_Click(object sender, EventArgs e)
        {
            TxtMenuArama.Focus();
        }

        private void TlpServisIcerik_SizeChanged(object sender, EventArgs e)
        {
            if (this.DesignMode || PnlMenuKart == null || PnlMasalarKart == null)
                return;
            float olcek = Math.Max(1F, this.CurrentAutoScaleDimensions.Width / 6F);
            int baslangicSol = (int)(292 * olcek);
            int maxSolArtis = (int)(125 * olcek);
            int baslangicMenu = (int)(351 * olcek);
            int maxMenuArtis = (int)(614 * olcek);
            int sagMin = (int)(292 * olcek);
            int scrollPay = (int)(19 * olcek);
            int icGenislik = TlpServisIcerik.ClientSize.Width - TlpServisIcerik.Padding.Horizontal;
            int ekstra = Math.Max(0, icGenislik - (baslangicSol + baslangicMenu + sagMin));
            int solArtis = Math.Min(maxSolArtis, ekstra);
            int menuArtis = Math.Min(maxMenuArtis, ekstra - solArtis);
            int yeniSolSutun = baslangicSol + solArtis;
            int yeniMenuSutun = baslangicMenu + menuArtis;
            int solFlowGenislik = yeniSolSutun - PnlMasalarKart.Margin.Horizontal - PnlMasalarKart.Padding.Horizontal;
            int menuFlowGenislik = yeniMenuSutun - PnlMenuKart.Margin.Horizontal - PnlMenuKart.Padding.Horizontal;
            int maxYukseklik = TlpServisIcerik.ClientSize.Height - TlpServisIcerik.Padding.Vertical;
            int solMaxH = Math.Max((int)(120 * olcek), maxYukseklik - (PnlMasalarBaslik.Height + PnlMasaFiltreDis.Height + PnlMasalarKart.Padding.Vertical));
            int menuMaxH = Math.Max((int)(120 * olcek), maxYukseklik - (PnlMenuBaslik.Height + PnlMenuAramaDis.Height + PnlMenuKategorilerDis.Height + PnlMenuKart.Padding.Vertical));
            TlpServisIcerik.SuspendLayout();
            TlpServisIcerik.ColumnStyles[0].Width = yeniSolSutun;
            TlpServisIcerik.ColumnStyles[1].Width = yeniMenuSutun;
            FlpMasalar.MinimumSize = new Size(0, (int)(120 * olcek));
            FlpMasalar.MaximumSize = new Size(solFlowGenislik, solMaxH);
            FlpMasalar.MinimumSize = new Size(solFlowGenislik + scrollPay, (int)(120 * olcek));
            FlpMenuUrunler.MinimumSize = new Size(0, (int)(120 * olcek));
            FlpMenuUrunler.MaximumSize = new Size(menuFlowGenislik, menuMaxH);
            FlpMenuUrunler.MinimumSize = new Size(menuFlowGenislik + scrollPay, (int)(120 * olcek));
            TlpServisIcerik.ResumeLayout(true);
        }
    }
}
