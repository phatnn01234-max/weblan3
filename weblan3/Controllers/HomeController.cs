using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using weblan3.AppData;
using weblan3.Models;

namespace weblan3.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDBcontext _context;

        public HomeController(ILogger<HomeController> logger, AppDBcontext context)
        {
            _logger = logger;
            this._context = context;
        }
        public IActionResult Index()
        {
            List<Product> products = this._context.Products
                           .Where(p => p.Discount == null || p.Discount == 0)
                           .ToList();

            // 2. Chỉ lấy những sản phẩm CÓ giảm giá (Discount > 0)
            ViewBag.DiscountProducts = this._context.Products
                                   .Where(p => p.Discount != null && p.Discount > 0)
                                   .ToList();

            return View(products);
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
