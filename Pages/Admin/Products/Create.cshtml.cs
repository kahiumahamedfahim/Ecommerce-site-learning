using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using EcommerceRazorApp.Models;
using EcommerceRazorApp.Services.Interfaces;

namespace EcommerceRazorApp.Pages.Admin.Products
{
    public class CreateModel : PageModel
    {
        private readonly IAdminProductService _productService;
        private readonly ILogger<CreateModel> _logger;

        public CreateModel(IAdminProductService productService, ILogger<CreateModel> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        [BindProperty]
        public Product Product { get; set; } = new();

        public SelectList CategorySelectList { get; set; } = new SelectList(new List<Category>());

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                await LoadCategoriesAsync();
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Create page");
                TempData["ErrorMessage"] = "Failed to load page.";
                return RedirectToPage("Index");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                _logger.LogInformation("OnPost called - Creating product: {ProductName}", Product.Name);

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("ModelState invalid. Errors: {@Errors}", 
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

                _logger.LogInformation("Calling CreateProductAsync for: {ProductName}, Price: {Price}, Stock: {Stock}", 
                    Product.Name, Product.Price, Product.Stock);

              
                var createdProduct = await _productService.CreateProductAsync(Product);

                _logger.LogInformation("Product created successfully with ID: {ProductId}", createdProduct.ProductId);
                TempData["SuccessMessage"] = $"Product '{createdProduct.Name}' created successfully!";
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product - Exception: {ExceptionMessage}", ex.Message);
                TempData["ErrorMessage"] = $"Failed to create product: {ex.Message}";
                await LoadCategoriesAsync();
                return Page();
            }
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                var categories = await _productService.GetAllCategoriesAsync();
                _logger.LogInformation("Loaded {CategoryCount} categories", categories.Count);
                CategorySelectList = new SelectList(categories, "CategoryId", "Name");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading categories");
                TempData["ErrorMessage"] = "Failed to load categories.";
            }
        }
    }
}