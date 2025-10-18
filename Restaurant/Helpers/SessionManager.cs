using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Helpers
{
    public static class SessionManager
    {
        public static Account? CurrentUser { get; set; }
    }
}
