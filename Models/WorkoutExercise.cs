using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeFit_regular_MVC.Models
{
    public class WorkoutExercise
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Ćwiczenie")]
        public int ExerciseTypeId { get; set; }

        [ForeignKey("ExerciseTypeId")]
        public ExerciseType? ExerciseType { get; set; }

        [Required]
        [Display(Name = "Sesja")]
        public int WorkoutSessionId { get; set; }

        [ForeignKey("WorkoutSessionId")]
        public WorkoutSession? WorkoutSession { get; set; }

        [Required]
        [Display(Name = "Liczba powtórzeń")]
        public int Repetitions { get; set; }

        [Display(Name = "Uwagi")]
        public string? Notes { get; set; }
    }
}