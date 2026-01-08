using System;
using System.Data;
using System.Data.SqlClient;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using System.Collections.Generic;

namespace BankaOto
{
    /// <summary>
    /// Müşteri Paneli - DevExpress ile modern tasarım
    /// İşlem geçmişi, şifre değiştirme ve çıkış özellikleri
    /// </summary>
    public partial class MusteriForm : XtraForm
    {
        private Musteri aktifMusteri;

        public MusteriForm(Musteri musteri)
        {
            InitializeComponent();
            aktifMusteri = musteri;
        }

        private void MusteriForm_Load(object sender, EventArgs e)
        {
            BakiyeGuncelle();
            SonIslemleriYukle();
            DovizKurlariniYukle();
            BildirimKontrol();
            TemaButonuGuncelle();
            lblWelcome.Text = $"Hoş Geldiniz, {aktifMusteri.Ad} {aktifMusteri.Soyad}";
            lblMusteriNo.Text = $"Müşteri No: {aktifMusteri.MusteriNo}";
            this.Text = $"Müşteri Paneli - {aktifMusteri.Ad} {aktifMusteri.Soyad}";

            // AI Asistan Butonu Ekleme
            SimpleButton btnAsistan = new SimpleButton();
            btnAsistan.Appearance.BackColor = System.Drawing.Color.SlateBlue;
            btnAsistan.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnAsistan.Appearance.ForeColor = System.Drawing.Color.White;
            btnAsistan.Appearance.Options.UseBackColor = true;
            btnAsistan.Appearance.Options.UseFont = true;
            btnAsistan.Appearance.Options.UseForeColor = true;
            btnAsistan.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            btnAsistan.Location = new System.Drawing.Point(1010, 30); 
            btnAsistan.Size = new System.Drawing.Size(120, 90); 
            btnAsistan.Text = "🤖 AI Asistan";
            btnAsistan.Click += btnAsistan_Click;
            
            panelHeader.Controls.Add(btnAsistan);
            
            // YENİ: Arayüzü Yapılandır (Tablar ve Yatırım Ekranı)
            ArayuzuYapilandir();
        }

        private void btnAsistan_Click(object sender, EventArgs e)
        {
            var islemler = IslemleriGetir();
            var asistanForm = new AsistanForm(aktifMusteri, islemler);
            asistanForm.Show();
        }

        // ... (UI Kontrolleri definitions remain same) ...






                   




        // YENİ: UI Kontrolleri
        private DevExpress.XtraTab.XtraTabControl tabControl;
        private DevExpress.XtraTab.XtraTabPage tabAnaSayfa;
        private DevExpress.XtraTab.XtraTabPage tabYatirim;
        private DevExpress.XtraTab.XtraTabPage tabKartlarim;
        
        // Yatırım Kontrolleri
        private DevExpress.XtraEditors.ComboBoxEdit cmbYatirimTuru; // Dolar, Euro, Altın
        private DevExpress.XtraEditors.TextEdit txtYatirimMiktar;
        private DevExpress.XtraEditors.SimpleButton btnYatirimAl;
        private DevExpress.XtraEditors.SimpleButton btnYatirimSat;
        private DevExpress.XtraCharts.ChartControl chartYatirim;
        private DevExpress.XtraEditors.LabelControl lblYatirimBilgi;

        // Kredi Kartı Kontrolleri
        private DevExpress.XtraEditors.GroupControl grpKartBasvuru;
        private DevExpress.XtraEditors.ComboBoxEdit cmbFaizOrani;
        private DevExpress.XtraEditors.LabelControl lblKartLimit;
        private DevExpress.XtraEditors.SimpleButton btnKartBasvur;
        private DevExpress.XtraGrid.GridControl gridKartlarim;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewKartlarim;
        private DevExpress.XtraEditors.LabelControl lblKartBorcBilgi;
        
        // Borç Ödeme Kontrolleri (YENİ)
        private DevExpress.XtraEditors.SimpleButton btnBorcOde;
        private DevExpress.XtraEditors.GroupControl grpBorcOde;
        private DevExpress.XtraEditors.ComboBoxEdit cmbBorcKartlar;
        private DevExpress.XtraEditors.TextEdit txtBorcTutar;
        private DevExpress.XtraEditors.SimpleButton btnBorcOdeOnay;
        private List<BorcKarti> odenecekKartlar = new List<BorcKarti>();

        private class BorcKarti 
        {
            public int ID { get; set; }
            public string Ad { get; set; }
            public decimal Borc { get; set; }
            public decimal Faiz { get; set; }
            public override string ToString() => $"{Ad} (Borç: {Borc:N2} TL)";
        }

        // Load içinde çağrılacak yeni metot
        private void ArayuzuYapilandir()
        {
            // 1. TabControl Oluştur
            tabControl = new DevExpress.XtraTab.XtraTabControl();
            tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            
            tabAnaSayfa = new DevExpress.XtraTab.XtraTabPage();
            tabAnaSayfa.Text = "🏠 Ana Sayfa";
            
            tabYatirim = new DevExpress.XtraTab.XtraTabPage();
            tabYatirim.Text = "💰 Yatırım Hesabı";

            tabKartlarim = new DevExpress.XtraTab.XtraTabPage();
            tabKartlarim.Text = "💳 Kartlarım";

            // 2. Mevcut kontrolleri Ana Sayfa'ya taşı
            // Mevcut kontroller: grpParaIslem, grpHavale, grpSonIslemler, grpDoviz, grpFatura, grpHesap
            // Bu kontrollerin Designer'da eklendiği 'this.Controls' koleksiyonundan alınıp tab'a taşınması lazım.
            // Ancak Designer'da .Parent = this olarak ayarlı olabilirler.
            // En güvenlisi, bu kontrolleri tek tek tabAnaSayfa'ya eklemek.
            
            // 2. Mevcut kontrolleri Ana Sayfa'ya taşı ve Konumlarını Düzelt (Header Payını Sil)
            int shiftY = 160; // Header yüksekliği

            MoveControlToTab(grpParaIslem, tabAnaSayfa);
            if(grpParaIslem != null) grpParaIslem.Top -= shiftY;

            MoveControlToTab(grpHavale, tabAnaSayfa);
            if(grpHavale != null) grpHavale.Top -= shiftY;

            MoveControlToTab(grpSonIslemler, tabAnaSayfa);
            if(grpSonIslemler != null) grpSonIslemler.Top -= shiftY;

            MoveControlToTab(grpDoviz, tabAnaSayfa);
            if(grpDoviz != null) grpDoviz.Top -= shiftY;

            MoveControlToTab(grpFatura, tabAnaSayfa);
            if(grpFatura != null) grpFatura.Top -= shiftY;

            MoveControlToTab(grpHesap, tabAnaSayfa);
            if(grpHesap != null) grpHesap.Top -= shiftY;

            tabControl.TabPages.Add(tabAnaSayfa);
            tabControl.TabPages.Add(tabYatirim);
            tabControl.TabPages.Add(tabKartlarim);
            
            // UI DÜZELTME: Docking Sıralaması
            // Header'ın en üstte kalması ve TabControl'ün geri kalanını doldurması için:
            // 1. TabControl'ü ekle
            this.Controls.Add(tabControl);
            
            // 2. Header'ı Dock.Top yap ve En Arkaya (SendToBack) gönder.
            // WinForms'da SendToBack = Layout Engine tarafından İLK işlenir.
            panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            panelHeader.SendToBack();
            
            // 3. TabControl'ü En Öne (BringToFront) getir (Layout Engine tarafından SON işlenir -> Kalanı doldurur)
            tabControl.BringToFront();

            // 3. Yatırım Sekmesi Dizaynı
            YatirimSekmesiniHazirla();
            
            // 4. Kartlarım Sekmesi Dizaynı
            KartlarimSekmesiniHazirla();
        }

        private void MoveControlToTab(System.Windows.Forms.Control ctrl, DevExpress.XtraTab.XtraTabPage page)
        {
            if(ctrl != null) 
            {
                this.Controls.Remove(ctrl);
                page.Controls.Add(ctrl);
            }
        }

        private void YatirimSekmesiniHazirla()
        {
            // Panel Create for Controls
            var panelYatirimIslem = new DevExpress.XtraEditors.GroupControl();
            panelYatirimIslem.Text = "Alım / Satım İşlemleri";
            panelYatirimIslem.Size = new System.Drawing.Size(300, 250);
            panelYatirimIslem.Location = new System.Drawing.Point(20, 20);
            
            // Kombolar ve Textler
            cmbYatirimTuru = new DevExpress.XtraEditors.ComboBoxEdit();
            cmbYatirimTuru.Properties.Items.AddRange(new object[] { "USD", "EUR", "ALTIN (GR)" });
            cmbYatirimTuru.SelectedIndex = 0;
            cmbYatirimTuru.Location = new System.Drawing.Point(20, 40);
            cmbYatirimTuru.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            
            txtYatirimMiktar = new DevExpress.XtraEditors.TextEdit();
            txtYatirimMiktar.Location = new System.Drawing.Point(20, 80);
            txtYatirimMiktar.Properties.NullText = "Miktar Giriniz...";

            btnYatirimAl = new DevExpress.XtraEditors.SimpleButton();
            btnYatirimAl.Text = "SATIN AL";
            btnYatirimAl.Location = new System.Drawing.Point(20, 120);
            btnYatirimAl.Size = new System.Drawing.Size(120, 40);
            btnYatirimAl.Appearance.BackColor = System.Drawing.Color.ForestGreen;
            btnYatirimAl.Click += BtnYatirimAl_Click;

            btnYatirimSat = new DevExpress.XtraEditors.SimpleButton();
            btnYatirimSat.Text = "BOZDUR (SAT)";
            btnYatirimSat.Location = new System.Drawing.Point(150, 120);
            btnYatirimSat.Size = new System.Drawing.Size(120, 40);
            btnYatirimSat.Appearance.BackColor = System.Drawing.Color.Firebrick;
            btnYatirimSat.Click += BtnYatirimSat_Click;

            lblYatirimBilgi = new DevExpress.XtraEditors.LabelControl();
            lblYatirimBilgi.Text = "Kur Bilgisi: Seçiniz...";
            lblYatirimBilgi.Location = new System.Drawing.Point(20, 180);
            lblYatirimBilgi.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);

