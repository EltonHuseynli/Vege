using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vege.Areas.AdminPanel.ViewModel;
using Vege.Data;
using Vege.Models;

namespace Vege.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class ProductController : Controller
    {
        private VegeDbContext _context { get; }
        public ProductController(VegeDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            List<Product> products = _context.products.Where(c => !c.isDeleted).ToList();
            return View(products);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Create(ProductVM productVM)
        {
            if (!ModelState.IsValid)
            {
                return View(productVM);
            }
            Product product = new Product
            {
                isDeleted = false,
                Name = productVM.name_,
                imageURL = productVM.Imageurl_,
                Price = productVM.price_
            };
            await _context.products.AddAsync(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Update()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Update(UpdateVM updateVM)
        {
            if (!ModelState.IsValid)
            {
                return View(updateVM);
            }

            Product? product = await _context.products.FirstOrDefaultAsync(c =>c.Id == updateVM.Id);
            product.Name = updateVM.name_;
            product.imageURL = updateVM.Imageurl_;
            product.Price = updateVM.price_;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if(id==null)
            {
                return BadRequest();
            }
            Product exsistproduct = _context.products.Where(c => !c.isDeleted).FirstOrDefault(i => i.Id == id);
            exsistproduct.isDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
