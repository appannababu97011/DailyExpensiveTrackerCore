using Microsoft.AspNetCore.Mvc;
using ExpenseTrackerCore.Data;
using ExpenseTrackerCore.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ExpenseTrackerCore.Controllers
{
    public class EntertainmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EntertainmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Entertainment
        public IActionResult Index()
        {
            return View(_context.Entertainments.ToList());
        }

        // GET: Entertainment/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
                return BadRequest();

            var entertainment = _context.Entertainments.Find(id);

            if (entertainment == null)
                return NotFound();

            return View(entertainment);
        }

        // GET: Entertainment/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Entertainment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("EntertainmentId,TDate,Description,Movies,Subscriptions,Books,Gaming")] Entertainment entertainment)
        {
            if (ModelState.IsValid)
            {
                _context.Entertainments.Add(entertainment);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(entertainment);
        }

        // GET: Entertainment/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return BadRequest();

            var entertainment = _context.Entertainments.Find(id);

            if (entertainment == null)
                return NotFound();

            return View(entertainment);
        }

        // POST: Entertainment/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([Bind("EntertainmentId,TDate,Description,Movies,Subscriptions,Books,Gaming")] Entertainment entertainment)
        {
            if (ModelState.IsValid)
            {
                ((dynamic)_context.Entry(entertainment)).State = EntityState.Modified;
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(entertainment);
        }

        // GET: Entertainment/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return BadRequest();

            var entertainment = _context.Entertainments.Find(id);

            if (entertainment == null)
                return NotFound();

            return View(entertainment);
        }

        // POST: Entertainment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var entertainment = _context.Entertainments.Find(id);

            if (entertainment != null)
            {
                _context.Entertainments.Remove(entertainment);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}