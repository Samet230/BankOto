using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using System.Drawing;

namespace BankaOto
{
    partial class MusteriForm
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

        private void InitializeComponent()
        {
            // Header Panel
            this.panelHeader = new DevExpress.XtraEditors.PanelControl();
            this.lblWelcome = new DevExpress.XtraEditors.LabelControl();
            this.lblBakiyeLabel = new DevExpress.XtraEditors.LabelControl();
            this.lblBakiye = new DevExpress.XtraEditors.LabelControl();
            this.lblMusteriNo = new DevExpress.XtraEditors.LabelControl();
            this.btnCikis = new DevExpress.XtraEditors.SimpleButton();
            this.btnTema = new DevExpress.XtraEditors.SimpleButton();
            
            // Para İşlemleri
            this.grpParaIslem = new DevExpress.XtraEditors.GroupControl();
            this.lblTutar = new DevExpress.XtraEditors.LabelControl();
            this.txtTutar = new DevExpress.XtraEditors.TextEdit();
            this.btnYatir = new DevExpress.XtraEditors.SimpleButton();
            this.btnCek = new DevExpress.XtraEditors.SimpleButton();
            
            // Havale
            this.grpHavale = new DevExpress.XtraEditors.GroupControl();
            this.lblHedef = new DevExpress.XtraEditors.LabelControl();
            this.txtHedefNo = new DevExpress.XtraEditors.TextEdit();
            this.btnHavale = new DevExpress.XtraEditors.SimpleButton();

            // Son İşlemler Paneli (YENİ)
            this.grpSonIslemler = new DevExpress.XtraEditors.GroupControl();
            this.gridSonIslemler = new DevExpress.XtraGrid.GridControl();
            this.gridViewSonIslemler = new DevExpress.XtraGrid.Views.Grid.GridView();

            // Döviz Kurları Paneli (YENİ)
            this.grpDoviz = new DevExpress.XtraEditors.GroupControl();
            this.lblUSD = new DevExpress.XtraEditors.LabelControl();
            this.lblEUR = new DevExpress.XtraEditors.LabelControl();
            this.lblAltin = new DevExpress.XtraEditors.LabelControl();

            // Fatura Ödeme Paneli (YENİ)
            this.grpFatura = new DevExpress.XtraEditors.GroupControl();
            this.cmbFaturaTipi = new DevExpress.XtraEditors.ComboBoxEdit();
            this.txtFaturaTutar = new DevExpress.XtraEditors.TextEdit();
            this.btnFaturaOde = new DevExpress.XtraEditors.SimpleButton();

            // Hesap İşlemleri
            this.grpHesap = new DevExpress.XtraEditors.GroupControl();
            this.btnGecmis = new DevExpress.XtraEditors.SimpleButton();
            this.btnSifreDegistir = new DevExpress.XtraEditors.SimpleButton();

            ((System.ComponentModel.ISupportInitialize)(this.panelHeader)).BeginInit();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpParaIslem)).BeginInit();
            this.grpParaIslem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpHavale)).BeginInit();
            this.grpHavale.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpSonIslemler)).BeginInit();
            this.grpSonIslemler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSonIslemler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewSonIslemler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpHesap)).BeginInit();
            this.grpHesap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtTutar.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHedefNo.Properties)).BeginInit();
            this.SuspendLayout();

            // 
            // panelHeader - Gradient mavi başlık
            // 
            this.panelHeader.Appearance.BackColor = Color.FromArgb(41, 128, 185);
            this.panelHeader.Appearance.BackColor2 = Color.FromArgb(52, 152, 219);
            this.panelHeader.Appearance.Options.UseBackColor = true;
            this.panelHeader.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelHeader.Controls.Add(this.lblWelcome);
            this.panelHeader.Controls.Add(this.lblBakiyeLabel);
            this.panelHeader.Controls.Add(this.lblBakiye);
            this.panelHeader.Controls.Add(this.lblMusteriNo);
            this.panelHeader.Controls.Add(this.btnCikis);
            this.panelHeader.Controls.Add(this.btnTema);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Size = new Size(1300, 160);

            // 
            // lblWelcome
            // 
            this.lblWelcome.Appearance.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblWelcome.Appearance.ForeColor = Color.White;
            this.lblWelcome.Appearance.Options.UseFont = true;
            this.lblWelcome.Appearance.Options.UseForeColor = true;
            this.lblWelcome.Location = new Point(30, 15);
            this.lblWelcome.Text = "Hos Geldiniz";

            // 
            // lblMusteriNo
            // 
            this.lblMusteriNo.Appearance.Font = new Font("Segoe UI", 10F);
            this.lblMusteriNo.Appearance.ForeColor = Color.FromArgb(200, 230, 255);
            this.lblMusteriNo.Appearance.Options.UseFont = true;
            this.lblMusteriNo.Appearance.Options.UseForeColor = true;
            this.lblMusteriNo.Location = new Point(30, 50);
            this.lblMusteriNo.Text = "Musteri No: ####";

            // 
            // lblBakiyeLabel
            // 
            this.lblBakiyeLabel.Appearance.Font = new Font("Segoe UI", 11F);
            this.lblBakiyeLabel.Appearance.ForeColor = Color.FromArgb(200, 230, 255);
            this.lblBakiyeLabel.Appearance.Options.UseFont = true;
            this.lblBakiyeLabel.Appearance.Options.UseForeColor = true;
            this.lblBakiyeLabel.Location = new Point(30, 85);
            this.lblBakiyeLabel.Text = "Mevcut Bakiyeniz:";

            // 
            // lblBakiye
            // 
            this.lblBakiye.Appearance.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            this.lblBakiye.Appearance.ForeColor = Color.White;
            this.lblBakiye.Appearance.Options.UseFont = true;
            this.lblBakiye.Appearance.Options.UseForeColor = true;
            this.lblBakiye.Location = new Point(30, 110);
            this.lblBakiye.Text = "0,00 TL";

            // 
            // btnCikis
            // 
            this.btnCikis.Appearance.BackColor = Color.FromArgb(231, 76, 60);
            this.btnCikis.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCikis.Appearance.ForeColor = Color.White;
            this.btnCikis.Appearance.Options.UseBackColor = true;
            this.btnCikis.Appearance.Options.UseFont = true;
            this.btnCikis.Appearance.Options.UseForeColor = true;
            this.btnCikis.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnCikis.Location = new Point(1150, 30);
            this.btnCikis.Size = new Size(120, 40);
            this.btnCikis.Text = "🚪 Çıkış";
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);

            // 
            // btnTema - Tema Değiştir
            // 
            this.btnTema.Appearance.BackColor = Color.FromArgb(52, 73, 94);
            this.btnTema.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnTema.Appearance.ForeColor = Color.White;
            this.btnTema.Appearance.Options.UseBackColor = true;
            this.btnTema.Appearance.Options.UseFont = true;
            this.btnTema.Appearance.Options.UseForeColor = true;
            this.btnTema.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnTema.Location = new Point(1150, 80);
            this.btnTema.Size = new Size(120, 40);
            this.btnTema.Text = "☀️ Light";
            this.btnTema.Click += new System.EventHandler(this.btnTema_Click);

            // 
            // grpParaIslem - Para İşlemleri Kartı
            // 
            this.grpParaIslem.Appearance.BackColor = Color.White;
            this.grpParaIslem.Appearance.Options.UseBackColor = true;
            this.grpParaIslem.AppearanceCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.grpParaIslem.AppearanceCaption.ForeColor = Color.FromArgb(52, 73, 94);
            this.grpParaIslem.AppearanceCaption.Options.UseFont = true;
            this.grpParaIslem.AppearanceCaption.Options.UseForeColor = true;
            this.grpParaIslem.Controls.Add(this.lblTutar);
            this.grpParaIslem.Controls.Add(this.txtTutar);
            this.grpParaIslem.Controls.Add(this.btnYatir);
            this.grpParaIslem.Controls.Add(this.btnCek);
            this.grpParaIslem.Location = new Point(40, 180);
            this.grpParaIslem.Size = new Size(380, 240);
            this.grpParaIslem.Text = "💰 Para İşlemleri";

            // 
            // lblTutar
            // 
            this.lblTutar.Appearance.Font = new Font("Segoe UI", 10F);
            this.lblTutar.Appearance.ForeColor = Color.Gray;
            this.lblTutar.Appearance.Options.UseFont = true;
            this.lblTutar.Appearance.Options.UseForeColor = true;
            this.lblTutar.Location = new Point(20, 40);
            this.lblTutar.Text = "İşlem Tutarı (₺)";

            // 
            // txtTutar
            // 
            this.txtTutar.Location = new Point(20, 65);
            this.txtTutar.Properties.Appearance.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.txtTutar.Properties.Appearance.ForeColor = Color.FromArgb(41, 128, 185);
            this.txtTutar.Properties.Appearance.Options.UseFont = true;
            this.txtTutar.Properties.Appearance.Options.UseForeColor = true;
            this.txtTutar.Properties.NullValuePrompt = "0,00";
            this.txtTutar.Properties.NullValuePromptShowForEmptyValue = true;
            this.txtTutar.Size = new Size(310, 45);

            // 
            // btnYatir
            // 
            this.btnYatir.Appearance.BackColor = Color.FromArgb(39, 174, 96);
            this.btnYatir.Appearance.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnYatir.Appearance.ForeColor = Color.White;
            this.btnYatir.Appearance.Options.UseBackColor = true;
            this.btnYatir.Appearance.Options.UseFont = true;
            this.btnYatir.Appearance.Options.UseForeColor = true;
            this.btnYatir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnYatir.Location = new Point(20, 150);
            this.btnYatir.Size = new Size(160, 60);
            this.btnYatir.Text = "⬆️ YATIR";
            this.btnYatir.Click += new System.EventHandler(this.btnYatir_Click);

            // 
            // btnCek
            // 
            this.btnCek.Appearance.BackColor = Color.FromArgb(231, 76, 60);
            this.btnCek.Appearance.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnCek.Appearance.ForeColor = Color.White;
            this.btnCek.Appearance.Options.UseBackColor = true;
            this.btnCek.Appearance.Options.UseFont = true;
            this.btnCek.Appearance.Options.UseForeColor = true;
            this.btnCek.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnCek.Location = new Point(200, 150);
            this.btnCek.Size = new Size(160, 60);
            this.btnCek.Text = "⬇️ ÇEK";
            this.btnCek.Click += new System.EventHandler(this.btnCek_Click);

            // 
            // grpHavale - Havale Kartı
            // 
            this.grpHavale.Appearance.BackColor = Color.White;
            this.grpHavale.Appearance.Options.UseBackColor = true;
            this.grpHavale.AppearanceCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.grpHavale.AppearanceCaption.ForeColor = Color.FromArgb(52, 73, 94);
            this.grpHavale.AppearanceCaption.Options.UseFont = true;
            this.grpHavale.AppearanceCaption.Options.UseForeColor = true;
            this.grpHavale.Controls.Add(this.lblHedef);
            this.grpHavale.Controls.Add(this.txtHedefNo);
            this.grpHavale.Controls.Add(this.btnHavale);
            this.grpHavale.Location = new Point(440, 180);
            this.grpHavale.Size = new Size(380, 240);
            this.grpHavale.Text = "📤 Havale / EFT";

            // 
            // lblHedef
            // 
            this.lblHedef.Appearance.Font = new Font("Segoe UI", 10F);
            this.lblHedef.Appearance.ForeColor = Color.Gray;
            this.lblHedef.Appearance.Options.UseFont = true;
            this.lblHedef.Appearance.Options.UseForeColor = true;
            this.lblHedef.Location = new Point(20, 40);
            this.lblHedef.Text = "Alıcı Müşteri Numarası";

            // 
            // txtHedefNo
            // 
            this.txtHedefNo.Location = new Point(20, 65);
            this.txtHedefNo.Properties.Appearance.Font = new Font("Segoe UI", 14F);
            this.txtHedefNo.Properties.Appearance.Options.UseFont = true;
            this.txtHedefNo.Properties.NullValuePrompt = "Müşteri No girin";
            this.txtHedefNo.Properties.NullValuePromptShowForEmptyValue = true;
            this.txtHedefNo.Size = new Size(340, 36);

            // 
            // btnHavale
            // 
            this.btnHavale.Appearance.BackColor = Color.FromArgb(52, 152, 219);
            this.btnHavale.Appearance.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.btnHavale.Appearance.ForeColor = Color.White;
            this.btnHavale.Appearance.Options.UseBackColor = true;
            this.btnHavale.Appearance.Options.UseFont = true;
            this.btnHavale.Appearance.Options.UseForeColor = true;
            this.btnHavale.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnHavale.Location = new Point(20, 150);
            this.btnHavale.Size = new Size(340, 60);
            this.btnHavale.Text = "💸 HAVALE YAP";
            this.btnHavale.Click += new System.EventHandler(this.btnHavale_Click);

            // 
            // grpSonIslemler - Son İşlemler Paneli (YENİ)
            // 
            this.grpSonIslemler.Appearance.BackColor = Color.White;
            this.grpSonIslemler.Appearance.Options.UseBackColor = true;
            this.grpSonIslemler.AppearanceCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.grpSonIslemler.AppearanceCaption.ForeColor = Color.FromArgb(155, 89, 182);
            this.grpSonIslemler.AppearanceCaption.Options.UseFont = true;
            this.grpSonIslemler.AppearanceCaption.Options.UseForeColor = true;
            this.grpSonIslemler.Controls.Add(this.gridSonIslemler);
            this.grpSonIslemler.Location = new Point(840, 180);
            this.grpSonIslemler.Size = new Size(420, 580);
            this.grpSonIslemler.Text = "📋 Son 5 İşlem";

            // 
            // gridSonIslemler
            // 
            this.gridSonIslemler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridSonIslemler.MainView = this.gridViewSonIslemler;
            this.gridSonIslemler.Location = new Point(2, 25);
            this.gridSonIslemler.Size = new Size(416, 553);

            // 
            // gridViewSonIslemler
            // 
            this.gridViewSonIslemler.OptionsBehavior.Editable = false;
            this.gridViewSonIslemler.OptionsView.ShowGroupPanel = false;
            this.gridViewSonIslemler.OptionsView.ShowColumnHeaders = true;
            // Emoji icin daha buyuk satir yuksekligi
            this.gridViewSonIslemler.Appearance.Row.Font = new Font("Segoe UI", 9F);
            this.gridViewSonIslemler.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.gridViewSonIslemler.RowHeight = 32; // Emoji icin yeterli ve kompakt yükseklik

            // 
            // grpDoviz - Döviz Kurları Paneli
            // 
            this.grpDoviz.Appearance.BackColor = Color.FromArgb(44, 62, 80);
            this.grpDoviz.Appearance.Options.UseBackColor = true;
            this.grpDoviz.AppearanceCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.grpDoviz.AppearanceCaption.ForeColor = Color.FromArgb(241, 196, 15);
            this.grpDoviz.AppearanceCaption.Options.UseFont = true;
            this.grpDoviz.AppearanceCaption.Options.UseForeColor = true;
            this.grpDoviz.Controls.Add(this.lblUSD);
            this.grpDoviz.Controls.Add(this.lblEUR);
            this.grpDoviz.Controls.Add(this.lblAltin);
            // Doviz paneli Hesap Islemleri ve Fatura'nin altinda
            this.grpDoviz.Location = new Point(40, 600);
            this.grpDoviz.Size = new Size(780, 80);
            this.grpDoviz.Text = "Döviz Kurları (Canlı)";

            // 
            // lblUSD
            // 
            this.lblUSD.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblUSD.Appearance.ForeColor = Color.FromArgb(46, 204, 113);
            this.lblUSD.Appearance.Options.UseFont = true;
            this.lblUSD.Appearance.Options.UseForeColor = true;
            this.lblUSD.Location = new Point(20, 50);
            this.lblUSD.Text = "USD: Yukleniyor...";

            // 
            // lblEUR
            // 
            this.lblEUR.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblEUR.Appearance.ForeColor = Color.FromArgb(52, 152, 219);
            this.lblEUR.Appearance.Options.UseFont = true;
            this.lblEUR.Appearance.Options.UseForeColor = true;
            this.lblEUR.Location = new Point(280, 50);
            this.lblEUR.Text = "EUR: Yukleniyor...";

            // 
            // 
            // lblAltin
            // 

            this.lblAltin.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblAltin.Appearance.ForeColor = Color.FromArgb(241, 196, 15); // Altın sarısı
            this.lblAltin.Appearance.Options.UseFont = true;
            this.lblAltin.Appearance.Options.UseForeColor = true;
            this.lblAltin.Location = new Point(540, 50);
            this.lblAltin.Text = "ALTIN: Yukleniyor...";

            // 
            // grpFatura - Fatura Ödeme Paneli
            // 
            this.grpFatura.Appearance.BackColor = Color.White;
            this.grpFatura.Appearance.Options.UseBackColor = true;
            this.grpFatura.AppearanceCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.grpFatura.AppearanceCaption.ForeColor = Color.FromArgb(230, 126, 34);
            this.grpFatura.AppearanceCaption.Options.UseFont = true;
            this.grpFatura.AppearanceCaption.Options.UseForeColor = true;
            this.grpFatura.Controls.Add(this.cmbFaturaTipi);
            this.grpFatura.Controls.Add(this.txtFaturaTutar);
            this.grpFatura.Controls.Add(this.btnFaturaOde);
            // Panel boyutunu buyuttum - buton sigsin diye
            // Fatura paneli Hesap Islemleri'nin saginda
            this.grpFatura.Location = new Point(440, 440);
            this.grpFatura.Size = new Size(380, 140);
            this.grpFatura.Text = "Fatura Odeme";

            //
            // cmbFaturaTipi
            //
            this.cmbFaturaTipi.Location = new Point(20, 40);
            this.cmbFaturaTipi.Properties.Appearance.Font = new Font("Segoe UI", 10F);
            this.cmbFaturaTipi.Properties.Appearance.Options.UseFont = true;
            // Emoji simgeleri
            this.cmbFaturaTipi.Properties.Items.AddRange(new object[] {
                "💡 Elektrik",
                "💧 Su",
                "🔥 Doğalgaz",
                "🌐 İnternet",
                "📱 Telefon"});
            this.cmbFaturaTipi.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbFaturaTipi.Properties.DropDownRows = 5;
            // Daha geniş boyut - tüm yazı görünsün
            this.cmbFaturaTipi.Size = new Size(200, 30);
            this.cmbFaturaTipi.SelectedIndex = 0;

            // 
            // txtFaturaTutar
            // 
            this.txtFaturaTutar.Location = new Point(20, 80);
            this.txtFaturaTutar.Properties.Appearance.Font = new Font("Segoe UI", 11F);
            this.txtFaturaTutar.Properties.Appearance.Options.UseFont = true;
            this.txtFaturaTutar.Properties.NullValuePrompt = "Tutar (TL)";
            this.txtFaturaTutar.Properties.NullValuePromptShowForEmptyValue = true;
            this.txtFaturaTutar.Size = new Size(160, 30);

            // 
            // btnFaturaOde
            // 
            this.btnFaturaOde.Appearance.BackColor = Color.FromArgb(230, 126, 34);
            this.btnFaturaOde.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnFaturaOde.Appearance.ForeColor = Color.White;
            this.btnFaturaOde.Appearance.Options.UseBackColor = true;
            this.btnFaturaOde.Appearance.Options.UseFont = true;
            this.btnFaturaOde.Appearance.Options.UseForeColor = true;
            this.btnFaturaOde.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            // Buton konumu ve boyutu duzeltildi - sagda
            this.btnFaturaOde.Location = new Point(230, 40);
            this.btnFaturaOde.Size = new Size(130, 60);
            this.btnFaturaOde.Text = "ÖDE";
            this.btnFaturaOde.Click += new System.EventHandler(this.btnFaturaOde_Click);

            // 
            // grpHesap - Hesap İşlemleri
            // 
            this.grpHesap.Appearance.BackColor = Color.White;
            this.grpHesap.Appearance.Options.UseBackColor = true;
            this.grpHesap.AppearanceCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.grpHesap.AppearanceCaption.ForeColor = Color.FromArgb(142, 68, 173);
            this.grpHesap.AppearanceCaption.Options.UseFont = true;
            this.grpHesap.AppearanceCaption.Options.UseForeColor = true;
            this.grpHesap.Controls.Add(this.btnGecmis);
            this.grpHesap.Controls.Add(this.btnSifreDegistir);
            this.grpHesap.Location = new Point(40, 440);
            this.grpHesap.Size = new Size(380, 140);
            this.grpHesap.Text = "Hesap Islemleri";

            // 
            // btnGecmis
            // 
            this.btnGecmis.Appearance.BackColor = Color.FromArgb(155, 89, 182);
            this.btnGecmis.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnGecmis.Appearance.ForeColor = Color.White;
            this.btnGecmis.Appearance.Options.UseBackColor = true;
            this.btnGecmis.Appearance.Options.UseFont = true;
            this.btnGecmis.Appearance.Options.UseForeColor = true;
            this.btnGecmis.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnGecmis.Location = new Point(20, 60);
            this.btnGecmis.Size = new Size(340, 50);
            this.btnGecmis.Text = "📜 Tüm İşlem Geçmişi";
            this.btnGecmis.Click += new System.EventHandler(this.btnGecmis_Click);

            // 
            // btnSifreDegistir
            // 
            // btnSifreDegistir
            // 
            this.btnSifreDegistir.Appearance.BackColor = Color.FromArgb(241, 196, 15);
            this.btnSifreDegistir.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnSifreDegistir.Appearance.ForeColor = Color.FromArgb(44, 62, 80);
            this.btnSifreDegistir.Appearance.Options.UseBackColor = true;
            this.btnSifreDegistir.Appearance.Options.UseFont = true;
            this.btnSifreDegistir.Appearance.Options.UseForeColor = true;
            this.btnSifreDegistir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            // Eski yer: 260, 35. 220x40
            // Bunu Asistan butonu ile çakışmaması için veya yer olmadığı için kaldırmamalıyız.
            // Grubu 2'ye böldük: Gecmis ve SifreDegistir.
            // grpHesap artık 380 genişliğinde.
            // btnGecmis 20,60,340,50 dedik.
            // Sifre değiştir butonunu nereye koyacağız?
            // Belki grpHesap 2 buton alt alta?
            // btnGecmis: 20, 35, 340, 40
            // btnSifre: 20, 85, 340, 40
            // grpHesap yükseklik 140 yeterli.
            // Düzeltiyorum:
            // btnGecmis
            this.btnGecmis.Location = new Point(20, 35);
            this.btnGecmis.Size = new Size(340, 40);
            
            this.btnSifreDegistir.Location = new Point(20, 85);
            this.btnSifreDegistir.Size = new Size(340, 40);
            this.btnSifreDegistir.Text = "🔐 Şifre Değiştir";
            this.btnSifreDegistir.Click += new System.EventHandler(this.btnSifreDegistir_Click);

            // 
            // MusteriForm
            // 
            this.Appearance.BackColor = Color.FromArgb(240, 244, 248);
            this.Appearance.Options.UseBackColor = true;
            // Form boyutu - tum paneller sigsin diye
            this.ClientSize = new Size(1300, 800);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.grpParaIslem);
            this.Controls.Add(this.grpHavale);
            this.Controls.Add(this.grpSonIslemler);
            this.Controls.Add(this.grpDoviz);
            this.Controls.Add(this.grpFatura);
            this.Controls.Add(this.grpHesap);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MusteriForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Müşteri Paneli";
            this.Load += new System.EventHandler(this.MusteriForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.panelHeader)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpParaIslem)).EndInit();
            this.grpParaIslem.ResumeLayout(false);
            this.grpParaIslem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpHavale)).EndInit();
            this.grpHavale.ResumeLayout(false);
            this.grpHavale.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpSonIslemler)).EndInit();
            this.grpSonIslemler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridSonIslemler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewSonIslemler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpHesap)).EndInit();
            this.grpHesap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtTutar.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHedefNo.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        private DevExpress.XtraEditors.PanelControl panelHeader;
        private DevExpress.XtraEditors.LabelControl lblWelcome;
        private DevExpress.XtraEditors.LabelControl lblBakiyeLabel;
        private DevExpress.XtraEditors.LabelControl lblBakiye;
        private DevExpress.XtraEditors.LabelControl lblMusteriNo;
        private DevExpress.XtraEditors.SimpleButton btnCikis;
        private DevExpress.XtraEditors.GroupControl grpParaIslem;
        private DevExpress.XtraEditors.LabelControl lblTutar;
        private DevExpress.XtraEditors.TextEdit txtTutar;
        private DevExpress.XtraEditors.SimpleButton btnYatir;
        private DevExpress.XtraEditors.SimpleButton btnCek;
        private DevExpress.XtraEditors.GroupControl grpHavale;
        private DevExpress.XtraEditors.LabelControl lblHedef;
        private DevExpress.XtraEditors.TextEdit txtHedefNo;
        private DevExpress.XtraEditors.SimpleButton btnHavale;
        private DevExpress.XtraEditors.GroupControl grpSonIslemler;
        private DevExpress.XtraGrid.GridControl gridSonIslemler;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewSonIslemler;
        private DevExpress.XtraEditors.GroupControl grpHesap;
        private DevExpress.XtraEditors.SimpleButton btnGecmis;
        private DevExpress.XtraEditors.SimpleButton btnSifreDegistir;
        private DevExpress.XtraEditors.GroupControl grpDoviz;
        private DevExpress.XtraEditors.LabelControl lblUSD;
        private DevExpress.XtraEditors.LabelControl lblEUR;
        private DevExpress.XtraEditors.LabelControl lblAltin;
        private DevExpress.XtraEditors.GroupControl grpFatura;
        private DevExpress.XtraEditors.ComboBoxEdit cmbFaturaTipi;
        private DevExpress.XtraEditors.TextEdit txtFaturaTutar;
        private DevExpress.XtraEditors.SimpleButton btnFaturaOde;
        private DevExpress.XtraEditors.SimpleButton btnTema;
    }
}
