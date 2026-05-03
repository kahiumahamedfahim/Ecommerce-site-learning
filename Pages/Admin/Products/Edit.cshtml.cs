using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using EcommerceRazorApp.Models;
using EcommerceRazorApp.Services.Interfaces;

namespace EcommerceRazorApp.Pages.Admin.Products
{
    public class EditModel : PageModel
    {
        private readonly IAdminProductService _productService;
        private readonly ILogger<EditModel> _logger;

        public EditModel(IAdminProductService productService, ILogger<EditModel> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        [BindProperty]
        public Product Product { get; set; } = new();

        public SelectList CategorySelectList { get; set; } = new SelectList(new List<Category>());

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (!id.HasValue || id <= 0)
            {
                _logger.LogWarning("Edit page accessed without valid product ID");
                return RedirectToPage("Index");
            }

            try
            {
                _logger.LogInformation("Loading product {ProductId} for edit", id);
                Product = await _productService.GetProductByIdAsync(id.Value);

                if (Product == null)
                {
                    _logger.LogWarning("Product {ProductId} not found", id);
                    TempData["ErrorMessage"] = "Product not found.";
                    return RedirectToPage("Index");
                }

                await LoadCategoriesAsync();
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading product {ProductId} for edit", id);
                TempData["ErrorMessage"] = "Failed to load product.";
                return RedirectToPage("Index");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                _logger.LogInformation("OnPostAsync - Updating product ID: {ProductId}, Name: {ProductName}", 
                    Product.ProductId, Product.Name);

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("ModelState invalid during product update. Errors: {@Errors}", 
                        ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)));
                    await LoadCategoriesAsync();
                    return Page();
                }

              
                var categories = await _productService.GetAllCategoriesAsync();
                if (Product.CategoryId == 0 || !categories.Any(c => c.CategoryId == Product.CategoryId))
                {
                    _logger.LogWarning("Invalid category selected: {CategoryId}", Product.CategoryId);
                    ModelState.AddModelError("Product.CategoryId", "Please select a valid category.");
                    await LoadCategoriesAsync();
                    return Page();
                }

                
                var existingProduct = await _productService.GetProductByIdAsync(Product.ProductId);
                if (existingProduct == null)
                {
                    _logger.LogWarning("Product {ProductId} not found for update", Product.ProductId);
                    TempData["ErrorMessage"] = "Product not found.";
                    return RedirectToPage("Index");
                }

                _logger.LogInformation("Calling UpdateProductAsync for product {ProductId}", Product.ProductId);
                await _productService.UpdateProductAsync(Product);

                _logger.LogInformation("Product {ProductId} updated successfully", Product.ProductId);
                TempData["SuccessMessage"] = $"Product '{Product.Name}' updated successfully!";
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product {ProductId} - Exception: {ExceptionMessage}", 
                    Product.ProductId, ex.Message);
                TempData["ErrorMessage"] = $"Failed to update product: {ex.Message}";
                await LoadCategoriesAsync();
                return Page();
            }
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                var categories = await _productService.GetAllCategoriesAsync();
                _logger.LogInformation("Loaded {CategoryCount} categories for dropdown", categories.Count);
                CategorySelectList = new SelectList(categories, "CategoryId", "Name", Product.CategoryId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading categories");
                TempData["ErrorMessage"] = "Failed to load categories.";
            }
        }
    }
}