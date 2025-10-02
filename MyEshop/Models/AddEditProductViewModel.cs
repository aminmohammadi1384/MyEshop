using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MyEshop.Models
{
    public class AddEditProductViewModel
    {
        public int Id { get; set; }

        [Display(Name = "نام کالا")]
        public string Name { get; set; }

        [Display(Name = "توضیحات")]
        public string Description { get; set; }

        [Display(Name = "قیمت")]
        public decimal Price { get; set; }

        [Display(Name = "موجودی")]
        public int QuantityInStock { get; set; }

        [Display(Name = "عکس کالا")]
        public IFormFile Picture { get; set; }
        /*public List<Category> Categories { get; set; }*/
        public List<CategoryCheckboxItem> Categories { get; set; } = new();

    }
    public class CategoryCheckboxItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsSelected { get; set; }
    }

}
