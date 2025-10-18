using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Restaurant.Models.Order;

namespace Restaurant.Models
{
    public enum RoleType
    {
        None = 0,
        Client,
        Admin
    }

    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        public RoleType RoleType { get; set; } = RoleType.None;

        public virtual List<Account> Accounts { get; set; } = new();
    }
}

