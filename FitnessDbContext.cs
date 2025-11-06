using Microsoft.EntityFrameworkCore;
using Fitnesslog_Bucio.Models;  

namespace Fitnesslog_Bucio.Data

public class FitnessDbContext : DbContext
{
    public FitnessDbContext(DbContextOptions<FitnessDbContext> options)
        : base(options) { }

   
    public DbSet<Workout> Workouts { get; set; }
}