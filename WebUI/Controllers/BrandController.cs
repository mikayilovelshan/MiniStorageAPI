using Business.Abstract;
using Entities.DTOs.BrandDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace WebUI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class BrandController(IBrandService _brandService) : ControllerBase
    {
        [HttpGet("{id}")]

        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _brandService.GetAsync(id);

            if(result == null)  
                return NotFound();
            return Ok(result);  
                
        }


        [HttpGet]

        public async Task<IActionResult> GetAll()
        {
            var result = await _brandService.GetAllAsync();

            return Ok(result);
            
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Add(CreateBrandDTO model)
        {
            if(!ModelState.IsValid)
                return BadRequest();

            await _brandService.AddAsync(model);
            return StatusCode(201);
        }

        [HttpPut]

        public async Task<IActionResult> Update(UpdateBrandDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            await _brandService.UpdateAsync(model);
            return Ok(model);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete (Guid id)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            await _brandService.DeleteAsync(id);
            return Ok();
        }
    }
}
