using FitnessLog_Bucio.Data;
using FitnessLog_Bucio.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace FitnessLog_Bucio.Controllers
{
    public class WorkoutController : Controller
    {
        private readonly FitnessDbContext _context;
        public WorkoutController(FitnessDbContext context)
        {
            _context = context;
        }

    
        public async Task<IActionResult> Index()
        {
            var list = await _context.Workouts.OrderByDescending(w => w.Date).ToListAsync();
            return View(list);
        }

        
        public IActionResult Create()
        {
            return View();
        }

  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Workout workout)
        {
            if (ModelState.IsValid)
            {
                _context.Workouts.Add(workout);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(workout);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExportCsv()
        {
            var workouts = await _context.Workouts.OrderByDescending(w => w.Date).ToListAsync();
            var csv = new StringBuilder();
            csv.AppendLine("Id,ExerciseName,Repetitions,Duration,Date");
            foreach (var w in workouts)
                csv.AppendLine($"{w.Id},\"{w.ExerciseName}\",{w.Repetitions},{w.Duration},{w.Date:O}");

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", "workouts.csv");
        }
    }
}
