using BeFit_regular_MVC.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BeFit_regular_MVC.Controllers
{
    [Authorize]
    public class StatisticsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatisticsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Challenge();

            var fourWeeksAgo = DateTime.Now.AddDays(-28);
            
            var stats = await _context.WorkoutExercises
                .Where(we => we.WorkoutSession.UserId == userId &&
                             we.WorkoutSession.Date >= fourWeeksAgo)
                .GroupBy(we => we.ExerciseType)
                .Select(g => new
                {
                    Name = g.Key.Name,
                    Count = g.Count()
                })
                .ToListAsync();

            return View(stats);
        }
    }
}