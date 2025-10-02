using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyEshop.Data;
using MyEshop.Models;

namespace MyEshop.Pages.Admin
{
    public class AddCategoryModel : PageModel
    {
        private MyEshopContext _context;
        public AddCategoryModel(MyEshopContext context)
        {
            _context = context;
        }
        [BindProperty]
        public Category Category { get; set; }
        public void OnGet()
        {
            Category = new Category();
        }
        public IActionResult OnPost()
        {

            //if (!ModelState.IsValid)
            //{
            //    return Page();
            //}
            var cat = new Category()
            {
                Name = Category.Name,
                Description = Category.Description              
            };
            _context.Add(cat);
            _context.SaveChanges();
            return RedirectToPage("Index");
        }
    }
}
