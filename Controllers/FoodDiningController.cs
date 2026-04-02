using Microsoft.AspNetCore.Mvc;
using ExpenseTrackerCore.Data;
using ExpenseTrackerCore.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ExpenseTrackerCore.Controllers
{
    public class FoodDiningController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FoodDiningController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FoodDining
        public IActionResult Index()
        {
            return View(_context.FoodDining.ToList());
        }

        // GET: FoodDining/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
                return BadRequest();

            var foodDining = _context.FoodDining.Find(id);

            if (foodDining == null)
                return NotFound();

            return View(foodDining);
        }

        // GET: FoodDining/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: FoodDining/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(FoodDining foodDining)
        {
            if (ModelState.IsValid)
            {
                _context.FoodDining.Add(foodDining);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(foodDining);
        }

        // GET: FoodDining/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return BadRequest();

            var foodDining = _context.FoodDining.Find(id);

            if (foodDining == null)
                return NotFound();

            return View(foodDining);
        }

        // POST: FoodDining/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(FoodDining foodDining)
        {
            if (ModelState.IsValid)
            {
                _context.Update(foodDining); // ✅ clean fix
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(foodDining);
        }

        // GET: FoodDining/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return BadRequest();

            var foodDining = _context.FoodDining.Find(id);

            if (foodDining == null)
                return NotFound();

            return View(foodDining);
        }

        // POST: FoodDining/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var foodDining = _context.FoodDining.Find(id);

            if (foodDining != null)
            {
                _context.FoodDining.Remove(foodDining);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}