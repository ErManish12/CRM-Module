using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class SearchParamsForPlan : PlanMaster
    {
        public string ColumnNames { get; set; }
        public string PlanIDs { get; set; }
    }
}
