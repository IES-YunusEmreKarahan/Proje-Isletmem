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
            if (this.DesignMode || ısletmemPanel5 == null || ısletmemPanel6 == null)
                return;
            float olcek = Math.Max(1F, this.CurrentAutoScaleDimensions.Width / 6F);
            int baslangicSol = (int)(292 * olcek);
            int maxSolArtis = (int)(125 * olcek);
            int baslangicMenu = (int)(351 * olcek);
            int maxMenuArtis = (int)(614 * olcek);
            int sagMin = (int)(292 * olcek);
            int scrollPay = (int)(19 * olcek);
            int icGenislik = tableLayoutPanel2.ClientSize.Width - tableLayoutPanel2.Padding.Horizontal;
            int ekstra = Math.Max(0, icGenislik - (baslangicSol + baslangicMenu + sagMin));
            int solArtis = Math.Min(maxSolArtis, ekstra);
            int menuArtis = Math.Min(maxMenuArtis, ekstra - solArtis);
            int yeniSolSutun = baslangicSol + solArtis;
            int yeniMenuSutun = baslangicMenu + menuArtis;
            int solFlowGenislik = yeniSolSutun - ısletmemPanel6.Margin.Horizontal - ısletmemPanel6.Padding.Horizontal;
            int menuFlowGenislik = yeniMenuSutun - ısletmemPanel5.Margin.Horizontal - ısletmemPanel5.Padding.Horizontal;
            int maxYukseklik = tableLayoutPanel2.ClientSize.Height - tableLayoutPanel2.Padding.Vertical;
            int solMaxH = Math.Max((int)(120 * olcek), maxYukseklik - (panel2.Height + panel3.Height + ısletmemPanel6.Padding.Vertical));
            int menuMaxH = Math.Max((int)(120 * olcek), maxYukseklik - (panel4.Height + panel6.Height + panel7.Height + ısletmemPanel5.Padding.Vertical));
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel2.ColumnStyles[0].Width = yeniSolSutun;
            tableLayoutPanel2.ColumnStyles[1].Width = yeniMenuSutun;
            flowLayoutPanel1.MinimumSize = new Size(0, (int)(120 * olcek));
            flowLayoutPanel1.MaximumSize = new Size(solFlowGenislik, solMaxH);
            flowLayoutPanel1.MinimumSize = new Size(solFlowGenislik + scrollPay, (int)(120 * olcek));
            flowLayoutPanel3.MinimumSize = new Size(0, (int)(120 * olcek));
            flowLayoutPanel3.MaximumSize = new Size(menuFlowGenislik, menuMaxH);
            flowLayoutPanel3.MinimumSize = new Size(menuFlowGenislik + scrollPay, (int)(120 * olcek));
            tableLayoutPanel2.ResumeLayout(true);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
