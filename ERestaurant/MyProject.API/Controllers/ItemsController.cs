using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProject.Application.DTOs;
using MyProject.Application.Services;
using MyProject.Infrastructure.Entities;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MyProject.API.Controllers
{
    [ApiController]
    [Route("api/items")]
    public class ItemsController : ControllerBase
    {
        private readonly ItemService _service;

        public ItemsController(ItemService service)
        {
            _service = service;
        }

    
        [AllowAnonymous]
        [HttpGet("by-category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var items = await _service.GetByCategoryAsync(categoryId);
            if (items == null || !items.Any())
                return NotFound();

            var dtos = items.Select(MapToDto).ToList();
            return Ok(dtos);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var items = await _service.GetAllAsync();
            var dtos = items.Select(MapToDto).ToList();
            return Ok(dtos);
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();

            return Ok(MapToDto(item));
        }

        
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] ItemCreateFormDto dto)
        {
            var item = new Item
            {
                NameEn = dto.NameEn,
                NameAr = dto.NameAr,
                DescriptionEn = dto.DescriptionEn,
                DescriptionAr = dto.DescriptionAr,
                Price = dto.Price,
                CategoryId = dto.CategoryId,
                IsMeal = dto.IsMeal,
                IsAvailable = dto.IsAvailable,
                CreatedAt = DateTime.UtcNow
            };

            await _service.CreateAsync(item);

          
            if (dto.Images != null && dto.Images.Any())
            {
                bool isFirst = true;
                foreach (var file in dto.Images)
                {
                    var folder = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot/images/items"
                    );

                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                    var filePath = Path.Combine(folder, fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await file.CopyToAsync(stream);

                    await _service.AddImageAsync(new ItemImage
                    {
                        ItemId = item.Id,
                        ImageUrl = $"/images/items/{fileName}",
                        IsDefault = isFirst
                    });

                    isFirst = false;
                }
            }

            var createdItem = await _service.GetByIdAsync(item.Id);
            return Ok(MapToDto(createdItem));
        }

        
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(int id, [FromForm] ItemCreateFormDto dto)
        {
            var existingItem = await _service.GetByIdAsync(id);
            if (existingItem == null) return NotFound();

            existingItem.NameEn = dto.NameEn;
            existingItem.NameAr = dto.NameAr;
            existingItem.DescriptionEn = dto.DescriptionEn;
            existingItem.DescriptionAr = dto.DescriptionAr;
            existingItem.Price = dto.Price;
            existingItem.CategoryId = dto.CategoryId;
            existingItem.IsMeal = dto.IsMeal;
            existingItem.IsAvailable = dto.IsAvailable;

            var updatedItem = await _service.UpdateAsync(existingItem, dto.Images);
            return Ok(MapToDto(updatedItem));
        }

     
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

   
        private static ItemDto MapToDto(Item item)
        {
            return new ItemDto
            {
                Id = item.Id,
                NameEn = item.NameEn,
                NameAr = item.NameAr,
                DescriptionEn = item.DescriptionEn,
                DescriptionAr = item.DescriptionAr,
                Price = item.Price,
                CategoryId = item.CategoryId,
                CategoryName = item.Category?.NameEn ?? "",
                IsMeal = item.IsMeal,
                IsAvailable = item.IsAvailable,
                ImageUrls = item.ItemImages.Select(img => img.ImageUrl).ToList()
            };
        }
    }
}
