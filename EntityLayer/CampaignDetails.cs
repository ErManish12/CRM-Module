using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class CampaignDetails
    {
        public int ID { get; set; }
        public int Campaign_ID { get; set; }
        public long Source_TFN { get; set; }
        public string Source_Campaign { get; set; }
        public string Source_MediaChannel { get; set; }
        public string Source_Affiliate { get; set; }
        public DateTime Launch_Date { get; set; }
        public DateTime End_Date { get; set; }
    }
}
