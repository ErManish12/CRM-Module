using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class LookupData
    {
        public int? Id { get; set; }
        public string DataGroup { get; set; }
        public string CodeVal { get; set; }
        public string TxtVal { get; set; }
        public string ModuleName { get; set; }
        public string FieldName { get; set; }
        public int? SortOrder { get; set; }
        public bool? Active { get; set; }

        public LookupData()
        {
            this.Id = null;
            this.DataGroup = string.Empty;
            this.CodeVal = string.Empty;
            this.TxtVal = string.Empty;
            this.ModuleName = string.Empty;
            this.FieldName = string.Empty;
            this.SortOrder = null;
            this.Active = null;
        }
    }
}
