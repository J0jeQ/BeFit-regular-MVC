using System.ComponentModel.DataAnnotations;

namespace BeFit_regular_MVC.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa ćwiczenia jest wymagana")]
        [StringLength(100, ErrorMessage = "Nazwa nie może być dłuższa niż 100 znaków")]
        [Display(Name = "Nazwa ćwiczenia")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Opis nie może być dłuższy niż 500 znaków")]
        [Display(Name = "Opis ćwiczenia")]
        public string? Description { get; set; }
    }
}