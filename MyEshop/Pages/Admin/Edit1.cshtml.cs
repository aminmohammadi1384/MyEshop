using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyEshop.Data;
using MyEshop.Models;

namespace MyEshop.Pages.Admin
{
    public class EditModel : PageModel
    {
        private readonly MyEshopContext _context;

        public EditModel(MyEshopContext context)
        {
            _context = context;
        }

        [BindProperty]
        public AddEditProductViewModel Product { get; set; }

        public void OnGet(int id)
        {
            var productEntity = _context.Product
                .Include(p => p.Item)
                .FirstOrDefault(p => p.Id == id);

            if (productEntity == null) return;

            Product = new AddEditProductViewModel
            {
                Id = productEntity.Id,
                Name = productEntity.Name,
                Description = productEntity.Description,
                QuantityInStock = productEntity.Item.QuantityInStock,
                Price = productEntity.Item.Price
            };

            var allCategories = _context.categories.ToList();
            var selectedCategoryIds = _context.CategoryToProduct
                .Where(c => c.ProductId == id)
                .Select(c => c.CategoryId)
                .ToList();

            Product.Categories = allCategories.Select(cat => new CategoryCheckboxItem
            {
                Id = cat.Id,
                Name = cat.Name,
                IsSelected = selectedCategoryIds.Contains(cat.Id)
            }).ToList();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid) return Page();

            var productEntity = _context.Product.Find(Product.Id);
            var itemEntity = _context.Item.First(p => p.Id == productEntity.ItemId);

            productEntity.Name = Product.Name;
            productEntity.Description = Product.Description;
            itemEntity.Price = Product.Price;
            itemEntity.QuantityInStock = Product.QuantityInStock;

            _context.SaveChanges();

            if (Product.Picture?.Length > 0)
            {
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images",
                    productEntity.Id + Path.GetExtension(Product.Picture.FileName));

                using var stream = new FileStream(filePath, FileMode.Create);
                Product.Picture.CopyTo(stream);
            }

            var existingLinks = _context.CategoryToProduct.Where(c => c.ProductId == Product.Id).ToList();
            _context.CategoryToProduct.RemoveRange(existingLinks);

            var selectedIds = Product.Categories.Where(c => c.IsSelected).Select(c => c.Id).ToList();
            foreach (var catId in selectedIds)
            {
                _context.CategoryToProduct.Add(new CategoryToProduct
                {
                    ProductId = Product.Id,
                    CategoryId = catId
                });
            }

            _context.SaveChanges();
            return RedirectToPage("Index");
        }
    }
}