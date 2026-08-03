using Business.Abstract;
using Entities.DTOs.CarAnnouncemenDTOs;
using Entities.DTOs.CarAnnouncementDTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebUI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarAnnouncementController : ControllerBase
    {
        private readonly ICarAnnouncementService _carAnnouncementService;

        public CarAnnouncementController(ICarAnnouncementService carAnnouncementService)
        {
            _carAnnouncementService = carAnnouncementService;
        }

        [HttpGet("Get All")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _carAnnouncementService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> Get(Guid Id)
        {
            var result = await _carAnnouncementService.GetAsync(Id);
            if(result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreateCarAnnouncementDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _carAnnouncementService.AddAsync(model);
            return StatusCode(201);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateCarAnnouncementDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            await _carAnnouncementService.UpdateAsync(model);
            return Ok();
        }

        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            if (Id == null)
            {
                return NotFound();
            }

            await _carAnnouncementService.DeleteAsync(Id);
            return Ok();

        }
    }
}
