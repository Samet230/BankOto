using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using System.Drawing;

namespace BankaOto
{
    partial class AdminForm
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
            // Header
            this.panelHeader = new DevExpress.XtraEditors.PanelControl();
            this.lblTitle = new DevExpress.XtraEditors.LabelControl();
            this.lblSubtitle = new DevExpress.XtraEditors.LabelControl();
            this.btnCikis = new DevExpress.XtraEditors.SimpleButton();
            
            // Grid
            this.gridMusteriler = new DevExpress.XtraGrid.GridControl();
            this.gridViewMusteriler = new DevExpress.XtraGrid.Views.Grid.GridView();
            
            // Yeni Müşteri
            this.grpYeniMusteri = new DevExpress.XtraEditors.GroupControl();
            this.lblYeniAd = new DevExpress.XtraEditors.LabelControl();
            this.txtYeniAd = new DevExpress.XtraEditors.TextEdit();
            this.lblYeniSoyad = new DevExpress.XtraEditors.LabelControl();
            this.txtYeniSoyad = new DevExpress.XtraEditors.TextEdit();
            this.btnEkle = new DevExpress.XtraEditors.SimpleButton();
            
            // Alt butonlar
            this.btnBanla = new DevExpress.XtraEditors.SimpleButton();
            this.btnBanKaldir = new DevExpress.XtraEditors.SimpleButton();
            this.btnHesapKabul = new DevExpress.XtraEditors.SimpleButton();
            this.btnYenile = new DevExpress.XtraEditors.SimpleButton();

