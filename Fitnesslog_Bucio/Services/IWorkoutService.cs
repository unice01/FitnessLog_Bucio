using FitnessLog_Bucio.Models;
using FitnessLog_Bucio.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FitnessLog_Bucio.Services
{
    public interface IWorkoutService
    {
        Task<List<Workout>> GetAllAsync();
        Task AddAsync(Workout workout);
        Task DeleteAsync(int id);
    }
}
