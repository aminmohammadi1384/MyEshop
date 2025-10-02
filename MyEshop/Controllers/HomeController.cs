using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyEshop.Data;
using MyEshop.Models;
using System.Diagnostics;
using System.Security.Claims;

namespace MyEshop.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private MyEshopContext _context;
        
        public HomeController(ILogger<HomeController> logger, MyEshopContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var products = _context.Product.ToList();
            return View(products);
        }

        public IActionResult Detail(int id)
        {
            var product = _context.Product
                .Include(p => p.Item)
                .SingleOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            var categories = _context.Product.Where(c => c.Id == id)
                .SelectMany(c => c.CategoryToProducts)
                .Select(ca => ca.Category).ToList();
            var vm = new DetailesViewModel()
            {
                Product = product,
                Categories = categories
            };
            return View(vm);
        }
        [Authorize]
        public IActionResult AddToCart(int itemId)
        {
            try
            {
                // اول محصول رو پیدا کن
                var product = _context.Product
                    .Include(p => p.Item)
                    .SingleOrDefault(p => p.Id == itemId); // تغییر: از Id استفاده کن نه ItemId

                if (product != null)
                {
                    int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier).ToString());

                    // بررسی کن سفارش باز وجود داره یا نه
                    var order = _context.Orders
                        .FirstOrDefault(o => o.UserId == userId && !o.IsFinally);

                    if (order != null)
                    {
                        var orderDetail = _context.OrderDetails
                            .FirstOrDefault(d => d.OrderId == order.OrderId && d.ProductId == product.Id);

                        if (orderDetail != null)
                        {
                            orderDetail.Count += 1;
                        }
                        else
                        {
                            _context.OrderDetails.Add(new OrderDetails()
                            {
                                OrderId = order.OrderId,
                                ProductId = product.Id,
                                Price = product.Item.Price,
                                Count = 1
                            });
                        }
                    }
                    else
                    {
                        order = new Order()
                        {
                            IsFinally = false,
                            UserId = userId,
                            CreatedDate = DateTime.Now
                        };
                        _context.Orders.Add(order);
                        _context.SaveChanges();

                        _context.OrderDetails.Add(new OrderDetails()
                        {
                            OrderId = order.OrderId,
                            ProductId = product.Id,
                            Price = product.Item.Price,
                            Count = 1
                        });
                    }
                    _context.SaveChanges();
                }
                return RedirectToAction("ShowCart");
            }
            catch (Exception ex)
            {
                // خطا رو لاگ کن
                _logger.LogError(ex, "Error in AddToCart");
                return RedirectToAction("Error");
            }
        }

        public IActionResult ShowCart()
        {
            var UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier).ToString());
            var order = _context.Orders.Where(o => o.UserId == UserId && !o.IsFinally)
                .Include(g => g.OrderDetails)
                .ThenInclude(o => o.Product).FirstOrDefault();
            return View(order);
        }
        [Authorize]
        public IActionResult RemoveCart(int detailId)
        {
            var orderDetail = _context.OrderDetails.Find(detailId);
            _context.Remove(orderDetail);
            _context.SaveChanges();
            return RedirectToAction("ShowCart");
        }

        [Route("ContactUs")]
        public IActionResult ContactUs()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
