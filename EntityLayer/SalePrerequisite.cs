using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace CRM.Models
{
    public class SalePrerequisite
    {
        [DisplayName("New Customer")]
        public bool IsNewCustomer { get; set; }
        public int IsNewCustomer_bit { get { return Convert.ToInt32(IsNewCustomer); } set { } }
        [XmlElement(IsNullable = true)]
        [DisplayName("Existing Customer")]
        public int? CustDetail_ID { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("First Name")]
        public string FirstName { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("Middle Name")]
        public string MiddleName { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("Last Name")]
        public string LastName { get; set; }
        [DisplayName("Phone number")]
        public string Phone { get; set; }
        [XmlElement(IsNullable = true)]
        public string Zip { get; set; }
        [XmlElement(IsNullable = true)]
        public string City { get; set; }
        [XmlElement(IsNullable = true)]
        public string State { get; set; }
        [XmlElement(IsNullable = true)]
        public string Country { get; set; }
        public string Email { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? DOB { get; set; }
        public string DOB_string { get { return Convert.ToDateTime(DOB).ToString("yyyy-MM-dd"); } set { } }
        [XmlElement(IsNullable = true)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [DisplayName("Medicare Part-A Effective Date")]
        public DateTime? PartA_EffectiveDate { get; set; }
        [DisplayName("Medicare Part-A Effective Date (yyyy-MM-dd)")]
        public string PartA_EffectiveDate_string { get { return Convert.ToDateTime(PartA_EffectiveDate).ToString("yyyy-MM-dd"); } set { } }
        [XmlElement(IsNullable = true)]
        [DisplayName("Medicare Number")]
        public string Medicare_Number { get; set; }
        [DisplayName("New Lead")]
        public bool IsNewLead { get; set; }
        public int IsNewLead_bit { get { return Convert.ToInt32(IsNewLead); } set { } }
        public int? CustLead_ID { get; set; }
        [DisplayName("Campaign")]
        public int Campaign_ID { get; set; }
        public int? CallInteraction_ID { get; set; }
        //[XmlElement(IsNullable = true)]
        public DateTime? Interaction_Date { get; set; }
        public string Interaction_Date_string { get { return Convert.ToDateTime(Interaction_Date).ToString("yyyy-MM-dd"); } set { } }
        [DisplayName("Plan")]
        public int PlanID { get; set; }
        public long? CustQuote_ID { get; set; }
        //[XmlElement(IsNullable = true)]
        public DateTime Quotation_Date { get; set; }
        public string Quotation_Date_String { get { return Convert.ToDateTime(Quotation_Date).ToString("yyyy-MM-dd"); } set { } }
        public string Product { get; set; }
        [DisplayName("Contract Number")]
        public string ContractNumber { get; set; }
        [DisplayName("PBP Number")]
        public string PBPNumber { get; set; }
        public string Carrier { get; set; }
        [DisplayName("Copay Base Riders")]
        public string CopayBase_Riders { get; set; }
        [DisplayName("Coverage Amount")]
        public decimal Coverage_Amount { get; set; }
        [DisplayName("Effective Date")]
        public DateTime? Effective_Date { get; set; }
        [DisplayName("Effective Date (yyyy-MM-dd)")]
        public string Effective_DateString { get { return Convert.ToDateTime(Effective_Date).ToString("yyyy-MM-dd"); } set { } }
        [DisplayName("Plan Type")]
        public string Quoted_PlanType { get; set; }
        [DisplayName("Policy Type")]
        public string Quoted_PolicyType { get; set; }
        [DisplayName("Quoted Rate")]
        public decimal Quoted_Rate { get; set; }
        public string SNP { get; set; }
        public string Agent_ID { get; set; }
    }
}
