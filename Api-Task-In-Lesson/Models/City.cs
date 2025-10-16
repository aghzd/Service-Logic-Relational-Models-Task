namespace Api_Intro_Task_In_Lesson.Models
{
    public class City:BaseEntity
    {
        public string Name { get; set; }
        public int Population { get; set; }
        public int CountryId { get; set; }
        public Country Country { get; set; }
    }
}
