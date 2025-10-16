using System.ComponentModel.DataAnnotations;

namespace Api_Intro_Task_In_Lesson.DTOs.City
{
    public class CityEditDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public int Population { get; set; }
        [Required]
        public int CountryId { get; set; }
    }
}
