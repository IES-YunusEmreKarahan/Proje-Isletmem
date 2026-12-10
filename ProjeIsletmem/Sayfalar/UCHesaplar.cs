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
    public partial class UCHesaplar : UserControl
    {
        public UCHesaplar()
        {
            InitializeComponent();
        }

        private void PnlHesapAramaKutusu_Click(object sender, EventArgs e)
        {
            TxtHesapArama.Focus();
        }

        private void PicHesapArama_Click(object sender, EventArgs e)
        {
            TxtHesapArama.Focus();
        }

        private void TxtHesapArama_Click(object sender, EventArgs e)
        {
            TxtHesapArama.Focus();
        }
    }
}
