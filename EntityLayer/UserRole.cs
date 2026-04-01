using CRM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class UserRole
    {
        public int UserID { get; set; }
        public UserProfile User { get; set; }

        public int RoleID { get; set; }
        public Role Role { get; set; }
    }

}
