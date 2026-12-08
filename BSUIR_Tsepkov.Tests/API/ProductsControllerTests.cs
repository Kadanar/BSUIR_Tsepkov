using System.Reflection;
using BSUIR_Tsepkov.API.Controllers;
using BSUIR_Tsepkov.API.Services;
using BSUIR_Tsepkov.Domain.Entities;
using BSUIR_Tsepkov.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace BSUIR_Tsepkov.Tests.API
{
    public class ProductsControllerTests
    {
        private readonly IProductService _service = Substitute.For<IProductService>();

        [Fact]
        public async Task GetProducts_Success_ReturnsOk()
        {
            _service.GetProductListAsync(null, 1, 3)
                .Returns(ResponseData<ListModel<Product>>.Success(new ListModel<Product>()));
            var controller = new ProductsController(_service);

            var result = await controller.GetProducts(null);

            Assert.IsType<OkObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetProducts_WrongPage_ReturnsNotFound()
        {
            _service.GetProductListAsync("toys", 10, 3)
                .Returns(ResponseData<ListModel<Product>>.Error("Нет такой страницы"));
            var controller = new ProductsController(_service);

            var result = await controller.GetProducts("toys", 10);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetProduct_NotExisting_ReturnsNotFound()
        {
            _service.GetProductByIdAsync(5).Returns(ResponseData<Product>.Error("не найден"));
            var controller = new ProductsController(_service);

            var result = await controller.GetProduct(5);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task DeleteProduct_NotExisting_ReturnsNotFound()
        {
            _service.DeleteProductAsync(5).ThrowsAsync(new KeyNotFoundException("не найден"));
            var controller = new ProductsController(_service);

            var result = await controller.DeleteProduct(5);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task DeleteProduct_Existing_ReturnsNoContent()
        {
            var controller = new ProductsController(_service);

            var result = await controller.DeleteProduct(1);

            Assert.IsType<NoContentResult>(result);
            await _service.Received(1).DeleteProductAsync(1);
        }

        [Theory]
        [InlineData(nameof(ProductsController.PostProduct))]
        [InlineData(nameof(ProductsController.PutProduct))]
        [InlineData(nameof(ProductsController.DeleteProduct))]
        [InlineData(nameof(ProductsController.PostImage))]
        public void ChangingMethods_RequireAdminPolicy(string methodName)
        {
            var method = typeof(ProductsController).GetMethod(methodName)!;

            var attribute = method.GetCustomAttribute<AuthorizeAttribute>();

            Assert.NotNull(attribute);
            Assert.Equal("admin", attribute!.Policy);
        }

        [Theory]
        [InlineData(nameof(ProductsController.GetProducts))]
        [InlineData(nameof(ProductsController.GetProduct))]
        public void ReadingMethods_AllowAnonymous(string methodName)
        {
            var method = typeof(ProductsController).GetMethod(methodName)!;

            Assert.Null(method.GetCustomAttribute<AuthorizeAttribute>());
        }
    }
}
