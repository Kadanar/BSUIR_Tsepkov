using System.ComponentModel.DataAnnotations;

namespace BSUIR_Tsepkov.Domain.Entities
{
    /// <summary>
    /// Товар зоомагазина
    /// </summary>
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Укажите название")]
        [Display(Name = "Название")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Описание")]
        public string Description { get; set; } = string.Empty;

        [Range(0.01, 100000, ErrorMessage = "Цена должна быть больше нуля")]
        [Display(Name = "Цена, руб")]
        public decimal Price { get; set; }

        // Путь к файлу изображения
        [Display(Name = "Изображение")]
        public string? Image { get; set; }

        // Mime тип изображения
        public string? MimeType { get; set; }

        [Display(Name = "Категория")]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}
