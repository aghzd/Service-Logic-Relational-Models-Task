using Api_Intro_Task_In_Lesson.DTOs.City;
using Api_Intro_Task_In_Lesson.Models;

namespace Api_Intro_Task_In_Lesson.Services.Interfaces
{
    public interface ICityService
    {
        Task<IEnumerable<CityDto>> GetAllAsync();
        Task CreateAsync(CityCreateDto request);
        Task<CityDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task EditAsync(int id,CityEditDto request);
        Task<IEnumerable<City>> SearchAsync(string search);
        Task<IEnumerable<City>> SortAsync(string sort);
        Task<IEnumerable<CityFilterDto>> FilterAsync(string filter);
    }
}