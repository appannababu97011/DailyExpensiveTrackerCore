using Microsoft.AspNetCore.Mvc;
using ExpenseTrackerCore.Data;
using ExpenseTrackerCore.Models;
using System.Linq;

namespace ExpenseTrackerCore.Controllers
{
    public class IncomeEntryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public IncomeEntryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: IncomeEntry
        public IActionResult Index()
        {
            return View(_context.IncomeEntry.ToList());
        }

        // GET: IncomeEntry/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
                return BadRequest();

            var data = _context.IncomeEntry.Find(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        // GET: IncomeEntry/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: IncomeEntry/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(IncomeEntry model)
        {
            if (ModelState.IsValid)
            {
                _context.IncomeEntry.Add(model);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: IncomeEntry/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return BadRequest();

            var data = _context.IncomeEntry.Find(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        // POST: IncomeEntry/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(IncomeEntry model)
        {
            if (ModelState.IsValid)
            {
                _context.Update(model);   // ✅ Correct EF Core way
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: IncomeEntry/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return BadRequest();

            var data = _context.IncomeEntry.Find(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        // POST: IncomeEntry/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var data = _context.IncomeEntry.Find(id);

            if (data != null)
            {
                _context.IncomeEntry.Remove(data);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}