            // Add to Panel
            panelYatirimIslem.Controls.Add(cmbYatirimTuru);
            panelYatirimIslem.Controls.Add(txtYatirimMiktar);
            panelYatirimIslem.Controls.Add(btnYatirimAl);
            panelYatirimIslem.Controls.Add(btnYatirimSat);
            panelYatirimIslem.Controls.Add(lblYatirimBilgi);

            // Chart Control
            chartYatirim = new DevExpress.XtraCharts.ChartControl();
            chartYatirim.Location = new System.Drawing.Point(340, 20);
            chartYatirim.Size = new System.Drawing.Size(800, 400);
            // Chart Setup logic later...
            
            tabYatirim.Controls.Add(panelYatirimIslem);
            tabYatirim.Controls.Add(chartYatirim);
            
            // Kur seçimi değişince label güncelle
            cmbYatirimTuru.SelectedIndexChanged += (s, e) => YatirimBilgiGuncelle();
            YatirimBilgiGuncelle(); // İlk açılış
            GrafikOlustur();
        }

        private void KartlarimSekmesiniHazirla()
        {
            // Kredi Kartı Başvuru Paneli
            grpKartBasvuru = new DevExpress.XtraEditors.GroupControl();
            grpKartBasvuru.Text = "💳 Kredi Kartı Başvurusu";
            grpKartBasvuru.Size = new System.Drawing.Size(350, 280);
            grpKartBasvuru.Location = new System.Drawing.Point(20, 20);

            // Faiz Oranı Seçimi
            var lblFaiz = new DevExpress.XtraEditors.LabelControl();
            lblFaiz.Text = "Faiz Oranı Seçin:";
            lblFaiz.Location = new System.Drawing.Point(20, 40);

            cmbFaizOrani = new DevExpress.XtraEditors.ComboBoxEdit();
            cmbFaizOrani.Properties.Items.AddRange(new object[] { 
                "%1.5 - Limit: 5.000 TL", 
                "%2.0 - Limit: 10.000 TL", 
                "%2.5 - Limit: 25.000 TL", 
                "%3.0 - Limit: 50.000 TL" 
            });
            cmbFaizOrani.SelectedIndex = 0;
            cmbFaizOrani.Location = new System.Drawing.Point(20, 65);
            cmbFaizOrani.Size = new System.Drawing.Size(300, 30);
            cmbFaizOrani.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbFaizOrani.SelectedIndexChanged += (s, e) => KartLimitGuncelle();

            // Limit Bilgisi
            lblKartLimit = new DevExpress.XtraEditors.LabelControl();
            lblKartLimit.Text = "Seçilen Limit: 5.000 TL";
            lblKartLimit.Location = new System.Drawing.Point(20, 110);
            lblKartLimit.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblKartLimit.Appearance.ForeColor = System.Drawing.Color.ForestGreen;

            // Başvuru Butonu
            btnKartBasvur = new DevExpress.XtraEditors.SimpleButton();
            btnKartBasvur.Text = "BAŞVUR";
            btnKartBasvur.Location = new System.Drawing.Point(20, 160);
            btnKartBasvur.Size = new System.Drawing.Size(300, 50);
            btnKartBasvur.Appearance.BackColor = System.Drawing.Color.FromArgb(155, 89, 182);
            btnKartBasvur.Appearance.ForeColor = System.Drawing.Color.White;
            btnKartBasvur.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            btnKartBasvur.Click += BtnKartBasvur_Click;

            grpKartBasvuru.Controls.Add(lblFaiz);
            grpKartBasvuru.Controls.Add(cmbFaizOrani);
            grpKartBasvuru.Controls.Add(lblKartLimit);
            grpKartBasvuru.Controls.Add(btnKartBasvur);

            // Mevcut Kartlarım Grid
            var grpMevcutKartlar = new DevExpress.XtraEditors.GroupControl();
            grpMevcutKartlar.Text = "📋 Kartlarım";
            grpMevcutKartlar.Size = new System.Drawing.Size(800, 400);
            grpMevcutKartlar.Location = new System.Drawing.Point(400, 20);

            gridKartlarim = new DevExpress.XtraGrid.GridControl();
            gridViewKartlarim = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridKartlarim.MainView = gridViewKartlarim;
            gridKartlarim.Dock = System.Windows.Forms.DockStyle.Fill;
            gridViewKartlarim.OptionsBehavior.Editable = false;
            gridViewKartlarim.OptionsView.ShowGroupPanel = false;
            gridViewKartlarim.RowHeight = 30;
            gridViewKartlarim.Appearance.Row.Font = new System.Drawing.Font("Segoe UI", 10F);
            
            // Kart tıklama olayı - karta geçiş
            gridViewKartlarim.RowClick += GridViewKartlarim_RowClick;

            grpMevcutKartlar.Controls.Add(gridKartlarim);

            // Borç Bilgi Etiketi
            lblKartBorcBilgi = new DevExpress.XtraEditors.LabelControl();
            lblKartBorcBilgi.Text = "";
            lblKartBorcBilgi.Location = new System.Drawing.Point(400, 430);
            lblKartBorcBilgi.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblKartBorcBilgi.Appearance.ForeColor = System.Drawing.Color.Firebrick;

            // Borç Öde Butonu
            btnBorcOde = new DevExpress.XtraEditors.SimpleButton();
            btnBorcOde.Text = "💸 Borç Öde";
            btnBorcOde.Location = new System.Drawing.Point(850, 425);
            btnBorcOde.Size = new System.Drawing.Size(150, 40);
            btnBorcOde.Appearance.BackColor = System.Drawing.Color.Firebrick;
            btnBorcOde.Appearance.ForeColor = System.Drawing.Color.White;
            btnBorcOde.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnBorcOde.Click += BtnBorcOde_Click;
            
            // Borç Ödeme Paneli (Başlangıçta gizli)
            grpBorcOde = new DevExpress.XtraEditors.GroupControl();
            grpBorcOde.Text = "💳 Borç Ödeme";
            grpBorcOde.Size = new System.Drawing.Size(300, 220);
            grpBorcOde.Location = new System.Drawing.Point(650, 100); // Gridin üzerinde ortada
            grpBorcOde.Visible = false;
            
            var lblSec = new DevExpress.XtraEditors.LabelControl();
            lblSec.Text = "Kart Seçin:";
            lblSec.Location = new System.Drawing.Point(20, 40);
            
            cmbBorcKartlar = new DevExpress.XtraEditors.ComboBoxEdit();
            cmbBorcKartlar.Location = new System.Drawing.Point(20, 60);
            cmbBorcKartlar.Size = new System.Drawing.Size(260, 30);
            cmbBorcKartlar.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            
            var lblTutar2 = new DevExpress.XtraEditors.LabelControl();
            lblTutar2.Text = "Ödenecek Tutar:";
            lblTutar2.Location = new System.Drawing.Point(20, 100);
            
            txtBorcTutar = new DevExpress.XtraEditors.TextEdit();
            txtBorcTutar.Location = new System.Drawing.Point(20, 120);
            txtBorcTutar.Size = new System.Drawing.Size(260, 30);
            
            btnBorcOdeOnay = new DevExpress.XtraEditors.SimpleButton();
            btnBorcOdeOnay.Text = "ÖDEMEYİ TAMAMLA";
            btnBorcOdeOnay.Location = new System.Drawing.Point(20, 160);
            btnBorcOdeOnay.Size = new System.Drawing.Size(260, 40);
            btnBorcOdeOnay.Appearance.BackColor = System.Drawing.Color.ForestGreen;
            btnBorcOdeOnay.Appearance.ForeColor = System.Drawing.Color.White;
            btnBorcOdeOnay.Click += BtnBorcOdeOnay_Click;
            
            grpBorcOde.Controls.Add(lblSec);
            grpBorcOde.Controls.Add(cmbBorcKartlar);
            grpBorcOde.Controls.Add(lblTutar2);
            grpBorcOde.Controls.Add(txtBorcTutar);
            grpBorcOde.Controls.Add(btnBorcOdeOnay);
            
            // Paneli en üstte göster
            tabKartlarim.Controls.Add(grpBorcOde);
            grpBorcOde.BringToFront();

            tabKartlarim.Controls.Add(grpKartBasvuru);
            tabKartlarim.Controls.Add(grpMevcutKartlar);
            tabKartlarim.Controls.Add(lblKartBorcBilgi);
            tabKartlarim.Controls.Add(btnBorcOde);

            // Kartları yükle
            KartlariYukle();
        }

        private void BtnBorcOde_Click(object sender, EventArgs e)
        {
            if (aktifKartID != 0)
            {
                XtraMessageBox.Show("Borç ödeme işlemi için lütfen Ana Hesaba geçiniz.", "Uyarı");
                return;
            }

            if (grpBorcOde.Visible)
            {
                grpBorcOde.Visible = false;
                return;
            }

            // Kartları doldur
            odenecekKartlar.Clear();
            cmbBorcKartlar.Properties.Items.Clear();
            txtBorcTutar.Text = "";

            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    // Kullanılan limiti olan onaylı kartları getir
                    // Kullanılan limiti olan onaylı kartları getir (MusteriNo ile)
                    string sorgu = @"SELECT k.ID, k.KartAdi, k.KullanilanLimit, k.FaizOrani 
                                   FROM KrediKartlari k
                                   INNER JOIN Musteriler m ON k.MusteriID = m.ID
                                   WHERE m.MusteriNo = @no AND k.OnayDurumu = 1 AND k.KullanilanLimit > 0";
                    
                    var komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);
                    
