using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcReports.Data;
using MvcReports.Models;
using MvcReports.ViewModels;

namespace MvcReports.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int reportID)
        {
            var products = await _context.Products.Where(p => p.ReportID == reportID).ToListAsync();

            var vm = new ProductViewModel(products)
            {
                ReportID = reportID
            };

            return View(vm);
        }

        [HttpGet]
        public IActionResult Create(int reportID)
        {
            var product = new Product(reportID);
            return View(product); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.Products.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { reportID = model.ReportID });
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.ID == id);

            if (product == null)
            {
                return NotFound(); 
            }

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]  
        public async Task<IActionResult> Edit(Product model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.Products.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index),new { reportID = model.ReportID });
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            var product = _context.Products.FirstOrDefault(p => p.ID == id); 

            if (product == null)
            {
                return NotFound(); 
            }

            return View(product); 
        }

        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = _context.Products.FirstOrDefault(x => x.ID == id);

            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index),new { reportID = product.ReportID });
        }
    }
}