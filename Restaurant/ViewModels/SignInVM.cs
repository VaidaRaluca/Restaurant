using Microsoft.Identity.Client;
using Restaurant.BLL;
using Restaurant.Commands;
using Restaurant.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Restaurant.ViewModels
{
    public class SignInVM : BaseVM
    {
        private string email ="Email";
        private string password ="Password";
        private readonly AccountBLL accountBLL;

        public ICommand NavigateBackCommand { get; }

        public event Action NavigateToOptionsRequested = delegate { };

        public event Action NavigateToMenuVisualizerRequested = delegate { };
        public event Action NavigateToAdminSettingsRequested = delegate { };

        public string Email
        {
            get => email;
            set
            {
                email = value;
                OnPropertyChanged();
            }
        }

        public string Password
        {
            get => password;
            set
            {
                password = value;
                OnPropertyChanged();
            } 
        }

        public ICommand SignInCommand { get; }


        public SignInVM()
        {
            accountBLL = new AccountBLL
            {
                OnError = msg => MessageBox.Show(msg) 
            };

            SignInCommand = new RelayCommand(async() => await SignInAsync());
            NavigateBackCommand = new RelayCommand(() => NavigateToOptionsRequested?.Invoke());
        }

        private async Task SignInAsync()
        {

            var user = await accountBLL.AuthenticateAsync(Email, Password);

            if (user != null)
            {
                SessionManager.CurrentUser = user;
                if (user.Role.RoleType == Models.RoleType.Admin) // or user.Role == "Admin" or similar
                {
                    NavigateToAdminSettingsRequested?.Invoke();
                }
                else
                {
                    NavigateToMenuVisualizerRequested?.Invoke();
                }
            }
        }

    }
}
