using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class CustomerLeadAndInteractionSummary
    {
        public int CustDetail_ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Zip { get; set; }
        public List<LeadSummary> Leads { get; set; }

        public class LeadSummary
        {
            public int CustLead_ID { get; set; }
            public DateTime CaseCreatedDate { get; set; }
            public DateTime? CaseLastUpdatedOn { get; set; }
            public string CaseStatusCode { get; set; }
            public int InteractionCount { get; set; }
            public bool Selected { get; set; }
        }
    }
}
