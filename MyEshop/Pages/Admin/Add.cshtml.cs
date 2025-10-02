using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyEshop.Data;
using MyEshop.Models;
using System.Runtime.CompilerServices;

namespace MyEshop.Pages.Admin
{
    public class AddModel : PageModel
    {
        private MyEshopContext _context;
        public AddModel(MyEshopContext context)
        {
            _context = context;
        }
        [BindProperty]
        public AddEditProductViewModel Product { get; set; }
        public void OnGet()
        {
            Product = new AddEditProductViewModel();
        }
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            var Item = new Item()
            {
               Price = Product.Price,
               QuantityInStock = Product.QuantityInStock
            };
            _context.Add(Item);
            _context.SaveChanges();
            var pro = new Product()
            {
                Name = Product.Name,
                Description = Product.Description,
                Item = Item,
                ItemId = Product.Id
            };
            _context.Add(pro);
            _context.SaveChanges();
            
            if (Product.Picture?.Length>0)
            {
                string filepath = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "images",
                    pro.Id+".jpg");
                using (var stream = new FileStream(filepath,FileMode.Create))
                {
                    Product.Picture.CopyTo(stream);
                }
            }
            return RedirectToPage("Index");
        }
    }
}
