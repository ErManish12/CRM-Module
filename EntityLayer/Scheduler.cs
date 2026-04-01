using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class Scheduler
    {
        public int Appointment_ID { get; set; }
        public DateTime Appointment_DateTime { get; set; }
        public string Appointment_DateTime_String 
        { 
            get { return Appointment_DateTime.ToString("yyyy-MM-dd"); } set { } 
        }
        public int Campaign_ID { get; set; }
        public string Campaign_Name { get; set; }
        public string Campaign_Type_Code { get; set; }
        public string Campaign_Type_Text { get; set; }
        public string Campaign_Recurrence_Type { get; set; }
        public string Campaign_Recurrence_Pattern { get; set; }
        public int Reminder_Interval { get; set; }
        public DateTime Reminder_DateTime { get; set; }
        public string Reminder_DateTime_String
        {
            get { return Reminder_DateTime.ToString("yyyy-MM-dd"); } set { }
        }
        public string ReminderType_Val { get; set; }
        public string ReminderType_Val_Txt { get; set; }
        public string Customer_ID { get; set; }
        public string Customer_Name { get; set; }
        public double Customer_Phone { get; set; }
        public string Customer_Email { get; set; }
        public int Agent_ID { get; set; }
        public string Agent_Name { get; set; }
        public string Project_Owner { get; set; }
        public string Project_Owner_MailId { get; set; }
        public string Project_Stakeholders { get; set; }
        public string Project_Stakeholder_MailIds { get; set; }
    }
}
