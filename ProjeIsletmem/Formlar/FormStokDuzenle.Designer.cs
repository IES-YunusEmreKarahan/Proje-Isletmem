namespace ProjeIsletmem.Formlar
{
    partial class FormStokDuzenle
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
            this.LblUrun = new System.Windows.Forms.Label();
            this.CmbUrun = new IsletmemComboBox();
            this.LblMiktar = new System.Windows.Forms.Label();
            this.TxtMiktar = new System.Windows.Forms.TextBox();
            this.LblBilgi = new System.Windows.Forms.Label();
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
            this.LblBaslik.TabIndex = 4;
            this.LblBaslik.Text = "Stok Ekle";
            // 
            // LblUrun
            // 
            this.LblUrun.AutoSize = true;
            this.LblUrun.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblUrun.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.LblUrun.Location = new System.Drawing.Point(18, 55);
            this.LblUrun.Name = "LblUrun";
            this.LblUrun.Size = new System.Drawing.Size(60, 13);
            this.LblUrun.TabIndex = 5;
            this.LblUrun.Text = "Ürün";
            // 
            // CmbUrun
            // 
            this.CmbUrun.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.CmbUrun.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.CmbUrun.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.CmbUrun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbUrun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CmbUrun.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.CmbUrun.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.CmbUrun.FormattingEnabled = true;
            this.CmbUrun.ItemHeight = 26;
            this.CmbUrun.Location = new System.Drawing.Point(20, 73);
            this.CmbUrun.Name = "CmbUrun";
            this.CmbUrun.Size = new System.Drawing.Size(340, 32);
            this.CmbUrun.TabIndex = 0;
            // 
            // LblMiktar
            // 
            this.LblMiktar.AutoSize = true;
            this.LblMiktar.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblMiktar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.LblMiktar.Location = new System.Drawing.Point(18, 117);
            this.LblMiktar.Name = "LblMiktar";
            this.LblMiktar.Size = new System.Drawing.Size(60, 13);
            this.LblMiktar.TabIndex = 6;
            this.LblMiktar.Text = "Miktar";
            // 
            // TxtMiktar
            // 
            this.TxtMiktar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.TxtMiktar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtMiktar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtMiktar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.TxtMiktar.Location = new System.Drawing.Point(20, 135);
            this.TxtMiktar.Name = "TxtMiktar";
            this.TxtMiktar.Size = new System.Drawing.Size(340, 25);
            this.TxtMiktar.TabIndex = 1;
            // 
            // LblBilgi
            // 
            this.LblBilgi.AutoSize = true;
            this.LblBilgi.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(100)))));
            this.LblBilgi.Location = new System.Drawing.Point(18, 175);
            this.LblBilgi.Name = "LblBilgi";
            this.LblBilgi.Size = new System.Drawing.Size(220, 13);
            this.LblBilgi.TabIndex = 7;
            this.LblBilgi.Text = "Miktar 0 girilirse ürün \"Tükendi\" olarak görünür.";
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
            this.BtnIptal.Location = new System.Drawing.Point(170, 207);
            this.BtnIptal.Name = "BtnIptal";
            this.BtnIptal.Size = new System.Drawing.Size(90, 35);
            this.BtnIptal.TabIndex = 3;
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
            this.BtnKaydet.Location = new System.Drawing.Point(270, 207);
            this.BtnKaydet.Name = "BtnKaydet";
            this.BtnKaydet.Size = new System.Drawing.Size(90, 35);
            this.BtnKaydet.TabIndex = 2;
            this.BtnKaydet.Text = "Kaydet";
            this.BtnKaydet.UseVisualStyleBackColor = false;
            // 
            // FormStokDuzenle
            // 
            this.AcceptButton = this.BtnKaydet;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.CancelButton = this.BtnIptal;
            this.ClientSize = new System.Drawing.Size(380, 262);
            this.Controls.Add(this.BtnKaydet);
            this.Controls.Add(this.BtnIptal);
            this.Controls.Add(this.LblBilgi);
            this.Controls.Add(this.TxtMiktar);
            this.Controls.Add(this.LblMiktar);
            this.Controls.Add(this.CmbUrun);
            this.Controls.Add(this.LblUrun);
            this.Controls.Add(this.LblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormStokDuzenle";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Stok Ekle";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblBaslik;
        private System.Windows.Forms.Label LblUrun;
        private IsletmemComboBox CmbUrun;
        private System.Windows.Forms.Label LblMiktar;
        private System.Windows.Forms.TextBox TxtMiktar;
        private System.Windows.Forms.Label LblBilgi;
        private IsletmemButton BtnIptal;
        private IsletmemButton BtnKaydet;
    }
}
