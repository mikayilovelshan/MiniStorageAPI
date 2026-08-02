using Business.Abstract;
using DataAccess.Context;
using Entities.DTOs.CityDTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebUI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        private readonly ICityService _cityService;

        public CityController(ICityService cityService)
        {
            _cityService = cityService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _cityService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> Get(Guid Id)
        {
            var result = await _cityService.GetAsync(Id);

            if (result == null)
            {
                return NotFound($"Id si {Id} olan City tapilmadi");
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreateCityDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            await _cityService.AddAsync(model);
            return StatusCode(201);
        }


        [HttpPut]
        public async Task<IActionResult> Update(UpdateCityDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            await _cityService.UpdateAsync(model);
            return Ok();
        }


        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete(Guid id)
        {
            if (id == null)
            {
                return NotFound();
            }
            
            await _cityService.DeleteAsync(id);
            return Ok();
        }
    }
}
