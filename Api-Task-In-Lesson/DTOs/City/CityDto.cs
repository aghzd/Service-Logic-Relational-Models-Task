using Api_Intro_Task_In_Lesson.Models;

namespace Api_Intro_Task_In_Lesson.DTOs.City
{
    public class CityDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Population { get; set; }
        public string CountryName { get; set; }
    }
}
