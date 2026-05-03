using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EcommerceRazorApp.Models;
using EcommerceRazorApp.Services.Interfaces;

namespace EcommerceRazorApp.Pages.Admin.Products
{
    public class DeleteModel : PageModel
    {
        private readonly IAdminProductService _productService;
        private readonly ILogger<DeleteModel> _logger;

        public DeleteModel(IAdminProductService productService, ILogger<DeleteModel> logger)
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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (!id.HasValue)
                return RedirectToPage("Index");

            try
            {
                var success = await _productService.DeleteProductAsync(id.Value);
                if (success)
                {
                    TempData["SuccessMessage"] = "Product deleted successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Product not found.";
                }
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product");
                TempData["ErrorMessage"] = "Failed to delete product.";
                return RedirectToPage("Index");
            }
        }
    }
}