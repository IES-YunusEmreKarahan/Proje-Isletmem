namespace ProjeIsletmem.Formlar
{
    partial class FormMenuDuzenle
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.LblBaslik = new System.Windows.Forms.Label();
            this.LblUrunKodu = new System.Windows.Forms.Label();
            this.TxtUrunKodu = new System.Windows.Forms.TextBox();
            this.LblUrunAdi = new System.Windows.Forms.Label();
            this.TxtUrunAdi = new System.Windows.Forms.TextBox();
            this.LblAciklama = new System.Windows.Forms.Label();
            this.TxtAciklama = new System.Windows.Forms.TextBox();
            this.LblKategori = new System.Windows.Forms.Label();
            this.CmbKategori = new IsletmemComboBox();
            this.LblFiyat = new System.Windows.Forms.Label();
            this.TxtFiyat = new System.Windows.Forms.TextBox();
            this.LblMutfakTipi = new System.Windows.Forms.Label();
            this.CmbMutfakTipi = new IsletmemComboBox();
            this.BtnIptal = new IsletmemButton();
            this.BtnKaydet = new IsletmemButton();
            this.SuspendLayout();
            // 
            // LblBaslik
            // 
            this.LblBaslik.AutoSize = true;
            this.LblBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.LblBaslik.Location = new System.Drawing.Point(17, 15);
            this.LblBaslik.Name = "LblBaslik";
            this.LblBaslik.Size = new System.Drawing.Size(90, 21);
            this.LblBaslik.TabIndex = 8;
            this.LblBaslik.Text = "Ürün Ekle";
            // 
            // LblUrunKodu
            // 
            this.LblUrunKodu.AutoSize = true;
            this.LblUrunKodu.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblUrunKodu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.LblUrunKodu.Location = new System.Drawing.Point(18, 55);
            this.LblUrunKodu.Name = "LblUrunKodu";
            this.LblUrunKodu.Size = new System.Drawing.Size(60, 13);
            this.LblUrunKodu.TabIndex = 9;
            this.LblUrunKodu.Text = "Ürün Kodu";
            // 
            // TxtUrunKodu
            // 
            this.TxtUrunKodu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.TxtUrunKodu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtUrunKodu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtUrunKodu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.TxtUrunKodu.Location = new System.Drawing.Point(20, 73);
            this.TxtUrunKodu.Name = "TxtUrunKodu";
            this.TxtUrunKodu.Size = new System.Drawing.Size(340, 25);
            this.TxtUrunKodu.TabIndex = 0;
            // 
            // LblUrunAdi
            // 
            this.LblUrunAdi.AutoSize = true;
            this.LblUrunAdi.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblUrunAdi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.LblUrunAdi.Location = new System.Drawing.Point(18, 117);
            this.LblUrunAdi.Name = "LblUrunAdi";
            this.LblUrunAdi.Size = new System.Drawing.Size(60, 13);
            this.LblUrunAdi.TabIndex = 10;
            this.LblUrunAdi.Text = "Ürün Adı";
            // 
            // TxtUrunAdi
            // 
            this.TxtUrunAdi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.TxtUrunAdi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtUrunAdi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtUrunAdi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.TxtUrunAdi.Location = new System.Drawing.Point(20, 135);
            this.TxtUrunAdi.Name = "TxtUrunAdi";
            this.TxtUrunAdi.Size = new System.Drawing.Size(340, 25);
            this.TxtUrunAdi.TabIndex = 1;
            // 
            // LblAciklama
            // 
            this.LblAciklama.AutoSize = true;
            this.LblAciklama.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblAciklama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.LblAciklama.Location = new System.Drawing.Point(18, 179);
            this.LblAciklama.Name = "LblAciklama";
            this.LblAciklama.Size = new System.Drawing.Size(60, 13);
            this.LblAciklama.TabIndex = 11;
            this.LblAciklama.Text = "Açıklama";
            // 
            // TxtAciklama
            // 
            this.TxtAciklama.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.TxtAciklama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtAciklama.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtAciklama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.TxtAciklama.Location = new System.Drawing.Point(20, 197);
            this.TxtAciklama.Name = "TxtAciklama";
            this.TxtAciklama.Size = new System.Drawing.Size(340, 25);
            this.TxtAciklama.TabIndex = 2;
            // 
            // LblKategori
            // 
            this.LblKategori.AutoSize = true;
            this.LblKategori.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblKategori.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.LblKategori.Location = new System.Drawing.Point(18, 241);
            this.LblKategori.Name = "LblKategori";
            this.LblKategori.Size = new System.Drawing.Size(60, 13);
            this.LblKategori.TabIndex = 12;
            this.LblKategori.Text = "Kategori";
            // 
            // CmbKategori
            // 
            this.CmbKategori.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.CmbKategori.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.CmbKategori.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.CmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbKategori.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CmbKategori.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.CmbKategori.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.CmbKategori.FormattingEnabled = true;
            this.CmbKategori.ItemHeight = 26;
            this.CmbKategori.Items.AddRange(new object[] {
            "Başlangıçlar",
            "Ana Yemekler",
            "Tatlılar",
            "İçecekler"});
            this.CmbKategori.Location = new System.Drawing.Point(20, 259);
            this.CmbKategori.Name = "CmbKategori";
            this.CmbKategori.Size = new System.Drawing.Size(340, 32);
            this.CmbKategori.TabIndex = 3;
            // 
            // LblFiyat
            // 
            this.LblFiyat.AutoSize = true;
            this.LblFiyat.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblFiyat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.LblFiyat.Location = new System.Drawing.Point(18, 303);
            this.LblFiyat.Name = "LblFiyat";
            this.LblFiyat.Size = new System.Drawing.Size(60, 13);
            this.LblFiyat.TabIndex = 13;
            this.LblFiyat.Text = "Fiyat (₺)";
            // 
            // TxtFiyat
            // 
            this.TxtFiyat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.TxtFiyat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtFiyat.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtFiyat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.TxtFiyat.Location = new System.Drawing.Point(20, 321);
            this.TxtFiyat.Name = "TxtFiyat";
            this.TxtFiyat.Size = new System.Drawing.Size(340, 25);
            this.TxtFiyat.TabIndex = 4;
            // 
            // LblMutfakTipi
            // 
            this.LblMutfakTipi.AutoSize = true;
            this.LblMutfakTipi.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblMutfakTipi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.LblMutfakTipi.Location = new System.Drawing.Point(18, 365);
            this.LblMutfakTipi.Name = "LblMutfakTipi";
            this.LblMutfakTipi.Size = new System.Drawing.Size(60, 13);
            this.LblMutfakTipi.TabIndex = 14;
            this.LblMutfakTipi.Text = "Hazırlandığı Yer";
            // 
            // CmbMutfakTipi
            // 
            this.CmbMutfakTipi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.CmbMutfakTipi.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.CmbMutfakTipi.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.CmbMutfakTipi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbMutfakTipi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CmbMutfakTipi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.CmbMutfakTipi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.CmbMutfakTipi.FormattingEnabled = true;
            this.CmbMutfakTipi.ItemHeight = 26;
            this.CmbMutfakTipi.Items.AddRange(new object[] {
            "Mutfak",
            "Bar"});
            this.CmbMutfakTipi.Location = new System.Drawing.Point(20, 383);
            this.CmbMutfakTipi.Name = "CmbMutfakTipi";
            this.CmbMutfakTipi.Size = new System.Drawing.Size(340, 32);
            this.CmbMutfakTipi.TabIndex = 5;
            // 
            // BtnIptal
            // 
            this.BtnIptal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.BtnIptal.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.BtnIptal.BorderRadius = 5;
            this.BtnIptal.BorderSize = 2;
            this.BtnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BtnIptal.FlatAppearance.BorderSize = 0;
            this.BtnIptal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnIptal.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnIptal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnIptal.IconChar = FontAwesome.Sharp.IconChar.None;
            this.BtnIptal.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnIptal.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnIptal.Location = new System.Drawing.Point(170, 435);
            this.BtnIptal.Name = "BtnIptal";
            this.BtnIptal.Size = new System.Drawing.Size(90, 35);
            this.BtnIptal.TabIndex = 7;
            this.BtnIptal.Text = "İptal";
            this.BtnIptal.UseVisualStyleBackColor = false;
            // 
            // BtnKaydet
            // 
            this.BtnKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnKaydet.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnKaydet.BorderRadius = 5;
            this.BtnKaydet.BorderSize = 0;
            this.BtnKaydet.FlatAppearance.BorderSize = 0;
            this.BtnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnKaydet.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnKaydet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnKaydet.IconChar = FontAwesome.Sharp.IconChar.None;
            this.BtnKaydet.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnKaydet.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnKaydet.Location = new System.Drawing.Point(270, 435);
            this.BtnKaydet.Name = "BtnKaydet";
            this.BtnKaydet.Size = new System.Drawing.Size(90, 35);
            this.BtnKaydet.TabIndex = 6;
            this.BtnKaydet.Text = "Kaydet";
            this.BtnKaydet.UseVisualStyleBackColor = false;
            // 
            // FormMenuDuzenle
            // 
            this.AcceptButton = this.BtnKaydet;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.CancelButton = this.BtnIptal;
            this.ClientSize = new System.Drawing.Size(380, 490);
            this.Controls.Add(this.BtnKaydet);
            this.Controls.Add(this.BtnIptal);
            this.Controls.Add(this.CmbMutfakTipi);
            this.Controls.Add(this.LblMutfakTipi);
            this.Controls.Add(this.TxtFiyat);
            this.Controls.Add(this.LblFiyat);
            this.Controls.Add(this.CmbKategori);
            this.Controls.Add(this.LblKategori);
            this.Controls.Add(this.TxtAciklama);
            this.Controls.Add(this.LblAciklama);
            this.Controls.Add(this.TxtUrunAdi);
            this.Controls.Add(this.LblUrunAdi);
            this.Controls.Add(this.TxtUrunKodu);
            this.Controls.Add(this.LblUrunKodu);
            this.Controls.Add(this.LblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormMenuDuzenle";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ürün Ekle";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblBaslik;
        private System.Windows.Forms.Label LblUrunKodu;
        private System.Windows.Forms.TextBox TxtUrunKodu;
        private System.Windows.Forms.Label LblUrunAdi;
        private System.Windows.Forms.TextBox TxtUrunAdi;
        private System.Windows.Forms.Label LblAciklama;
        private System.Windows.Forms.TextBox TxtAciklama;
        private System.Windows.Forms.Label LblKategori;
        private IsletmemComboBox CmbKategori;
        private System.Windows.Forms.Label LblFiyat;
        private System.Windows.Forms.TextBox TxtFiyat;
        private System.Windows.Forms.Label LblMutfakTipi;
        private IsletmemComboBox CmbMutfakTipi;
        private IsletmemButton BtnIptal;
        private IsletmemButton BtnKaydet;
    }
}
