using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.ViewModels
{
    public class MenuVM : BaseVM
    {
        private readonly Menu menu;

        public MenuVM(Menu menu)
        {
            this.menu = menu;
        }

        public int MenuID => menu.MenuID;
        public string MenuName
        {
            get => menu.MenuName;
            set
            {
                if (menu.MenuName != value)
                {
                    menu.MenuName = value;
                    OnPropertyChanged();
                }
            }
        }

        public double Discount
        {
            get => menu.Discount;
            set
            {
                if (menu.Discount != value)
                {
                    menu.Discount = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(MenuPrice));
                }
            }
        }

        public double MenuPrice => menu.MenuPrice;

    }
}
