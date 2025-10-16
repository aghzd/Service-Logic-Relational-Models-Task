namespace Api_Intro_Task_In_Lesson.Models
{
    public class Country:BaseEntity
    {
        public string Name { get; set; }
        public int Population { get; set; }
        public IEnumerable<City> Cities { get; set; }
    }
}
