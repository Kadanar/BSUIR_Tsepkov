namespace BSUIR_Tsepkov.Domain.Models
{
    /// <summary>
    /// Данные, используемые при получении списка объектов
    /// </summary>
    public class ListModel<T>
    {
        // запрошенный список объектов
        public List<T> Items { get; set; } = new();

        // номер текущей страницы
        public int CurrentPage { get; set; } = 1;

        // общее количество страниц
        public int TotalPages { get; set; } = 1;
    }
}
