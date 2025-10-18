using Restaurant.Commands;
using Restaurant.Models;
using Restaurant.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Restaurant.Helpers
{
    public class OrderDisplay : BaseVM
    {
        public string UniqueCode { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Items { get; set; }
        public double TotalPrice { get; set; }
        public Order.OrderStatus CurrentStatus { get; set; }
        public DateTime ExpectedDeliveryTime { get; set; }
        public bool CanCancel => CurrentStatus == Order.OrderStatus.Registered ||
                         CurrentStatus == Order.OrderStatus.Preparing ||
                         CurrentStatus == Order.OrderStatus.Delivering;
        public event Action<OrderDisplay>? CancelOrderRequested;
        public ICommand CancelOrderCommand { get; set; }
        public OrderDisplay()
        {
            CancelOrderCommand = new RelayCommand(() =>
            {
                CancelOrderRequested?.Invoke(this);
            }, () => CanCancel);
        }
        public void UpdateStatus(Order.OrderStatus newStatus)
        {
            CurrentStatus = newStatus;
            OnPropertyChanged(nameof(CurrentStatus));
            OnPropertyChanged(nameof(CanCancel));
            (CancelOrderCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }


        // for admin
        public string ClientFirstName { get; set; }
        public string ClientLastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }

    }

}
