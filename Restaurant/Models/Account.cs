using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Models
{
    public class Account
    {
        [Key]
        public int AccountID { get; set; }
        [MaxLength(20), Required]
        public string LastName { get; set; }
        [MaxLength(20),Required]
        public string FirstName { get; set; }
        [Required]
        public string Email { get; set; }
        public string? PhoneNumber { get; set; }
        [MaxLength(100),Required]
        public string Address { get; set; }
        [MinLength(8),Required]
        public string Password { get; set; }

        public int RoleID { get; set; }

        //[ForeignKey(nameof(RoleId))]
        public Role Role { get; set; }

       public virtual List<Order> Orders { get; set; } = new();
    }
}
