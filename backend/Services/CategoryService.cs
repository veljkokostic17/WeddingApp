using backend.Data;
using backend.Dtos.Category;
using backend.Interfaces;
using Microsoft.EntityFrameworkCore;
using backend.Mappers;

namespace backend.Services
{
    public class CategoryService : ICategoryService
    {

        private readonly ApplicationDbContext _context;
        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<CategoryDto>> GetAllAsync()
        {
            var categories = await _context.Categories.ToListAsync();
            var categoryDtos = categories.Select(c => c.ToCategoryDto());

            return categoryDtos.ToList();
        }
        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(u => u.Id == id);

            if (category == null)
            {
                return null;
            }

            return category.ToCategoryDto();
        }
        public async Task<CategoryDto> CreateAsync(CreateCategoryDto categoryDto)
        {
            var categoryModel = categoryDto.ToCategoryFromCreateDto();

            _context.Categories.Add(categoryModel);
            await _context.SaveChangesAsync();

            return categoryModel.ToCategoryDto();
        }
        public async Task<CategoryDto?> UpdateAsync(int id, UpdateCategoryDto categoryDto)
        {
            var categoryModel = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);

            if (categoryModel == null)
            {
                return null;
            }

            categoryModel.Name = categoryDto.Name;

            await _context.SaveChangesAsync();
            return categoryModel.ToCategoryDto();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var categoryModel = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);

            if (categoryModel == null)
            {
                return false;
            }

            _context.Categories.Remove(categoryModel);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Categories.AnyAsync(c => c.Id == id);
        }



    }
}