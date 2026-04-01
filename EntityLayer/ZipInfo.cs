using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class ZipInfo
    {
        public string Country { get; set; }
        public string StateShort { get; set; }
        public string StateFull { get; set; }
        public string City { get; set; }
        public int ZipCode { get; set; }
        public int ZipRange_From { get; set; }
        public int ZipRange_To { get; set; }
    }
}
