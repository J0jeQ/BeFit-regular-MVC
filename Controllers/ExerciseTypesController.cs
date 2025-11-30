using BeFit_regular_MVC.Data;
using BeFit_regular_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeFit_regular_MVC.Controllers
{
    [Authorize]
    public class ExerciseTypesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ExerciseTypesController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index() => View(await _context.ExerciseTypes.ToListAsync());

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description")] ExerciseType exerciseType)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(exerciseType);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    Console.WriteLine(ex.Message);
                    ModelState.AddModelError("", "Wystąpił błąd przy zapisie do bazy danych.");
                }
            }
            return View(exerciseType);
        }

        // GET
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var exerciseType = await _context.ExerciseTypes.FindAsync(id);
            if (exerciseType == null) return NotFound();

            return View(exerciseType);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description")] ExerciseType exerciseType)
        {
            if (id != exerciseType.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(exerciseType);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExerciseTypeExists(exerciseType.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(exerciseType);
        }
        private bool ExerciseTypeExists(int id) => _context.ExerciseTypes.Any(e => e.Id == id);

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var exerciseType = await _context.ExerciseTypes.FirstOrDefaultAsync(e => e.Id == id);
            if (exerciseType == null) return NotFound();
            return View(exerciseType);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var exerciseType = await _context.ExerciseTypes.FindAsync(id);
            _context.ExerciseTypes.Remove(exerciseType!);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        
        [Authorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var exerciseType = await _context.ExerciseTypes
                .FirstOrDefaultAsync(et => et.Id == id);

            if (exerciseType == null) return NotFound();

            return View(exerciseType);
        }
        
    }
}
