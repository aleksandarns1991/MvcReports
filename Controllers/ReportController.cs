using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcReports.Data;
using MvcReports.Models;
using MvcReports.ViewModels;
using System.Security.Claims;

namespace MvcReports.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly AppDbContext _context;

        public ReportController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(Month? month)
        {
            month ??= (Month)DateTime.Now.Month;

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var reports = await _context.Reports.Where(r => r.UserID == userId && r.CreatedAt.HasValue && r.CreatedAt.Value.Month == (int)month).ToListAsync();

            var vm = new ReportViewModel(reports)
            {
                CurrentMonth = month
            };

            return View(vm);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Report model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.UserID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            _context.Reports.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var report = _context.Reports.FirstOrDefault(r => r.ID == id); 

            if (report == null)
            {
                return NotFound();
            }

            return View(report);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Report model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.UserID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            _context.Reports.Update(model);
            await _context.SaveChangesAsync(); 

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            var report = _context.Reports.FirstOrDefault(r => r.ID == id); 

            if (report == null)
            {
                return NotFound(); 
            }

            return View(report);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var report = _context.Reports.FirstOrDefault(r => r.ID == id); 

            if (report != null)
            {
                _context.Reports.Remove(report);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> ShowAllReports()
        {
            var reports = await _context.Reports.ToListAsync();
            return View(reports);
        }
    }
}