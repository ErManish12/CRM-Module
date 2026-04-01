using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class Sales
    {
        [DisplayName("Customer Name")]
        public string CustomerFullName { get; set; }
        [DisplayName("Customer Address Zip")]
        public string CustomerAddressZip { get; set; }
        public int Sales_ID { get; set; }
        public int CustDetail_ID { get; set; }
        public int CustLead_ID { get; set; }
        public int CallInteraction_ID { get; set; }
        public int CustQuote_ID { get; set; }
        [DisplayName("Medicare Number")]
        public string HICN_MBI { get; set; }
        public string Carrier { get; set; }
        public int Plan_ID { get; set; }
        public string PlanName { get; set; }
        [DisplayName("Plan Type")]
        public string PlanType { get; set; }
        [DisplayName("Contract Number")]
        public string ContractNumber { get; set; }
        [DisplayName("PBP Number")]
        public string PBPNumber { get; set; }
        [DisplayName("Confirmation Number")]
        public string ConfirmationNumber { get; set; }
        public string PolicyNumber { get; set; }
        public string SubmitStatus { get; set; }
        public string IssueStatus { get; set; }
        public string SourceOfSale { get; set; }
        public string TypeOfSale { get; set; }
    }
}
