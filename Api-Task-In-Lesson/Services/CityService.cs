using Api_Intro_Task_In_Lesson.Data;
using Api_Intro_Task_In_Lesson.DTOs.City;
using Api_Intro_Task_In_Lesson.Helpers.Exceptions;
using Api_Intro_Task_In_Lesson.Models;
using Api_Intro_Task_In_Lesson.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Api_Intro_Task_In_Lesson.Services
{
    public class CityService : ICityService
    {
        private readonly AppDbContext _context;
        public CityService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(CityCreateDto request)
        {
            City city = new()
            {
                Name = request.Name,
                Population = request.Population,
                CountryId = request.CountryId,
            };
            await _context.AddAsync(city);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var city = await _context.Cities.FindAsync(id);
            if (city == null) throw new NotFoundException("Data notfound");
            _context.Cities.Remove(city);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(int id, CityEditDto request)
        {
            var city = await _context.Cities.FindAsync(id);
            if (city == null) throw new NotFoundException("Data notfound");
            city.Name= request.Name;
            city.Population= request.Population;
            city.CountryId = request.CountryId;
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CityFilterDto>> FilterAsync(string filter)
        {
            var cities = await _context.Cities.Include(c => c.Country)
                .Where(c => c.Country.Name.Contains(filter))
                .Select(c=> new CityFilterDto
                {
                    Name = c.Name,
                    Population = c.Population,
                    CountryName = c.Country.Name
                }).ToListAsync();
            return cities;
        }

        public async Task<IEnumerable<CityDto>> GetAllAsync()
        {
            var cities = await _context.Cities.Select(c=>new CityDto
            {
                Id = c.Id,
                Name = c.Name,
                Population = c.Population,
                CountryName = c.Country.Name
            }).ToListAsync();
            return cities;
        }

        public async Task<CityDto> GetByIdAsync(int id)
        {
            var city = await _context.Cities.Select(c=> new CityDto
            {
                Id = c.Id,
                Name = c.Name,
                Population = c.Population,
                CountryName = c.Country.Name
            }).FirstOrDefaultAsync(c => c.Id == id);
            return city;
        }

        public async Task<IEnumerable<City>> SearchAsync(string search)
        {
            var cities = await _context.Cities.Where(c => c.Name.Contains(search)).ToListAsync();
            return cities;
        }

        public async Task<IEnumerable<City>> SortAsync(string sort)
        {
            if (sort.Trim().ToLower() == "asc")
            {
                var cities = await _context.Cities.OrderBy(c=>c.Population).ToListAsync();
                return cities;
            }
            if (sort.Trim().ToLower() == "desc")
            {
                var cities = await _context.Cities.OrderByDescending(c => c.Population).ToListAsync();
                return cities;
            }
            return await _context.Cities.ToListAsync();
        }
    }
}