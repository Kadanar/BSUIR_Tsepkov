using BSUIR_Tsepkov.Domain.Entities;
using BSUIR_Tsepkov.Domain.Models;
using BSUIR_Tsepkov.UI.Controllers;
using BSUIR_Tsepkov.UI.Services;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace BSUIR_Tsepkov.Tests.UI
{
    public class ProductControllerTests
    {
        private readonly IProductService _productService = Substitute.For<IProductService>();
        private readonly ICategoryService _categoryService = Substitute.For<ICategoryService>();

        private static List<Category> Categories() => new()
        {
            new Category { Id = 1, Name = "Корм для собак", NormalizedName = "dog-food" },
            new Category { Id = 2, Name = "Игрушки", NormalizedName = "toys" }
        };

        private static ListModel<Product> Products() => new()
        {
            Items = new List<Product>
            {
                new() { Id = 1, Name = "Корм", CategoryId = 1, Price = 10 },
                new() { Id = 2, Name = "Мяч", CategoryId = 2, Price = 5 }
            },
            CurrentPage = 1,
            TotalPages = 1
        };

        private ProductController CreateController(
            ResponseData<List<Category>> categories, ResponseData<ListModel<Product>> products)
        {
            _categoryService.GetCategoryListAsync().Returns(categories);
            _productService.GetProductListAsync(Arg.Any<string?>(), Arg.Any<int>()).Returns(products);
            return new ProductController(_productService, _categoryService);
        }

        [Fact]
        public async Task Index_CategoriesNotReceived_ReturnsNotFound()
        {
            var controller = CreateController(
                ResponseData<List<Category>>.Error("Ошибка"),
                ResponseData<ListModel<Product>>.Success(Products()));

            var result = await controller.Index(null);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Index_ProductsNotReceived_ReturnsNotFound()
        {
            var controller = CreateController(
                ResponseData<List<Category>>.Success(Categories()),
                ResponseData<ListModel<Product>>.Error("Нет такой страницы"));

            var result = await controller.Index(null, 99);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Нет такой страницы", notFound.Value);
        }

        [Fact]
        public async Task Index_Success_ReturnsViewWithProductList()
        {
            var products = Products();
            var controller = CreateController(
                ResponseData<List<Category>>.Success(Categories()),
                ResponseData<ListModel<Product>>.Success(products));

            var result = await controller.Index(null);

            var view = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ListModel<Product>>(view.Model);
            Assert.Equal(products.Items.Count, model.Items.Count);
        }

        [Fact]
        public async Task Index_Success_PassesCategoriesToView()
        {
            var controller = CreateController(
                ResponseData<List<Category>>.Success(Categories()),
                ResponseData<ListModel<Product>>.Success(Products()));

            var result = await controller.Index(null);

            var view = Assert.IsType<ViewResult>(result);
            var categories = Assert.IsType<List<Category>>(view.ViewData["Categories"]);
            Assert.Equal(2, categories.Count);
        }

        [Fact]
        public async Task Index_NoCategory_CurrentCategoryIsAll()
        {
            var controller = CreateController(
                ResponseData<List<Category>>.Success(Categories()),
                ResponseData<ListModel<Product>>.Success(Products()));

            var result = await controller.Index(null);

            var view = Assert.IsType<ViewResult>(result);
            Assert.Equal("Все", view.ViewData["CurrentCategory"]);
        }

        [Fact]
        public async Task Index_WithCategory_CurrentCategoryIsCategoryName()
        {
            var controller = CreateController(
                ResponseData<List<Category>>.Success(Categories()),
                ResponseData<ListModel<Product>>.Success(Products()));

            var result = await controller.Index("toys");

            var view = Assert.IsType<ViewResult>(result);
            Assert.Equal("Игрушки", view.ViewData["CurrentCategory"]);
            await _productService.Received(1).GetProductListAsync("toys", 1);
        }
    }
}
