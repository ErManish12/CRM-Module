using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;


namespace CRM.Models
{
    public class CampaignBasicDetails
    {
        [DisplayName("Campaign ID")]
        public long Campaign_ID { get; set; }

        [DisplayName("Campaign Name")]
        public string Campaign_Name { get; set; }

        [DisplayName("Campaign Type")]
        public string Campaign_Type { get; set; }
        public string Campaign_Type_Code { get; set; }

        [DisplayName("Brand")]
        public string Campaign_Brand { get; set; }

        [DisplayName("Wave")]
        public string Wave { get; set; }
        [DisplayName("Recurrence Type")]
        public string Campaign_Recurrence_Type { get; set; }

        public string Campaign_Recurrence_Pattern { get; set; }

        [DisplayName("Start Date (yyyy-MM-dd)")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Start_Date { get; set; }
        public string Start_Date_string { get { return Convert.ToDateTime(Start_Date).ToString("yyyy-MM-dd"); } set { } }
        //[XmlElement(IsNullable = true)]

        [DisplayName("Project Owner")]
        public string Project_Owner { get; set; }

        [DisplayName("Stakeholder")]
        public string Stakeholder { get; set; }

        [DisplayName("Sample Selection")]
        public string Sample_Selection { get; set; }
        public string Agent_ID { get; set; }

        [DisplayName("Expiry Date (yyyy-MM-dd)")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? ExpiryDate { get; set; }
        public string Expiry_Date_string { get { return Convert.ToDateTime(ExpiryDate).ToString("yyyy-MM-dd"); } set { } }

    }
}