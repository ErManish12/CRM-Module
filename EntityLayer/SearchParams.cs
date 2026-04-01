using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class SearchParams
    {
        public string ParamGroup { get; set; }
        public string ParamCode { get; set; }
        public string ParamField { get; set; }
        public string ParamVal { get; set; }
    }
}
