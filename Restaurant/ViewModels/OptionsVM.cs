using Restaurant.BLL;
using Restaurant.Commands;
using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using Restaurant.Views;
namespace Restaurant.ViewModels
{
    public class OptionsVM : BaseVM
    {
        public ICommand SwitchToSignInCommand { get; }
        public ICommand SwitchToSignUpCommand { get; }
        public ICommand SwitchToMenuVisualizerCommand { get; }

        public OptionsVM()
        {
            SwitchToSignInCommand = new RelayCommand(SwitchToSignIn);
            SwitchToSignUpCommand = new RelayCommand(SwitchToSignUp);
            SwitchToMenuVisualizerCommand = new RelayCommand(SwitchToMenu);
        }

        public event Action NavigateToSignInRequested = delegate { };
        private void SwitchToSignIn()
        {
            NavigateToSignInRequested?.Invoke();
        }

        public event Action NavigateToSignUpRequested = delegate { };
        private void SwitchToSignUp()
        {
            NavigateToSignUpRequested?.Invoke();
        }

        public event Action NavigateToMenuVisualizerRequested = delegate { };
        private void SwitchToMenu()
        {
            NavigateToMenuVisualizerRequested?.Invoke();
        }
    }


}
