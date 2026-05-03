using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EcommerceRazorApp.Models;
using EcommerceRazorApp.Services.Interfaces;

namespace EcommerceRazorApp.Pages.Admin.Categories
{
    public class DeleteModel : PageModel
    {
        private readonly ICategoryService _categoryService;
        private readonly ILogger<DeleteModel> _logger;

        public DeleteModel(ICategoryService categoryService, ILogger<DeleteModel> logger)
        {
            _categoryService = categoryService;
            _logger = logger;
        }

        public Category? Category { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (!id.HasValue)
                return RedirectToPage("Index");

            try
            {
                Category = await _categoryService.GetCategoryByIdAsync(id.Value);
                if (Category == null)
                    return NotFound();

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading category");
                return RedirectToPage("Index");
            }
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (!id.HasValue)
                return RedirectToPage("Index");

            try
            {
                var success = await _categoryService.DeleteCategoryAsync(id.Value);
                if (success)
                {
                    TempData["SuccessMessage"] = "Category deleted successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Category not found.";
                }
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting category");
                TempData["ErrorMessage"] = "Failed to delete category.";
                return RedirectToPage("Index");
            }
        }
    }
}