using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EcommerceRazorApp.Models;
using EcommerceRazorApp.Services.Interfaces;

namespace EcommerceRazorApp.Pages.Admin.Products
{
    public class DetailsModel : PageModel
    {
        private readonly IAdminProductService _productService;
        private readonly ILogger<DetailsModel> _logger;

        public DetailsModel(IAdminProductService productService, ILogger<DetailsModel> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        public Product? Product { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (!id.HasValue)
                return RedirectToPage("Index");

            try
            {
                Product = await _productService.GetProductByIdAsync(id.Value);
                if (Product == null)
                    return NotFound();

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading product");
                return RedirectToPage("Index");
            }
        }
    }
}