using System.Windows.Media;

namespace MirIgrushekApp
{
    /// <summary>
    /// Константы оформления из руководства по стилю.
    /// </summary>
    public static class AppStyle
    {
        /// <summary>Название компании для заголовков окон.</summary>
        public const string CompanyName = "МирИгрушек";

        /// <summary>Скидка, больше которой строка подсвечивается (в процентах).</summary>
        public const int DiscountThreshold = 17;

        /// <summary>Фон строки с большой скидкой.</summary>
        public static readonly Brush DiscountBrush = MakeBrush("#FFDEAD");

        /// <summary>Цвет текста на фоне большой скидки.</summary>
        public static readonly Brush DiscountForeground = MakeBrush("#000000");

        /// <summary>Фон строки товара, которого нет на складе.</summary>
        public static readonly Brush NoStockBrush = MakeBrush("#ADD8E6");

        private static Brush MakeBrush(string hex)
        {
            SolidColorBrush brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex);
            brush.Freeze();
            return brush;
        }
    }
}
