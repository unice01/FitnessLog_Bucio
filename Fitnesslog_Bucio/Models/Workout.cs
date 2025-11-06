namespace FitnessLog_Bucio.Models
{
    public class Workout
    {
        public int Id { get; set; }
        public string ExerciseName { get; set; } = string.Empty;
        public int Repetitions { get; set; }
        public double Duration { get; set; } 
        public DateTime Date { get; set; } = DateTime.Now;
    }
}


