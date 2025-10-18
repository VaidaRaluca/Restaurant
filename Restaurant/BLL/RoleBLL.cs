using Restaurant.DAL;
using Restaurant.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Restaurant.BLL
{
    public class RoleBLL
    {
        private readonly RoleDAL roleDal;

        public RoleBLL()
        {
            roleDal = new RoleDAL();
        }

        public Task<List<Role>> GetAllRolesAsync()
        {
            return roleDal.GetAllRolesAsync();
        }

        public Task<Role> GetRoleByIdAsync(int roleId)
        {
            return roleDal.GetRoleByIdAsync(roleId);
        }

        public Task AddRoleAsync(Role role)
        {
            return roleDal.AddRoleAsync(role);
        }

        public Task UpdateRoleAsync(Role role)
        {
            return roleDal.UpdateRoleAsync(role);
        }

        public Task DeleteRoleAsync(Role role)
        {
            return roleDal.DeleteRoleAsync(role);
        }
    }
}
