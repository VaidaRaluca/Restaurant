using Restaurant.Models;
using Restaurant.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Helpers
{
    public class FoodItemWithQuantity : BaseVM
    {
        public FoodItem FoodItem { get; set; }
        private int quantity;
        public int Quantity
        {
            get => quantity;
            set
            {
                quantity = value;
                OnPropertyChanged(nameof(Quantity));
                OnPropertyChanged(nameof(TotalPrice));
            }
        }
        public double TotalPrice => (FoodItem.FoodItemPrice ?? 0) * Quantity;

    }
}
