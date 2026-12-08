namespace BSUIR_Tsepkov.UI.Models
{
    /// <summary>
    /// Данные для отрисовки кнопок переключения страниц
    /// </summary>
    public class PagerModel
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        // Формирует адрес страницы по её номеру
        public Func<int, string> PageUrl { get; set; } = _ => "#";
    }
}
