using CRUD_API_Ecommerce.Data;
using CRUD_API_Ecommerce.DTO;
using CRUD_API_Ecommerce.Model;
using CRUD_API_Ecommerce.Service.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUD_API_Ecommerce.Service
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Delete(Guid id)
        {
            var user = await _context.Users
                .Include(i=>i.Orders)
                .ThenInclude(i=>i.OrderItems)
                .FirstOrDefaultAsync(i=>i.UserId==id && !i.IsDeleted);
            if (user == null) return false;
            //_context.Remove(user);
            user.IsDeleted = true;
            foreach(var i in user.Orders)
            {
                i.IsDeleted = true;
                foreach (var j in i.OrderItems)
                {
                    j.IsDeleted = true;
                }
            }
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<User>> Get(int page,int pageSize)
        {
            var totalCount =  _context.Users.Count();
            var totalPages  = (int)(Math.Ceiling((decimal)totalCount/page));
            var users = await _context.Users
                    .Where(i=>!i.IsDeleted)
                    .Skip((page-1)*pageSize)
                    .Take(pageSize)
                    .ToListAsync();

            if (users == null) return null;
            return users;
        }

        public async Task<User> GetById(Guid id)
        {
            var user = await _context.Users
                .Include(i => i.Orders)
                .ThenInclude(i => i.OrderItems)
                .FirstOrDefaultAsync(i => i.UserId == id && i.IsDeleted == false);
            if (user == null) return null;
            return user;
        }

        public async Task<UserUpdateDTO> Update(Guid id, UserUpdateDTO userDto)
        {
            var user = await _context.Users
                .Include(i => i.Orders)
                .ThenInclude(i => i.OrderItems)
                .FirstOrDefaultAsync(i => i.UserId == id && i.IsDeleted == false);
           
            if (user == null) return null;

            user.Name = userDto.Name;
            user.Email = userDto.Email;
            user.Role = userDto.Role;
            user.CreatedAt = DateTime.UtcNow;
            //user.PasswordHash = userDto.PasswordHash;

            await _context.SaveChangesAsync();

            return new UserUpdateDTO { Name = user.Name,Email=user.Email,Role=user.Role };
        }
    }
}
