using EcommerceRazorApp.Data;
using EcommerceRazorApp.Models;
using EcommerceRazorApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRazorApp.Services.Implementations
{
    public class AdminProductService : IAdminProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdminProductService> _logger;

        public AdminProductService(ApplicationDbContext context, ILogger<AdminProductService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            try
            {
                _logger.LogInformation("Fetching all products");
                return await _context.Products.Include(p => p.Category).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching products");
                throw;
            }
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Fetching product {ProductId}", id);
                return await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.ProductId == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching product {ProductId}", id);
                throw;
            }
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            try
            {
                _logger.LogInformation("Creating new product: {ProductName}", product.Name);
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Product created with ID {ProductId}", product.ProductId);
                return product;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product");
                throw;
            }
        }

        public async Task<Product> UpdateProductAsync(Product product)
        {
            try
            {
                _logger.LogInformation("Updating product {ProductId}", product.ProductId);

                
                var existing = await _context.Products.FindAsync(product.ProductId);
                if (existing == null)
                {
                    throw new Exception($"Product {product.ProductId} not found");
                }

                existing.Name = product.Name;
                existing.Description = product.Description;
                existing.Price = product.Price;
                existing.Stock = product.Stock;
                existing.ImageUrl = product.ImageUrl;
                existing.IsFeatured = product.IsFeatured;
                existing.CategoryId = product.CategoryId;

                await _context.SaveChangesAsync();
                _logger.LogInformation("Product {ProductId} updated successfully", product.ProductId);
                return existing;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product {ProductId}", product.ProductId);
                throw;
            }
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            try
            {
                _logger.LogInformation("Deleting product {ProductId}", id);
                var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == id);
                if (product == null)
                {
                    _logger.LogWarning("Product {ProductId} not found", id);
                    return false;
                }

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Product {ProductId} deleted successfully", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product {ProductId}", id);
                throw;
            }
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            try
            {
                _logger.LogInformation("Fetching all categories");
                return await _context.Categories.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching categories");
                throw;
            }
        }
    }
}