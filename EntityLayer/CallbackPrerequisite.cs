using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class CallbackPrerequisite
    {
        [DisplayName("Customer")]
        public int CustDetail_ID { get; set; }
        //public string CustomerFirstName { get; set; }
        //public string CustomerMiddleName { get; set; }
        //public string CustomerLastName { get; set; }
        [DisplayName("Customer Name")]
        public string CustomerName { get; set; } //{ get { return CustomerLastName + ", " + CustomerFirstName + " " + CustomerMiddleName; } set { } }
        [DisplayName("Customer Phone")]
        public string CustomerPhone { get; set; }
        [DisplayName("Customer Address Zip")]
        public string CustomerAddressZip { get; set; }
        public bool IsNewLead { get; set; }
        public int? CustLead_ID { get; set; }
        [DisplayName("Campaign")]
        public long Campaign_ID { get; set; }
        public int? CallInteraction_ID { get; set; }
        [DisplayName("Plan")]
        public int PlanID { get; set; }
    }
}
