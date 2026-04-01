using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class UserSession
    {
        public string SessionKey { get; set; }
        public string SessionMode { get; set; }

        public string CustomerMode { get; set; }
        public string LeadMode { get; set; }

        public LoginSessionDetails LoginDetails { get; set; }

        public class LoginSessionDetails
        {
            public UserProfile User { get; set; }
            public DateTime Start { get; set; }
            public DateTime? End { get; set; }
        }

        public DashboardStats UserDashboardStats { get; set; }

        public bool SearchCustomer { get; set; }
        public bool NewCustomer { get; set; }
        public bool ExistingCustomer { get; set; }
        public bool SearchLead { get; set; }
        public bool NewLead { get; set; }
        public bool ExistingLead { get; set; }
        public bool NewInteraction { get; set; }
        public bool ExistingInteraction { get; set; }
        public bool NewCallback { get; set; }
        public bool ExistingCallback { get; set; }
        public bool NewQuotation { get; set; }
        public bool ExistingQuotation { get; set; }
        public bool ConfirmEnrollment { get; set; }
        public bool NewCampaign { get; set; }
        public bool Provider { get; set; }
    }
}
