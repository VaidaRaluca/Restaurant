using Restaurant.BLL;
using Restaurant.Commands;
using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Restaurant.ViewModels
{
    public class SignUpVM : BaseVM
    {
        private string firstName = "FirstName";
        private string lastName = "LastName";
        private string email = "Email";
        private string phoneNumber = "PhoneNumber";
        private string address = "Address";
        private string password = "Password";
        private bool isEmailTaken;

        private readonly AccountBLL accountBLL;
        public ICommand SignUpCommand { get; }

        public ICommand NavigateBackCommand { get; }

        public event Action NavigateToOptionsRequested = delegate { };

        public string FirstName
        {
            get => firstName;
            set { firstName = value; OnPropertyChanged(); }
        }

        public string LastName
        {
            get => lastName;
            set { lastName = value; OnPropertyChanged(); }
        }
        public string Email
        {
            get => email;
            set
            {
                email = value;
                OnPropertyChanged();
                _ = CheckEmailAvailability();
            }
        }

        public string PhoneNumber
        {
            get => phoneNumber;
            set { phoneNumber = value; OnPropertyChanged(); }
        }

        public string Address
        {
            get => address;
            set { address = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get => password;
            set { password = value; OnPropertyChanged(); }
        }

        public bool IsEmailTaken
        {
            get => isEmailTaken;
            set { isEmailTaken = value; OnPropertyChanged(); }
        }


        public SignUpVM()
        {
            accountBLL = new AccountBLL
            {
                OnError = msg => MessageBox.Show(msg)
            };
            SignUpCommand = new RelayCommand(async () => await SignUpAsync());
            NavigateBackCommand = new RelayCommand(() => NavigateToOptionsRequested?.Invoke());
        }

        public RoleType SelectedRole => IsAdmin ? RoleType.Admin : RoleType.Client;
        private bool isClient = true;
        public bool IsClient
        {
            get => isClient;
            set
            {
                if (isClient != value)
                {
                    isClient = value;
                    if (value) IsAdmin = false;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(SelectedRole));
                }
            }
        }

        private bool isAdmin;
        public bool IsAdmin
        {
            get => isAdmin;
            set
            {
                if (isAdmin != value)
                {
                    isAdmin = value;
                    if (value) IsClient = false;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(SelectedRole));
                }
            }
        }

        private async Task CheckEmailAvailability()
        {
            IsEmailTaken = await accountBLL.AccountExistsByEmailAsync(Email);
        }

        private async Task SignUpAsync()
        {
            var newAccount = new Account
            {
                FirstName = FirstName,
                LastName = LastName,
                Email = Email,
                PhoneNumber = PhoneNumber,
                Address = Address,
                Password = Password,
                Role = new Role { RoleType = this.SelectedRole }
            };

            bool success = await accountBLL.AddAccount(newAccount);

            if (success)
            {
                MessageBox.Show("Successfully signed up!");
                // Navigate to sign-in or show success message here
            }
        }
    }
}
