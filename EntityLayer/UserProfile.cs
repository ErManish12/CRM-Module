using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class UserProfile
    {
        public string UserId { get; set; }
        //public string Pwd { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FullName { get { return LastName + ", " + FirstName + " " + MiddleName; } }
        public string EmailId { get; set; }
        //public string Mode { get; set; }
        public string UserType { get; set; }
        public int AgentId { get; set; }
        public bool Active { get; set; }
        public string UserRole { get; set; }
    }
}
