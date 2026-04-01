using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    //public class CampaignFilterCriteria
    //{
    //    public CampaignCustomer CampaignCustomer { get; set; }
    //    public string Sample_Selection { get; set; }
    //}

    public class CampaignCustomer
    {
        public string Campaign_Type { get; set; }
        public long? Campaign_ID { get; set; }
        public string Customer_ID { get; set; }
        [DisplayName("Campaign Customer Table")]
        public string Campaign_Table { get; set; }        
        public string Customer_Name { get; set; }
        public string Customer_Address1 { get; set; }
        public string Customer_City { get; set; }
        [DisplayName("State")]
        public string Customer_State { get; set; }
        public int? Customer_Zipcode { get; set; }
        public long? Customer_Phone { get; set; }
        public string Customer_Email { get; set; }
        public string Customer_Type { get; set; }
        public string OptIn { get; set; }
        public string Product { get; set; }
        public long Decile { get; set; }
        public string Tenure { get; set; }
        public string TargetVolume { get; set; }
        public string Error { get; set; }
        public string CustomerTypeText { get; set; }

    }
}
