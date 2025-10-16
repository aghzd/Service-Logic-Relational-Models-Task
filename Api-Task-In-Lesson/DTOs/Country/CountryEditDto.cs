using System.ComponentModel.DataAnnotations;

namespace Api_Intro_Task_In_Lesson.DTOs.Country
{
    public class CountryEditDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public int Population { get; set; }
    }
}
