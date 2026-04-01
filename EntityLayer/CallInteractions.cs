using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class CallInteractions
    {
        public int? CallInteraction_ID { get; set; }
        public int? CustLead_ID { get; set; }
        public int? ContactID { get; set; }
        public int? AgentMaster_ID { get; set; }
        [DisplayName("Agent Name")]
        public string AgentName { get; set; }
        [DisplayName("Interaction Date")]
        public DateTime InteractionDate { get; set; }
        public string InteractionDateString 
        { get { return InteractionDate.ToString("yyyy-MM-dd HH:mm:sss"); } set { } }
        public TimeSpan InteractionDuration { get; set; }
        public string InteractionDurationString { get { return InteractionDuration.ToString(@"hh\:mm\:ss"); } set { } }
        public string PrevIssueType { get; set; }
        public string IssueType { get; set; }
        public string PrevSubIssueID { get; set; }
        public string SubIssueID { get; set; }
        [DisplayName("Disposition")]
        public string IssueCode { get; set; }
        //Disposition ID actually
        public int IssueID { get; set; }
        public int PlanId { get; set; }
        [DisplayName("Plan Name")]
        public string PlanName { get; set; }
        public string Product { get; set; }
        [DisplayName("Contract Number")]
        public string ContractNumber { get; set; }
        [DisplayName("PBP Number")]
        public string PBP_Number { get; set; }
        public string PrevCaseStatusID { get; set; }
        public int? CaseStatusID { get; set; }
        [DisplayName("Case Status")]
        public string CaseStatusText { get; set; }
        public string CaseStatusCode { get; set; }
        public string PrevTierID { get; set; }
        public string TierID { get; set; }
        public int? TeleInteractionID { get; set; }
        public string Notify { get; set; }
        public string Priority { get; set; }
        public int? PriorityID { get; set; }
        public string PriorityCode { get; set; }
        public string ImpactID { get; set; }
        public string UrgencyID { get; set; }
        public string ContactTypeID { get; set; }
        [DisplayName("Campaign")]
        public int? Campaign_ID { get; set; }
        public int CustDetail_ID { get; set; }
        [DisplayName("First Name")]
        public string FirstName { get; set; }
        [DisplayName("Last Name")]
        public string LastName { get; set; }
        [DisplayName("Customer Name")]
        public string CustomerFullName 
        {
            get
            {
                return LastName + ", " + FirstName;
            }
            set
            {

            }
        }
        [DisplayName("Customer Address Zip")]
        public string CustomerAddressZip { get; set; }
        public long? Phone { get; set; }
        public string Notes { get; set; }
    }
}
