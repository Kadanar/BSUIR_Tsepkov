namespace BSUIR_Tsepkov.Domain.Entities
{
    /// <summary>
    /// Категория товаров зоомагазина
    /// </summary>
    public class Category
    {
        public int Id { get; set; }

        // Название категории для отображения
        public string Name { get; set; } = string.Empty;

        // Имя на английском в нотации kebab, используется в маршруте
        public string NormalizedName { get; set; } = string.Empty;
    }
}
