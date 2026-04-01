using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class PlanMaster
    {
        public int PlanID { get; set; }
        public string PlanName { get; set; }
        public string Product { get; set; }
        public string ContractNumber { get; set; }
        public string PBPNumber { get; set; }
        public string PlanType { get; set; }
        public string PolicyType { get; set; }
        public string Carrier { get; set; }
        public decimal Rate { get; set; }
        public decimal Coverage { get; set; }
        public bool Active { get; set; }
    }
}
