using Microsoft.AspNetCore.Mvc;
using ExpenseTrackerCore.Data;
using ExpenseTrackerCore.Models;
using System.Linq;

namespace ExpenseTrackerCore.Controllers
{
    public class HealthcareController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HealthcareController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Healthcare
        public IActionResult Index()
        {
            return View(_context.Healthcare.ToList());
        }

        // GET: Healthcare/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
                return BadRequest();

            var data = _context.Healthcare.Find(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        // GET: Healthcare/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Healthcare/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Healthcare model)
        {
            if (ModelState.IsValid)
            {
                _context.Healthcare.Add(model);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: Healthcare/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return BadRequest();

            var data = _context.Healthcare.Find(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        // POST: Healthcare/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Healthcare model)
        {
            if (ModelState.IsValid)
            {
                _context.Update(model);   // ✅ Correct way
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: Healthcare/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return BadRequest();

            var data = _context.Healthcare.Find(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        // POST: Healthcare/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var data = _context.Healthcare.Find(id);

            if (data != null)
            {
                _context.Healthcare.Remove(data);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}