using Microsoft.AspNetCore.Mvc;
using ExpenseTrackerCore.Data;
using ExpenseTrackerCore.Models;
using System.Linq;

namespace ExpenseTrackerCore.Controllers
{
    public class TransportationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TransportationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Transportation
        public IActionResult Index()
        {
            return View(_context.Transportation.ToList());
        }

        // GET: Transportation/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
                return BadRequest();

            var data = _context.Transportation.Find(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        // GET: Transportation/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Transportation/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Transportation model)
        {
            if (ModelState.IsValid)
            {
                _context.Transportation.Add(model);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: Transportation/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return BadRequest();

            var data = _context.Transportation.Find(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        // POST: Transportation/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Transportation model)
        {
            if (ModelState.IsValid)
            {
                _context.Update(model);   // ✅ EF Core way
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: Transportation/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return BadRequest();

            var data = _context.Transportation.Find(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        // POST: Transportation/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var data = _context.Transportation.Find(id);

            if (data != null)
            {
                _context.Transportation.Remove(data);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}