using AutoMapper;
using WebApplication1.DTOs;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<(List<CategoryDTO> Items, int TotalCount)> GetAllAsync(int page, int pageSize, CancellationToken ct)
        {
            var items = await _repository.GetAllAsync(page, pageSize, ct);
            var total = await _repository.CountAsync(ct);
            return (_mapper.Map<List<CategoryDTO>>(items), total);
        }

        public async Task<CategoryDTO?> GetByIdAsync(int id, CancellationToken ct)
        {
            var category = await _repository.GetByIdAsync(id, ct);
            return category is null ? null : _mapper.Map<CategoryDTO>(category);
        }

        public async Task<CategoryDTO> CreateAsync(CreateCategoryDTO dto, CancellationToken ct)
        {
            var category = _mapper.Map<Category>(dto);
            await _repository.AddAsync(category);
            await _repository.SaveChangesAsync();
            return _mapper.Map<CategoryDTO>(category);
        }

        public async Task<CategoryDTO?> UpdateAsync(int id, UpdateCategoryDTO dto, CancellationToken ct)
        {
            var category = await _repository.GetByIdAsync(id, ct);
            if (category is null) return null;

            _mapper.Map(dto, category);
            _repository.Update(category);
            await _repository.SaveChangesAsync();
            return _mapper.Map<CategoryDTO>(category);
        }

        public async Task<CategoryDTO?> PatchAsync(int id, PatchCategoryDTO dto, CancellationToken ct)
        {
            var category = await _repository.GetByIdAsync(id, ct);
            if (category is null) return null;

            if (dto.Title is not null) category.Title = dto.Title;
            if (dto.Parent_category_ID is not null) category.Parent_category_ID = dto.Parent_category_ID;

            _repository.Update(category);
            await _repository.SaveChangesAsync();
            return _mapper.Map<CategoryDTO>(category);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            var category = await _repository.GetByIdAsync(id, ct);
            if (category is null) return false;

            _repository.Remove(category);
            await _repository.SaveChangesAsync();
            return true;
        }
    }
}