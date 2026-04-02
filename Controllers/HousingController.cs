using Microsoft.AspNetCore.Mvc;
using ExpenseTrackerCore.Data;
using ExpenseTrackerCore.Models;
using System.Linq;

namespace ExpenseTrackerCore.Controllers
{
    public class HousingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HousingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Housing
        public IActionResult Index()
        {
            return View(_context.Housing.ToList());
        }

        // GET: Housing/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
                return BadRequest();

            var data = _context.Housing.Find(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        // GET: Housing/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Housing/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Housing model)
        {
            if (ModelState.IsValid)
            {
                _context.Housing.Add(model);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: Housing/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return BadRequest();

            var data = _context.Housing.Find(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        // POST: Housing/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Housing model)
        {
            if (ModelState.IsValid)
            {
                _context.Update(model);   // ✅ Correct EF Core way
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: Housing/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return BadRequest();

            var data = _context.Housing.Find(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        // POST: Housing/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var data = _context.Housing.Find(id);

            if (data != null)
            {
                _context.Housing.Remove(data);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}