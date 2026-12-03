using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;
using weblan3.AppData;
using weblan3.Models;
using Microsoft.EntityFrameworkCore;

namespace weblan3.Components
{


    public class CategoryViewComponent : ViewComponent
    {
        private readonly AppDBcontext _context;

        public CategoryViewComponent(AppDBcontext context)
        {
            this._context = context;
        }
 
        
      public async Task<IViewComponentResult> InvokeAsync()
        {
            List<Category> list = await this._context.Categories.ToListAsync();


            return View(list);
        }
    }
}
