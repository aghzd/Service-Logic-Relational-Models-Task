using Api_Intro_Task_In_Lesson.DTOs.City;
using Api_Intro_Task_In_Lesson.DTOs.Country;
using Api_Intro_Task_In_Lesson.Models;

namespace Api_Intro_Task_In_Lesson.Services.Interfaces
{
    public interface ICountryService
    {
        Task<IEnumerable<CountryDto>> GetAllAsync();
        Task CreateAsync(CountryCreateDto request);
        Task<CountryDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task EditAsync(int id, CountryEditDto request);
        Task<IEnumerable<Country>> SearchAsync(string search);
        Task<IEnumerable<CountryUIDto>> SortAsync(string sort);
    }
}
