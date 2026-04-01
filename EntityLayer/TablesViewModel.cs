using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class TablesViewModel
    {
        public DataTable Table1 { get; set; }
        public DataTable Table2 { get; set; }
        public DataTable Table3 { get; set; }
    }

    public class ApplicationModel
    {
        public string NPI { get; set; }
        public DateTime? ApplicationSubmitDate { get; set; }
        public DateTime? InitialRequestDate { get; set; }
        public DateTime? CommitteeSubmitDate { get; set; }
        public DateTime? CommitteeDecisionDate { get; set; }
    }
}
