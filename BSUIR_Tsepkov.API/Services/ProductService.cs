using BSUIR_Tsepkov.API.Data;
using BSUIR_Tsepkov.Domain.Entities;
using BSUIR_Tsepkov.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace BSUIR_Tsepkov.API.Services
{
    public class ProductService : IProductService
    {
        private const int MaxPageSize = 20;

        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ProductService(AppDbContext context, IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _env = env;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ResponseData<ListModel<Product>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1, int pageSize = 3)
        {
            if (pageSize > MaxPageSize) pageSize = MaxPageSize;
            if (pageSize < 1) pageSize = 1;

            var query = _context.Products.Include(p => p.Category).AsQueryable();
            if (!string.IsNullOrEmpty(categoryNormalizedName))
            {
                query = query.Where(p => p.Category!.NormalizedName == categoryNormalizedName);
            }

            var count = await query.CountAsync();
            if (count == 0)
            {
                return ResponseData<ListModel<Product>>.Success(new ListModel<Product>());
            }

            var totalPages = (int)Math.Ceiling(count / (double)pageSize);
            if (pageNo < 1 || pageNo > totalPages)
            {
                return ResponseData<ListModel<Product>>.Error("Нет такой страницы");
            }

            var items = await query
                .OrderBy(p => p.Id)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return ResponseData<ListModel<Product>>.Success(new ListModel<Product>
            {
                Items = items,
                CurrentPage = pageNo,
                TotalPages = totalPages
            });
        }

        public async Task<ResponseData<Product>> GetProductByIdAsync(int id)
        {
            var product = await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
            return product is null
                ? ResponseData<Product>.Error($"Товар с Id={id} не найден")
                : ResponseData<Product>.Success(product);
        }

        public async Task<ResponseData<Product>> CreateProductAsync(Product product)
        {
            product.Id = 0;
            product.Category = null;
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return ResponseData<Product>.Success(product);
        }

        public async Task UpdateProductAsync(int id, Product product)
        {
            var entity = await _context.Products.FindAsync(id)
                ?? throw new KeyNotFoundException($"Товар с Id={id} не найден");

            entity.Name = product.Name;
            entity.Description = product.Description;
            entity.Price = product.Price;
            entity.CategoryId = product.CategoryId;
            // Изображение меняется только если передано новое
            if (!string.IsNullOrEmpty(product.Image))
            {
                entity.Image = product.Image;
                entity.MimeType = product.MimeType;
            }
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(int id)
        {
            var entity = await _context.Products.FindAsync(id)
                ?? throw new KeyNotFoundException($"Товар с Id={id} не найден");
            _context.Products.Remove(entity);
            await _context.SaveChangesAsync();
            DeleteUploadedImage(entity.Image);
        }

        // Удаляет файл изображения, загруженный через API (имя файла — Guid)
        private void DeleteUploadedImage(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl)) return;
            var fileName = Path.GetFileName(new Uri(imageUrl).LocalPath);
            if (!Guid.TryParse(Path.GetFileNameWithoutExtension(fileName), out _)) return;
            var path = Path.Combine(_env.WebRootPath, "images", fileName);
            if (File.Exists(path)) File.Delete(path);
        }

        public async Task<ResponseData<string>> SaveImageAsync(int id, IFormFile formFile)
        {
            var product = await _context.Products.FindAsync(id);
            if (product is null)
            {
                return ResponseData<string>.Error($"Товар с Id={id} не найден");
            }

            var imagesPath = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(imagesPath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(formFile.FileName)}";
            await using (var stream = File.Create(Path.Combine(imagesPath, fileName)))
            {
                await formFile.CopyToAsync(stream);
            }

            var request = _httpContextAccessor.HttpContext!.Request;
            var url = $"{request.Scheme}://{request.Host}/images/{fileName}";

            product.Image = url;
            product.MimeType = formFile.ContentType;
            await _context.SaveChangesAsync();

            return ResponseData<string>.Success(url);
        }
    }
}
