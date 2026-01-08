using System.Collections.Generic;
using System.Threading.Tasks;

namespace BankaOto
{
    /// <summary>
    /// Yapay zeka servisleri için standart arayüz
    /// </summary>
    public interface IAiService
    {
        /// <summary>
        /// Kullanıcının sorusunu ve finansal verilerini analiz ederek yanıt üretir
        /// </summary>
        /// <param name="musteri">Müşteri bilgileri</param>
        /// <param name="sonIslemler">Son işlem geçmişi</param>
        /// <param name="kullaniciSorusu">Kullanıcının doğal dildeki sorusu</param>
        /// <returns>AI tarafından üretilen yanıt</returns>
        Task<string> AnalizEtAsync(Musteri musteri, List<Hareket> sonIslemler, string kullaniciSorusu);

        /// <summary>
        /// Servisin aktif ve çalışır durumda olup olmadığını kontrol eder
        /// </summary>
        Task<bool> BaglantiKontrolAsync();
    }
}
