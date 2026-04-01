using CRM.Common;
using CRM.DataLayer;
using CRM.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.BusinessLayer
{
    public class ScheduledCallbacksBL
    {
        CommonDL objCommon = new CommonDL();
        ScheduledCallbacksDL objDL = new ScheduledCallbacksDL();

        public bool SaveCallbackPrerequisiteInfo(CallbackPrerequisite callbackPrereq, int agentId, out DbResponse response)
        {
            string[] prerequisites = new string[6];
            prerequisites[0] = Convert.ToString(callbackPrereq.CustDetail_ID);
            prerequisites[1] = Convert.ToString(callbackPrereq.IsNewLead);
            prerequisites[2] = Convert.ToString(callbackPrereq.CustLead_ID);
            prerequisites[3] = Convert.ToString(callbackPrereq.Campaign_ID);
            prerequisites[4] = Convert.ToString(callbackPrereq.PlanID);
            prerequisites[5] = Convert.ToString(agentId);
            DataTable dbResponseTable = new DataTable();
            int rowsAffected = objDL.SaveCallbackPrerequisiteInfo(prerequisites, out dbResponseTable);
            response = new DbResponse() { RowCount = rowsAffected, Status = Convert.ToString(dbResponseTable.Rows[0]["Status"]), Description = Convert.ToString(dbResponseTable.Rows[0]["Description"]) };

            return (rowsAffected > 0);
        }

        public bool SaveScheduledCallback(ScheduledCallback scheduledCallbacks , out DbResponse response)
        {
            string __xmlScheduledCallbacks = Util.ObjectToXMLGeneric(scheduledCallbacks);
            DataTable dbResponseTable = new DataTable();
            int rowsAffected = objDL.SaveScheduledCallbacks(__xmlScheduledCallbacks, out dbResponseTable);
            response = new DbResponse() { RowCount = rowsAffected, Status = Convert.ToString(dbResponseTable.Rows[0]["Status"]), Description = Convert.ToString(dbResponseTable.Rows[0]["Description"]) };

            return (rowsAffected > 0);
        }

        public List<ScheduledCallback> GetAll(List<SearchParams> searchParams)
        {
            string __group = Constants.GROUP_CODE2TABLE;
            string __code = Constants.CODE_SCHEDULEDCALLBACK;
            string __orderColumn = string.Empty;
            int __limit = 10;
            string __sortDirection = string.Empty;
            int __start = 0;
            string __xmlSearchParams = Util.ObjectToXMLGeneric(searchParams);
            bool __needPaging = false;

            DataTable dt = objDL.GetSearchData(__orderColumn, __limit, __sortDirection, __start, __xmlSearchParams, __needPaging);

            List<ScheduledCallback> lst = new List<ScheduledCallback>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    ScheduledCallback scheduledCallback = convertTo(dr);
                    lst.Add(scheduledCallback);
                }
            }

            return lst;
        }

        public ScheduledCallback GetScheduledCallbackByID(int scheduledCallbackID)
        {
            string __group = Constants.GROUP_CODE2TABLE;
            string __code = Constants.CODE_SCHEDULEDCALLBACK;
            string __orderColumn = string.Empty;
            int __limit = 10;
            string __sortDirection = string.Empty;
            int __start = 0;
            List<SearchParams> searchParams = new List<SearchParams>();
            searchParams.Add(new SearchParams { ParamGroup = Constants.GROUP_SCHEDULEDCALLBACK_SEARCHPARAM2, ParamCode = Constants.CODE_SCHEDULEDCALLBACK_SEARCHBYID, ParamVal = Convert.ToString(scheduledCallbackID) });
            string __xmlSearchParams = Util.ObjectToXMLGeneric(searchParams);
            bool __needPaging = false;

            //DataTable dt = objCommon.GetSearchData(__group, __code, __orderColumn, __limit, __sortDirection, __start, __xmlSearchParams, __needPaging);
            DataTable dt = objDL.GetSearchData(__orderColumn, __limit, __sortDirection, __start, __xmlSearchParams, __needPaging);

            ScheduledCallback scheduledCallback = dt.Rows.Count > 0 ? convertTo(dt.Rows[0]) : new ScheduledCallback();
            return scheduledCallback;
        }

        private ScheduledCallback convertTo(DataRow dr)
        {
            ScheduledCallback scheduledCallback = new ScheduledCallback();
            if (dr.Table.Columns.Contains("CustomerFirstName"))
            {
                scheduledCallback.CustomerFirstName = Convert.ToString(dr["CustomerFirstName"]);
            }
            if (dr.Table.Columns.Contains("CustomerMiddleName"))
            {
                scheduledCallback.CustomerMiddleName = Convert.ToString(dr["CustomerMiddleName"]);
            }
            if (dr.Table.Columns.Contains("CustomerLastName"))
            {
                scheduledCallback.CustomerLastName = Convert.ToString(dr["CustomerLastName"]);
            }
            if (dr.Table.Columns.Contains("CustomerAddressZip"))
            {
                scheduledCallback.CustomerAddressZip = Convert.ToString(dr["CustomerAddressZip"]);
            }
            if (dr.Table.Columns.Contains("CustomerMedicareNumber"))
            {
                scheduledCallback.CustomerMedicareNumber = Convert.ToString(dr["CustomerMedicareNumber"]);
            }
            scheduledCallback.ScheduledCallback_ID = Convert.ToInt32(dr["ScheduledCallback_ID"]);
            scheduledCallback.BrandID = Util.GetNullableIntDataFrom(dr["BrandID"]);
            scheduledCallback.AppointmentTypeID = Util.GetNullableIntDataFrom(dr["AppointmentTypeID"]);
            scheduledCallback.Appointment_Date = Util.GetNullableDatetimeDataFrom(dr["Appointment_Date"]);
            scheduledCallback.Callback_Date = Util.GetNullableDatetimeDataFrom(dr["Callback_Date"]);
            scheduledCallback.Callback_Text = Util.GetStringDataFrom(dr["Callback_Text"]);
            scheduledCallback.Callback_Time = Util.GetStringDataFrom(dr["Callback_Time"]);
            scheduledCallback.CallbackTimeOption = Util.GetStringDataFrom(dr["CallbackTimeOption"]);
            if (string.IsNullOrWhiteSpace(Util.GetStringDataFrom(dr["Send_Reminder"])))
                scheduledCallback.SendReminder = false;
            else
            {
                scheduledCallback.SendReminder = Convert.ToBoolean(Util.GetStringDataFrom(dr["Send_Reminder"]));
                scheduledCallback.ReminderType = Util.GetStringDataFrom(dr["Reminder_Type"]);
            }
            if (dr.Table.Columns.Contains("CustDetail_ID"))
            {
                scheduledCallback.CustDetail_ID = Convert.ToInt32(dr["CustDetail_ID"]);
            }
            scheduledCallback.CustLead_ID = Util.GetNullableIntDataFrom(dr["CustLead_ID"]);
            scheduledCallback.CallInteraction_ID = Util.GetNullableIntDataFrom(dr["CallInteraction_ID"]);
            scheduledCallback.Priority = Util.GetNullableIntDataFrom(dr["Priority"]);
            scheduledCallback.AgentType = Util.GetNullableIntDataFrom(dr["AgentType"]);
            scheduledCallback.Completion_Time = Util.GetStringDataFrom(dr["Completion_Time"]);
            scheduledCallback.Completion_Agent = Util.GetNullableIntDataFrom(dr["Completion_Agent"]);
            scheduledCallback.Active = Util.GetNullableIntDataFrom(dr["Active"]);
            scheduledCallback.AppointmentTime2 = Util.GetStringDataFrom(dr["CallbackTime2"]);
            scheduledCallback.Category = Util.GetStringDataFrom(dr["Category"]);
            scheduledCallback.AgentMaster_ID = Util.GetNullableIntDataFrom(dr["AgentMaster_ID"]);
            scheduledCallback.CallBackNumber = double.Parse(Convert.ToString(dr["CallBackNumber"]));
            scheduledCallback.Dispostion_ID = Util.GetStringDataFrom(dr["Dispostion_ID"]);

            return scheduledCallback;
        }
    }
}
