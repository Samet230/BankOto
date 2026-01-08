using System;
using System.Data.SqlClient;
using System.IO;
using System.Text.Json;

namespace BankaOto
{
    /// <summary>
    /// Veritabanı bağlantı yönetimi
    /// Connection string artık appsettings.json'dan okunuyor
    /// </summary>
    public static class VeritabaniBaglantisi
    {
        private static string? _connectionString;

        /// <summary>
        /// Connection string'i appsettings.json'dan okur
        /// </summary>
        private static string ConnectionString
        {
            get
            {
                if (_connectionString == null)
                {
                    try
                    {
                        string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
                        if (File.Exists(configPath))
                        {
                            string json = File.ReadAllText(configPath);
                            using (JsonDocument doc = JsonDocument.Parse(json))
                            {
                                _connectionString = doc.RootElement
                                    .GetProperty("ConnectionStrings")
                                    .GetProperty("BankaDb")
                                    .GetString();
                            }
                        }
                        
                        // Fallback - config dosyası yoksa varsayılan
                        if (string.IsNullOrEmpty(_connectionString))
                        {
                            _connectionString = "Server=NEBULIM\\SQLEXPRESS07;Database=BankaOtoDb;Trusted_Connection=True;TrustServerCertificate=True;";
                        }
                    }
                    catch
                    {
                        // Hata durumunda varsayılan connection string
                        _connectionString = "Server=NEBULIM\\SQLEXPRESS07;Database=BankaOtoDb;Trusted_Connection=True;TrustServerCertificate=True;";
                    }
                }
                return _connectionString!;
            }
        }

        /// <summary>
        /// Yeni bir SQL bağlantısı döndürür
        /// </summary>
        public static SqlConnection BaglantiGetir()
        {
            return new SqlConnection(ConnectionString);
        }

        /// <summary>
        /// Admin bilgilerini config'den okur
        /// </summary>
        public static (string username, string passwordHash) AdminBilgileriGetir()
        {
            try
            {
                string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
                if (File.Exists(configPath))
                {
                    string json = File.ReadAllText(configPath);
                    using (JsonDocument doc = JsonDocument.Parse(json))
                    {
                        var admin = doc.RootElement.GetProperty("AdminCredentials");
                        string username = admin.GetProperty("Username").GetString() ?? "admin";
                        string passwordHash = admin.GetProperty("PasswordHash").GetString() ?? "";
                        return (username, passwordHash);
                    }
                }
            }
            catch { }
            
            // Fallback
            return ("admin", SifrelemeHelper.SHA256Hash("123"));
        }
    }
}
