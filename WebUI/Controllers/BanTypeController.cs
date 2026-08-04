using Business.Abstract;
using Entities.DTOs.BanTypeDTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebUI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BanTypeController(IBanTypeService _banTypeService) : ControllerBase
    {
        [HttpGet("{id}")]

        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _banTypeService.GetAsync(id);

            if(result == null) 
                return NotFound();

            return Ok(result);
        }


        [HttpGet]

        public async Task<IActionResult> GetAll()
        {
            var result = await _banTypeService.GetAllAsync();

            if (result == null)
                return BadRequest();

            return Ok(result);
        }

        [HttpPost]

        public async Task<IActionResult> Add(CreateBanTypeDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest();
            
           await  _banTypeService.AddAsync(model);

            return StatusCode(201);
        }

        [HttpPut]

        public async Task<IActionResult> Update(UpdateBanTypeDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            await _banTypeService.UpdateAsync(model);

            return Ok();
        }

        [HttpDelete]

        public async Task<IActionResult> Delete(Guid id)
        {
            if(!ModelState.IsValid)
                return NotFound();
            await _banTypeService.DeleteAsync(id);
            return Ok();
        }
    }
}
