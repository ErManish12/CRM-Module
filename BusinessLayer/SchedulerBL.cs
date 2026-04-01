using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CRM.DataLayer;
using CRM.Models;

namespace CRM.BusinessLayer
{
    public class SchedulerBL
    {
        SchedulerDL objDL = new SchedulerDL();

        public List<Scheduler> GetScheduledRecords(string recordType, out int totalNumberOfRecords)
        {
            int totalRecords = -1;
            string __orderColumn = string.Empty;
            int __limit = 10;
            string __sortDirection = string.Empty;
            int __start = 0;
            //string __xmlSearchParams = Util.ObjectToXMLGeneric(searchParams);
            bool __needPaging = false;
            DataTable dt = objDL.GetScheduledRecords(null, null, null, null, recordType, null, 10, null, 0, 1);
            List<Scheduler> scheduleData = convertTo(dt, recordType);
            if (dt.Rows.Count > 0)
                totalRecords = Convert.ToInt32(dt.Rows[0]["TotalCount"]);

            totalNumberOfRecords = totalRecords;
            return scheduleData;
        }

        private List<Scheduler> convertTo(DataTable source, string recordType)
        {
            List<Scheduler> retVal = new List<Scheduler>();
            for (int i=0; i < source.Rows.Count; i++)
            {
                Scheduler objSchedule = null;
                if (recordType == "SRT001")
                {
                    objSchedule = new Scheduler()
                    {
                        Appointment_ID = Convert.ToInt32(Convert.ToString(source.Rows[i]["Appointment_ID"])),
                        Appointment_DateTime = Convert.ToDateTime(Convert.ToString(source.Rows[i]["Appointment_Datetime"])),
                        Campaign_ID = Convert.ToInt32(Convert.ToString(source.Rows[i]["Campaign_ID"])),
                        Campaign_Name = Convert.ToString(source.Rows[i]["Campaign_Name"]),
                        Campaign_Type_Code = Convert.ToString(source.Rows[i]["Campaign_Type"]),
                        Campaign_Type_Text = Convert.ToString(source.Rows[i]["Campaign_Type_String"]),
                        Campaign_Recurrence_Type = Convert.ToString(source.Rows[i]["Campaign_Recurrence_Type"]),
                        Campaign_Recurrence_Pattern = Convert.ToString(source.Rows[i]["Campaign_Recurrence_Pattern"]),
                        //Customer_Name = Convert.ToString(source.Rows[i]["Customer_Name"]),
                        //Customer_Phone = Convert.ToDouble(source.Rows[i]["Customer_Phone"]),
                        //Customer_Email = Convert.ToString(source.Rows[i]["Customer_Email"]),
                        //Reminder_Interval = Convert.ToInt32(source.Rows[i]["Interval"]),
                        //Reminder_DateTime = Convert.ToDateTime(source.Rows[i]["Reminder_DateTime"]),
                        //Customer_ID = Convert.ToString(source.Rows[i]["Customer_ID"]),
                        Agent_ID = Convert.ToInt32(source.Rows[i]["Agent_ID"]),
                        Agent_Name = Convert.ToString(source.Rows[i]["Agent_Name"]),
                        Project_Owner = Convert.ToString(source.Rows[i]["Project_Owner"]),
                        Project_Stakeholders = Convert.ToString(source.Rows[i]["Stakeholder"])
                    };
                }
                else if (recordType == "SRT002")
                {
                    objSchedule = new Scheduler()
                    {
                        Appointment_ID = Convert.ToInt32(Convert.ToString(source.Rows[i]["ScheduledCallback_ID"])),
                        Appointment_DateTime = Convert.ToDateTime(Convert.ToString(source.Rows[i]["Callback_DateTime"])),
                        //Campaign_ID = Convert.ToInt32(Convert.ToString(source.Rows[i]["Campaign_ID"])),
                        //Campaign_Name = Convert.ToString(source.Rows[i]["Campaign_For_Plan"]),
                        //Campaign_Type_Code = Convert.ToString(source.Rows[i]["Campaign_Type"]),
                        //Campaign_Type_Text = Convert.ToString(source.Rows[i]["Campaign_Type_String"]),
                        //Campaign_Recurrence_Type = Convert.ToString(source.Rows[i]["Campaign_Recurrence_Type"]),
                        //Campaign_Recurrence_Pattern = Convert.ToString(source.Rows[i]["Campaign_Recurrence_Pattern"]),
                        Customer_Name = Convert.ToString(source.Rows[i]["Customer_Name"]),
                        Customer_Phone = Convert.ToDouble(source.Rows[i]["Customer_Phone"]),
                        Customer_Email = Convert.ToString(source.Rows[i]["Customer_Email"]),
                        //Reminder_Interval = Convert.ToInt32(source.Rows[i]["Interval"]),
                        Reminder_DateTime = Convert.ToDateTime(source.Rows[i]["Callback_DateTime"]).AddDays(-1),
                        ReminderType_Val = Convert.ToString(source.Rows[i]["Reminder_Type"]),
                        ReminderType_Val_Txt = Convert.ToString(source.Rows[i]["Reminder_Type_Txt"]),
                        //Customer_ID = Convert.ToString(source.Rows[i]["Customer_ID"]),
                        Agent_ID = Convert.ToInt32(source.Rows[i]["AgentMaster_ID"]),
                        Agent_Name = Convert.ToString(source.Rows[i]["Agent_Name"])
                    };
                }

                retVal.Add(objSchedule);
            }
            return retVal;
        }
    }
}
