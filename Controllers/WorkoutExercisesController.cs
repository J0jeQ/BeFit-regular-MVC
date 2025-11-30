using BeFit_regular_MVC.Data;
using BeFit_regular_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BeFit_regular_MVC.Controllers
{
    [Authorize]
    public class WorkoutExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public WorkoutExercisesController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var exercises = await _context.WorkoutExercises
                .Include(e => e.ExerciseType)
                .Include(e => e.WorkoutSession)
                .Where(e => e.WorkoutSession.UserId == userId)
                .ToListAsync();
            return View(exercises);
        }

        public async Task<IActionResult> Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name");
            ViewData["WorkoutSessionId"] = new SelectList(
                _context.WorkoutSessions.Where(s => s.UserId == userId), "Id", "Date");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ExerciseTypeId,WorkoutSessionId,Repetitions,Notes")] WorkoutExercise exercise)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var session =
                await _context.WorkoutSessions.FirstOrDefaultAsync(s =>
                    s.Id == exercise.WorkoutSessionId && s.UserId == userId);
            if (session == null) return BadRequest("Niepoprawna sesja");

            if (ModelState.IsValid)
            {
                _context.Add(exercise);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", exercise.ExerciseTypeId);
            ViewData["WorkoutSessionId"] = new SelectList(
                _context.WorkoutSessions.Where(s => s.UserId == userId), "Id", "Date", exercise.WorkoutSessionId);
            return View(exercise);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var exercise = await _context.WorkoutExercises
                .Include(e => e.ExerciseType)
                .Include(e => e.WorkoutSession)
                .FirstOrDefaultAsync(e => e.Id == id && e.WorkoutSession.UserId == userId);

            if (exercise == null) return NotFound();
            return View(exercise);
        }
        
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var exercise = await _context.WorkoutExercises
                .Include(e => e.WorkoutSession)
                .FirstOrDefaultAsync(e => e.Id == id && e.WorkoutSession.UserId == userId);

            if (exercise == null) return NotFound();

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", exercise.ExerciseTypeId);
            ViewData["WorkoutSessionId"] = new SelectList(
                _context.WorkoutSessions.Where(s => s.UserId == userId), "Id", "Date", exercise.WorkoutSessionId);

            return View(exercise);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,ExerciseTypeId,WorkoutSessionId,Repetitions,Notes")] WorkoutExercise exercise)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (id != exercise.Id) return NotFound();

            var existing = await _context.WorkoutExercises
                .Include(e => e.WorkoutSession)
                .FirstOrDefaultAsync(e => e.Id == id && e.WorkoutSession.UserId == userId);

            if (existing == null) return NotFound();

            if (ModelState.IsValid)
            {
                existing.ExerciseTypeId = exercise.ExerciseTypeId;
                existing.WorkoutSessionId = exercise.WorkoutSessionId;
                existing.Repetitions = exercise.Repetitions;
                existing.Notes = exercise.Notes;

                _context.Update(existing);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", exercise.ExerciseTypeId);
            ViewData["WorkoutSessionId"] = new SelectList(
                _context.WorkoutSessions.Where(s => s.UserId == userId), "Id", "Date", exercise.WorkoutSessionId);

            return View(exercise);
        }
        
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var exercise = await _context.WorkoutExercises
                .Include(e => e.ExerciseType)
                .Include(e => e.WorkoutSession)
                .FirstOrDefaultAsync(e => e.Id == id && e.WorkoutSession.UserId == userId);

            if (exercise == null) return NotFound();
            return View(exercise);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var exercise = await _context.WorkoutExercises
                .Include(e => e.WorkoutSession)
                .FirstOrDefaultAsync(e => e.Id == id && e.WorkoutSession.UserId == userId);

            if (exercise != null)
            {
                _context.WorkoutExercises.Remove(exercise);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
