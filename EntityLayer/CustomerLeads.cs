using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace CRM.Models
{
    public class CustomerLeads
    {
        public int? CustLead_ID { get; set; }
        [DisplayName("Brand ID")]
        public int? BrandID { get; set; }
        public int? CustDetail_ID { get; set; }
        [DisplayName("Customer Name")]
        [XmlElement(IsNullable = true)]
        public string CustomerName { get; set; }
        [DisplayName("Customer Address Zipcode")]
        [XmlElement(IsNullable = true)]
        public string CustomerAddressZip { get; set; }
        [DisplayName("Contact ID")]
        public int? ContactID { get; set; }
        [DisplayName("Campaign")]
        public long? Source_TFN { get; set; }
        public float? Source_TFN_Number { get; set; }
        public string Source_Campaign { get; set; }
        [DisplayName("Agent ID")]
        public int? AgentMaster_ID { get; set; }
        [XmlElement(IsNullable = true)]
        public string AgentName { get; set; }
        [DisplayName("Pre-Issue Type")]
        public int? PreIssueType { get; set; }
        [DisplayName("Issue Type")]
        public int? IssueType { get; set; }
        [DisplayName("Issue ID")]
        public int? IssueID { get; set; }
        [DisplayName("Pre Issue Sub ID")]
        public int? PreIssueSubID { get; set; }
        [DisplayName("Sub Issue ID")]
        public int? SubIssueID { get; set; }
        [DisplayName("Prev Case Status ID")]
        public int? PrevCaseStatusID { get; set; }
        //[DisplayName("Case Status")]
        public int? CaseStatusID { get; set; }
        [DisplayName("Case Status")]
        public string CaseStatusCode { get; set; }
        public string CaseStatusText { get; set; }
        [DisplayName("Created On")]
        public DateTime? CreatedDate { get; set; }
        [XmlElement(IsNullable = true)]
        public string CreatedDateString 
        { 
            get 
            { 
                if (CreatedDate.HasValue) 
                { 
                    return CreatedDate.Value.ToString("yyyy-MM-dd HH:mm:ss"); 
                }
                else
                { 
                    return null; 
                }
            }
            set { }
        }
        [DisplayName("Last Updated On")]
        [XmlElement(IsNullable = true)]
        public string LastUpdate { get; set; }
        public string LastUpdateDateString 
        {
            get 
            {
                return !string.IsNullOrWhiteSpace(LastUpdate) ? Convert.ToDateTime(LastUpdate).ToString("yyyy-MM-dd HH:mm:ss") : null;
            }
            set { } 
        }
        [DisplayName("Previous Tier")]
        public int? PrevTier { get; set; }
        [DisplayName("Notes")]
        [XmlElement(IsNullable = true)]
        public string Notes { get; set; }
        [DisplayName("Tier")]
        public int? Tier { get; set; }
        [DisplayName("Assigned Agent ID")]
        public int? AssignedAgent_ID { get; set; }
        [DisplayName("Priority ID")]
        public int? PriorityID { get; set; }
        [DisplayName("Classification")]
        public int? Classification { get; set; }
        [DisplayName("Urgency")]
        public int? Urgency { get; set; }
        [DisplayName("Impact ID")]
        public int? ImpactID { get; set; }
        [DisplayName("Case Type")]
        public int? CaseType { get; set; }
        [DisplayName("Rule Ticker")]
        [XmlElement(IsNullable = true)]
        public string RuleTicker { get; set; }
        [DisplayName("Session ID")]
        [XmlElement(IsNullable = true)]
        public string Session_ID { get; set; }
        [DisplayName("Enrolled Medicare A/B")]
        [XmlElement(IsNullable = true)]
        public string EnrolledMedicareAB { get; set; }
        [DisplayName("Medicare CVG6mt")]
        [XmlElement(IsNullable = true)]
        public string MedicareCVG6mt { get; set; }
        [DisplayName("Medicare CVG6mt Date")]
        public DateTime? MedicareCVG6MT_Date { get; set; }
    }
}
