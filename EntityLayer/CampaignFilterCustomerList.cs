using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class CampaignFilterCustomerList
    {
        public CampaignFilter Campaign_Filter { get; set; }
        public List<CampaignCustomer> Campaign_Customer { get; set; }

        // public DateTime Uploaded_On { get; set; }
    }

    public class CampaignFilter
    {
        public long CampFilter_ID { get; set; }
        public long Campaign_ID { get; set; }
        public string Sample_Selection { get; set; }
        [DisplayName("State")]
        public string Criteria_State { get; set; }
        [DisplayName("Product")]
        public string Criteria_Product { get; set; }
        [DisplayName("Decile")]
        public string Criteria_Decile { get; set; }
        [DisplayName("Tenure")]
        public string Criteria_Tenure { get; set; }
        [DisplayName("Customer Table")]
        public string Customer_TableName { get; set; }
        [DisplayName("Target Volume")]
        public string TargetVolume { get; set; }
        
    }
    //public class CampaignCustomer
    //{
    //    public long Campaign_ID { get; set; }
    //    public string Customer_ID { get; set; }
    //    public string Customer_Name { get; set; }
    //    public string Customer_Address1 { get; set; }
    //    public string Customer_City { get; set; }
    //    public string Customer_State { get; set; }
    //    public int Customer_Zipcode { get; set; }
    //    public long Customer_Phone { get; set; }
    //    public string Customer_Email { get; set; }
    //    public string Customer_Type { get; set; }
    //    public string OptIn { get; set; }
    //    public string Product { get; set; }
    //    public long Decile { get; set; }
    //    public string Tenure { get; set; }
    //}
}
