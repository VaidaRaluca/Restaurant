using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Helpers
{
    public class SearchResultItem
    {
        public enum ResultTypeEnum { FoodCategory, FoodItem, Menu }
        public ResultTypeEnum ResultType { get; set; }
        public string DisplayName { get; set; }
        public FoodCategory FoodCategory { get; set; }
        public FoodItem FoodItem { get; set; }
        public Menu Menu { get; set; }
    }
}
