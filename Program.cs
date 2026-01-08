using System;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.UserSkins;

namespace BankaOto
{
    internal static class Program
    {
        /// <summary>
        /// Banka Otomasyonu - Premium UI
        /// </summary>
        [STAThread]
        static void Main()
        {
            // DevExpress Premium Tema - Office 2019 Colorful (Modern & Profesyonel)
            DevExpress.XtraEditors.WindowsFormsSettings.DefaultLookAndFeel.SetSkinStyle(
                SkinSvgPalette.Bezier.OfficeColorful);
            
            // Modern font ayarları
            DevExpress.XtraEditors.WindowsFormsSettings.DefaultFont = 
                new System.Drawing.Font("Segoe UI", 10F);
            
            // Touch scroll desteği
            DevExpress.XtraEditors.WindowsFormsSettings.ScrollUIMode = 
                DevExpress.XtraEditors.ScrollUIMode.Touch;
            
            // Form köşelerini yuvarla
            DevExpress.XtraEditors.WindowsFormsSettings.FormThickBorder = true;
            
            // High DPI desteği
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            ApplicationConfiguration.Initialize();
            
            // Veritabanını Güncelle
            VeritabaniGuncelle();

            // Uygulamayı başlat
            Application.Run(new LoginForm());
        }

        private static void VeritabaniGuncelle()
        {
            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    
                    // 1. Musteriler Tablosu Güncellemesi
                    string checkMusteriler = "SELECT * FROM sys.columns WHERE Name = N'BakiyeDolar' AND Object_ID = Object_ID(N'Musteriler')";
                    var cmdCheck = new System.Data.SqlClient.SqlCommand(checkMusteriler, baglanti);
                    var exists = cmdCheck.ExecuteScalar();
                    
                    if (exists == null)
                    {
                        string alterMusteriler = @"
                            ALTER TABLE Musteriler ADD BakiyeDolar decimal(18,2) NOT NULL DEFAULT 0;
                            ALTER TABLE Musteriler ADD BakiyeEuro decimal(18,2) NOT NULL DEFAULT 0;
                            ALTER TABLE Musteriler ADD BakiyeAltin decimal(18,2) NOT NULL DEFAULT 0;";
                        
                        new System.Data.SqlClient.SqlCommand(alterMusteriler, baglanti).ExecuteNonQuery();
                    }

                    // 2. Hareketler Tablosu Güncellemesi
                    string checkHareketler = "SELECT * FROM sys.columns WHERE Name = N'ParaBirimi' AND Object_ID = Object_ID(N'Hareketler')";
                    cmdCheck.CommandText = checkHareketler;
                    exists = cmdCheck.ExecuteScalar();

                    if (exists == null)
                    {
                        string alterHareketler = @"
                            ALTER TABLE Hareketler ADD ParaBirimi nvarchar(10) NOT NULL DEFAULT 'TL';
                            ALTER TABLE Hareketler ADD Kur decimal(18, 4) NOT NULL DEFAULT 1;";
                        
                        new System.Data.SqlClient.SqlCommand(alterHareketler, baglanti).ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Kritik hata değilse devam et, ama kullanıcıyı uyar
                MessageBox.Show("Veritabanı güncellenirken bir sorun oluştu: " + ex.Message + 
                    "\n\nUygulama çalışabilir ancak bazı özellikler eksik olabilir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

    }
}
