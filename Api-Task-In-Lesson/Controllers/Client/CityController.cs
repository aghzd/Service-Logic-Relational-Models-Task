using Api_Intro_Task_In_Lesson.DTOs.City;
using Api_Intro_Task_In_Lesson.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_Intro_Task_In_Lesson.Controllers.Client
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        private readonly ICityService _cityService;
        public CityController(ICityService cityService)
        {
            _cityService = cityService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var city = await _cityService.GetAllAsync();
            return Ok(city);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var city = await _cityService.GetByIdAsync(id);
            return Ok(city);
        }
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string search)
        {
            var cities = await _cityService.SearchAsync(search);
            return Ok(cities);
        }
        [HttpGet]
        public async Task<IActionResult> Sort([FromQuery] string sort)
        {
           var cities = await _cityService.SortAsync(sort);
            return Ok(cities);
        }
        [HttpGet]
        public async Task<IActionResult> Filter([FromQuery] string filter)
        {
            var cities = await _cityService.FilterAsync(filter);
            return Ok(cities);
        }
    }
}