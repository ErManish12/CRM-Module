using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace CRM.Models
{
    public class ProviderLookUp
    {
        public int? Id { get; set; }
        public string Desc { get; set; }

        public ProviderLookUp()
        {
            this.Id = null;
            this.Desc = string.Empty;
           
        }
    }
}
