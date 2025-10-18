using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Restaurant.Context;
using Restaurant.Models;

namespace Restaurant.DAL
{
    public class AccountDAL
    {
        private readonly RestaurantDBContext context;

        public AccountDAL()
        {
            context = new RestaurantDBContext();
        }

        public async Task<List<Account>> GetAllAccountsAsync()
        {
            return await context.Accounts.ToListAsync();
        }

        public async Task<Account> GetAccountByIdAsync(int id)
        {
            return await context.Accounts.FirstOrDefaultAsync(a => a.AccountID == id);
        }

        public async Task<Account> GetAccountByEmailAsync(string email)
        {
            return await context.Accounts.Include(a=>a.Role).FirstOrDefaultAsync(a => a.Email == email);
        }


        public async Task<bool> AccountExistsByEmailAsync(string email)
        {
            return await context.Accounts.AnyAsync(a => a.Email == email);
        }

   

        public async Task AddAccountAsync(Account account)
        {
            await context.Accounts.AddAsync(account);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAccountAsync(Account account)
        {
            context.Accounts.Update(account);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAccountAsync(Account account)
        {
            context.Accounts.Remove(account);
            await context.SaveChangesAsync();
        }
    }
}
