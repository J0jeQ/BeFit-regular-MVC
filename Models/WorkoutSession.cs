using System.ComponentModel.DataAnnotations;

namespace BeFit_regular_MVC.Models
{
    public class WorkoutSession
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Data sesji")]
        public DateTime Date { get; set; } = DateTime.Now;
        
        public string UserId { get; set; } = string.Empty;

        [Display(Name = "Ćwiczenia w sesji")]
        public List<WorkoutExercise> Exercises { get; set; } = new List<WorkoutExercise>();
    }
}