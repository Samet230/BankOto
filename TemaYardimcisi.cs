using DevExpress.LookAndFeel;
using System.Drawing;

namespace BankaOto
{
    /// <summary>
    /// Tema yonetimi icin yardimci sinif
    /// Dark/Light mod gecisi saglar
    /// </summary>
    public static class TemaYardimcisi
    {
        private static bool _darkMode = false;

        /// <summary>
        /// Aktif tema Dark mi?
        /// </summary>
        public static bool DarkMode => _darkMode;

        // Dark tema renkleri
        public static readonly Color DarkBackground = Color.FromArgb(30, 30, 30);
        public static readonly Color DarkPanelBackground = Color.FromArgb(45, 45, 48);
        public static readonly Color DarkHeaderBackground = Color.FromArgb(28, 28, 28);
        public static readonly Color DarkText = Color.FromArgb(241, 241, 241);
        public static readonly Color DarkSecondaryText = Color.FromArgb(180, 180, 180);

        // Light tema renkleri
        public static readonly Color LightBackground = Color.FromArgb(240, 244, 248);
        public static readonly Color LightPanelBackground = Color.White;
        public static readonly Color LightHeaderBackground = Color.FromArgb(41, 128, 185);
        public static readonly Color LightText = Color.FromArgb(44, 62, 80);
        public static readonly Color LightSecondaryText = Color.Gray;

        /// <summary>
        /// Light temayi uygula
        /// </summary>
        public static void LightTemaUygula()
        {
            UserLookAndFeel.Default.SkinName = "Office 2019 Colorful";
            _darkMode = false;
        }

        /// <summary>
        /// Dark temayi uygula
        /// </summary>
        public static void DarkTemaUygula()
        {
            UserLookAndFeel.Default.SkinName = "Visual Studio 2013 Dark";
            _darkMode = true;
        }

        /// <summary>
        /// Tema arasinda gecis yap
        /// </summary>
        public static void TemaGecis()
        {
            if (_darkMode)
            {
                LightTemaUygula();
            }
            else
            {
                DarkTemaUygula();
            }
        }

        /// <summary>
        /// Mevcut arka plan rengini dondur
        /// </summary>
        public static Color ArkaPlanRengi => _darkMode ? DarkBackground : LightBackground;

        /// <summary>
        /// Mevcut panel arka plan rengini dondur
        /// </summary>
        public static Color PanelArkaPlanRengi => _darkMode ? DarkPanelBackground : LightPanelBackground;

        /// <summary>
        /// Mevcut header arka plan rengini dondur
        /// </summary>
        public static Color HeaderArkaPlanRengi => _darkMode ? DarkHeaderBackground : LightHeaderBackground;

        /// <summary>
        /// Mevcut metin rengini dondur
        /// </summary>
        public static Color MetinRengi => _darkMode ? DarkText : LightText;

        /// <summary>
        /// Mevcut tema adini dondur
        /// </summary>
        public static string MevcutTemaAdi => _darkMode ? "Light" : "Dark";
    }
}
