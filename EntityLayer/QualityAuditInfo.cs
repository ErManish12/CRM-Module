using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class QualityAuditInfo
    {
        public string ProviderNPI { get; set; }
        public string AuditParameter { get; set; }
        public int AuditError { get; set; }
        public string AuditComment { get; set; }
        public List<QualityAuditInfo> _lstParameters { get; set; }
    }
}
