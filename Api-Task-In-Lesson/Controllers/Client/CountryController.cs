using Api_Intro_Task_In_Lesson.Helpers.Exceptions;
using Api_Intro_Task_In_Lesson.Services;
using Api_Intro_Task_In_Lesson.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_Intro_Task_In_Lesson.Controllers.Client
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly ICountryService _countryService;
        public CountryController(ICountryService countryService)
        {
            _countryService = countryService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var countries = await _countryService.GetAllAsync();
            return Ok(countries);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            try
            {
                var city = await _countryService.GetByIdAsync(id);
                return Ok(city);
            }
            catch(NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string search)
        {
            var cities = await _countryService.SearchAsync(search);
            return Ok(cities);
        }
        [HttpGet]
        public async Task<IActionResult> Sort([FromQuery] string sort)
        {
            var cities = await _countryService.SortAsync(sort);
            return Ok(cities);
        }
    }
}
