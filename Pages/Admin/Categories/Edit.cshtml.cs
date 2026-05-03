using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EcommerceRazorApp.Models;
using EcommerceRazorApp.Services.Interfaces;

namespace EcommerceRazorApp.Pages.Admin.Categories
{
    public class EditModel : PageModel
    {
        private readonly ICategoryService _categoryService;
        private readonly ILogger<EditModel> _logger;

        public EditModel(ICategoryService categoryService, ILogger<EditModel> logger)
        {
            _categoryService = categoryService;
            _logger = logger;
        }

        [BindProperty]
        public Category Category { get; set; } = new();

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

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                if (!ModelState.IsValid)
                    return Page();

                await _categoryService.UpdateCategoryAsync(Category);
                TempData["SuccessMessage"] = "Category updated successfully.";
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating category");
                TempData["ErrorMessage"] = "Failed to update category.";
                return Page();
            }
        }
    }
}