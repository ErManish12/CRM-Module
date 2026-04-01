using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class CampaignEmail
    {
        public long Campaign_ID { get; set; }
        public string MailBody { get; set; }
        public string Brand { get; set; }
    }
}
