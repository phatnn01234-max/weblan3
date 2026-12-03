using Microsoft.AspNetCore.Mvc;
using weblan3.AppData;
using weblan3.Models;

namespace weblan3.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDBcontext _context;
        public ProductController(AppDBcontext context)
        {
            this._context = context;
        }
    

        public IActionResult Index(int id)
        {


            List<Product> prolist = this._context.Products.Where(p => p.CategoryId == id).ToList();

            ViewBag.DiscountProducts = this._context.Products.Where(p => p.Discount != null && p.Discount > 0).ToList();



            return View(prolist);
        }

        public IActionResult Detail(int id)
        {
            
            Product product = this._context.Products.FirstOrDefault(p => p.Id == id);
            return View(product);
        }
    }
}
