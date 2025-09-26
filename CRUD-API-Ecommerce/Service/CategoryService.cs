using CRUD_API_Ecommerce.Data;
using CRUD_API_Ecommerce.DTO;
using CRUD_API_Ecommerce.Model;
using CRUD_API_Ecommerce.Service.Interface;
using Microsoft.EntityFrameworkCore;

namespace CRUD_API_Ecommerce.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Category> Delete(Guid id)
        {
            var category = await _context.Categories
                .Include(i=>i.Products)
                .FirstOrDefaultAsync(i=>i.CategoryId==id && !i.IsDeleted);
            if (category == null) return null;
            
            category.IsDeleted = true;

            foreach (var item in category.Products)
            {
                item.IsDeleted = true;
            }

            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<IEnumerable<CategoryGetDTO>> Get(int page,int pageSize)
        {
            var totalCount = _context.Categories.Count();
            var totalPages = (int)(Math.Ceiling((decimal)totalCount / page));
            
            var cat = await _context.Categories
                    .Where(i=>!i.IsDeleted)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
            if (cat == null) return null;
            return cat.Select(i => new CategoryGetDTO
            {
                CategoryId = i.CategoryId,
                Name = i.Name,
                Description = i.Description
            });
        }

        public async Task<Category> GetById(Guid id)
        {
            var categoriesToGet = await _context.Categories
                .Include(p => p.Products)
                .FirstOrDefaultAsync(x => x.CategoryId == id && !x.IsDeleted);

            if (categoriesToGet == null) return null;

             return categoriesToGet;
        }

        public async Task<CategoryDTO> Post(CategoryDTO newCategory)
        {
            var category = new Category
            {
                Name = newCategory.Name,
                Description = newCategory.Description
            };
            //category.CategoryId
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return newCategory;
        }

        public async Task<CategoryDTO> Put(Guid id, CategoryDTO newCategory)
        {
            var category = await _context.Categories
                .Where(i=>!i.IsDeleted)
                .FirstOrDefaultAsync(i=>i.CategoryId==id && !i.IsDeleted);
            if (category == null) return null;

            category.Name = newCategory.Name;
            category.Description = newCategory.Description;

            await _context.SaveChangesAsync();
            return new CategoryDTO { Name=category.Name,Description=category.Description};
        }
    }
}