                    using(var reader = komut.ExecuteReader())
                    {
                        while(reader.Read())
                        {
                            decimal kullanilan = reader.GetDecimal(2);
                            decimal faiz = reader.GetDecimal(3);
                            decimal borc = kullanilan * (1 + (faiz / 100));

                            var kart = new BorcKarti
                            {
                                ID = reader.GetInt32(0),
                                Ad = reader.GetString(1),
                                Borc = borc,
                                Faiz = faiz
                            };
                            odenecekKartlar.Add(kart);
                            cmbBorcKartlar.Properties.Items.Add(kart);
                        }
                    }
                }

                if (odenecekKartlar.Count == 0)
                {
                    XtraMessageBox.Show("Ödenecek kart borcunuz bulunmamaktadır.", "Bilgi");
                    return;
                }

                cmbBorcKartlar.SelectedIndex = 0;
                grpBorcOde.Visible = true;
                grpBorcOde.BringToFront();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Kart listesi alınamadı: " + ex.Message);
            }
        }

        private void BtnBorcOdeOnay_Click(object sender, EventArgs e)
        {
            if (cmbBorcKartlar.SelectedItem is not BorcKarti seciliKart) return;
            
            if (!decimal.TryParse(txtBorcTutar.Text, out decimal tutar) || tutar <= 0)
            {
                XtraMessageBox.Show("Geçersiz tutar!", "Hata");
                return;
            }

            if (tutar > aktifMusteri.Bakiye)
            {
                XtraMessageBox.Show("Yetersiz hesap bakiyesi!", "Hata");
                return;
            }

            if (tutar > seciliKart.Borc + 1) // Kuruş farkı için +1
            {
                XtraMessageBox.Show("Ödenecek tutar borçtan büyük olamaz!", "Hata");
                return;
            }

            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    SqlTransaction trans = baglanti.BeginTransaction();

                    try
                    {
                        // 1. Ana hesaptan düş
                        string sorgu1 = "UPDATE Musteriler SET Bakiye = Bakiye - @tutar WHERE MusteriNo = @no";
                        var komut1 = new SqlCommand(sorgu1, baglanti, trans);
                        komut1.Parameters.AddWithValue("@tutar", tutar);
                        komut1.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);
                        komut1.ExecuteNonQuery();

                        // 2. Kredi kartı borcundan düş (KullanılanLimit'i azalt)
                        // Matematik: Tutar = KullanilanDususu * (1 + Faiz) 
                        // KullanilanDususu = Tutar / (1 + Faiz)
                        decimal anaParaDususu = tutar / (1 + (seciliKart.Faiz / 100));
                        
                        string sorgu2 = "UPDATE KrediKartlari SET KullanilanLimit = KullanilanLimit - @dusush, Borc = Borc - @dusush WHERE ID = @kid"; 
                        // Not: DB'deki Borc kolonunu da KullanilanLimit ile senkron tutuyoruz
                        var komut2 = new SqlCommand(sorgu2, baglanti, trans);
                        komut2.Parameters.AddWithValue("@dusush", anaParaDususu);
                        komut2.Parameters.AddWithValue("@kid", seciliKart.ID);
                        komut2.ExecuteNonQuery();

                        // 3. İşlem Kaydet
                        IslemKaydet(baglanti, trans, "Borç Ödeme", tutar, $"Kredi Kartı Borç Ödeme ({seciliKart.Ad})");

                        trans.Commit();
                        
                        XtraMessageBox.Show($"✅ {tutar:N2} TL borç başarıyla ödendi.", "Başarılı");
                        grpBorcOde.Visible = false;
                        BakiyeGuncelle();
                        KartlariYukle();
                        SonIslemleriYukle();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Ödeme hatası: " + ex.Message);
            }
        }

        private void KartLimitGuncelle()
        {
            if (cmbFaizOrani == null || lblKartLimit == null) return;
            
            decimal limit = cmbFaizOrani.SelectedIndex switch
            {
                0 => 5000,
                1 => 10000,
                2 => 25000,
                3 => 50000,
                _ => 5000
            };
            lblKartLimit.Text = $"Seçilen Limit: {limit:N0} TL";
        }

        private (decimal faiz, decimal limit) GetFaizVeLimit()
        {
            return cmbFaizOrani.SelectedIndex switch
            {
                0 => (1.5m, 5000m),
                1 => (2.0m, 10000m),
                2 => (2.5m, 25000m),
                3 => (3.0m, 50000m),
                _ => (1.5m, 5000m)
            };
        }

        private void BtnKartBasvur_Click(object sender, EventArgs e)
        {
            var (faiz, limit) = GetFaizVeLimit();
            
            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    
                    // Tabloyu kontrol et ve yoksa oluştur
                    EnsureKrediKartlariTableExists(baglanti);
                    
                    // Rastgele 16 haneli kart numarası oluştur
                    var rnd = new Random();
                    string kartNo = $"{rnd.Next(1000, 9999)}{rnd.Next(1000, 9999)}{rnd.Next(1000, 9999)}{rnd.Next(1000, 9999)}";
                    
                    // Kart adı
                    string kartAdi = limit switch
                    {
                        5000 => "Classic",
                        10000 => "Gold",
                        25000 => "Platinum",
                        50000 => "Black",
                        _ => "Standard"
                    };

                    string sorgu = @"INSERT INTO KrediKartlari (MusteriID, KartNo, KartAdi, [Limit], FaizOrani, OnayDurumu)
                                     SELECT ID, @kartNo, @kartAdi, @limit, @faiz, 0
                                     FROM Musteriler WHERE MusteriNo = @no";

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@kartNo", kartNo);
                    komut.Parameters.AddWithValue("@kartAdi", kartAdi);
                    komut.Parameters.AddWithValue("@limit", limit);
                    komut.Parameters.AddWithValue("@faiz", faiz);
                    komut.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);
                    komut.ExecuteNonQuery();

                    XtraMessageBox.Show(
                        $"Kredi kartı başvurunuz alındı!\n\n" +
                        $"Kart Tipi: {kartAdi}\n" +
                        $"Limit: {limit:N0} TL\n" +
                        $"Faiz Oranı: %{faiz}\n\n" +
                        $"⏳ Admin onayı bekleniyor.",
                        "Başvuru Alındı",
                        System.Windows.Forms.MessageBoxButtons.OK,
                        System.Windows.Forms.MessageBoxIcon.Information);

                    KartlariYukle();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Başvuru hatası: " + ex.Message, "Hata",
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        private void EnsureKrediKartlariTableExists(SqlConnection baglanti)
        {
            string checkTable = @"
                IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[KrediKartlari]') AND type in (N'U'))
                BEGIN
                    CREATE TABLE [dbo].[KrediKartlari](
                        [ID] [int] IDENTITY(1,1) NOT NULL,
                        [MusteriID] [int] NOT NULL,
                        [KartNo] [nvarchar](16) NOT NULL,
                        [KartAdi] [nvarchar](50) NOT NULL,
                        [Limit] [decimal](18, 2) NOT NULL,
                        [KullanilanLimit] [decimal](18, 2) NOT NULL DEFAULT 0,
                        [FaizOrani] [decimal](5, 2) NOT NULL,
                        [Borc] [decimal](18, 2) NOT NULL DEFAULT 0,
                        [OnayDurumu] [int] NOT NULL DEFAULT 0,
                        [BasvuruTarihi] [datetime] NOT NULL DEFAULT GETDATE(),
                        [OnayTarihi] [datetime] NULL,
                        CONSTRAINT [PK_KrediKartlari] PRIMARY KEY CLUSTERED ([ID] ASC)
                    )
                END";
            SqlCommand cmd = new SqlCommand(checkTable, baglanti);
            cmd.ExecuteNonQuery();
        }

        private void KartlariYukle()
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("Kart Tipi", typeof(string));
                dt.Columns.Add("Son 4 Hane", typeof(string));
                dt.Columns.Add("Limit", typeof(decimal));
                dt.Columns.Add("Kullanılan", typeof(decimal));
                dt.Columns.Add("Borç", typeof(decimal));
                dt.Columns.Add("Faiz %", typeof(decimal));
                dt.Columns.Add("Durum", typeof(string));
                dt.Columns.Add("KartID", typeof(int));
                
                // 1. Ana Hesap - her zaman ilk sırada
                DataRow anaHesapRow = dt.NewRow();
                anaHesapRow["Kart Tipi"] = "🏦 Ana Hesap";
                anaHesapRow["Son 4 Hane"] = aktifMusteri.MusteriNo.ToString();
                anaHesapRow["Limit"] = aktifMusteri.Bakiye;
                anaHesapRow["Kullanılan"] = 0m;
                anaHesapRow["Borç"] = 0m;
                anaHesapRow["Faiz %"] = 0m;
                anaHesapRow["Durum"] = aktifKartID == 0 ? "✅ Aktif" : "";
                anaHesapRow["KartID"] = 0; // 0 = Ana hesap
                dt.Rows.Add(anaHesapRow);

                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    
                    string sorgu = @"SELECT 
                        k.ID,
                        KartAdi as [KartTipi],
                        RIGHT(KartNo, 4) as [Son4Hane],
                        k.[Limit],
                        KullanilanLimit,
                        CAST(KullanilanLimit * (1.0 + (FaizOrani / 100.0)) as decimal(18,2)) as Borc,
                        FaizOrani,
                        OnayDurumu
                    FROM KrediKartlari k
                    INNER JOIN Musteriler m ON k.MusteriID = m.ID
                    WHERE m.MusteriNo = @no
                    ORDER BY k.OnayDurumu ASC, k.BasvuruTarihi DESC";

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);
                    
                    using (var reader = komut.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DataRow row = dt.NewRow();
                            int kartId = reader.GetInt32(0);
                            row["Kart Tipi"] = "💳 " + reader.GetString(1);
                            row["Son 4 Hane"] = reader.GetString(2);
                            row["Limit"] = reader.GetDecimal(3);
                            row["Kullanılan"] = reader.GetDecimal(4);
                            row["Borç"] = reader.GetDecimal(5);
                            row["Faiz %"] = reader.GetDecimal(6);
                            
                            int onayDurumu = reader.GetInt32(7);
                            string durum = onayDurumu switch
                            {
                                0 => "⏳ Onay Bekliyor",
                                1 => aktifKartID == kartId ? "✅ Aktif" : "✅ Onaylı",
                                2 => "❌ Reddedildi",
                                _ => ""
                            };
                            row["Durum"] = durum;
                            row["KartID"] = kartId;
                            dt.Rows.Add(row);
                        }
                    }
                }
                
                gridKartlarim.DataSource = dt;
                gridViewKartlarim.BestFitColumns();
                
                // KartID kolonunu gizle
                if (gridViewKartlarim.Columns["KartID"] != null)
                    gridViewKartlarim.Columns["KartID"].Visible = false;
                
                // Toplam borç bilgisi
                decimal toplamBorc = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (row["Borç"] != DBNull.Value)
                        toplamBorc += Convert.ToDecimal(row["Borç"]);
                }
                if (toplamBorc > 0)
                    lblKartBorcBilgi.Text = $"⚠️ Toplam Kredi Kartı Borcunuz: {toplamBorc:C2}";
                else
                    lblKartBorcBilgi.Text = "";
            }
            catch (Exception)
            {
                // Tablo henüz yok olabilir
            }
        }

        // Aktif kart ID'si (0 = Ana Hesap)
        private int aktifKartID = 0;

        private void GridViewKartlarim_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0) return;
            
            object kartIdObj = gridViewKartlarim.GetRowCellValue(e.RowHandle, "KartID");
            object kartTipiObj = gridViewKartlarim.GetRowCellValue(e.RowHandle, "Kart Tipi");
            object durumObj = gridViewKartlarim.GetRowCellValue(e.RowHandle, "Durum");
            
            if (kartIdObj == null) return;
            
            int seciliKartId = Convert.ToInt32(kartIdObj);
            string durum = durumObj?.ToString() ?? "";
            
            // Onay bekleyen veya reddedilen kartlar seçilemez
            if (durum.Contains("Bekliyor") || durum.Contains("Reddedildi"))
            {
                XtraMessageBox.Show("Bu kart henüz aktif değil.", "Uyarı", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }
            
            // Zaten aktif mi kontrol et
            if (seciliKartId == aktifKartID)
            {
                return; // Zaten bu kart aktif
            }
            
            var onay = XtraMessageBox.Show(
                $"{kartTipiObj} kartına geçmek istiyor musunuz?",
                "Kart Değiştir",
                System.Windows.Forms.MessageBoxButtons.YesNo,
                System.Windows.Forms.MessageBoxIcon.Question);
            
            if (onay == System.Windows.Forms.DialogResult.Yes)
            {
                aktifKartID = seciliKartId;
                KartlariYukle(); // Listeyi yenile (aktif kartı göster)
                BakiyeGuncelle();
                
                XtraMessageBox.Show($"✅ {kartTipiObj} kartına geçildi!", "Başarılı",
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
            }
        }

        private List<Hareket> IslemleriGetir()
        {
            var list = new List<Hareket>();
            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    // Son 20 işlemi çekelim - Türkçe karakter düzeltmesi ile
                    string sorgu = @"SELECT TOP 20 
                                    h.ID, h.MusteriID, h.IslemTuru, h.Tutar, h.Tarih, 
                                    REPLACE(REPLACE(REPLACE(REPLACE(ISNULL(h.Aciklama, ''), 
                                        'Dogalgaz', 'Doğalgaz'), 
                                        'Dogalaaz', 'Doğalgaz'),
                                        'Internet', 'İnternet'),
                                        'Elektrik', '💡 Elektrik') as Aciklama
                                    FROM Hareketler h
                                    INNER JOIN Musteriler m ON h.MusteriID = m.ID
                                    WHERE m.MusteriNo = @no
                                    ORDER BY h.Tarih DESC";
                    
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);
                    
                    using (SqlDataReader reader = komut.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Hareket
                            {
                                ID = Convert.ToInt32(reader["ID"]),
                                MusteriID = Convert.ToInt32(reader["MusteriID"]),
                                IslemTuru = reader["IslemTuru"].ToString(),
                                Tutar = Convert.ToDecimal(reader["Tutar"]),
                                Tarih = Convert.ToDateTime(reader["Tarih"]),
                                Aciklama = reader["Aciklama"] != DBNull.Value ? reader["Aciklama"].ToString() : ""
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Veri alınırken hata: " + ex.Message);
            }
            return list;
        }

        /// <summary>
        /// Tema butonunun metnini mevcut temaya gore guncelle
        /// </summary>
        private void TemaButonuGuncelle()
        {
            btnTema.Text = TemaYardimcisi.MevcutTemaAdi;
        }

        /// <summary>
        /// Dark/Light tema arasinda gecis yap
        /// </summary>
        private void btnTema_Click(object sender, EventArgs e)
        {
            TemaYardimcisi.TemaGecis();
            TemaButonuGuncelle();
            TemaUygula();
        }

        /// <summary>
        /// Tum UI elementlerine aktif temayi uygula
        /// </summary>
        private void TemaUygula()
        {
            // Form arka plani
            this.Appearance.BackColor = TemaYardimcisi.ArkaPlanRengi;
            
            // Header paneli
            if (TemaYardimcisi.DarkMode)
            {
                panelHeader.Appearance.BackColor = TemaYardimcisi.DarkHeaderBackground;
                panelHeader.Appearance.BackColor2 = System.Drawing.Color.FromArgb(40, 40, 40);
            }
            else
            {
                panelHeader.Appearance.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
                panelHeader.Appearance.BackColor2 = System.Drawing.Color.FromArgb(52, 152, 219);
            }

            // Panel arka planlari (DevExpress temalari bunlari otomatik yapiyor,
            // ancak bazi ozel renkler manuel ayarlanabilir)
        }

        /// <summary>
        /// Son 24 saat içinde gelen havaleler için bildirim gösterir
        /// </summary>
        private void BildirimKontrol()
        {
            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    string sorgu = @"SELECT COUNT(*) as Adet, SUM(Tutar) as Toplam
                                    FROM Hareketler h
                                    INNER JOIN Musteriler m ON h.MusteriID = m.ID
                                    WHERE m.MusteriNo = @no 
                                    AND h.IslemTuru = 'Havale Alındı'
                                    AND h.Tarih >= DATEADD(HOUR, -24, GETDATE())";
                    
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);
                    
                    using (SqlDataReader reader = komut.ExecuteReader())
                    {
                        if (reader.Read() && reader["Adet"] != DBNull.Value)
                        {
                            int adet = Convert.ToInt32(reader["Adet"]);
                            if (adet > 0)
                            {
                                decimal toplam = reader["Toplam"] != DBNull.Value 
                                    ? Convert.ToDecimal(reader["Toplam"]) : 0;
                                
                                XtraMessageBox.Show(
                                    $"📩 Son 24 saat içinde {adet} adet havale aldınız!\n\n" +
                                    $"Toplam Tutar: ₺ {toplam:N2}\n\n" +
                                    $"Detaylar için 'İşlem Geçmişi' butonuna tıklayınız.",
                                    "💰 Havale Bildirimi",
                                    System.Windows.Forms.MessageBoxButtons.OK,
                                    System.Windows.Forms.MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch
            {
                // Bildirim gösterilemezse sessizce geç
            }
        }

        /// <summary>
        /// Son 5 işlemi dashboard paneline yükler
        /// </summary>
        private void SonIslemleriYukle()
        {
            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    string sorgu = @"SELECT TOP 5 
                                    FORMAT(h.Tarih, 'dd.MM HH:mm') as 'Tarih', 
                                    h.IslemTuru as 'İşlem', 
                                    h.Tutar as 'Tutar',
                                    REPLACE(REPLACE(REPLACE(REPLACE(ISNULL(h.Aciklama, '-'), 
                                        'Dogalgaz', 'Doğalgaz'), 
                                        'Dogalaaz', 'Doğalgaz'),
                                        'Internet', 'İnternet'),
                                        'Elektrik', '💡 Elektrik') as 'Açıklama'
                                    FROM Hareketler h
                                    INNER JOIN Musteriler m ON h.MusteriID = m.ID
                                    WHERE m.MusteriNo = @no
                                    ORDER BY h.Tarih DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(sorgu, baglanti);
                    adapter.SelectCommand.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);
                    
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    
                    gridSonIslemler.DataSource = dt;
                    gridViewSonIslemler.BestFitColumns();
                    
                    // Açıklama sütununu daha geniş yap
                    if (gridViewSonIslemler.Columns["Açıklama"] != null)
                        gridViewSonIslemler.Columns["Açıklama"].MinWidth = 150;
                }
            }
            catch (Exception ex)
            {
                // Sessizce geç - kritik değil
                System.Diagnostics.Debug.WriteLine("Son işlemler yüklenemedi: " + ex.Message);
            }
        }

        // Döviz Kurları (Yatırım Hesabı İçin)
        private decimal guncelDolar = 0;
        private decimal guncelEuro = 0;
        private decimal guncelAltin = 0; // Gram altın aslında XML'de yoksa, mocklayabiliriz veya başka yerden çekmeliyiz.

        /// <summary>
        /// Döviz kurlarını TCMB'den çeker (Gerçek Veriler)
        /// </summary>
        private async void DovizKurlariniYukle()
        {
            // Başlangıçta "Yükleniyor" göster
            lblUSD.Text = "USD: Yükleniyor...";
            lblEUR.Text = "EUR: Yükleniyor...";
            lblAltin.Text = "ALTIN: Yükleniyor...";

            try
            {
                using (var client = new System.Net.Http.HttpClient())
                {
                    // TCMB günlük kur XML'i
                    string url = "https://www.tcmb.gov.tr/kurlar/today.xml";
                    string xml = await client.GetStringAsync(url);

                    System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                    doc.LoadXml(xml);

                    // USD kurunu al
                    var usdNode = doc.SelectSingleNode("//Currency[@Kod='USD']/ForexSelling");
                    var eurNode = doc.SelectSingleNode("//Currency[@Kod='EUR']/ForexSelling");
                    
                    decimal usdKur = usdNode != null ? decimal.Parse(usdNode.InnerText, System.Globalization.CultureInfo.InvariantCulture) : 0;
                    decimal eurKur = eurNode != null ? decimal.Parse(eurNode.InnerText, System.Globalization.CultureInfo.InvariantCulture) : 0;
                    
                    // Değişkenlere ata
                    guncelDolar = usdKur;
                    guncelEuro = eurKur;
                    // Altın TCMB'de doğrudan yok, temsili bir değer (örneğin USD * 30 gibi) veya sabit alalım
                    guncelAltin = usdKur * 30; // Yaklaşık gram altın fiyatı simülasyonu

                    // UI'ı güncelle
                    lblUSD.Text = $"USD: {usdKur:N2} TL";
                    lblEUR.Text = $"EUR: {eurKur:N2} TL";
                    lblAltin.Text = $"ALTIN: {guncelAltin:N2} TL/GR";
                    
                    // Yatırım bilgisini güncelle
                    YatirimBilgiGuncelle();
                }
            }
            catch (Exception ex)
            {
                // Hata durumunda varsayılan/simüle kurlar göster (hafta sonu için)
                System.Diagnostics.Debug.WriteLine("Döviz kuru hatası: " + ex.Message);
                
                // Fallback kurlar (yaklaşık değerler)
                guncelDolar = 35.50m;
                guncelEuro = 38.20m;
                guncelAltin = 3200m;
                
                lblUSD.Text = $"USD: {guncelDolar:N2} TL (Tahmini)";
                lblEUR.Text = $"EUR: {guncelEuro:N2} TL (Tahmini)";
                lblAltin.Text = $"ALTIN: {guncelAltin:N2} TL/GR (Tahmini)";
                
                YatirimBilgiGuncelle();
            }
        }

        private void YatirimBilgiGuncelle()
        {
            if (cmbYatirimTuru.SelectedItem == null) return;
            string tur = cmbYatirimTuru.SelectedItem.ToString();
            decimal kur = 0;
            decimal bakiye = 0;

            if (tur == "USD") { kur = guncelDolar; bakiye = aktifMusteri.BakiyeDolar; }
            else if (tur == "EUR") { kur = guncelEuro; bakiye = aktifMusteri.BakiyeEuro; }
            else if (tur == "ALTIN (GR)") { kur = guncelAltin; bakiye = aktifMusteri.BakiyeAltin; }

            lblYatirimBilgi.Text = $"Birim Fiyat: {kur:N2} TL\nSenin Bakiyen: {bakiye:N2} {tur}";
        }

        private void BtnYatirimAl_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtYatirimMiktar.Text, out decimal miktar) || miktar <= 0)
            {
                XtraMessageBox.Show("Geçersiz miktar!", "Hata", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                return;
            }

            string tur = cmbYatirimTuru.SelectedItem.ToString();
            decimal kur = (tur == "USD") ? guncelDolar : (tur == "EUR") ? guncelEuro : guncelAltin;
            decimal tutarTL = miktar * kur;

            if (aktifMusteri.Bakiye < tutarTL)
            {
                XtraMessageBox.Show("Yetersiz TL bakiyesi!", "Hata", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                return;
            }

            if (XtraMessageBox.Show($"{tutarTL:N2} TL karşılığında {miktar} {tur} almak istiyor musunuz?", "Onay", System.Windows.Forms.MessageBoxButtons.YesNo, System.Windows.Forms.MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
            {
                YatirimIslemiYap(tur, miktar, tutarTL, "AL");
            }
        }

        private void BtnYatirimSat_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtYatirimMiktar.Text, out decimal miktar) || miktar <= 0)
            {
                XtraMessageBox.Show("Geçersiz miktar!", "Hata", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                return;
            }

            string tur = cmbYatirimTuru.SelectedItem.ToString();
            decimal mevcutBakiye = (tur == "USD") ? aktifMusteri.BakiyeDolar : (tur == "EUR") ? aktifMusteri.BakiyeEuro : aktifMusteri.BakiyeAltin;
            
            if (mevcutBakiye < miktar)
            {
                XtraMessageBox.Show($"Yetersiz {tur} bakiyesi!", "Hata", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                return;
            }

            decimal kur = (tur == "USD") ? guncelDolar : (tur == "EUR") ? guncelEuro : guncelAltin;
            decimal tutarTL = miktar * kur;

            if (XtraMessageBox.Show($"{miktar} {tur} satıp {tutarTL:N2} TL almak istiyor musunuz?", "Onay", System.Windows.Forms.MessageBoxButtons.YesNo, System.Windows.Forms.MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
            {
                YatirimIslemiYap(tur, miktar, tutarTL, "SAT");
            }
        }

        private void YatirimIslemiYap(string tur, decimal miktar, decimal tutarTL, string islemTipi)
        {
            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    SqlTransaction trans = baglanti.BeginTransaction();
                    try
                    {
                        // 1. TL Bakiyeyi Güncelle
                        string sqlTL = islemTipi == "AL" 
                            ? "UPDATE Musteriler SET Bakiye = Bakiye - @tl WHERE MusteriNo = @no"
                            : "UPDATE Musteriler SET Bakiye = Bakiye + @tl WHERE MusteriNo = @no";
                        
                        SqlCommand cmdTL = new SqlCommand(sqlTL, baglanti, trans);
                        cmdTL.Parameters.AddWithValue("@tl", tutarTL);
                        cmdTL.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);
                        cmdTL.ExecuteNonQuery();

                        // 2. Döviz Bakiyesini Güncelle
                        string kolon = (tur == "USD") ? "BakiyeDolar" : (tur == "EUR") ? "BakiyeEuro" : "BakiyeAltin";
                        string sqlDoviz = islemTipi == "AL"
                            ? $"UPDATE Musteriler SET {kolon} = {kolon} + @mik WHERE MusteriNo = @no"
                            : $"UPDATE Musteriler SET {kolon} = {kolon} - @mik WHERE MusteriNo = @no";
                        
                        SqlCommand cmdDoviz = new SqlCommand(sqlDoviz, baglanti, trans);
                        cmdDoviz.Parameters.AddWithValue("@mik", miktar);
                        cmdDoviz.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);
                        cmdDoviz.ExecuteNonQuery();

                        // 3. Döviz Hareketi Ekle (Alım: +miktar, Satım: -miktar)
                        decimal kur = tutarTL / miktar;
                        decimal dovizMiktar = islemTipi == "AL" ? miktar : -miktar;
                        string insertDoviz = @"INSERT INTO Hareketler (MusteriID, IslemTuru, Tutar, Tarih, Aciklama, ParaBirimi, Kur)
                                        SELECT ID, @tur, @tutar, GETDATE(), @aciklama, @birim, @kur
                                        FROM Musteriler WHERE MusteriNo = @no";
                        
                        SqlCommand cmdHareketDoviz = new SqlCommand(insertDoviz, baglanti, trans);
                        cmdHareketDoviz.Parameters.AddWithValue("@tur", islemTipi == "AL" ? "Döviz Alım" : "Döviz Satım");
                        cmdHareketDoviz.Parameters.AddWithValue("@tutar", dovizMiktar);
                        cmdHareketDoviz.Parameters.AddWithValue("@aciklama", tur);
                        cmdHareketDoviz.Parameters.AddWithValue("@birim", tur);
                        cmdHareketDoviz.Parameters.AddWithValue("@kur", kur);
                        cmdHareketDoviz.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);
                        cmdHareketDoviz.ExecuteNonQuery();

                        // 4. TL Hareketi Ekle (Alım: -TL, Satım: +TL)
                        decimal tlMiktar = islemTipi == "AL" ? -tutarTL : tutarTL;
                        string insertTL = @"INSERT INTO Hareketler (MusteriID, IslemTuru, Tutar, Tarih, Aciklama, ParaBirimi, Kur)
                                        SELECT ID, @tur, @tutar, GETDATE(), @aciklama, @birim, @kur
                                        FROM Musteriler WHERE MusteriNo = @no";
                        
                        SqlCommand cmdHareketTL = new SqlCommand(insertTL, baglanti, trans);
                        cmdHareketTL.Parameters.AddWithValue("@tur", islemTipi == "AL" ? "TL Çıkış" : "TL Giriş");
                        cmdHareketTL.Parameters.AddWithValue("@tutar", tlMiktar);
                        cmdHareketTL.Parameters.AddWithValue("@aciklama", $"{tur} {(islemTipi == "AL" ? "Alım" : "Satım")}");
                        cmdHareketTL.Parameters.AddWithValue("@birim", "TL");
                        cmdHareketTL.Parameters.AddWithValue("@kur", kur);
                        cmdHareketTL.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);
                        cmdHareketTL.ExecuteNonQuery();

                        trans.Commit();
                        
                        // Local nesneyi güncelle
                        if(islemTipi == "AL") {
                            aktifMusteri.Bakiye -= tutarTL;
                            if(tur=="USD") aktifMusteri.BakiyeDolar+=miktar;
                            else if(tur=="EUR") aktifMusteri.BakiyeEuro+=miktar;
                            else aktifMusteri.BakiyeAltin+=miktar;
                        } else {
                            aktifMusteri.Bakiye += tutarTL;
                            if(tur=="USD") aktifMusteri.BakiyeDolar-=miktar;
                            else if(tur=="EUR") aktifMusteri.BakiyeEuro-=miktar;
                            else aktifMusteri.BakiyeAltin-=miktar;
                        }

                        XtraMessageBox.Show("İşlem Başarılı!", "Bilgi", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                        BakiyeGuncelle();
                        YatirimBilgiGuncelle();
                        SonIslemleriYukle();
                        GrafikGuncelle();
                    }
                    catch { trans.Rollback(); throw; }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Yatırım işlemi hatası: " + ex.Message, "Hata", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }
        


        private void GrafikOlustur() {
            // Basit grafik setup
            chartYatirim.Titles.Clear();
            chartYatirim.Titles.Add(new DevExpress.XtraCharts.ChartTitle { Text = "İşlem Hacmi (Saatlik Trend)" });
            
            GrafikGuncelle();
        }

        private void GrafikGuncelle() {
   try 
   {
       using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
       {
           baglanti.Open();
           // Tutar zaten +/- olarak kaydediliyor, direkt SUM al
           string sorgu = @"
                SELECT 
                    FORMAT(Tarih, 'dd.MM HH:00') as Zaman, 
                    ParaBirimi,
                    SUM(Tutar) as Toplam 
                FROM Hareketler h
                INNER JOIN Musteriler m ON h.MusteriID = m.ID
                WHERE m.MusteriNo = @no AND h.Tarih >= DATEADD(hour, -48, GETDATE())
                GROUP BY FORMAT(Tarih, 'dd.MM HH:00'), ParaBirimi
                ORDER BY MIN(Tarih)";

           SqlCommand komut = new SqlCommand(sorgu, baglanti);
           komut.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);
           
           SqlDataReader oku = komut.ExecuteReader();
           
           chartYatirim.Series.Clear();
           
           // Serileri oluştur (Bar/Sütun View)
           var seriTL = new DevExpress.XtraCharts.Series("TL", DevExpress.XtraCharts.ViewType.Bar);
           var seriUSD = new DevExpress.XtraCharts.Series("USD", DevExpress.XtraCharts.ViewType.Bar);
           var seriEUR = new DevExpress.XtraCharts.Series("EUR", DevExpress.XtraCharts.ViewType.Bar);
           var seriGR = new DevExpress.XtraCharts.Series("ALTIN (GR)", DevExpress.XtraCharts.ViewType.Bar);

           while(oku.Read())
           {
               string zaman = oku["Zaman"].ToString();
               string birim = oku["ParaBirimi"].ToString();
               decimal tutar = Convert.ToDecimal(oku["Toplam"]);

               if(birim.Contains("TL") || birim == "Para Yatırma" || birim == "Para Çekme") 
                   seriTL.Points.Add(new DevExpress.XtraCharts.SeriesPoint(zaman, tutar));
               else if(birim.Contains("USD")) 
                   seriUSD.Points.Add(new DevExpress.XtraCharts.SeriesPoint(zaman, tutar));
               else if(birim.Contains("EUR")) 
                   seriEUR.Points.Add(new DevExpress.XtraCharts.SeriesPoint(zaman, tutar));
               else 
                   seriGR.Points.Add(new DevExpress.XtraCharts.SeriesPoint(zaman, tutar));
           }

           chartYatirim.Series.Add(seriTL);
           chartYatirim.Series.Add(seriUSD);
           chartYatirim.Series.Add(seriEUR);
           chartYatirim.Series.Add(seriGR);
           
           // DİKKAT: Seriler eklendikten sonra Diagram otomatik XYDiagram olur.
           if (chartYatirim.Diagram is DevExpress.XtraCharts.XYDiagram diagram)
           {
                diagram.AxisX.Title.Text = "Saat";
                diagram.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                diagram.AxisY.Title.Text = "Tutar (TL)";
                diagram.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                
                // Y eksenini sıfırdan geçir (ortadan çizgi)
                diagram.AxisY.CrosshairAxisLabelOptions.Visibility = DevExpress.Utils.DefaultBoolean.True;
                
                // Sıfır çizgisini göster
                var zeroLine = new DevExpress.XtraCharts.ConstantLine();
                zeroLine.AxisValue = 0;
                zeroLine.Color = System.Drawing.Color.White;
                zeroLine.LineStyle.DashStyle = DevExpress.XtraCharts.DashStyle.Dash;
                zeroLine.LineStyle.Thickness = 2;
                zeroLine.ShowInLegend = false;
                diagram.AxisY.ConstantLines.Clear();
                diagram.AxisY.ConstantLines.Add(zeroLine);
           }
       }
   }
   catch(Exception ex)
   {
       System.Diagnostics.Debug.WriteLine("Grafik hatası: " + ex.Message);
   }
}

        #region Bakiye İşlemleri

        private void BakiyeGuncelle()
        {
            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();

                    if (aktifKartID == 0) // Ana Hesap
                    {
                        string sorgu = "SELECT Bakiye FROM Musteriler WHERE MusteriNo = @no";
                        SqlCommand komut = new SqlCommand(sorgu, baglanti);
                        komut.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);

                        object sonuc = komut.ExecuteScalar();
                        if (sonuc != null)
                        {
                            aktifMusteri.Bakiye = Convert.ToDecimal(sonuc);
                            lblBakiye.Text = $"{aktifMusteri.Bakiye:N2} TL";
                            lblBakiyeLabel.Text = "Mevcut Bakiyeniz:";
                        }
                    }
                    else // Kredi Kartı
                    {
                        string sorgu = @"SELECT k.KartAdi, k.[Limit], k.KullanilanLimit 
                                       FROM KrediKartlari k
                                       INNER JOIN Musteriler m ON k.MusteriID = m.ID
                                       WHERE k.ID = @id AND m.MusteriNo = @no";
                        
                        SqlCommand komut = new SqlCommand(sorgu, baglanti);
                        komut.Parameters.AddWithValue("@id", aktifKartID);
                        komut.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);

                        using (var reader = komut.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string kartAdi = reader.GetString(0);
                                decimal limit = reader.GetDecimal(1);
                                decimal kullanilan = reader.GetDecimal(2);
                                decimal kalanLimit = limit - kullanilan;

                                lblBakiye.Text = $"{kalanLimit:N2} TL";
                                lblBakiyeLabel.Text = $"{kartAdi} Limiti:";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Bakiye güncellenirken hata: " + ex.Message, "Hata", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Fatura Ödeme

        private void btnFaturaOde_Click(object sender, EventArgs e)
        {
            if (cmbFaturaTipi.SelectedItem == null)
            {
                XtraMessageBox.Show("Lütfen fatura tipi seçiniz!", "Uyarı", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtFaturaTutar.Text, out decimal tutar) || tutar <= 0)
            {
                XtraMessageBox.Show("Geçersiz tutar!", "Uyarı", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            if (aktifMusteri.Bakiye < tutar)
            {
                XtraMessageBox.Show("Yetersiz bakiye!", "Uyarı", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            string faturaTipi = cmbFaturaTipi.SelectedItem.ToString();
            
            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    SqlTransaction trans = baglanti.BeginTransaction();

                    try
                    {
                        // 1. Bakiyeyi düş
                        string sorgu1 = "UPDATE Musteriler SET Bakiye = Bakiye - @tutar WHERE MusteriNo = @no";
                        SqlCommand komut1 = new SqlCommand(sorgu1, baglanti, trans);
                        komut1.Parameters.AddWithValue("@tutar", tutar);
                        komut1.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);
                        komut1.ExecuteNonQuery();

                        // 2. İşlem geçmişine kaydet
                        IslemKaydet(baglanti, trans, "Fatura Ödeme", tutar, faturaTipi);

                        trans.Commit();
                        XtraMessageBox.Show($"✅ {faturaTipi} faturası ödendi!\n\nTutar: ₺ {tutar:N2}", 
                            "Fatura Ödeme Başarılı", 
                            System.Windows.Forms.MessageBoxButtons.OK, 
                            System.Windows.Forms.MessageBoxIcon.Information);
                        
                        txtFaturaTutar.Text = "";
                        BakiyeGuncelle();
                        SonIslemleriYukle();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Fatura ödeme hatası: " + ex.Message, "Hata", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Para Yatırma / Çekme

        private void btnYatir_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtTutar.Text, out decimal tutar) && tutar > 0)
            {
                IslemYap(tutar, aktifKartID == 0 ? "Para Yatırma" : "Kart Borcu Ödeme");
            }
            else
            {
                XtraMessageBox.Show("Geçersiz tutar!", "Uyarı", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
            }
        }

        private void btnCek_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtTutar.Text, out decimal tutar) && tutar > 0)
            {
                bool islemYapilabilir = false;

                if (aktifKartID == 0) // Ana Hesap
                {
                    if (aktifMusteri.Bakiye >= tutar)
                        islemYapilabilir = true;
                    else
                        XtraMessageBox.Show("Yetersiz bakiye!", "Uyarı", 
                            System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                }
                else // Kredi Kartı
                {
                    // Kart limitini kontrol et
                    try
                    {
                        using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                        {
                            baglanti.Open();
                            string sorgu = "SELECT [Limit], KullanilanLimit FROM KrediKartlari WHERE ID = @id";
                            SqlCommand komut = new SqlCommand(sorgu, baglanti);
                            komut.Parameters.AddWithValue("@id", aktifKartID);
                            
                            using (var reader = komut.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    decimal limit = reader.GetDecimal(0);
                                    decimal kullanilan = reader.GetDecimal(1);
                                    if (limit - kullanilan >= tutar)
                                        islemYapilabilir = true;
                                    else
                                        XtraMessageBox.Show("Kart limiti yetersiz!", "Uyarı", 
                                            System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        XtraMessageBox.Show("Kart bilgisi okunamadı: " + ex.Message);
                    }
                }

                if (islemYapilabilir)
                {
                    IslemYap(-tutar, aktifKartID == 0 ? "Para Çekme" : "Nakit Avans");
                }
            }
            else
            {
                XtraMessageBox.Show("Geçersiz tutar!", "Uyarı", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
            }
        }

        private void IslemYap(decimal tutar, string islemTuru)
        {
            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    SqlTransaction trans = baglanti.BeginTransaction();

                    try
                    {
                        string aciklamaEk = "";

                        if (aktifKartID == 0) // Ana Hesap
                        {
                            string sorgu = "UPDATE Musteriler SET Bakiye = Bakiye + @tutar WHERE MusteriNo = @no";
                            SqlCommand komut = new SqlCommand(sorgu, baglanti, trans);
                            komut.Parameters.AddWithValue("@tutar", tutar);
                            komut.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);
                            komut.ExecuteNonQuery();
                        }
                        else // Kredi Kartı
                        {
                            // Kart ismini al
                            string kartAdiSorgu = "SELECT KartAdi FROM KrediKartlari WHERE ID = @id";
                            SqlCommand kartKomut = new SqlCommand(kartAdiSorgu, baglanti, trans);
                            kartKomut.Parameters.AddWithValue("@id", aktifKartID);
                            string kartAdi = kartKomut.ExecuteScalar()?.ToString() ?? "Kredi Kartı";
                            aciklamaEk = $" ({kartAdi})";

                            if (tutar < 0) // Nakit Avans (Para Çekme) -> Borç Artar
                            {
                                decimal cekilen = Math.Abs(tutar);
                                string sorgu = "UPDATE KrediKartlari SET Borc = Borc + @cekilen, KullanilanLimit = KullanilanLimit + @cekilen WHERE ID = @id";
                                SqlCommand komut = new SqlCommand(sorgu, baglanti, trans);
                                komut.Parameters.AddWithValue("@cekilen", cekilen);
                                komut.Parameters.AddWithValue("@id", aktifKartID);
                                komut.ExecuteNonQuery();
                            }
                            else // Borç Ödeme (Para Yatırma) -> Borç Azalır
                            {
                                string sorgu = "UPDATE KrediKartlari SET Borc = Borc - @yatirilan, KullanilanLimit = KullanilanLimit - @yatirilan WHERE ID = @id";
                                SqlCommand komut = new SqlCommand(sorgu, baglanti, trans);
                                komut.Parameters.AddWithValue("@yatirilan", tutar);
                                komut.Parameters.AddWithValue("@id", aktifKartID);
                                komut.ExecuteNonQuery();
                            }
                        }

                        // 2. İşlem geçmişine kaydet
                        string aciklama = (tutar > 0 ? "Hesaba para yatırıldı" : "Hesaptan para çekildi") + aciklamaEk;
                        if (islemTuru == "Kart Borcu Ödeme") aciklama = "Kredi kartı borcu ödendi" + aciklamaEk;
                        if (islemTuru == "Nakit Avans") aciklama = "Kredi kartından nakit avans" + aciklamaEk;

                        IslemKaydet(baglanti, trans, islemTuru, Math.Abs(tutar), aciklama);

                        trans.Commit();

                        string mesaj = tutar > 0 ? "yatırıldı/ödendi" : "çekildi";
                        XtraMessageBox.Show($"₺ {Math.Abs(tutar):N2} {mesaj}.", "Başarılı", 
                            System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                        txtTutar.Text = "";
                        BakiyeGuncelle();
                        KartlariYukle(); // Kart bilgilerini de güncelle
                        SonIslemleriYukle(); // Geçmiş listesini güncelle
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("İşlem hatası: " + ex.Message, "Hata", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Havale İşlemi

        private void btnHavale_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtTutar.Text, out decimal tutar) || tutar <= 0)
            {
                XtraMessageBox.Show("Geçersiz tutar!", "Uyarı", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtHedefNo.Text, out int hedefNo))
            {
                XtraMessageBox.Show("Geçersiz hedef müşteri numarası.", "Uyarı", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            if (hedefNo == aktifMusteri.MusteriNo)
            {
                XtraMessageBox.Show("Kendinize havale yapamazsınız.", "Uyarı", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            decimal islemUcreti = 5.0m;

            if (aktifMusteri.Bakiye < tutar + islemUcreti)
            {
                XtraMessageBox.Show($"Yetersiz bakiye! İşlem ücreti ({islemUcreti:C2}) ile birlikte toplam {tutar+islemUcreti:C2} TL gerekmektedir.", "Uyarı", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = XtraMessageBox.Show(
                $"Bu işlemden {islemUcreti:C2} işlem ücreti alınacaktır.\n" +
                $"Toplam düşülecek tutar: {tutar + islemUcreti:C2}\n\n" +
                $"Onaylıyor musunuz?", 
                "Ücret Bilgilendirmesi", 
                System.Windows.Forms.MessageBoxButtons.YesNo, 
                System.Windows.Forms.MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                HavaleYap(tutar, hedefNo, islemUcreti);
            }
        }

        private void HavaleYap(decimal tutar, int hedefNo, decimal islemUcreti)
        {
            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    SqlTransaction trans = baglanti.BeginTransaction();

                    try
                    {
                        // Önce alıcının adını çek
                        string aliciAd = "";
                        string aliciSoyad = "";
                        string aliciSorgu = "SELECT Ad, Soyad FROM Musteriler WHERE MusteriNo = @aliciNo";
                        SqlCommand aliciKomut = new SqlCommand(aliciSorgu, baglanti, trans);
                        aliciKomut.Parameters.AddWithValue("@aliciNo", hedefNo);
                        using (SqlDataReader reader = aliciKomut.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                aliciAd = reader["Ad"].ToString();
                                aliciSoyad = reader["Soyad"].ToString();
                            }
                        }

                        if (string.IsNullOrEmpty(aliciAd))
                        {
                            trans.Rollback();
                            XtraMessageBox.Show("Hedef müşteri bulunamadı!", "Hata", 
                                System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                            return;
                        }

                        // 1. Gönderenden düş (Tutar + Ücret)
                        string sorgu1 = "UPDATE Musteriler SET Bakiye = Bakiye - @toplamTutar WHERE MusteriNo = @gonderenNo";
                        SqlCommand komut1 = new SqlCommand(sorgu1, baglanti, trans);
                        komut1.Parameters.AddWithValue("@toplamTutar", tutar + islemUcreti);
                        komut1.Parameters.AddWithValue("@gonderenNo", aktifMusteri.MusteriNo);
                        komut1.ExecuteNonQuery();

                        // 2. Alıcıya ekle (Sadece Tutar)
                        string sorgu2 = "UPDATE Musteriler SET Bakiye = Bakiye + @tutar WHERE MusteriNo = @aliciNo";
                        SqlCommand komut2 = new SqlCommand(sorgu2, baglanti, trans);
                        komut2.Parameters.AddWithValue("@tutar", tutar);
                        komut2.Parameters.AddWithValue("@aliciNo", hedefNo);
                        komut2.ExecuteNonQuery();

                        // 3. Gönderen için işlem kaydet (Havale)
                        IslemKaydet(baglanti, trans, "Havale Gönderme", tutar, 
                            $"Alıcı: Müşteri No {hedefNo}");

                        // 4. Gönderen için işlem kaydet (Ücret)
                        if (islemUcreti > 0)
                        {
                            IslemKaydet(baglanti, trans, "İşlem Ücreti", islemUcreti, "Havale İşlem Ücreti");
                        }

                        // 4. Alıcı için işlem kaydet (gönderenin bilgileri ile)
                        IslemKaydetAlici(baglanti, trans, hedefNo, "Havale Alındı", tutar, 
                            $"Gönderen: {aktifMusteri.Ad} {aktifMusteri.Soyad} (No: {aktifMusteri.MusteriNo})");

                        trans.Commit();
                        
                        // Maskelenmiş isim oluştur (S**** A****)
                        string maskeliAd = aliciAd.Length > 0 ? aliciAd[0] + new string('*', aliciAd.Length - 1) : "";
                        string maskeliSoyad = aliciSoyad.Length > 0 ? aliciSoyad[0] + new string('*', aliciSoyad.Length - 1) : "";
                        
                        XtraMessageBox.Show($"{maskeliAd} {maskeliSoyad} kişisine ₺{tutar:N2} gönderildi.", "Başarılı", 
                            System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                        txtTutar.Text = "";
                        txtHedefNo.Text = "";
                        BakiyeGuncelle();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Havale hatası: " + ex.Message, "Hata", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        #endregion

        #region İşlem Geçmişi

        /// <summary>
        /// Aktif müşteri için işlem kaydeder
        /// </summary>
        private void IslemKaydet(SqlConnection baglanti, SqlTransaction trans, string islemTuru, decimal tutar, string aciklama)
        {
            string idSorgu = "SELECT ID FROM Musteriler WHERE MusteriNo = @no";
            SqlCommand idKomut = new SqlCommand(idSorgu, baglanti, trans);
            idKomut.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);
            int musteriId = Convert.ToInt32(idKomut.ExecuteScalar());

            string sorgu = @"INSERT INTO Hareketler (MusteriID, IslemTuru, Tutar, Tarih, Aciklama) 
                            VALUES (@musteriId, @islemTuru, @tutar, GETDATE(), @aciklama)";
            SqlCommand komut = new SqlCommand(sorgu, baglanti, trans);
            komut.Parameters.AddWithValue("@musteriId", musteriId);
            komut.Parameters.AddWithValue("@islemTuru", islemTuru);
            komut.Parameters.AddWithValue("@tutar", tutar);
            komut.Parameters.AddWithValue("@aciklama", aciklama);
            komut.ExecuteNonQuery();
        }

        /// <summary>
        /// Alıcı müşteri için işlem kaydeder (havale alan kişi)
        /// </summary>
        private void IslemKaydetAlici(SqlConnection baglanti, SqlTransaction trans, int aliciMusteriNo, string islemTuru, decimal tutar, string aciklama)
        {
            string idSorgu = "SELECT ID FROM Musteriler WHERE MusteriNo = @no";
            SqlCommand idKomut = new SqlCommand(idSorgu, baglanti, trans);
            idKomut.Parameters.AddWithValue("@no", aliciMusteriNo);
            object result = idKomut.ExecuteScalar();
            
            if (result != null)
            {
                int aliciId = Convert.ToInt32(result);
                string sorgu = @"INSERT INTO Hareketler (MusteriID, IslemTuru, Tutar, Tarih, Aciklama) 
                                VALUES (@musteriId, @islemTuru, @tutar, GETDATE(), @aciklama)";
                SqlCommand komut = new SqlCommand(sorgu, baglanti, trans);
                komut.Parameters.AddWithValue("@musteriId", aliciId);
                komut.Parameters.AddWithValue("@islemTuru", islemTuru);
                komut.Parameters.AddWithValue("@tutar", tutar);
                komut.Parameters.AddWithValue("@aciklama", aciklama);
                komut.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// İşlem geçmişini DevExpress GridControl ile görüntüler
        /// </summary>
        private void btnGecmis_Click(object sender, EventArgs e)
        {
            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    string sorgu = @"SELECT 
                                    FORMAT(h.Tarih, 'dd.MM.yyyy HH:mm') as 'Tarih / Saat', 
                                    h.IslemTuru as 'İşlem Türü', 
                                    h.Tutar as 'Tutar (₺)', 
                                    h.Aciklama as 'Açıklama' 
                                    FROM Hareketler h
                                    INNER JOIN Musteriler m ON h.MusteriID = m.ID
                                    WHERE m.MusteriNo = @no
                                    ORDER BY h.Tarih DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(sorgu, baglanti);
                    adapter.SelectCommand.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);
                    
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // DevExpress XtraForm ile göster - BÜYÜK BOYUT
                    using (var gecmisForm = new XtraForm())
                    {
                        gecmisForm.Text = "📜 İşlem Geçmişi - " + aktifMusteri.Ad + " " + aktifMusteri.Soyad;
                        gecmisForm.Size = new System.Drawing.Size(800, 550);
                        gecmisForm.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
                        gecmisForm.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
                        gecmisForm.MaximizeBox = false;
                        gecmisForm.MinimizeBox = false;

                        var grid = new DevExpress.XtraGrid.GridControl();
                        grid.Dock = System.Windows.Forms.DockStyle.Fill;
                        grid.DataSource = dt;
                        
                        var view = new DevExpress.XtraGrid.Views.Grid.GridView(grid);
                        view.OptionsBehavior.Editable = false;
                        view.OptionsView.ShowGroupPanel = false;
                        view.OptionsView.RowAutoHeight = true;
                        view.Appearance.HeaderPanel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
                        view.Appearance.Row.Font = new System.Drawing.Font("Segoe UI", 10F);
                        view.RowHeight = 30;
                        grid.MainView = view;

                        gecmisForm.Controls.Add(grid);
                        gecmisForm.ShowDialog(this);
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Geçmiş yüklenirken hata: " + ex.Message, "Hata", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Şifre Değiştirme

        /// <summary>
        /// DevExpress ile şifre değiştirme dialog'u - BÜYÜK BOYUT
        /// </summary>
        private void btnSifreDegistir_Click(object sender, EventArgs e)
        {
            using (var sifreForm = new XtraForm())
            {
                sifreForm.Text = "🔐 Şifre Değiştir";
                sifreForm.Size = new System.Drawing.Size(450, 380);
                sifreForm.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
                sifreForm.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
                sifreForm.MaximizeBox = false;
                sifreForm.MinimizeBox = false;

                var lblEski = new LabelControl { Text = "Mevcut Şifre:", Location = new System.Drawing.Point(40, 40) };
                lblEski.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);

                var txtEski = new TextEdit { Location = new System.Drawing.Point(40, 70), Size = new System.Drawing.Size(350, 35) };
                txtEski.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
                txtEski.Properties.PasswordChar = '●';

                var lblYeni = new LabelControl { Text = "Yeni Şifre:", Location = new System.Drawing.Point(40, 120) };
                lblYeni.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);

                var txtYeni = new TextEdit { Location = new System.Drawing.Point(40, 150), Size = new System.Drawing.Size(350, 35) };
                txtYeni.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
                txtYeni.Properties.PasswordChar = '●';

                var lblTekrar = new LabelControl { Text = "Yeni Şifre (Tekrar):", Location = new System.Drawing.Point(40, 200) };
                lblTekrar.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);

                var txtTekrar = new TextEdit { Location = new System.Drawing.Point(40, 230), Size = new System.Drawing.Size(350, 35) };
                txtTekrar.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
                txtTekrar.Properties.PasswordChar = '●';

                var btnKaydet = new SimpleButton { Text = "ŞİFREYİ DEĞİŞTİR", Location = new System.Drawing.Point(110, 290), Size = new System.Drawing.Size(220, 50) };
                btnKaydet.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
                btnKaydet.Appearance.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
                btnKaydet.Appearance.ForeColor = System.Drawing.Color.White;
                btnKaydet.Appearance.Options.UseBackColor = true;
                btnKaydet.Appearance.Options.UseForeColor = true;
                btnKaydet.Appearance.Options.UseFont = true;
                btnKaydet.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;

                btnKaydet.Click += (s, args) =>
                {
                    if (txtYeni.Text != txtTekrar.Text)
                    {
                        XtraMessageBox.Show("Yeni şifreler eşleşmiyor!", "Uyarı", 
                            System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                        return;
                    }

                    if (txtYeni.Text.Length < 4)
                    {
                        XtraMessageBox.Show("Şifre en az 4 karakter olmalı!", "Uyarı", 
                            System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                        return;
                    }

                    if (SifreDegistir(txtEski.Text, txtYeni.Text))
                    {
                        XtraMessageBox.Show("Şifreniz başarıyla değiştirildi!", "Başarılı", 
                            System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                        sifreForm.Close();
                    }
                };

                sifreForm.Controls.AddRange(new System.Windows.Forms.Control[] { 
                    lblEski, txtEski, lblYeni, txtYeni, lblTekrar, txtTekrar, btnKaydet 
                });
                sifreForm.ShowDialog(this);
            }
        }

        private bool SifreDegistir(string eskiSifre, string yeniSifre)
        {
            try
            {
                string eskiHash = SifrelemeHelper.SHA256Hash(eskiSifre);
                string yeniHash = SifrelemeHelper.SHA256Hash(yeniSifre);

                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();

                    string kontrolSorgu = "SELECT COUNT(*) FROM Musteriler WHERE MusteriNo = @no AND Sifre = @eskiSifre";
                    SqlCommand kontrolKomut = new SqlCommand(kontrolSorgu, baglanti);
                    kontrolKomut.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);
                    kontrolKomut.Parameters.AddWithValue("@eskiSifre", eskiHash);
                    
                    int sonuc = Convert.ToInt32(kontrolKomut.ExecuteScalar());
                    if (sonuc == 0)
                    {
                        XtraMessageBox.Show("Mevcut şifre hatalı!", "Hata", 
                            System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                        return false;
                    }

                    string guncelSorgu = "UPDATE Musteriler SET Sifre = @yeniSifre WHERE MusteriNo = @no";
                    SqlCommand guncelKomut = new SqlCommand(guncelSorgu, baglanti);
                    guncelKomut.Parameters.AddWithValue("@yeniSifre", yeniHash);
                    guncelKomut.Parameters.AddWithValue("@no", aktifMusteri.MusteriNo);
                    guncelKomut.ExecuteNonQuery();

                    return true;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Şifre değiştirme hatası: " + ex.Message, "Hata", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }

        #endregion

        #region Çıkış

        private void btnCikis_Click(object sender, EventArgs e)
        {
            var result = XtraMessageBox.Show("Oturumu kapatmak istediğinize emin misiniz?", "Çıkış", 
                System.Windows.Forms.MessageBoxButtons.YesNo, System.Windows.Forms.MessageBoxIcon.Question);
            
            if (result == System.Windows.Forms.DialogResult.Yes)
            {
                var loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
        }

        #endregion
    }
}
