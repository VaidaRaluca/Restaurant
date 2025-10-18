using Microsoft.EntityFrameworkCore;
using Restaurant.Context;
using Restaurant.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Restaurant.DAL
{
    public class RoleDAL
    {
        private readonly RestaurantDBContext context;

        public RoleDAL()
        {
            context = new RestaurantDBContext();
        }

        public async Task<List<Role>> GetAllRolesAsync()
        {
            return await context.Roles
                .Include(r => r.Accounts)
                .ToListAsync();
        }

        public async Task<Role> GetRoleByIdAsync(int roleId)
        {
            return await context.Roles
                .Include(r => r.Accounts)
                .FirstOrDefaultAsync(r => r.RoleId == roleId);
        }

        public async Task AddRoleAsync(Role role)
        {
            await context.Roles.AddAsync(role);
            await context.SaveChangesAsync();
        }

        public async Task UpdateRoleAsync(Role role)
        {
            context.Roles.Update(role);
            await context.SaveChangesAsync();
        }

        public async Task DeleteRoleAsync(Role role)
        {
            context.Roles.Remove(role);
            await context.SaveChangesAsync();
        }
    }
}
