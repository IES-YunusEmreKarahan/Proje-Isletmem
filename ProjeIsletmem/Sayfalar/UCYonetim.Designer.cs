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
            this.PnlSekmeBar = new System.Windows.Forms.Panel();
            this.FLPSekmeler = new System.Windows.Forms.FlowLayoutPanel();
            this.BtnMenu = new IsletmemButton();
            this.BtnStok = new IsletmemButton();
            this.BtnMusteri = new IsletmemButton();
            this.PnlSayfaBaslik = new System.Windows.Forms.Panel();
            this.LblSayfaAciklama = new System.Windows.Forms.Label();
            this.LblSayfaBaslik = new System.Windows.Forms.Label();
            this.PnlBolumBaslikBar = new System.Windows.Forms.Panel();
            this.PnlEkleButon = new System.Windows.Forms.Panel();
            this.BtnEkle = new IsletmemButton();
            this.LblBolumBaslik = new System.Windows.Forms.Label();
            this.PnlListeDis = new System.Windows.Forms.Panel();
            this.PnlListeKart = new IsletmemPanel();
            this.PnlListeIcerik = new System.Windows.Forms.Panel();
            this.PnlOrnekSatir = new System.Windows.Forms.Panel();
            this.TlpOrnekSatir = new System.Windows.Forms.TableLayoutPanel();
            this.PnlOrnekSatirAksiyon = new System.Windows.Forms.Panel();
            this.PnlOrnekDuzenle = new System.Windows.Forms.Panel();
            this.BtnOrnekDuzenle = new IsletmemButton();
            this.PnlOrnekSatirBilgi = new System.Windows.Forms.Panel();
            this.PnlOrnekSatirAlt = new System.Windows.Forms.Panel();
            this.LblOrnekSatirAltBilgi = new System.Windows.Forms.Label();
            this.PnlOrnekSatirOrta = new System.Windows.Forms.Panel();
            this.LblOrnekSatirDetay = new System.Windows.Forms.Label();
            this.PnlOrnekSatirUst = new System.Windows.Forms.Panel();
            this.LblOrnekSatirBaslik = new System.Windows.Forms.Label();
            this.PnlIcerik = new System.Windows.Forms.Panel();
            this.PnlSekmeBar.SuspendLayout();
            this.FLPSekmeler.SuspendLayout();
            this.PnlSayfaBaslik.SuspendLayout();
            this.PnlBolumBaslikBar.SuspendLayout();
            this.PnlEkleButon.SuspendLayout();
            this.PnlListeDis.SuspendLayout();
            this.PnlListeKart.SuspendLayout();
            this.PnlListeIcerik.SuspendLayout();
            this.PnlOrnekSatir.SuspendLayout();
            this.TlpOrnekSatir.SuspendLayout();
            this.PnlOrnekSatirAksiyon.SuspendLayout();
            this.PnlOrnekDuzenle.SuspendLayout();
            this.PnlOrnekSatirBilgi.SuspendLayout();
            this.PnlOrnekSatirAlt.SuspendLayout();
            this.PnlOrnekSatirOrta.SuspendLayout();
            this.PnlOrnekSatirUst.SuspendLayout();
            this.PnlIcerik.SuspendLayout();
            this.SuspendLayout();
            // 
            // PnlSekmeBar
            // 
            this.PnlSekmeBar.Controls.Add(this.FLPSekmeler);
            this.PnlSekmeBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlSekmeBar.Location = new System.Drawing.Point(0, 75);
            this.PnlSekmeBar.Name = "PnlSekmeBar";
            this.PnlSekmeBar.Size = new System.Drawing.Size(975, 55);
            this.PnlSekmeBar.TabIndex = 9;
            // 
            // FLPSekmeler
            // 
            this.FLPSekmeler.Controls.Add(this.BtnMenu);
            this.FLPSekmeler.Controls.Add(this.BtnStok);
            this.FLPSekmeler.Controls.Add(this.BtnMusteri);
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
            // PnlSayfaBaslik
            // 
            this.PnlSayfaBaslik.Controls.Add(this.LblSayfaAciklama);
            this.PnlSayfaBaslik.Controls.Add(this.LblSayfaBaslik);
            this.PnlSayfaBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlSayfaBaslik.Location = new System.Drawing.Point(0, 0);
            this.PnlSayfaBaslik.Name = "PnlSayfaBaslik";
            this.PnlSayfaBaslik.Size = new System.Drawing.Size(975, 75);
            this.PnlSayfaBaslik.TabIndex = 8;
            // 
            // LblSayfaAciklama
            // 
            this.LblSayfaAciklama.AutoSize = true;
            this.LblSayfaAciklama.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.LblSayfaAciklama.Location = new System.Drawing.Point(28, 46);
            this.LblSayfaAciklama.Name = "LblSayfaAciklama";
            this.LblSayfaAciklama.Size = new System.Drawing.Size(163, 13);
            this.LblSayfaAciklama.TabIndex = 2;
            this.LblSayfaAciklama.Text = "Menü, stok ve müşteri kayıtları";
            // 
            // LblSayfaBaslik
            // 
            this.LblSayfaBaslik.AutoSize = true;
            this.LblSayfaBaslik.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblSayfaBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.LblSayfaBaslik.Location = new System.Drawing.Point(25, 15);
            this.LblSayfaBaslik.Name = "LblSayfaBaslik";
            this.LblSayfaBaslik.Size = new System.Drawing.Size(171, 30);
            this.LblSayfaBaslik.TabIndex = 1;
            this.LblSayfaBaslik.Text = "İşletme Yönetim";
            // 
            // PnlBolumBaslikBar
            // 
            this.PnlBolumBaslikBar.Controls.Add(this.PnlEkleButon);
            this.PnlBolumBaslikBar.Controls.Add(this.LblBolumBaslik);
            this.PnlBolumBaslikBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlBolumBaslikBar.Location = new System.Drawing.Point(0, 0);
            this.PnlBolumBaslikBar.Name = "PnlBolumBaslikBar";
            this.PnlBolumBaslikBar.Size = new System.Drawing.Size(975, 55);
            this.PnlBolumBaslikBar.TabIndex = 10;
            // 
            // PnlEkleButon
            // 
            this.PnlEkleButon.AutoSize = true;
            this.PnlEkleButon.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PnlEkleButon.Controls.Add(this.BtnEkle);
            this.PnlEkleButon.Dock = System.Windows.Forms.DockStyle.Right;
            this.PnlEkleButon.Location = new System.Drawing.Point(875, 0);
            this.PnlEkleButon.Name = "PnlEkleButon";
            this.PnlEkleButon.Padding = new System.Windows.Forms.Padding(0, 10, 20, 10);
            this.PnlEkleButon.Size = new System.Drawing.Size(100, 55);
            this.PnlEkleButon.TabIndex = 2;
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
            // PnlListeDis
            // 
            this.PnlListeDis.AutoSize = true;
            this.PnlListeDis.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PnlListeDis.Controls.Add(this.PnlListeKart);
            this.PnlListeDis.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlListeDis.Location = new System.Drawing.Point(0, 55);
            this.PnlListeDis.Margin = new System.Windows.Forms.Padding(0);
            this.PnlListeDis.Name = "PnlListeDis";
            this.PnlListeDis.Padding = new System.Windows.Forms.Padding(30, 10, 30, 10);
            this.PnlListeDis.Size = new System.Drawing.Size(975, 118);
            this.PnlListeDis.TabIndex = 11;
            // 
            // PnlListeKart
            // 
            this.PnlListeKart.AutoSize = true;
            this.PnlListeKart.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PnlListeKart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.PnlListeKart.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.PnlListeKart.BorderRadius = 15;
            this.PnlListeKart.Controls.Add(this.PnlListeIcerik);
            this.PnlListeKart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlListeKart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.PnlListeKart.Location = new System.Drawing.Point(30, 10);
            this.PnlListeKart.Name = "PnlListeKart";
            this.PnlListeKart.Padding = new System.Windows.Forms.Padding(7);
            this.PnlListeKart.Size = new System.Drawing.Size(915, 98);
            this.PnlListeKart.TabIndex = 0;
            // 
            // PnlListeIcerik
            // 
            this.PnlListeIcerik.AutoScroll = true;
            this.PnlListeIcerik.AutoSize = true;
            this.PnlListeIcerik.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PnlListeIcerik.Controls.Add(this.PnlOrnekSatir);
            this.PnlListeIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlListeIcerik.Location = new System.Drawing.Point(7, 7);
            this.PnlListeIcerik.Name = "PnlListeIcerik";
            this.PnlListeIcerik.Size = new System.Drawing.Size(901, 84);
            this.PnlListeIcerik.TabIndex = 11;
            // 
            // PnlOrnekSatir
            // 
            this.PnlOrnekSatir.AutoSize = true;
            this.PnlOrnekSatir.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PnlOrnekSatir.Controls.Add(this.TlpOrnekSatir);
            this.PnlOrnekSatir.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlOrnekSatir.Location = new System.Drawing.Point(0, 0);
            this.PnlOrnekSatir.Name = "PnlOrnekSatir";
            this.PnlOrnekSatir.Size = new System.Drawing.Size(901, 84);
            this.PnlOrnekSatir.TabIndex = 0;
            // 
            // TlpOrnekSatir
            // 
            this.TlpOrnekSatir.AutoSize = true;
            this.TlpOrnekSatir.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.TlpOrnekSatir.ColumnCount = 2;
            this.TlpOrnekSatir.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TlpOrnekSatir.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.TlpOrnekSatir.Controls.Add(this.PnlOrnekSatirAksiyon, 1, 0);
            this.TlpOrnekSatir.Controls.Add(this.PnlOrnekSatirBilgi, 0, 0);
            this.TlpOrnekSatir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TlpOrnekSatir.Location = new System.Drawing.Point(0, 0);
            this.TlpOrnekSatir.Name = "TlpOrnekSatir";
            this.TlpOrnekSatir.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.TlpOrnekSatir.RowCount = 1;
            this.TlpOrnekSatir.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TlpOrnekSatir.Size = new System.Drawing.Size(901, 84);
            this.TlpOrnekSatir.TabIndex = 0;
            // 
            // PnlOrnekSatirAksiyon
            // 
            this.PnlOrnekSatirAksiyon.Controls.Add(this.PnlOrnekDuzenle);
            this.PnlOrnekSatirAksiyon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlOrnekSatirAksiyon.Location = new System.Drawing.Point(806, 3);
            this.PnlOrnekSatirAksiyon.Name = "PnlOrnekSatirAksiyon";
            this.PnlOrnekSatirAksiyon.Padding = new System.Windows.Forms.Padding(5, 12, 5, 12);
            this.PnlOrnekSatirAksiyon.Size = new System.Drawing.Size(89, 78);
            this.PnlOrnekSatirAksiyon.TabIndex = 4;
            // 
            // PnlOrnekDuzenle
            // 
            this.PnlOrnekDuzenle.AutoSize = true;
            this.PnlOrnekDuzenle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PnlOrnekDuzenle.Controls.Add(this.BtnOrnekDuzenle);
            this.PnlOrnekDuzenle.Dock = System.Windows.Forms.DockStyle.Right;
            this.PnlOrnekDuzenle.Location = new System.Drawing.Point(14, 12);
            this.PnlOrnekDuzenle.Name = "PnlOrnekDuzenle";
            this.PnlOrnekDuzenle.Padding = new System.Windows.Forms.Padding(0, 10, 5, 10);
            this.PnlOrnekDuzenle.Size = new System.Drawing.Size(75, 54);
            this.PnlOrnekDuzenle.TabIndex = 4;
            // 
            // BtnOrnekDuzenle
            // 
            this.BtnOrnekDuzenle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.BtnOrnekDuzenle.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.BtnOrnekDuzenle.BorderRadius = 5;
            this.BtnOrnekDuzenle.BorderSize = 2;
            this.BtnOrnekDuzenle.Dock = System.Windows.Forms.DockStyle.Right;
            this.BtnOrnekDuzenle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnOrnekDuzenle.FlatAppearance.BorderSize = 0;
            this.BtnOrnekDuzenle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnOrnekDuzenle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnOrnekDuzenle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnOrnekDuzenle.IconChar = FontAwesome.Sharp.IconChar.None;
            this.BtnOrnekDuzenle.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnOrnekDuzenle.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnOrnekDuzenle.IconSize = 20;
            this.BtnOrnekDuzenle.Location = new System.Drawing.Point(0, 10);
            this.BtnOrnekDuzenle.Margin = new System.Windows.Forms.Padding(0);
            this.BtnOrnekDuzenle.Name = "BtnOrnekDuzenle";
            this.BtnOrnekDuzenle.Size = new System.Drawing.Size(70, 34);
            this.BtnOrnekDuzenle.TabIndex = 3;
            this.BtnOrnekDuzenle.Text = "Düzenle";
            this.BtnOrnekDuzenle.UseVisualStyleBackColor = false;
            // 
            // PnlOrnekSatirBilgi
            // 
            this.PnlOrnekSatirBilgi.AutoSize = true;
            this.PnlOrnekSatirBilgi.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PnlOrnekSatirBilgi.Controls.Add(this.PnlOrnekSatirAlt);
            this.PnlOrnekSatirBilgi.Controls.Add(this.PnlOrnekSatirOrta);
            this.PnlOrnekSatirBilgi.Controls.Add(this.PnlOrnekSatirUst);
            this.PnlOrnekSatirBilgi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlOrnekSatirBilgi.Location = new System.Drawing.Point(3, 3);
            this.PnlOrnekSatirBilgi.Name = "PnlOrnekSatirBilgi";
            this.PnlOrnekSatirBilgi.Size = new System.Drawing.Size(722, 78);
            this.PnlOrnekSatirBilgi.TabIndex = 1;
            // 
            // PnlOrnekSatirAlt
            // 
            this.PnlOrnekSatirAlt.AutoSize = true;
            this.PnlOrnekSatirAlt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PnlOrnekSatirAlt.Controls.Add(this.LblOrnekSatirAltBilgi);
            this.PnlOrnekSatirAlt.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlOrnekSatirAlt.Location = new System.Drawing.Point(0, 44);
            this.PnlOrnekSatirAlt.Name = "PnlOrnekSatirAlt";
            this.PnlOrnekSatirAlt.Padding = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.PnlOrnekSatirAlt.Size = new System.Drawing.Size(722, 22);
            this.PnlOrnekSatirAlt.TabIndex = 14;
            // 
            // LblOrnekSatirAltBilgi
            // 
            this.LblOrnekSatirAltBilgi.AutoSize = true;
            this.LblOrnekSatirAltBilgi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.LblOrnekSatirAltBilgi.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblOrnekSatirAltBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.LblOrnekSatirAltBilgi.Location = new System.Drawing.Point(5, 5);
            this.LblOrnekSatirAltBilgi.Margin = new System.Windows.Forms.Padding(0);
            this.LblOrnekSatirAltBilgi.Name = "LblOrnekSatirAltBilgi";
            this.LblOrnekSatirAltBilgi.Padding = new System.Windows.Forms.Padding(5, 0, 0, 5);
            this.LblOrnekSatirAltBilgi.Size = new System.Drawing.Size(145, 17);
            this.LblOrnekSatirAltBilgi.TabIndex = 11;
            this.LblOrnekSatirAltBilgi.Text = "Domates, Fesleğen, Zeytinyağı";
            // 
            // PnlOrnekSatirOrta
            // 
            this.PnlOrnekSatirOrta.AutoSize = true;
            this.PnlOrnekSatirOrta.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PnlOrnekSatirOrta.Controls.Add(this.LblOrnekSatirDetay);
            this.PnlOrnekSatirOrta.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlOrnekSatirOrta.Location = new System.Drawing.Point(0, 22);
            this.PnlOrnekSatirOrta.Name = "PnlOrnekSatirOrta";
            this.PnlOrnekSatirOrta.Padding = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.PnlOrnekSatirOrta.Size = new System.Drawing.Size(722, 22);
            this.PnlOrnekSatirOrta.TabIndex = 13;
            // 
            // LblOrnekSatirDetay
            // 
            this.LblOrnekSatirDetay.AutoSize = true;
            this.LblOrnekSatirDetay.Dock = System.Windows.Forms.DockStyle.Top;
            this.LblOrnekSatirDetay.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblOrnekSatirDetay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.LblOrnekSatirDetay.Location = new System.Drawing.Point(5, 5);
            this.LblOrnekSatirDetay.Margin = new System.Windows.Forms.Padding(0);
            this.LblOrnekSatirDetay.Name = "LblOrnekSatirDetay";
            this.LblOrnekSatirDetay.Padding = new System.Windows.Forms.Padding(5, 0, 0, 5);
            this.LblOrnekSatirDetay.Size = new System.Drawing.Size(136, 17);
            this.LblOrnekSatirDetay.TabIndex = 12;
            this.LblOrnekSatirDetay.Text = "Başlangıçlar - MG01 - ₺420,00";
            // 
            // PnlOrnekSatirUst
            // 
            this.PnlOrnekSatirUst.AutoSize = true;
            this.PnlOrnekSatirUst.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PnlOrnekSatirUst.Controls.Add(this.LblOrnekSatirBaslik);
            this.PnlOrnekSatirUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlOrnekSatirUst.Location = new System.Drawing.Point(0, 0);
            this.PnlOrnekSatirUst.Name = "PnlOrnekSatirUst";
            this.PnlOrnekSatirUst.Padding = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.PnlOrnekSatirUst.Size = new System.Drawing.Size(722, 22);
            this.PnlOrnekSatirUst.TabIndex = 12;
            // 
            // LblOrnekSatirBaslik
            // 
            this.LblOrnekSatirBaslik.AutoSize = true;
            this.LblOrnekSatirBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.LblOrnekSatirBaslik.Font = new System.Drawing.Font("Segoe UI Variable Display", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblOrnekSatirBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.LblOrnekSatirBaslik.Location = new System.Drawing.Point(5, 5);
            this.LblOrnekSatirBaslik.Margin = new System.Windows.Forms.Padding(8);
            this.LblOrnekSatirBaslik.Name = "LblOrnekSatirBaslik";
            this.LblOrnekSatirBaslik.Size = new System.Drawing.Size(53, 17);
            this.LblOrnekSatirBaslik.TabIndex = 10;
            this.LblOrnekSatirBaslik.Text = "Burrata";
            // 
            // PnlIcerik
            // 
            this.PnlIcerik.Controls.Add(this.PnlListeDis);
            this.PnlIcerik.Controls.Add(this.PnlBolumBaslikBar);
            this.PnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlIcerik.Location = new System.Drawing.Point(0, 130);
            this.PnlIcerik.Name = "PnlIcerik";
            this.PnlIcerik.Size = new System.Drawing.Size(975, 425);
            this.PnlIcerik.TabIndex = 10;
            // 
            // UCYonetim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.Controls.Add(this.PnlIcerik);
            this.Controls.Add(this.PnlSekmeBar);
            this.Controls.Add(this.PnlSayfaBaslik);
            this.Name = "UCYonetim";
            this.Size = new System.Drawing.Size(975, 555);
            this.PnlSekmeBar.ResumeLayout(false);
            this.FLPSekmeler.ResumeLayout(false);
            this.PnlSayfaBaslik.ResumeLayout(false);
            this.PnlSayfaBaslik.PerformLayout();
            this.PnlBolumBaslikBar.ResumeLayout(false);
            this.PnlBolumBaslikBar.PerformLayout();
            this.PnlEkleButon.ResumeLayout(false);
            this.PnlListeDis.ResumeLayout(false);
            this.PnlListeDis.PerformLayout();
            this.PnlListeKart.ResumeLayout(false);
            this.PnlListeKart.PerformLayout();
            this.PnlListeIcerik.ResumeLayout(false);
            this.PnlListeIcerik.PerformLayout();
            this.PnlOrnekSatir.ResumeLayout(false);
            this.PnlOrnekSatir.PerformLayout();
            this.TlpOrnekSatir.ResumeLayout(false);
            this.TlpOrnekSatir.PerformLayout();
            this.PnlOrnekSatirAksiyon.ResumeLayout(false);
            this.PnlOrnekSatirAksiyon.PerformLayout();
            this.PnlOrnekDuzenle.ResumeLayout(false);
            this.PnlOrnekSatirBilgi.ResumeLayout(false);
            this.PnlOrnekSatirBilgi.PerformLayout();
            this.PnlOrnekSatirAlt.ResumeLayout(false);
            this.PnlOrnekSatirAlt.PerformLayout();
            this.PnlOrnekSatirOrta.ResumeLayout(false);
            this.PnlOrnekSatirOrta.PerformLayout();
            this.PnlOrnekSatirUst.ResumeLayout(false);
            this.PnlOrnekSatirUst.PerformLayout();
            this.PnlIcerik.ResumeLayout(false);
            this.PnlIcerik.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PnlSekmeBar;
        private System.Windows.Forms.FlowLayoutPanel FLPSekmeler;
        private IsletmemButton BtnStok;
        private IsletmemButton BtnMenu;
        private System.Windows.Forms.Panel PnlSayfaBaslik;
        private System.Windows.Forms.Label LblSayfaAciklama;
        private System.Windows.Forms.Label LblSayfaBaslik;
        private IsletmemButton BtnMusteri;
        private System.Windows.Forms.Panel PnlBolumBaslikBar;
        private System.Windows.Forms.Panel PnlEkleButon;
        private IsletmemButton BtnEkle;
        private System.Windows.Forms.Label LblBolumBaslik;
        private System.Windows.Forms.Panel PnlListeDis;
        private IsletmemPanel PnlListeKart;
        private System.Windows.Forms.Panel PnlListeIcerik;
        private System.Windows.Forms.Panel PnlOrnekSatir;
        private System.Windows.Forms.TableLayoutPanel TlpOrnekSatir;
        private System.Windows.Forms.Panel PnlOrnekSatirAksiyon;
        private System.Windows.Forms.Panel PnlOrnekDuzenle;
        private IsletmemButton BtnOrnekDuzenle;
        private System.Windows.Forms.Panel PnlOrnekSatirBilgi;
        private System.Windows.Forms.Panel PnlOrnekSatirAlt;
        private System.Windows.Forms.Label LblOrnekSatirAltBilgi;
        private System.Windows.Forms.Panel PnlOrnekSatirOrta;
        private System.Windows.Forms.Label LblOrnekSatirDetay;
        private System.Windows.Forms.Panel PnlOrnekSatirUst;
        private System.Windows.Forms.Label LblOrnekSatirBaslik;
        private System.Windows.Forms.Panel PnlIcerik;
    }
}
