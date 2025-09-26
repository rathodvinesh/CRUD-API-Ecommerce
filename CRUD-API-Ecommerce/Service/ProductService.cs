using CRUD_API_Ecommerce.Data;
using CRUD_API_Ecommerce.DTO;
using CRUD_API_Ecommerce.Model;
using CRUD_API_Ecommerce.Service.Interface;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CRUD_API_Ecommerce.Service
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Product> Delete(Guid id)
        {
            var product =await _context.Products
                .FirstOrDefaultAsync(i=>i.ProductId==id  && !i.IsDeleted);
            if (product == null) return null;
            
            product.IsDeleted = true;

            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<IEnumerable<Product>> Get(int page,int pageSize)
        {
            var totalCount = _context.Products.Count();
            var totalPages = (int)(Math.Ceiling((decimal)totalCount / page));
            
            var product = await _context.Products
                .Where(i => !i.IsDeleted)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            if (product == null) return null;

            var prodDTO = product.Select(p => new ProductGetDTO
            {
                CategoryId = p.CategoryId,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity
            });

            return product;
        }

        public async Task<Product> GetById(Guid id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(i => i.ProductId == id && i.IsDeleted==false);

            if (product == null) return null;
            return product;
        }

        public async Task<ProductDTO> Post(ProductDTO newProduct)
        {
            //var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier); ;
            //if (userId == null) return null;

            //Guid userGuid = Guid.Parse(userId.Value);
            //Console.WriteLine(userGuid);

            var products = new Product
            {
                CategoryId = newProduct.CategoryId,
                Name = newProduct.Name,
                Description = newProduct.Description,
                Price = newProduct.Price,
                StockQuantity = newProduct.StockQuantity,
                CreatedByUser = newProduct.CreatedByUser
            };
            if (products == null) return null;
            _context.Products.Add(products);
            await _context.SaveChangesAsync();
            return new ProductDTO {CategoryId=products.CategoryId, Name=products.Name,Description=products.Description,Price=products.Price,StockQuantity=products.StockQuantity,CreatedByUser=products.CreatedByUser};
        }

        public async Task<ProductDTO> Update(Guid id, ProductDTO updateProduct)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null) return null;

            product.Name = updateProduct.Name;
            product.Description = updateProduct.Description;
            product.Price = updateProduct.Price;
            product.StockQuantity = updateProduct.StockQuantity;

            await _context.SaveChangesAsync();
            return new ProductDTO { CategoryId=product.CategoryId,Name=product.Name,Description=product.Description,Price=product.Price,StockQuantity=product.StockQuantity};
        }
    }
}
