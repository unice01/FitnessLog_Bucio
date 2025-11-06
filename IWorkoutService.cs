using System.Collections.Generic;
using System.Threading.Tasks;
using Fitnesslog_Bucio.Models;

namespace Fitnesslog_Bucio.Services
{
    public interface IWorkoutService
    {
        Task<List<Workout>> GetAllAsync();
        Task AddAsync(Workout workout);
        Task DeleteAsync(int id);
    }
}
