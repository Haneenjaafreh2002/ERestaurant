using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProject.Application.DTOs;
using MyProject.Application.Services;
using MyProject.Infrastructure.Entities;

namespace MyProject.API.Controllers
{
    [ApiController]
    [Route("api/ingredients")]
    public class IngredientsController : ControllerBase
    {
        private readonly IngredientService _service;

        public IngredientsController(IngredientService service)
        {
            _service = service;
        }

   
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Get()
            => Ok(await _service.GetAllAsync());

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var ingredient = await _service.GetByIdAsync(id);
            if (ingredient == null) return NotFound();
            return Ok(ingredient);
        }

   
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] IngredientCreateDto dto)
        {
            var ingredient = new Ingredient
            {
                NameEn = dto.NameEn,
                NameAr = dto.NameAr,
                Unit = dto.Unit,
                ImageUrl = dto.ImageUrl,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            await _service.CreateAsync(ingredient);
            return Ok(ingredient);
        }

       
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] IngredientUpdateDto dto)
        {
            var ingredient = await _service.GetByIdAsync(dto.Id);
            if (ingredient == null) return NotFound();

            ingredient.NameEn = dto.NameEn;
            ingredient.NameAr = dto.NameAr;
            ingredient.Unit = dto.Unit;
            ingredient.ImageUrl = dto.ImageUrl;
            ingredient.IsActive = dto.IsActive;

            await _service.UpdateAsync(ingredient);
            return NoContent();
        }

    
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
