using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Models
{
    public class OrderMenu
    {
        public int OrderID { get; set; }
        public virtual Order Order { get; set; }

        public int MenuID { get; set; }
        public virtual Menu Menu { get; set; }

        public int QuantityMenuOnOrder { get; set; }
    }
}
