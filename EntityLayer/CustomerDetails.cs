using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;

namespace CRM.Models
{
    public class CustomerDetails
    {
        //[XmlElement(IsNullable = true)]
        [DisplayName("Cust Detail ID")]
        public int? CustDetail_ID { get; set; }
        [DisplayName("Brand ID")]
        public int? BrandID { get; set; }
        [DisplayName("Record-Type ID")]
        public int? RecordType_ID { get; set; }
        [DisplayName("Master-Customer ID")]
        public int? MasterCustomer_ID { get; set; }
        [DisplayName("Session ID")]
        public int? Session_ID { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("First Name")]
        public string FirstName { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("Last Name")]
        public string LastName { get; set; }
        [DisplayName("Phone number")]
        public string Phone { get; set; }
        [XmlElement(IsNullable = true)]
        public string Email { get; set; }
        public int? Shared { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("Address 1")]
        public string Address1 { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("Address 2")]
        public string Address2 { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("Phone 2")]
        public string Phone2 { get; set; }
        [XmlElement(IsNullable = true)]
        public string City { get; set; }
        [XmlElement(IsNullable = true)]
        public string State { get; set; }
        [XmlElement(IsNullable = true)]
        public string Zip { get; set; }
        [XmlElement(IsNullable = true)]
        public string Gender { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? DOB { get; set; }
        [DisplayName("DOB (yyyy-MM-dd)")]
        public string DOB_string { get { return Convert.ToDateTime(DOB).ToString("yyyy-MM-dd"); } set { } }
        [XmlElement(IsNullable = true)]
        public string Salutation { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("Middle Name")]
        public string MiddleName { get; set; }
        [XmlElement(IsNullable = true)]
        public string Suffix { get; set; }
        [XmlElement(IsNullable = true)]
        public string Country { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("RAPPORT Family")]
        public string RAPPORT_Family { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("RAPPORT Travel")]
        public string RAPPORT_Travel { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("RAPPORT Hobbies")]
        public string RAPPORT_Hobbies { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("RAPPORT Military")]
        public string RAPPORT_Military { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("RAPPORT Pets")]
        public string RAPPORT_Pets { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("RAPPORT Weather")]
        public string RAPPORT_Weather { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("RAPPORT Political")]
        public string RAPPORT_Political { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("RAPPORT Important Date")]
        public string RAPPORT_Important_Date { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("RAPPORT Health Info")]
        public string RAPPORT_Health_Info { get; set; }
        [XmlElement(IsNullable = true)]
        public string Smoker { get; set; }
        [XmlElement(IsNullable = true)]
        public string Fips { get; set; }
        [DisplayFormat(DataFormatString = " {0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [DisplayName("Part-A Effective Date")]
        public DateTime? PartA_EffectiveDate { get; set; }
        public string PartA_EffectiveDate_String { get { return Convert.ToDateTime(PartA_EffectiveDate).ToString("yyyy-MM-dd"); } set { } }
        [DisplayFormat(DataFormatString = " {0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [DisplayName("Part-B Effective Date")]
        public DateTime? PartB_EffectiveDate { get; set; }
        public string PartB_EffectiveDate_String { get { return Convert.ToDateTime(PartB_EffectiveDate).ToString("yyyy-MM-dd"); } set { } }
        [DisplayName("Contact Preference")]
        [XmlElement(IsNullable = true)]
        public string ContactPreference { get; set; }
        public int? ContactPreference_Text { get; set; }
        public int? ContactPreference_Phone { get; set; }
        public int? ContactPreference_Email { get; set; }
        public int? ContactPreference_No_OptIN { get; set; }
        [DisplayName("Medicare Number")]
        [XmlElement(IsNullable = true)]
        public string Medicare_Number { get; set; }
        [DisplayName("Campaign ID")]
        public int? Campaign_ID { get; set; }
        [DisplayName("Opt out")]
        public string Optout { get; set; }
        [DisplayName("Referral ID")]
        public int? ReferralID { get; set; }
        public int? Text_OptIN { get; set; }
        public int? Email_OptIN { get; set; }
        public int? Phone_OptIN { get; set; }
        [DisplayName("Agent")]
        public string LastAgent { get; set; }
        public string LastAgent_ID { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("Medicaid Number")]
        public string Medicaid_Number { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("Representative Name")]
        public string RepName { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("Representative Phone number")]
        public string Rep_Phone { get; set; }
        [XmlElement(IsNullable = true)]
        [DisplayName("Relation with Representative")]
        public string Rep_Relationship { get; set; }
    }
}