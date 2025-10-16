using Api_Intro_Task_In_Lesson.Models;
using Microsoft.EntityFrameworkCore;

namespace Api_Intro_Task_In_Lesson.Data
{
    public class AppDbContext:DbContext
    {
        public DbSet<City> Cities { get; set; }
        public DbSet<Country> Countries { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
