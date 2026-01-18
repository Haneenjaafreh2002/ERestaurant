using MyProject.Application.Interfaces.Repositories;
using MyProject.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProject.Application.Services
{
    public class CategoryService
    {
        private readonly IGenericRepository<Category> _repo;

        public CategoryService(IGenericRepository<Category> repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Category>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<Category?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);

        public async Task CreateAsync(Category category) => await _repo.AddAsync(category);

        public async Task UpdateAsync(Category category) => _repo.Update(category);

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);

            if (entity == null)
                return false;

            try
            {
                _repo.Delete(entity);
                await _repo.SaveChangesAsync();
                return true;
            }
            catch
            {
              
                throw new InvalidOperationException("Cannot delete category. It may have related items.");
            }
        }

    }
}
