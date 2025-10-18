using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Restaurant.DAL;
using Restaurant.Models;

namespace Restaurant.BLL
{
    public class AccountBLL
    {
        private readonly AccountDAL accountDAL;

        public ObservableCollection<Account> AccountList { get; private set; } = new();
        public Action<string> OnError { get; set; } = msg => { };
        public AccountBLL()
        {
            accountDAL = new AccountDAL();
        }

        public async Task LoadAccounts()
        {
            var accounts = await accountDAL.GetAllAccountsAsync();
            AccountList = new ObservableCollection<Account>(accounts);
        }

        public async Task<bool> AddAccount(Account newAccount)
        {
            if (string.IsNullOrWhiteSpace(newAccount.Email))
            {
                OnError?.Invoke("Email is required");
                return false;
            }

            if (await accountDAL.AccountExistsByEmailAsync(newAccount.Email))
            {
                OnError?.Invoke("An account with this email already exists");
                return false;
            }

            if (newAccount.Role.RoleType != RoleType.Client && newAccount.Role.RoleType != RoleType.Admin)
            {
                OnError?.Invoke("A valid role must be selected");
                return false;
            }

            await accountDAL.AddAccountAsync(newAccount);
            AccountList.Add(newAccount);
            return true;
        }

        public async Task<Account?> AuthenticateAsync(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                OnError?.Invoke("Email and password are required.");
                return null;
            }
            var account = await accountDAL.GetAccountByEmailAsync(email);

            if (account == null)
            {
                OnError?.Invoke("No account found with this email.");
                return null;
            }
            if (account.Password != password)
            {
                OnError?.Invoke("Incorrect password.");
                return null;
            }
            return account;
        }

        public async Task<bool> AccountExistsByEmailAsync(string email)
        {
            return await accountDAL.AccountExistsByEmailAsync(email);
        }



        public async Task<Account> GetAccountById(int id)
        {
            var account = await accountDAL.GetAccountByIdAsync(id);
            if (account == null)
            {
                OnError?.Invoke("No account with this Id");
                return null;
            }
            return account;
        }

        public async Task<List<Account>> GetAllAccounts()
        {
            return await accountDAL.GetAllAccountsAsync();
        }



        public async Task UpdateAccount(Account account)
        {
            if (!AccountList.Any(a => a.AccountID == account.AccountID))
            {
                OnError?.Invoke("No account with this Id");
                return;
            }

            await accountDAL.UpdateAccountAsync(account);
        }

        public async Task DeleteAccount(Account account)
        {
            if (!AccountList.Any(a => a.AccountID == account.AccountID))
            {
                OnError?.Invoke("No account with this Id");
                return;
            }
            await accountDAL.DeleteAccountAsync(account);
            AccountList.Remove(account);
        }
    }
}
