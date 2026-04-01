using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace CRM.Models
{
    public class ScheduledCallback
    {
        public string CustomerFirstName { get; set; }
        public string CustomerMiddleName { get; set; }
        public string CustomerLastName { get; set; }
        public string CustomerMedicareNumber { get; set; }

        [DisplayName("Customer Name")]
        public string CustomerName { get { return CustomerLastName + ", " + CustomerFirstName + " " + CustomerMiddleName; } set { } }

        [DisplayName("Customer Address Zip")]
        public string CustomerAddressZip { get; set; }

        public int? ScheduledCallback_ID { get; set; }

        [DisplayName("Brand ID")]
        public int? BrandID { get; set; }

        [DisplayName("AppointmentType ID")]
        public int? AppointmentTypeID { get; set; }

        [XmlElement(IsNullable = true)]
        [DisplayName("Appointment Date")]
        public DateTime? Appointment_Date { get; set; }
        public string Appointment_DateString { get { return Convert.ToDateTime(Appointment_Date).ToString("yyyy-MM-dd HH:mm:sss"); } set { } }

        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [XmlElement(IsNullable = true)]
        [DisplayName("Callback Date")]
        public DateTime? Callback_Date { get; set; }

        [DisplayName("Send Reminder")]
        public bool SendReminder { get; set; }

        [DisplayName("Reminder Type")]
        public string ReminderType { get; set; }

        [XmlElement(IsNullable = true)]
        [DisplayName("Callback Text")]
        public string Callback_Text { get; set; }

        [DisplayName("Callback Time")]
        public string Callback_Time { get; set; }
        public string Callback_DateOnlyString
        {
            get
            {
                string callDateStr = Convert.ToDateTime(Callback_Date).ToString("yyyy-MM-dd");
                return callDateStr;
            }
            set { }
        }

        public string Callback_DateString 
        { 
            get 
            {
                string callDateStr = Convert.ToDateTime(Callback_Date).ToString("yyyy-MM-dd");
                if (!string.IsNullOrEmpty(Callback_Time))
                    callDateStr += " " + Callback_Time;

                return callDateStr;//Convert.ToDateTime(Callback_Date).ToString("yyyy-MM-dd"); 
            } 
            set { } 
        }

        [XmlElement(IsNullable = true)]
        [DisplayName("Callback Time Option")]
        public string CallbackTimeOption { get; set; }

        [DisplayName("CustLead ID")]
        public int? CustLead_ID { get; set; }
        public int? CustDetail_ID { get; set; }

        [DisplayName("CallInteraction ID")]
        public int? CallInteraction_ID { get; set; }

        [DisplayName("Priority")]
        public int? Priority { get; set; }

        [DisplayName("AgentType")]
        public int? AgentType { get; set; }

        [DisplayName("Completion Time")]
        public string Completion_Time { get; set; }

        [DisplayName("Completion Agent")]
        public int? Completion_Agent { get; set; }

        [DisplayName("Active")]
        public int? Active { get; set; }

        [XmlElement(IsNullable = true)]
        [DisplayName("Callback Time 2")]
        public string AppointmentTime2 { get; set; }

        [XmlElement(IsNullable = true)]
        [DisplayName("Category")]
        public string Category { get; set; }
        
        public int? AgentMaster_ID { get; set; }
        [DisplayName("Initial Agent")]
        public string AgentName { get; set; }

        [DisplayName("Callback Number")]
        public double? CallBackNumber { get; set; }

        [XmlElement(IsNullable = true)]
        //[DisplayName("Dispostion")]
        public string Dispostion_ID { get; set; }
    }
}
