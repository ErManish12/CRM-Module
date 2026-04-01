using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class DbResponse
    {
        public int RowCount { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
    }
}
