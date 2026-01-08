using System;
using System.Security.Cryptography;
using System.Text;

namespace BankaOto
{
    /// <summary>
    /// SHA256 şifreleme için yardımcı sınıf
    /// Kullanıcı şifrelerini güvenli bir şekilde hash'ler
    /// </summary>
    public static class SifrelemeHelper
    {
        /// <summary>
        /// Verilen metni SHA256 algoritması ile hashler
        /// </summary>
        /// <param name="metin">Hash'lenecek metin (şifre)</param>
        /// <returns>64 karakterlik SHA256 hash string'i</returns>
        public static string SHA256Hash(string metin)
        {
            if (string.IsNullOrEmpty(metin))
                return string.Empty;

            using (SHA256 sha256 = SHA256.Create())
            {
                // Metni byte array'e çevir
                byte[] bytes = Encoding.UTF8.GetBytes(metin);
                
                // Hash hesapla
                byte[] hashBytes = sha256.ComputeHash(bytes);
                
                // Byte array'i hexadecimal string'e çevir
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    builder.Append(hashBytes[i].ToString("x2")); // lowercase hex
                }
                
                return builder.ToString();
            }
        }

        /// <summary>
        /// İki hash'in eşit olup olmadığını kontrol eder
        /// </summary>
        public static bool HashKarsilastir(string plainText, string hash)
        {
            string hesaplananHash = SHA256Hash(plainText);
            return string.Equals(hesaplananHash, hash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
