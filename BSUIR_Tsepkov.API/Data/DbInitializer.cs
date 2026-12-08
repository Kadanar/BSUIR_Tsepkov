using BSUIR_Tsepkov.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BSUIR_Tsepkov.API.Data
{
    /// <summary>
    /// Создание базы данных и заполнение начальными данными
    /// </summary>
    public static class DbInitializer
    {
        public static async Task SeedData(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await context.Database.EnsureCreatedAsync();

            if (await context.Categories.AnyAsync()) return;

            // Адрес, по которому API раздаёт файлы изображений
            var appUrl = app.Configuration["AppUrl"]!.TrimEnd('/');

            var categories = new[]
            {
                new Category { Name = "Корм для собак", NormalizedName = "dog-food" },
                new Category { Name = "Корм для кошек", NormalizedName = "cat-food" },
                new Category { Name = "Игрушки", NormalizedName = "toys" },
                new Category { Name = "Аксессуары", NormalizedName = "accessories" },
                new Category { Name = "Витамины и уход", NormalizedName = "vitamins" }
            };
            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            Category C(string name) => categories.First(c => c.NormalizedName == name);

            Product P(string name, string description, decimal price, string category, string image) => new()
            {
                Name = name,
                Description = description,
                Price = price,
                Category = C(category),
                Image = $"{appUrl}/images/{image}",
                MimeType = "image/svg+xml"
            };

            var products = new[]
            {
                P("Royal Canin Medium", "Сухой корм для взрослых собак средних пород 11–25 кг", 45.90m, "dog-food", "dog-001.svg"),
                P("Pedigree для щенков", "Сухой корм для щенков всех пород с курицей и рисом", 32.00m, "dog-food", "dog-002.svg"),
                P("Chappi говядина и овощи", "Влажный корм для взрослых собак с говядиной", 18.50m, "dog-food", "dog-003.svg"),
                P("Purina Pro Plan Large", "Сухой корм для собак крупных пород", 58.40m, "dog-food", "dog-004.svg"),
                P("Whiskas для кошек", "Сухой корм для взрослых кошек с курицей", 12.50m, "cat-food", "cat-001.svg"),
                P("Felix паучи", "Влажный корм в пауче с лососем и форелью", 8.90m, "cat-food", "cat-002.svg"),
                P("Purina One Sterilised", "Сухой корм для стерилизованных кошек", 22.00m, "cat-food", "cat-003.svg"),
                P("Royal Canin Kitten", "Сухой корм для котят до 12 месяцев", 27.30m, "cat-food", "cat-004.svg"),
                P("Теннисные мячи, 3 шт.", "Набор теннисных мячей для игр с собакой", 6.20m, "toys", "bal-001.svg"),
                P("Светящийся мяч", "Мяч, светящийся в темноте, для вечерних прогулок", 9.80m, "toys", "bal-003.svg"),
                P("Канат с двумя узлами", "Верёвочная игрушка для перетягивания", 7.50m, "toys", "rpe-001.svg"),
                P("Мячик резиновый", "Прочный резиновый мячик для активных игр", 5.50m, "toys", "toy-001.svg"),
                P("Удочка с мышкой", "Дразнилка для кошек на гибкой удочке", 3.90m, "toys", "tsr-001.svg"),
                P("Ошейник светоотражающий", "Нейлоновый ошейник со светоотражающей полосой, размер M", 15.00m, "accessories", "col-001.svg"),
                P("Рулетка-поводок 5 м", "Поводок-рулетка для собак до 20 кг", 24.90m, "accessories", "lsh-001.svg"),
                P("Миска керамическая «Лапки»", "Керамическая миска 0,5 л", 11.40m, "accessories", "bwl-001.svg"),
                P("Лежанка «Пончик»", "Круглая мягкая лежанка диаметром 60 см", 49.00m, "accessories", "bed-001.svg"),
                P("Витамины 8in1 для собак", "Комплекс витаминов для поддержания здоровья собак", 22.00m, "vitamins", "vit-001.svg"),
                P("Капли от блох Frontline", "Капли на холку от блох и клещей", 35.00m, "vitamins", "vit-002.svg"),
                P("Витамины с таурином", "Витамины для кошек с таурином", 14.60m, "vitamins", "vit-003.svg"),
                P("Пуходёрка с кнопкой очистки", "Щётка для вычёсывания шерсти", 16.80m, "vitamins", "grm-001.svg")
            };
            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }
    }
}
