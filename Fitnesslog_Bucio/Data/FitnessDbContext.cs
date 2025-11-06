using Microsoft.EntityFrameworkCore;
using FitnessLog_Bucio.Models;  

namespace FitnessLog_Bucio.Data
{
    public class FitnessDbContext : DbContext
    {
        public FitnessDbContext(DbContextOptions<FitnessDbContext> options)
            : base(options) { }

        
        public DbSet<Workout> Workouts { get; set; }
    }
}
