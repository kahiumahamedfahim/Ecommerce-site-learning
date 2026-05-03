using Microsoft.AspNetCore.Mvc.RazorPages;
using EcommerceRazorApp.Models;
using EcommerceRazorApp.Services.Interfaces;

namespace EcommerceRazorApp.Pages.Admin.Products
{
    public class IndexModel : PageModel
    {
        private readonly IAdminProductService _productService;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(IAdminProductService productService, ILogger<IndexModel> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        public List<Product> Products { get; set; } = new();

        public async Task OnGetAsync()
        {
            try
            {
                _logger.LogInformation("Loading products for admin panel");
                Products = await _productService.GetAllProductsAsync();
                _logger.LogInformation("Loaded {Count} products", Products.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading products");
                TempData["ErrorMessage"] = "Failed to load products.";
            }
        }
    }
}