            ((System.ComponentModel.ISupportInitialize)(this.panelHeader)).BeginInit();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMusteriler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewMusteriler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpYeniMusteri)).BeginInit();
            this.grpYeniMusteri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtYeniAd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtYeniSoyad.Properties)).BeginInit();
            this.SuspendLayout();

            // 
            // panelHeader - Mor gradient başlık
            // 
            this.panelHeader.Appearance.BackColor = Color.FromArgb(102, 51, 153);
            this.panelHeader.Appearance.BackColor2 = Color.FromArgb(142, 68, 173);
            this.panelHeader.Appearance.Options.UseBackColor = true;
            this.panelHeader.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.lblSubtitle);
            this.panelHeader.Controls.Add(this.btnCikis);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Size = new Size(1000, 100);

            // 
            // lblTitle
            // 
            this.lblTitle.Appearance.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            this.lblTitle.Appearance.ForeColor = Color.White;
            this.lblTitle.Appearance.Options.UseFont = true;
            this.lblTitle.Appearance.Options.UseForeColor = true;
            this.lblTitle.Location = new Point(30, 20);
            this.lblTitle.Text = "⚙️ YÖNETİCİ PANELİ";

            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Appearance.Font = new Font("Segoe UI", 11F);
            this.lblSubtitle.Appearance.ForeColor = Color.FromArgb(220, 200, 255);
            this.lblSubtitle.Appearance.Options.UseFont = true;
            this.lblSubtitle.Appearance.Options.UseForeColor = true;
            this.lblSubtitle.Location = new Point(35, 70);
            this.lblSubtitle.Text = "Müşteri yönetimi ve sistem kontrolü";

            // 
            // btnCikis
            // 
            this.btnCikis.Appearance.BackColor = Color.FromArgb(192, 57, 43);
            this.btnCikis.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCikis.Appearance.ForeColor = Color.White;
            this.btnCikis.Appearance.Options.UseBackColor = true;
            this.btnCikis.Appearance.Options.UseFont = true;
            this.btnCikis.Appearance.Options.UseForeColor = true;
            this.btnCikis.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnCikis.Location = new Point(860, 30);
            this.btnCikis.Size = new Size(120, 40);
            this.btnCikis.Text = "🚪 Çıkış";
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);

            // 
            // gridMusteriler - Müşteri Grid
            // 
            this.gridMusteriler.Location = new Point(25, 120);
            this.gridMusteriler.Size = new Size(680, 380);
            this.gridMusteriler.MainView = this.gridViewMusteriler;

            // 
            // gridViewMusteriler
            // 
            this.gridViewMusteriler.OptionsBehavior.Editable = false;
            this.gridViewMusteriler.OptionsView.ShowGroupPanel = false;
            this.gridViewMusteriler.OptionsView.RowAutoHeight = true;
            this.gridViewMusteriler.Appearance.HeaderPanel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.gridViewMusteriler.Appearance.Row.Font = new Font("Segoe UI", 10F);
            this.gridViewMusteriler.RowHeight = 35;

            // 
            // grpYeniMusteri - Yeni Müşteri Ekleme
            // 
            this.grpYeniMusteri.Appearance.BackColor = Color.White;
            this.grpYeniMusteri.Appearance.Options.UseBackColor = true;
            this.grpYeniMusteri.AppearanceCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.grpYeniMusteri.AppearanceCaption.ForeColor = Color.FromArgb(39, 174, 96);
            this.grpYeniMusteri.AppearanceCaption.Options.UseFont = true;
            this.grpYeniMusteri.AppearanceCaption.Options.UseForeColor = true;
            this.grpYeniMusteri.Controls.Add(this.lblYeniAd);
            this.grpYeniMusteri.Controls.Add(this.txtYeniAd);
            this.grpYeniMusteri.Controls.Add(this.lblYeniSoyad);
            this.grpYeniMusteri.Controls.Add(this.txtYeniSoyad);
            this.grpYeniMusteri.Controls.Add(this.btnEkle);
            this.grpYeniMusteri.Location = new Point(725, 120);
            this.grpYeniMusteri.Size = new Size(255, 260);
            this.grpYeniMusteri.Text = "➕ Yeni Müşteri";

            // 
            // lblYeniAd
            // 
            this.lblYeniAd.Appearance.Font = new Font("Segoe UI", 10F);
            this.lblYeniAd.Location = new Point(20, 45);
            this.lblYeniAd.Text = "Ad";

            this.txtYeniAd.Location = new Point(20, 70);
            this.txtYeniAd.Size = new Size(210, 32);
            this.txtYeniAd.Properties.Appearance.Font = new Font("Segoe UI", 11F);
            this.txtYeniAd.Properties.Appearance.Options.UseFont = true;
            this.txtYeniAd.Properties.NullValuePrompt = "Müşteri adı";
            this.txtYeniAd.Properties.NullValuePromptShowForEmptyValue = true;

            // 
            // lblYeniSoyad
            // 
            this.lblYeniSoyad.Appearance.Font = new Font("Segoe UI", 10F);
            this.lblYeniSoyad.Location = new Point(20, 110);
            this.lblYeniSoyad.Text = "Soyad";

            this.txtYeniSoyad.Location = new Point(20, 135);
            this.txtYeniSoyad.Size = new Size(210, 32);
            this.txtYeniSoyad.Properties.Appearance.Font = new Font("Segoe UI", 11F);
            this.txtYeniSoyad.Properties.Appearance.Options.UseFont = true;
            this.txtYeniSoyad.Properties.NullValuePrompt = "Müşteri soyadı";
            this.txtYeniSoyad.Properties.NullValuePromptShowForEmptyValue = true;

            // 
            // btnEkle
            // 
            this.btnEkle.Appearance.BackColor = Color.FromArgb(39, 174, 96);
            this.btnEkle.Appearance.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnEkle.Appearance.ForeColor = Color.White;
            this.btnEkle.Appearance.Options.UseBackColor = true;
            this.btnEkle.Appearance.Options.UseFont = true;
            this.btnEkle.Appearance.Options.UseForeColor = true;
            this.btnEkle.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnEkle.Location = new Point(20, 190);
            this.btnEkle.Size = new Size(210, 50);
            this.btnEkle.Text = "MÜŞTERİ EKLE";
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            // 
            // btnBanla
            // 
            this.btnBanla.Appearance.BackColor = Color.FromArgb(231, 76, 60);
            this.btnBanla.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnBanla.Appearance.ForeColor = Color.White;
            this.btnBanla.Appearance.Options.UseBackColor = true;
            this.btnBanla.Appearance.Options.UseFont = true;
            this.btnBanla.Appearance.Options.UseForeColor = true;
            this.btnBanla.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnBanla.Location = new Point(25, 520);
            this.btnBanla.Size = new Size(200, 50);
            this.btnBanla.Text = "🚫 Hesabı Banla";
            this.btnBanla.Click += new System.EventHandler(this.btnBanla_Click);

            // 
            // btnBanKaldir
            // 
            this.btnBanKaldir.Appearance.BackColor = Color.FromArgb(52, 152, 219);
            this.btnBanKaldir.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnBanKaldir.Appearance.ForeColor = Color.White;
            this.btnBanKaldir.Appearance.Options.UseBackColor = true;
            this.btnBanKaldir.Appearance.Options.UseFont = true;
            this.btnBanKaldir.Appearance.Options.UseForeColor = true;
            this.btnBanKaldir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnBanKaldir.Location = new Point(245, 520);
            this.btnBanKaldir.Size = new Size(200, 50);
            this.btnBanKaldir.Text = "✅ Banı Kaldır";
            this.btnBanKaldir.Click += new System.EventHandler(this.btnBanKaldir_Click);

            // 
            // btnYenile
            // 
            this.btnYenile.Appearance.BackColor = Color.FromArgb(149, 165, 166);
            this.btnYenile.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnYenile.Appearance.ForeColor = Color.White;
            this.btnYenile.Appearance.Options.UseBackColor = true;
            this.btnYenile.Appearance.Options.UseFont = true;
            this.btnYenile.Appearance.Options.UseForeColor = true;
            this.btnYenile.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnYenile.Location = new Point(685, 520);
            this.btnYenile.Size = new Size(140, 50);
            this.btnYenile.Text = "🔄 Yenile";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);

            // 
            // btnHesapKabul - Onay bekleyen hesaplar için
            // 
            this.btnHesapKabul.Appearance.BackColor = Color.FromArgb(39, 174, 96);
            this.btnHesapKabul.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnHesapKabul.Appearance.ForeColor = Color.White;
            this.btnHesapKabul.Appearance.Options.UseBackColor = true;
            this.btnHesapKabul.Appearance.Options.UseFont = true;
            this.btnHesapKabul.Appearance.Options.UseForeColor = true;
            this.btnHesapKabul.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnHesapKabul.Location = new Point(465, 520);
            this.btnHesapKabul.Size = new Size(200, 50);
            this.btnHesapKabul.Text = "✅ Hesap Kabul";
            this.btnHesapKabul.Click += new System.EventHandler(this.btnHesapKabul_Click);

            // 
            // AdminForm
            // 
            this.Appearance.BackColor = Color.FromArgb(240, 244, 248);
            this.Appearance.Options.UseBackColor = true;
            this.ClientSize = new Size(1000, 640);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.gridMusteriler);
            this.Controls.Add(this.grpYeniMusteri);
            this.Controls.Add(this.btnBanla);
            this.Controls.Add(this.btnBanKaldir);
            this.Controls.Add(this.btnHesapKabul);
            this.Controls.Add(this.btnYenile);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yönetici Paneli";
            this.Load += new System.EventHandler(this.AdminForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.panelHeader)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMusteriler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewMusteriler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpYeniMusteri)).EndInit();
            this.grpYeniMusteri.ResumeLayout(false);
            this.grpYeniMusteri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtYeniAd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtYeniSoyad.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        private DevExpress.XtraEditors.PanelControl panelHeader;
        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.LabelControl lblSubtitle;
        private DevExpress.XtraEditors.SimpleButton btnCikis;
        private DevExpress.XtraGrid.GridControl gridMusteriler;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewMusteriler;
        private DevExpress.XtraEditors.GroupControl grpYeniMusteri;
        private DevExpress.XtraEditors.LabelControl lblYeniAd;
        private DevExpress.XtraEditors.TextEdit txtYeniAd;
        private DevExpress.XtraEditors.LabelControl lblYeniSoyad;
        private DevExpress.XtraEditors.TextEdit txtYeniSoyad;
        private DevExpress.XtraEditors.SimpleButton btnEkle;
        private DevExpress.XtraEditors.SimpleButton btnBanla;
        private DevExpress.XtraEditors.SimpleButton btnBanKaldir;
        private DevExpress.XtraEditors.SimpleButton btnHesapKabul;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
    }
}
