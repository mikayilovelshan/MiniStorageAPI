using Business.Abstract;
using Entities.DTOs.ModelDTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebUI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModelController(IModelService _modelService) : ControllerBase
    {
        [HttpGet("{id}")]

        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _modelService.GetAsync(id);  
            if(result == null) 
                return NotFound();
            return Ok(result);
        }

        [HttpGet]

        public async Task<IActionResult> GetAll()
        {
            var result = await _modelService.GetAllAsync();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreateModelDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            await _modelService.AddAsync(model);

            return StatusCode(201);

        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateModelDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            await _modelService.UpdateAsync(model);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            await _modelService.DeleteAsync(id);

            return Ok();
        }
    }
}
