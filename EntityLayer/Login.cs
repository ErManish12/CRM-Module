using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class Login
    {
        //public int PlanId { get; set; }
        [Required]
        [DisplayName("User ID")]
        public string UserId { get; set; }
        [Required]
        [DisplayName("Password")]
        public string Password { get; set; }

        public string SelectedRole { get; set; }
        public string Mode { get; set; }
        //public string UserType { get; set; }
        //public int AgentId { get; set; }
        //public bool Active { get; set; }
        public DashboardStats Stats { get; set; }

        //Calender
      


    }
    public class Calendar
    {
            }
}
