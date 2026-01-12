using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vege.Data;
using Vege.Models;

namespace Vege.Controllers
{
    
    public class HomeController : Controller
    {
        private VegeDbContext _context { get; }
        public HomeController(VegeDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Product> products = _context.products.Where(c => !c.isDeleted).ToList();
            return View(products);
        }
    }
}
