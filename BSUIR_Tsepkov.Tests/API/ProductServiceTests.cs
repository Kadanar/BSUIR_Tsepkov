using BSUIR_Tsepkov.API.Data;
using BSUIR_Tsepkov.API.Services;
using BSUIR_Tsepkov.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace BSUIR_Tsepkov.Tests.API
{
    /// <summary>
    /// Проверка постраничной выдачи и фильтрации на базе SQLite в памяти
    /// </summary>
    public class ProductServiceTests : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly AppDbContext _context;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _connection = new SqliteConnection("Filename=:memory:");
            _connection.Open();
            var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;
            _context = new AppDbContext(options);
            _context.Database.EnsureCreated();

            var dogs = new Category { Name = "Корм для собак", NormalizedName = "dog-food" };
            var toys = new Category { Name = "Игрушки", NormalizedName = "toys" };
            _context.Categories.AddRange(dogs, toys);
            for (var i = 1; i <= 5; i++)
            {
                _context.Products.Add(new Product { Name = $"Корм {i}", Price = i, Category = dogs });
            }
            _context.Products.Add(new Product { Name = "Мяч", Price = 3, Category = toys });
            _context.SaveChanges();

            _service = new ProductService(_context, Substitute.For<IWebHostEnvironment>(), Substitute.For<IHttpContextAccessor>());
        }

        [Fact]
        public async Task GetProductList_FirstPage_ReturnsThreeItems()
        {
            var result = await _service.GetProductListAsync(null);

            Assert.True(result.Successfull);
            Assert.Equal(3, result.Data!.Items.Count);
            Assert.Equal(1, result.Data.CurrentPage);
            Assert.Equal(2, result.Data.TotalPages);
        }

        [Fact]
        public async Task GetProductList_SecondPage_ReturnsRestItems()
        {
            var result = await _service.GetProductListAsync(null, 2);

            Assert.Equal(3, result.Data!.Items.Count);
            Assert.Equal(2, result.Data.CurrentPage);
        }

        [Fact]
        public async Task GetProductList_FilterByCategory_ReturnsOnlyCategoryItems()
        {
            var result = await _service.GetProductListAsync("toys");

            var item = Assert.Single(result.Data!.Items);
            Assert.Equal("Мяч", item.Name);
        }

        [Fact]
        public async Task GetProductList_PageOutOfRange_ReturnsError()
        {
            var result = await _service.GetProductListAsync(null, 3);

            Assert.False(result.Successfull);
        }

        [Fact]
        public async Task GetProductById_NotExisting_ReturnsError()
        {
            var result = await _service.GetProductByIdAsync(100);

            Assert.False(result.Successfull);
        }

        public void Dispose()
        {
            _context.Dispose();
            _connection.Dispose();
        }
    }
}
