using Microsoft.AspNetCore.Mvc;
using ExpenseTrackerCore.Data;
using ExpenseTrackerCore.Models;
using System.Linq;

namespace ExpenseTrackerCore.Controllers
{
    public class PersonalCareController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PersonalCareController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: PersonalCare
        public IActionResult Index()
        {
            return View(_context.PersonalCare.ToList());
        }

        // GET: PersonalCare/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
                return BadRequest();

            var data = _context.PersonalCare.Find(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        // GET: PersonalCare/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PersonalCare/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PersonalCare model)
        {
            if (ModelState.IsValid)
            {
                _context.PersonalCare.Add(model);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: PersonalCare/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return BadRequest();

            var data = _context.PersonalCare.Find(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        // POST: PersonalCare/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(PersonalCare model)
        {
            if (ModelState.IsValid)
            {
                _context.Update(model);   // ✅ EF Core way
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: PersonalCare/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return BadRequest();

            var data = _context.PersonalCare.Find(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        // POST: PersonalCare/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var data = _context.PersonalCare.Find(id);

            if (data != null)
            {
                _context.PersonalCare.Remove(data);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}