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

        private void ısletmemPanel13_Click(object sender, EventArgs e)
        {
            TxtMenuArama.Text = string.Empty;
            TxtMenuArama.Focus();
        }

        private void ısletmemPictureBox4_Click(object sender, EventArgs e)
        {
            TxtMenuArama.Text = string.Empty;
            TxtMenuArama.Focus();
        }

        private void TxtMenuArama_Click(object sender, EventArgs e)
        {
            TxtMenuArama.Text = string.Empty;
        }
    }
}
