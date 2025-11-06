using FitnessLog_Bucio.Data;
using FitnessLog_Bucio.Models;
using FitnessLog_Bucio.Services;
using FitnessLog_Bucio.Data;
using FitnessLog_Bucio.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FitnessLog_Bucio.Services
{
    public class WorkoutService : IWorkoutService
    {
        private readonly FitnessDbContext _context;

        public WorkoutService(FitnessDbContext context)
        {
            _context = context;
        }

        public async Task<List<Workout>> GetAllAsync()
        {
            return await _context.Workouts.ToListAsync();
        }

        public async Task AddAsync(Workout workout)
        {
            _context.Workouts.Add(workout);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var workout = await _context.Workouts.FindAsync(id);
            if (workout != null)
            {
                _context.Workouts.Remove(workout);
                await _context.SaveChangesAsync();
            }
        }
    }
}
