using MyProject.Application.Interfaces.Repositories;
using MyProject.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



    namespace MyProject.Application.Services
    {
        public class IngredientService
        {
            private readonly IGenericRepository<Ingredient> _repo;

            public IngredientService(IGenericRepository<Ingredient> repo)
            {
                _repo = repo;
            }

            public async Task<IEnumerable<Ingredient>> GetAllAsync() => await _repo.GetAllAsync();

            public async Task<Ingredient?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);

            public async Task CreateAsync(Ingredient ingredient) => await _repo.AddAsync(ingredient);

            public async Task UpdateAsync(Ingredient ingredient) => _repo.Update(ingredient);

            public async Task DeleteAsync(int id)
            {
                var entity = await _repo.GetByIdAsync(id);
                if (entity != null)
                    _repo.Delete(entity);
            }
        }
    }

