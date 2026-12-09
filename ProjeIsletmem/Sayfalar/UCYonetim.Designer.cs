namespace ProjeIsletmem.Sayfalar
{
    partial class UCYonetim
    {
        /// <summary> 
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Bileşen Tasarımcısı üretimi kod

        /// <summary> 
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel2 = new System.Windows.Forms.Panel();
            this.FLPSekmeler = new System.Windows.Forms.FlowLayoutPanel();
            this.BtnMenu = new IsletmemButton();
            this.BtnStok = new IsletmemButton();
            this.BtnMusteri = new IsletmemButton();
            this.BtnPersonel = new IsletmemButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.LblYonetimAciklama = new System.Windows.Forms.Label();
            this.LblYonetimBaslik = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel8 = new System.Windows.Forms.Panel();
            this.BtnEkle = new IsletmemButton();
            this.LblBolumBaslik = new System.Windows.Forms.Label();
            this.panel18 = new System.Windows.Forms.Panel();
            this.PanelListeKart = new IsletmemPanel();
            this.PanelListeIcerik = new System.Windows.Forms.Panel();
            this.PanelSatir = new System.Windows.Forms.Panel();
            this.TLPSatir = new System.Windows.Forms.TableLayoutPanel();
            this.panel23 = new System.Windows.Forms.Panel();
            this.panel11 = new System.Windows.Forms.Panel();
            this.BtnDuzenle = new IsletmemButton();
            this.panel7 = new System.Windows.Forms.Panel();
            this.BtnRecete = new IsletmemButton();
            this.panel24 = new System.Windows.Forms.Panel();
            this.panel29 = new System.Windows.Forms.Panel();
            this.LblSatirAltBilgi = new System.Windows.Forms.Label();
            this.panel22 = new System.Windows.Forms.Panel();
            this.LblSatirDetay = new System.Windows.Forms.Label();
            this.panel21 = new System.Windows.Forms.Panel();
            this.LblSatirBaslik = new System.Windows.Forms.Label();
            this.PanelIcerik = new System.Windows.Forms.Panel();
            this.panel2.SuspendLayout();
            this.FLPSekmeler.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel8.SuspendLayout();
            this.panel18.SuspendLayout();
            this.PanelListeKart.SuspendLayout();
            this.PanelListeIcerik.SuspendLayout();
            this.PanelSatir.SuspendLayout();
            this.TLPSatir.SuspendLayout();
            this.panel23.SuspendLayout();
            this.panel11.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel24.SuspendLayout();
            this.panel29.SuspendLayout();
            this.panel22.SuspendLayout();
            this.panel21.SuspendLayout();
            this.PanelIcerik.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.FLPSekmeler);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 75);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(975, 55);
            this.panel2.TabIndex = 9;
            // 
            // FLPSekmeler
            // 
            this.FLPSekmeler.Controls.Add(this.BtnMenu);
            this.FLPSekmeler.Controls.Add(this.BtnStok);
            this.FLPSekmeler.Controls.Add(this.BtnMusteri);
            this.FLPSekmeler.Controls.Add(this.BtnPersonel);
            this.FLPSekmeler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FLPSekmeler.Location = new System.Drawing.Point(0, 0);
            this.FLPSekmeler.Name = "FLPSekmeler";
            this.FLPSekmeler.Padding = new System.Windows.Forms.Padding(20, 10, 0, 10);
            this.FLPSekmeler.Size = new System.Drawing.Size(975, 55);
            this.FLPSekmeler.TabIndex = 0;
            this.FLPSekmeler.WrapContents = false;
            // 
            // BtnMenu
            // 
            this.BtnMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.BtnMenu.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.BtnMenu.BorderRadius = 5;
            this.BtnMenu.BorderSize = 2;
            this.BtnMenu.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnMenu.FlatAppearance.BorderSize = 0;
            this.BtnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnMenu.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnMenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnMenu.IconChar = FontAwesome.Sharp.IconChar.None;
            this.BtnMenu.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnMenu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnMenu.IconSize = 20;
            this.BtnMenu.Location = new System.Drawing.Point(20, 10);
            this.BtnMenu.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.BtnMenu.Name = "BtnMenu";
            this.BtnMenu.Size = new System.Drawing.Size(60, 35);
            this.BtnMenu.TabIndex = 0;
            this.BtnMenu.Text = "Menü";
            this.BtnMenu.UseVisualStyleBackColor = false;
            // 
            // BtnStok
            // 
            this.BtnStok.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.BtnStok.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.BtnStok.BorderRadius = 5;
            this.BtnStok.BorderSize = 2;
            this.BtnStok.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnStok.FlatAppearance.BorderSize = 0;
            this.BtnStok.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnStok.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnStok.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnStok.IconChar = FontAwesome.Sharp.IconChar.None;
            this.BtnStok.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnStok.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnStok.IconSize = 20;
            this.BtnStok.Location = new System.Drawing.Point(90, 10);
            this.BtnStok.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.BtnStok.Name = "BtnStok";
            this.BtnStok.Size = new System.Drawing.Size(60, 35);
            this.BtnStok.TabIndex = 1;
            this.BtnStok.Text = "Stok";
            this.BtnStok.UseVisualStyleBackColor = false;
            // 
            // BtnMusteri
            // 
            this.BtnMusteri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.BtnMusteri.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.BtnMusteri.BorderRadius = 5;
            this.BtnMusteri.BorderSize = 2;
            this.BtnMusteri.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnMusteri.FlatAppearance.BorderSize = 0;
            this.BtnMusteri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnMusteri.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnMusteri.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnMusteri.IconChar = FontAwesome.Sharp.IconChar.None;
            this.BtnMusteri.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnMusteri.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnMusteri.IconSize = 20;
            this.BtnMusteri.Location = new System.Drawing.Point(160, 10);
            this.BtnMusteri.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.BtnMusteri.Name = "BtnMusteri";
            this.BtnMusteri.Size = new System.Drawing.Size(70, 35);
            this.BtnMusteri.TabIndex = 2;
            this.BtnMusteri.Text = "Müşteri";
            this.BtnMusteri.UseVisualStyleBackColor = false;
            // 
            // BtnPersonel
            // 
            this.BtnPersonel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.BtnPersonel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.BtnPersonel.BorderRadius = 5;
            this.BtnPersonel.BorderSize = 2;
            this.BtnPersonel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnPersonel.FlatAppearance.BorderSize = 0;
            this.BtnPersonel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnPersonel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnPersonel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnPersonel.IconChar = FontAwesome.Sharp.IconChar.None;
            this.BtnPersonel.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnPersonel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnPersonel.IconSize = 20;
            this.BtnPersonel.Location = new System.Drawing.Point(240, 10);
            this.BtnPersonel.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.BtnPersonel.Name = "BtnPersonel";
            this.BtnPersonel.Size = new System.Drawing.Size(75, 35);
            this.BtnPersonel.TabIndex = 3;
            this.BtnPersonel.Text = "Personel";
            this.BtnPersonel.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.LblYonetimAciklama);
            this.panel1.Controls.Add(this.LblYonetimBaslik);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(975, 75);
            this.panel1.TabIndex = 8;
            // 
            // LblYonetimAciklama
            // 
            this.LblYonetimAciklama.AutoSize = true;
            this.LblYonetimAciklama.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.LblYonetimAciklama.Location = new System.Drawing.Point(28, 46);
            this.LblYonetimAciklama.Name = "LblYonetimAciklama";
            this.LblYonetimAciklama.Size = new System.Drawing.Size(163, 13);
            this.LblYonetimAciklama.TabIndex = 2;
            this.LblYonetimAciklama.Text = "Menü, stok ve müşteri kayıtları";
            // 
            // LblYonetimBaslik
            // 
            this.LblYonetimBaslik.AutoSize = true;
            this.LblYonetimBaslik.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblYonetimBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.LblYonetimBaslik.Location = new System.Drawing.Point(25, 15);
            this.LblYonetimBaslik.Name = "LblYonetimBaslik";
            this.LblYonetimBaslik.Size = new System.Drawing.Size(171, 30);
            this.LblYonetimBaslik.TabIndex = 1;
            this.LblYonetimBaslik.Text = "İşletme Yönetim";
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.panel8);
            this.panel6.Controls.Add(this.LblBolumBaslik);
            this.panel6.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel6.Location = new System.Drawing.Point(0, 0);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(975, 55);
            this.panel6.TabIndex = 10;
            // 
            // panel8
            // 
            this.panel8.AutoSize = true;
            this.panel8.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel8.Controls.Add(this.BtnEkle);
            this.panel8.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel8.Location = new System.Drawing.Point(875, 0);
            this.panel8.Name = "panel8";
            this.panel8.Padding = new System.Windows.Forms.Padding(0, 10, 20, 10);
            this.panel8.Size = new System.Drawing.Size(100, 55);
            this.panel8.TabIndex = 2;
            // 
            // BtnEkle
            // 
            this.BtnEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.BtnEkle.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.BtnEkle.BorderRadius = 5;
            this.BtnEkle.BorderSize = 2;
            this.BtnEkle.Dock = System.Windows.Forms.DockStyle.Right;
            this.BtnEkle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnEkle.FlatAppearance.BorderSize = 0;
            this.BtnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEkle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnEkle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnEkle.IconChar = FontAwesome.Sharp.IconChar.None;
            this.BtnEkle.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnEkle.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnEkle.IconSize = 20;
            this.BtnEkle.Location = new System.Drawing.Point(0, 10);
            this.BtnEkle.Margin = new System.Windows.Forms.Padding(0);
            this.BtnEkle.Name = "BtnEkle";
            this.BtnEkle.Size = new System.Drawing.Size(80, 35);
            this.BtnEkle.TabIndex = 3;
            this.BtnEkle.Text = "Ürün Ekle";
            this.BtnEkle.UseVisualStyleBackColor = false;
            // 
            // LblBolumBaslik
            // 
            this.LblBolumBaslik.AutoSize = true;
            this.LblBolumBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblBolumBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.LblBolumBaslik.Location = new System.Drawing.Point(25, 15);
            this.LblBolumBaslik.Name = "LblBolumBaslik";
            this.LblBolumBaslik.Size = new System.Drawing.Size(137, 21);
            this.LblBolumBaslik.TabIndex = 1;
            this.LblBolumBaslik.Text = "Menü ve Fiyatlar";
            // 
            // panel18
            // 
            this.panel18.AutoSize = true;
            this.panel18.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel18.Controls.Add(this.PanelListeKart);
            this.panel18.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel18.Location = new System.Drawing.Point(0, 55);
            this.panel18.Margin = new System.Windows.Forms.Padding(0);
            this.panel18.Name = "panel18";
            this.panel18.Padding = new System.Windows.Forms.Padding(30, 10, 30, 10);
            this.panel18.Size = new System.Drawing.Size(975, 118);
            this.panel18.TabIndex = 11;
            // 
            // PanelListeKart
            // 
            this.PanelListeKart.AutoSize = true;
            this.PanelListeKart.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PanelListeKart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.PanelListeKart.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.PanelListeKart.BorderRadius = 15;
            this.PanelListeKart.Controls.Add(this.PanelListeIcerik);
            this.PanelListeKart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelListeKart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.PanelListeKart.Location = new System.Drawing.Point(30, 10);
            this.PanelListeKart.Name = "PanelListeKart";
            this.PanelListeKart.Padding = new System.Windows.Forms.Padding(7);
            this.PanelListeKart.Size = new System.Drawing.Size(915, 98);
            this.PanelListeKart.TabIndex = 0;
            // 
            // PanelListeIcerik
            // 
            this.PanelListeIcerik.AutoScroll = true;
            this.PanelListeIcerik.AutoSize = true;
            this.PanelListeIcerik.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PanelListeIcerik.Controls.Add(this.PanelSatir);
            this.PanelListeIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelListeIcerik.Location = new System.Drawing.Point(7, 7);
            this.PanelListeIcerik.Name = "PanelListeIcerik";
            this.PanelListeIcerik.Size = new System.Drawing.Size(901, 84);
            this.PanelListeIcerik.TabIndex = 11;
            // 
            // PanelSatir
            // 
            this.PanelSatir.AutoSize = true;
            this.PanelSatir.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PanelSatir.Controls.Add(this.TLPSatir);
            this.PanelSatir.Dock = System.Windows.Forms.DockStyle.Top;
            this.PanelSatir.Location = new System.Drawing.Point(0, 0);
            this.PanelSatir.Name = "PanelSatir";
            this.PanelSatir.Size = new System.Drawing.Size(901, 84);
            this.PanelSatir.TabIndex = 0;
            // 
            // TLPSatir
            // 
            this.TLPSatir.AutoSize = true;
            this.TLPSatir.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.TLPSatir.ColumnCount = 2;
            this.TLPSatir.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TLPSatir.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.TLPSatir.Controls.Add(this.panel23, 1, 0);
            this.TLPSatir.Controls.Add(this.panel24, 0, 0);
            this.TLPSatir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TLPSatir.Location = new System.Drawing.Point(0, 0);
            this.TLPSatir.Name = "TLPSatir";
            this.TLPSatir.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.TLPSatir.RowCount = 1;
            this.TLPSatir.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TLPSatir.Size = new System.Drawing.Size(901, 84);
            this.TLPSatir.TabIndex = 0;
            // 
            // panel23
            // 
            this.panel23.Controls.Add(this.panel11);
            this.panel23.Controls.Add(this.panel7);
            this.panel23.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel23.Location = new System.Drawing.Point(731, 3);
            this.panel23.Name = "panel23";
            this.panel23.Padding = new System.Windows.Forms.Padding(5, 12, 5, 12);
            this.panel23.Size = new System.Drawing.Size(164, 78);
            this.panel23.TabIndex = 4;
            // 
            // panel11
            // 
            this.panel11.AutoSize = true;
            this.panel11.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel11.Controls.Add(this.BtnDuzenle);
            this.panel11.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel11.Location = new System.Drawing.Point(14, 12);
            this.panel11.Name = "panel11";
            this.panel11.Padding = new System.Windows.Forms.Padding(0, 10, 5, 10);
            this.panel11.Size = new System.Drawing.Size(75, 54);
            this.panel11.TabIndex = 4;
            // 
            // BtnDuzenle
            // 
            this.BtnDuzenle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.BtnDuzenle.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.BtnDuzenle.BorderRadius = 5;
            this.BtnDuzenle.BorderSize = 2;
            this.BtnDuzenle.Dock = System.Windows.Forms.DockStyle.Right;
            this.BtnDuzenle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnDuzenle.FlatAppearance.BorderSize = 0;
            this.BtnDuzenle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnDuzenle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnDuzenle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnDuzenle.IconChar = FontAwesome.Sharp.IconChar.None;
            this.BtnDuzenle.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnDuzenle.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnDuzenle.IconSize = 20;
            this.BtnDuzenle.Location = new System.Drawing.Point(0, 10);
            this.BtnDuzenle.Margin = new System.Windows.Forms.Padding(0);
            this.BtnDuzenle.Name = "BtnDuzenle";
            this.BtnDuzenle.Size = new System.Drawing.Size(70, 34);
            this.BtnDuzenle.TabIndex = 3;
            this.BtnDuzenle.Text = "Düzenle";
            this.BtnDuzenle.UseVisualStyleBackColor = false;
            // 
            // panel7
            // 
            this.panel7.AutoSize = true;
            this.panel7.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel7.Controls.Add(this.BtnRecete);
            this.panel7.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel7.Location = new System.Drawing.Point(89, 12);
            this.panel7.Name = "panel7";
            this.panel7.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this.panel7.Size = new System.Drawing.Size(70, 54);
            this.panel7.TabIndex = 3;
            // 
            // BtnRecete
            // 
            this.BtnRecete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.BtnRecete.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.BtnRecete.BorderRadius = 5;
            this.BtnRecete.BorderSize = 2;
            this.BtnRecete.Dock = System.Windows.Forms.DockStyle.Right;
            this.BtnRecete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnRecete.FlatAppearance.BorderSize = 0;
            this.BtnRecete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRecete.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnRecete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnRecete.IconChar = FontAwesome.Sharp.IconChar.None;
            this.BtnRecete.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnRecete.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnRecete.IconSize = 20;
            this.BtnRecete.Location = new System.Drawing.Point(0, 10);
            this.BtnRecete.Margin = new System.Windows.Forms.Padding(0);
            this.BtnRecete.Name = "BtnRecete";
            this.BtnRecete.Size = new System.Drawing.Size(70, 34);
            this.BtnRecete.TabIndex = 3;
            this.BtnRecete.Text = "Reçete";
            this.BtnRecete.UseVisualStyleBackColor = false;
            // 
            // panel24
            // 
            this.panel24.AutoSize = true;
            this.panel24.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel24.Controls.Add(this.panel29);
            this.panel24.Controls.Add(this.panel22);
            this.panel24.Controls.Add(this.panel21);
            this.panel24.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel24.Location = new System.Drawing.Point(3, 3);
            this.panel24.Name = "panel24";
            this.panel24.Size = new System.Drawing.Size(722, 78);
            this.panel24.TabIndex = 1;
            // 
            // panel29
            // 
            this.panel29.AutoSize = true;
            this.panel29.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel29.Controls.Add(this.LblSatirAltBilgi);
            this.panel29.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel29.Location = new System.Drawing.Point(0, 44);
            this.panel29.Name = "panel29";
            this.panel29.Padding = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.panel29.Size = new System.Drawing.Size(722, 22);
            this.panel29.TabIndex = 14;
            // 
            // LblSatirAltBilgi
            // 
            this.LblSatirAltBilgi.AutoSize = true;
            this.LblSatirAltBilgi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.LblSatirAltBilgi.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblSatirAltBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.LblSatirAltBilgi.Location = new System.Drawing.Point(5, 5);
            this.LblSatirAltBilgi.Margin = new System.Windows.Forms.Padding(0);
            this.LblSatirAltBilgi.Name = "LblSatirAltBilgi";
            this.LblSatirAltBilgi.Padding = new System.Windows.Forms.Padding(5, 0, 0, 5);
            this.LblSatirAltBilgi.Size = new System.Drawing.Size(101, 17);
            this.LblSatirAltBilgi.TabIndex = 11;
            this.LblSatirAltBilgi.Text = "Reçete Tanımlanmadı";
            // 
            // panel22
            // 
            this.panel22.AutoSize = true;
            this.panel22.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel22.Controls.Add(this.LblSatirDetay);
            this.panel22.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel22.Location = new System.Drawing.Point(0, 22);
            this.panel22.Name = "panel22";
            this.panel22.Padding = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.panel22.Size = new System.Drawing.Size(722, 22);
            this.panel22.TabIndex = 13;
            // 
            // LblSatirDetay
            // 
            this.LblSatirDetay.AutoSize = true;
            this.LblSatirDetay.Dock = System.Windows.Forms.DockStyle.Top;
            this.LblSatirDetay.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblSatirDetay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.LblSatirDetay.Location = new System.Drawing.Point(5, 5);
            this.LblSatirDetay.Margin = new System.Windows.Forms.Padding(0);
            this.LblSatirDetay.Name = "LblSatirDetay";
            this.LblSatirDetay.Padding = new System.Windows.Forms.Padding(5, 0, 0, 5);
            this.LblSatirDetay.Size = new System.Drawing.Size(136, 17);
            this.LblSatirDetay.TabIndex = 12;
            this.LblSatirDetay.Text = "Başlangıçlar - MG01 - ₺420,00";
            // 
            // panel21
            // 
            this.panel21.AutoSize = true;
            this.panel21.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel21.Controls.Add(this.LblSatirBaslik);
            this.panel21.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel21.Location = new System.Drawing.Point(0, 0);
            this.panel21.Name = "panel21";
            this.panel21.Padding = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.panel21.Size = new System.Drawing.Size(722, 22);
            this.panel21.TabIndex = 12;
            // 
            // LblSatirBaslik
            // 
            this.LblSatirBaslik.AutoSize = true;
            this.LblSatirBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.LblSatirBaslik.Font = new System.Drawing.Font("Segoe UI Variable Display", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblSatirBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.LblSatirBaslik.Location = new System.Drawing.Point(5, 5);
            this.LblSatirBaslik.Margin = new System.Windows.Forms.Padding(8);
            this.LblSatirBaslik.Name = "LblSatirBaslik";
            this.LblSatirBaslik.Size = new System.Drawing.Size(53, 17);
            this.LblSatirBaslik.TabIndex = 10;
            this.LblSatirBaslik.Text = "Burrata";
            // 
            // PanelIcerik
            // 
            this.PanelIcerik.Controls.Add(this.panel18);
            this.PanelIcerik.Controls.Add(this.panel6);
            this.PanelIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelIcerik.Location = new System.Drawing.Point(0, 130);
            this.PanelIcerik.Name = "PanelIcerik";
            this.PanelIcerik.Size = new System.Drawing.Size(975, 425);
            this.PanelIcerik.TabIndex = 10;
            // 
            // UCYonetim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.Controls.Add(this.PanelIcerik);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "UCYonetim";
            this.Size = new System.Drawing.Size(975, 555);
            this.panel2.ResumeLayout(false);
            this.FLPSekmeler.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel8.ResumeLayout(false);
            this.panel18.ResumeLayout(false);
            this.panel18.PerformLayout();
            this.PanelListeKart.ResumeLayout(false);
            this.PanelListeKart.PerformLayout();
            this.PanelListeIcerik.ResumeLayout(false);
            this.PanelListeIcerik.PerformLayout();
            this.PanelSatir.ResumeLayout(false);
            this.PanelSatir.PerformLayout();
            this.TLPSatir.ResumeLayout(false);
            this.TLPSatir.PerformLayout();
            this.panel23.ResumeLayout(false);
            this.panel23.PerformLayout();
            this.panel11.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.panel24.ResumeLayout(false);
            this.panel24.PerformLayout();
            this.panel29.ResumeLayout(false);
            this.panel29.PerformLayout();
            this.panel22.ResumeLayout(false);
            this.panel22.PerformLayout();
            this.panel21.ResumeLayout(false);
            this.panel21.PerformLayout();
            this.PanelIcerik.ResumeLayout(false);
            this.PanelIcerik.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.FlowLayoutPanel FLPSekmeler;
        private IsletmemButton BtnStok;
        private IsletmemButton BtnMenu;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label LblYonetimAciklama;
        private System.Windows.Forms.Label LblYonetimBaslik;
        private IsletmemButton BtnPersonel;
        private IsletmemButton BtnMusteri;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel8;
        private IsletmemButton BtnEkle;
        private System.Windows.Forms.Label LblBolumBaslik;
        private System.Windows.Forms.Panel panel18;
        private IsletmemPanel PanelListeKart;
        private System.Windows.Forms.Panel PanelListeIcerik;
        private System.Windows.Forms.Panel PanelSatir;
        private System.Windows.Forms.TableLayoutPanel TLPSatir;
        private System.Windows.Forms.Panel panel23;
        private System.Windows.Forms.Panel panel11;
        private IsletmemButton BtnDuzenle;
        private System.Windows.Forms.Panel panel7;
        private IsletmemButton BtnRecete;
        private System.Windows.Forms.Panel panel24;
        private System.Windows.Forms.Panel panel29;
        private System.Windows.Forms.Label LblSatirAltBilgi;
        private System.Windows.Forms.Panel panel22;
        private System.Windows.Forms.Label LblSatirDetay;
        private System.Windows.Forms.Panel panel21;
        private System.Windows.Forms.Label LblSatirBaslik;
        private System.Windows.Forms.Panel PanelIcerik;
    }
}
