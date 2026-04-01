using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class CustomerQuotation
    {
        public string CustomerFullName { get; set; }
        public string CustomerAddressZip { get; set; }
        public long? CustQuote_ID { get; set; }
        public long? CustLead_ID { get; set; }
        public string Carrier { get; set; }
        [DisplayName("Copay Base Riders")]
        public string CopayBase_Riders { get; set; }
        [DisplayName("Coverage Amount")]
        public decimal Coverage_Amount { get; set; }
        public DateTime? Effective_Date { get; set; }
        [DisplayName("Effective Date")]
        public string Effective_DateString { get { return Convert.ToDateTime(Effective_Date).ToString("yyyy-MM-dd"); } set { } }
        public string Info_ProviderMethod { get; set; }
        public string LocationSpecified_Options { get; set; }
        public int PlanID { get; set; }
        [DisplayName("Plan Name")]
        public string Plan_Name { get; set; }
        [DisplayName("Plan Type")]
        public string Quoted_PlanType { get; set; }
        [DisplayName("Policy Type")]
        public string Quoted_PolicyType { get; set; }
        [DisplayName("Quoted Rate")]
        public decimal Quoted_Rate { get; set; }
        [DisplayName("Riders")]
        public string Riders { get; set; }
        public string SNP { get; set; }
        public int? CustDetail_ID { get; set; }
        public DateTime? Quotation_Date { get; set; }
        public string Quotation_DateString { get { return Convert.ToDateTime(Quotation_Date).ToString("yyyy-MM-dd"); } set { } }
        public string Enrolled { get; set; }
        public int? CallInteraction_ID { get; set; }
        public int? Tenant_ID { get; set; }
        public string Status { get; set; }
    }
}
