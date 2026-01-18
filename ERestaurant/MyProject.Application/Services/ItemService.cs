using MyProject.Application.DTOs;
using MyProject.Infrastructure.Entities;
using MyProject.Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace MyProject.Application.Services
{
    public class ItemService
    {
        private readonly IGenericRepository<Item> _repo;
        private readonly IGenericRepository<ItemImage> _imageRepo;
        private readonly IGenericRepository<ItemIngredient> _ingredientRepo;
        private readonly IGenericRepository<MealItem> _mealRepo;

        public ItemService(
            IGenericRepository<Item> repo,
            IGenericRepository<ItemImage> imageRepo,
            IGenericRepository<ItemIngredient> ingredientRepo,
            IGenericRepository<MealItem> mealRepo)
        {
            _repo = repo;
            _imageRepo = imageRepo;
            _ingredientRepo = ingredientRepo;
            _mealRepo = mealRepo;
        }
     
        public async Task<List<Item>> GetByCategoryAsync(int categoryId)
        {
            return await _repo.Query()
                .Include(i => i.Category)
                .Include(i => i.ItemImages)
                .Where(i => i.CategoryId == categoryId && i.IsAvailable)
                .ToListAsync();
        }


        
        public async Task<List<Item>> GetAllAsync()
        {
            return await _repo.Query()
                .Include(i => i.Category)
                .Include(i => i.ItemImages)
                .ToListAsync();
        }

       
        public async Task<Item?> GetByIdAsync(int id)
        {
            return await _repo.Query()
                .Include(i => i.Category)
                .Include(i => i.ItemImages)
                .Include(i => i.ItemIngredients)
                .Include(i => i.MealItemItems)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

     
        public async Task<Item> CreateAsync(Item item)
        {
            await _repo.AddAsync(item);

            if (item.ItemImages != null && item.ItemImages.Any())
            {
                foreach (var img in item.ItemImages)
                {
                    img.ItemId = item.Id;
                    await _imageRepo.AddAsync(img);
                }
            }

            return item;
        }


       
        public async Task<Item?> UpdateAsync(Item item)
        {
            var existingItem = await _repo.GetByIdAsync(item.Id);
            if (existingItem == null) return null;

          
            existingItem.NameEn = item.NameEn;
            existingItem.NameAr = item.NameAr;
            existingItem.DescriptionEn = item.DescriptionEn;
            existingItem.DescriptionAr = item.DescriptionAr;
            existingItem.Price = item.Price;
            existingItem.CategoryId = item.CategoryId;
            existingItem.IsMeal = item.IsMeal;
            existingItem.IsAvailable = item.IsAvailable;

            _repo.Update(existingItem);

            
            if (item.ItemImages != null)
            {
                var oldImages = _imageRepo.Query().Where(img => img.ItemId == item.Id).ToList();
                foreach (var img in oldImages)
                    _imageRepo.Delete(img);

                foreach (var img in item.ItemImages)
                {
                    img.ItemId = item.Id;
                    await _imageRepo.AddAsync(img);
                }
            }

            
            if (item.ItemIngredients != null)
            {
                var oldIngredients = _ingredientRepo.Query().Where(ii => ii.ItemId == item.Id).ToList();
                foreach (var ii in oldIngredients)
                    _ingredientRepo.Delete(ii);

                foreach (var ii in item.ItemIngredients)
                {
                    ii.ItemId = item.Id;
                    await _ingredientRepo.AddAsync(ii);
                }
            }

          
            if (item.MealItemItems != null)
            {
                var oldMeals = _mealRepo.Query().Where(mi => mi.MealId == item.Id).ToList();
                foreach (var mi in oldMeals)
                    _mealRepo.Delete(mi);

                foreach (var mi in item.MealItemItems)
                {
                    mi.MealId = item.Id;
                    await _mealRepo.AddAsync(mi);
                }
            }

            return existingItem;
        }
        public async Task AddImageAsync(ItemImage image)
        {
            await _imageRepo.AddAsync(image);
        }


       
        public async Task DeleteAsync(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return;

            var images = _imageRepo.Query().Where(img => img.ItemId == id).ToList();
            foreach (var img in images) _imageRepo.Delete(img);

            var ingredients = _ingredientRepo.Query().Where(ii => ii.ItemId == id).ToList();
            foreach (var ii in ingredients) _ingredientRepo.Delete(ii);

            var meals = _mealRepo.Query().Where(mi => mi.MealId == id).ToList();
            foreach (var mi in meals) _mealRepo.Delete(mi);

            _repo.Delete(item);
        }
  
        public async Task<Item?> UpdateAsync(Item item, List<IFormFile>? newImages = null)
        {
            var existingItem = await _repo.GetByIdAsync(item.Id);
            if (existingItem == null) return null;

         
            existingItem.NameEn = item.NameEn;
            existingItem.NameAr = item.NameAr;
            existingItem.DescriptionEn = item.DescriptionEn;
            existingItem.DescriptionAr = item.DescriptionAr;
            existingItem.Price = item.Price;
            existingItem.CategoryId = item.CategoryId;
            existingItem.IsMeal = item.IsMeal;
            existingItem.IsAvailable = item.IsAvailable;

            _repo.Update(existingItem);

            
            if (newImages != null && newImages.Any())
            {
                
                var oldImages = _imageRepo.Query().Where(img => img.ItemId == item.Id).ToList();
                foreach (var img in oldImages)
                    _imageRepo.Delete(img);

               
                foreach (var file in newImages)
                {
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/items");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                    var filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var itemImage = new ItemImage
                    {
                        ItemId = existingItem.Id,
                        ImageUrl = $"/images/items/{fileName}",
                        IsDefault = existingItem.ItemImages.Count == 0
                    };

                    await _imageRepo.AddAsync(itemImage);
                }
            }

            return existingItem;
        }

    }
}
