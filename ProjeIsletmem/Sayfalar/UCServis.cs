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

        private void textBox1_Click(object sender, EventArgs e)
        {
            TxtMenuArama.Text = string.Empty;
        }

        private void ısletmemPictureBox4_Click(object sender, EventArgs e)
        {
            TxtMenuArama.Text = string.Empty;
            TxtMenuArama.Focus();
        }

        private void ısletmemPanel13_Click(object sender, EventArgs e)
        {
            TxtMenuArama.Text = string.Empty;
            TxtMenuArama.Focus();
        }

        private void tableLayoutPanel2_SizeChanged(object sender, EventArgs e)
        {
            int BaslangicMenuSutun = 292;
            int MaxMenuArtis = 125;
            int BaslangicUrunlerSutun = 351;
            int MaxUrunlerArtis = 614;
            int UrunlerMinSutun = 292;
            int icGenislik = tableLayoutPanel2.ClientSize.Width - tableLayoutPanel2.Padding.Horizontal;
            int ekstra = Math.Max(0, icGenislik - (BaslangicMenuSutun + BaslangicUrunlerSutun + UrunlerMinSutun));
            int solArtis = Math.Min(MaxMenuArtis, ekstra);
            int menuArtis = Math.Min(MaxUrunlerArtis, ekstra - solArtis);
            int yeniSolSutun = BaslangicMenuSutun + solArtis;
            int yeniMenuSutun = BaslangicUrunlerSutun + menuArtis;
            int solFlowGenislik = yeniSolSutun - ısletmemPanel6.Margin.Horizontal - ısletmemPanel6.Padding.Horizontal;
            int menuFlowGenislik = yeniMenuSutun - ısletmemPanel5.Margin.Horizontal - ısletmemPanel5.Padding.Horizontal;
            // Pencere yüksekliğine göre dinamik maksimum yükseklikler (scroll'un çalışması için şart)
            int maxYukseklik = tableLayoutPanel2.ClientSize.Height - tableLayoutPanel2.Padding.Vertical;
            int solMaxH = Math.Max(120, maxYukseklik - (panel2.Height + panel3.Height + ısletmemPanel6.Padding.Vertical));
            int menuMaxH = Math.Max(120, maxYukseklik - (panel4.Height + panel6.Height + panel7.Height + ısletmemPanel5.Padding.Vertical));
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel2.ColumnStyles[0].Width = yeniSolSutun;
            tableLayoutPanel2.ColumnStyles[1].Width = yeniMenuSutun;
            // Masalar (flowLayoutPanel1)
            flowLayoutPanel1.MinimumSize = new Size(0, 120);
            flowLayoutPanel1.MaximumSize = new Size(solFlowGenislik, solMaxH);
            flowLayoutPanel1.MinimumSize = new Size(solFlowGenislik + 19, 120);
            // Menü (flowLayoutPanel3)
            flowLayoutPanel3.MinimumSize = new Size(0, 120);
            flowLayoutPanel3.MaximumSize = new Size(menuFlowGenislik, menuMaxH);
            flowLayoutPanel3.MinimumSize = new Size(menuFlowGenislik + 19, 120);
            tableLayoutPanel2.ResumeLayout(true);
        }
    }
}
