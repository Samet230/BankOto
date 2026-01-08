using System;

namespace BankaOto
{
    /// <summary>
    /// Hesap hareketlerini (Para yatırma, çekme, havale vb.) temsil eden model sınıfı
    /// </summary>
    public class Hareket
    {
        public int ID { get; set; }
        public int MusteriID { get; set; }
        public string IslemTuru { get; set; } // "Yatirma", "Cekme", "Havale"
        public decimal Tutar { get; set; }
        public DateTime Tarih { get; set; }
        public string Aciklama { get; set; }

        public override string ToString()
        {
            return $"{Tarih:dd.MM.yyyy HH:mm} - {IslemTuru}: {Tutar:C2} ({Aciklama})";
        }
    }
}
