using Api_Intro_Task_In_Lesson.Data;
using Api_Intro_Task_In_Lesson.DTOs.City;
using Api_Intro_Task_In_Lesson.DTOs.Country;
using Api_Intro_Task_In_Lesson.Helpers.Exceptions;
using Api_Intro_Task_In_Lesson.Models;
using Api_Intro_Task_In_Lesson.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Api_Intro_Task_In_Lesson.Services
{
    public class CountryService : ICountryService
    {
        private readonly AppDbContext _context;
        public CountryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(CountryCreateDto request)
        {
            Country country = new() 
            {
                Name = request.Name,
                Population = request.Population
            };
            await _context.AddAsync(country);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country == null) throw new NotFoundException("Data notfound");
            _context.Countries.Remove(country);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(int id, CountryEditDto request)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country == null) throw new NotFoundException("Data notfound");
            country.Name = request.Name;
            country.Population = request.Population;
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CountryDto>> GetAllAsync()
        {
            var countries = await _context.Countries.Include(c => c.Cities).Select(c => new CountryDto
            {
                Id = c.Id,
                Name = c.Name,
                Population = c.Population
            }).ToListAsync();
            return countries;
        }

        public async Task<CountryDto> GetByIdAsync(int id)
        {

            var country = await _context.Countries.FindAsync(id);
            if (country == null) throw new NotFoundException("Data notfound");
          
            CountryDto result = new()
            {
                Id = country.Id,
                Name = country.Name,
                Population = country.Population
            };
            return result;
        }

        public async Task<IEnumerable<Country>> SearchAsync(string search)
        {
            var countries = await _context.Countries.Where(c => c.Name.Contains(search)).ToListAsync();
            return countries;
        }

        public async Task<IEnumerable<CountryUIDto>> SortAsync(string sort)
        {
            if (sort.Trim().ToLower() == "asc")
            {
                var countries = await _context.Countries.OrderBy(c => c.Population)
                    .Select(c=>new CountryUIDto
                    {
                        Name = c.Name,
                        Population = c.Population
                    }).ToListAsync();
                return countries;
            }
            if (sort.Trim().ToLower() == "desc")
            {
                var countries = await _context.Countries.OrderByDescending(c => c.Population)
                    .Select(c => new CountryUIDto
                    {
                        Name = c.Name,
                        Population = c.Population
                    }).ToListAsync();
                return countries;
            }
            return await _context.Countries.Select(c => new CountryUIDto
            {
                Name = c.Name,
                Population = c.Population
            }).ToListAsync();
        }
    }
}
