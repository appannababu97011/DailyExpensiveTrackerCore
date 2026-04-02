using Microsoft.AspNetCore.Mvc;
using ExpenseTrackerCore.Data;
using ExpenseTrackerCore.Models;
using System.Linq;

namespace ExpenseTrackerCore.Controllers
{
    public class SavingsInvestmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SavingsInvestmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: SavingsInvestments
        public IActionResult Index()
        {
            return View(_context.SavingsInvestments.ToList());
        }

        // GET: SavingsInvestments/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
                return BadRequest();

            var data = _context.SavingsInvestments.Find(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        // GET: SavingsInvestments/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: SavingsInvestments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SavingsInvestments model)
        {
            if (ModelState.IsValid)
            {
                _context.SavingsInvestments.Add(model);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: SavingsInvestments/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return BadRequest();

            var data = _context.SavingsInvestments.Find(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        // POST: SavingsInvestments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(SavingsInvestments model)
        {
            if (ModelState.IsValid)
            {
                _context.Update(model);   // ✅ EF Core way
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: SavingsInvestments/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return BadRequest();

            var data = _context.SavingsInvestments.Find(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        // POST: SavingsInvestments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var data = _context.SavingsInvestments.Find(id);

            if (data != null)
            {
                _context.SavingsInvestments.Remove(data);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}