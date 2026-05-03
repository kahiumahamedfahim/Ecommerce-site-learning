using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EcommerceRazorApp.Models;
using EcommerceRazorApp.Services.Interfaces;

namespace EcommerceRazorApp.Pages.Admin.Categories
{
    public class IndexModel : PageModel
    {
        private readonly ICategoryService _categoryService;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ICategoryService categoryService, ILogger<IndexModel> logger)
        {
            _categoryService = categoryService;
            _logger = logger;
        }

        public List<Category> Categories { get; set; } = new();

        public async Task OnGetAsync()
        {
            try
            {
                Categories = await _categoryService.GetAllCategoriesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading categories");
                TempData["ErrorMessage"] = "Failed to load categories.";
            }
        }
    }
}