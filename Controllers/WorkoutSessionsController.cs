using BeFit_regular_MVC.Data;
using BeFit_regular_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BeFit_regular_MVC.Controllers
{
    [Authorize] // tylko zalogowani
    public class WorkoutSessionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public WorkoutSessionsController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var sessions = await _context.WorkoutSessions
                .Where(s => s.UserId == userId)
                .Include(s => s.Exercises)
                    .ThenInclude(e => e.ExerciseType)
                .ToListAsync();
            return View(sessions);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Date")] WorkoutSession session)
        {
            session.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Console.WriteLine(session);
            if (ModelState.IsValid)
            {
                _context.Add(session);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            if (!ModelState.IsValid)
            {
                foreach (var kv in ModelState)
                {
                    foreach (var error in kv.Value.Errors)
                        Console.WriteLine($"{kv.Key}: {error.ErrorMessage}");
                }
            }
            return View(session);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var session = await _context.WorkoutSessions
                .Include(s => s.Exercises)
                    .ThenInclude(e => e.ExerciseType)
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (session == null) return NotFound();
            return View(session);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var session = await _context.WorkoutSessions.FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);
            if (session == null) return NotFound();
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Date")] WorkoutSession session)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (id != session.Id) return NotFound();

            var existingSession = await _context.WorkoutSessions.FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);
            if (existingSession == null) return NotFound();

            if (ModelState.IsValid)
            {
                existingSession.Date = session.Date;
                _context.Update(existingSession);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var session = await _context.WorkoutSessions.FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);
            if (session == null) return NotFound();
            return View(session);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var session = await _context.WorkoutSessions.FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);
            if (session != null)
            {
                _context.WorkoutSessions.Remove(session);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
