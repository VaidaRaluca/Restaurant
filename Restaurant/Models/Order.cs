using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Models
{
    public class Order
    {
        [Key]
        public int OrderID { get; set; }

        public string UniqueCode { get; set; } = Guid.NewGuid().ToString(); // uniquecode
        public virtual List<OrderFoodItem> OrderFoodItems { get; set; } = new();
        public virtual List<OrderMenu> OrderMenus { get; set; } = new();

        public enum OrderStatus
        {
            Registered = 0,
            Preparing ,
            Delivering ,
            Delivered,
            Cancelled
        }

        public int AccountID { get; set; }

        public Account Owner { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Registered;

        public DateTime CreatedAt { get; set; }

        [NotMapped]
        public OrderStatus ComputedStatus
        {
            get
            {
                var elapsed = DateTime.Now - CreatedAt;

                if (Status == OrderStatus.Cancelled)
                    return OrderStatus.Cancelled;

                if (elapsed < TimeSpan.FromMinutes(2))
                    return OrderStatus.Registered;
                else if (elapsed < TimeSpan.FromMinutes(20))
                    return OrderStatus.Preparing;
                else if (elapsed < TimeSpan.FromMinutes(40))
                    return OrderStatus.Delivering;
                else
                    return OrderStatus.Delivered;
            }
        }


        public void UpdateStatusBasedOnTime()
        {
            if (Status == OrderStatus.Cancelled || Status == OrderStatus.Delivered)
                return; 

            Status = ComputedStatus;
        }


    }
}
