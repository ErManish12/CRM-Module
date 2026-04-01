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
    public class CallInteractionsBL
    {
        CallInteractionsDL objDL = new CallInteractionsDL();
        CommonDL objCommon = new CommonDL();

        public List<CallInteractions> GetAll(List<SearchParams> searchParams)
        {
            string __group = Constants.GROUP_CODE2TABLE;
            string __code = Constants.CODE_CALLINTERACTIONS;
            string __orderColumn = string.Empty;
            int __limit = 10;
            string __sortDirection = string.Empty;
            int __start = 0;
            string __xmlSearchParams = Util.ObjectToXMLGeneric(searchParams);
            bool __needPaging = false;

            DataTable dt = objCommon.GetSearchData(__group, __code, __orderColumn, __limit, __sortDirection, __start, __xmlSearchParams, __needPaging);

            List<CallInteractions> lst = new List<CallInteractions>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    CallInteractions callInetractions = convertTo(dr);
                    lst.Add(callInetractions);
                }
            }

            return lst;
        }

        public List<CallInteractions> GetAnyByLead(int custLeadId, int limit, int start, out int totalRecords)
        {
            //string __group = Constants.GROUP_CODE2TABLE;
            //string __code = Constants.CODE_CALLINTERACTIONS;
            //string __orderColumn = string.Empty;
            //int __limit = 10;
            //string __sortDirection = string.Empty;
            //int __start = 0;
            //List<SearchParams> searchParams = new List<SearchParams>();
            //searchParams.Add(new SearchParams { ParamGroup = Constants.GROUP_CALLINTERACTIONS_SEARCHPARAM1, ParamCode = Constants.CODE_CALLINTERACTIONS_SEARCHbyCUSTLEADID, ParamVal = Convert.ToString(custLeadId) });
            //string __xmlSearchParams = Util.ObjectToXMLGeneric(searchParams);
            //bool __needPaging = false;

            //DataTable dt = objCommon.GetSearchData(__group, __code, __orderColumn, __limit, __sortDirection, __start, __xmlSearchParams, __needPaging);

            DataTable dt = objDL.GetAnyByLead(custLeadId, limit, start);
            List<CallInteractions> lst = new List<CallInteractions>();
            if (dt.Rows.Count > 0)
            {
                totalRecords = Convert.ToInt32(Convert.ToString(dt.Rows[0]["TotalRecords"]));
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    CallInteractions interaction = convertTo(dr);
                    lst.Add(interaction);
                }
            }
            else
                totalRecords = 0;

            return lst;
        }

        public CallInteractions GetOne(int callInteractionId)
        {
            //string __group = Constants.GROUP_CODE2TABLE;
            //string __code = Constants.CODE_CALLINTERACTIONS;
            //string __orderColumn = string.Empty;
            //int __limit = 10;
            //string __sortDirection = string.Empty;
            //int __start = 0;
            //List<SearchParams> searchParams = new List<SearchParams>();
            //searchParams.Add(new SearchParams { ParamGroup = Constants.GROUP_CALLINTERACTIONS_SEARCHPARAM2, ParamCode = Constants.CODE_CALLINTERACTIONS_SEARCHbyCALLINTERACTIONID, ParamVal = Convert.ToString(callInteractionId) });
            //string __xmlSearchParams = Util.ObjectToXMLGeneric(searchParams);
            //bool __needPaging = false;
            //DataTable dt = objCommon.GetSearchData(__group, __code, __orderColumn, __limit, __sortDirection, __start, __xmlSearchParams, __needPaging);
            DataTable dt = objDL.GetInteractionByInteractionId(callInteractionId);

            CallInteractions interaction = new CallInteractions();
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                interaction = convertTo(dr);
            }

            return interaction;
        }

        public bool SaveCallInteraction(CallInteractions interaction, out DbResponse response)
        {
            string __xmlInteractionDetails = Util.ObjectToXMLGeneric(interaction);
            DataTable dbResponseTable = new DataTable();
            int rowsAffected = objDL.SaveCallInteraction(__xmlInteractionDetails, out dbResponseTable);
            response = new DbResponse() { RowCount = rowsAffected, Status = Convert.ToString(dbResponseTable.Rows[0]["Status"]), Description = Convert.ToString(dbResponseTable.Rows[0]["Description"]) };

            return (rowsAffected > 0);
        }

        private CallInteractions convertTo(DataRow dr)
        {
            CallInteractions calls = new CallInteractions();
            calls.CallInteraction_ID = Convert.ToInt32(dr["CallInteraction_ID"]);
            calls.CustLead_ID = Convert.ToInt32(dr["CustLead_ID"]);
            calls.AgentMaster_ID = Util.GetNullableIntDataFrom(dr["AgentMaster_ID"]);
            calls.AgentName = Util.GetStringDataFrom(dr["AgentName"]);
            calls.PlanId = Convert.ToInt32(dr["PlanId"]);
            calls.PlanName = Util.GetStringDataFrom(dr["PlanName"]);
            calls.Product = Util.GetStringDataFrom(dr["Product"]);
            calls.ContractNumber = Util.GetStringDataFrom(dr["ContractNumber"]);
            calls.PBP_Number= Util.GetStringDataFrom(dr["PBP_Number"]);
            //calls.Campaign_ID = Util.GetNullableInt64DataFrom(dr["Campaign_ID"]);
            calls.CaseStatusID = Util.GetNullableIntDataFrom(dr["CaseStatusID"]);
            //calls.Contact_ID = Convert.ToInt64(dr["Contact_ID"]);
            calls.ContactTypeID = Util.GetStringDataFrom(dr["ContactTypeID"]);
            calls.InteractionDate = Convert.ToDateTime(dr["InteractionDate"]);
            if (dr.Table.Columns.Contains("InteractionDuration"))
                calls.InteractionDuration = TimeSpan.Parse(Convert.ToString(dr["InteractionDuration"]));

            calls.FirstName = Util.GetStringDataFrom(dr["FirstName"]);
            calls.LastName = Util.GetStringDataFrom(dr["LastName"]);
            //calls.WebExConsent = Util.GetStringDataFrom(dr["WebExConsent"]);
            //calls.WebExOffered = Util.GetStringDataFrom(dr["WebExOffered"]);
            //calls.WebExMethod = Util.GetStringDataFrom(dr["WebExMethod"]);
            calls.ImpactID = Util.GetStringDataFrom(dr["ImpactID"]);
            if (dr.Table.Columns.Contains("DispositionCode"))
                calls.IssueCode = Util.GetStringDataFrom(dr["DispositionCode"]);

            calls.IssueType = Util.GetStringDataFrom(dr["IssueType"]);
            calls.CaseStatusCode = Util.GetStringDataFrom(dr["CaseStatusID"]);
            calls.Notify = Util.GetStringDataFrom(dr["Notify"]);
            calls.PrevCaseStatusID = Util.GetStringDataFrom(dr["PrevCaseStatusID"]);
            calls.PrevIssueType = Util.GetStringDataFrom(dr["PrevIssueType"]);
            calls.PrevSubIssueID = Util.GetStringDataFrom(dr["PrevSubIssueID"]);
            calls.PrevTierID = Util.GetStringDataFrom(dr["PrevTierID"]);
            calls.Priority = Util.GetStringDataFrom(dr["Priority"]);
            calls.SubIssueID = Util.GetStringDataFrom(dr["SubIssueID"]);
            calls.TeleInteractionID = Util.GetNullableIntDataFrom(dr["TeleInteractionID"]);
            calls.Phone = Util.GetNullableInt64DataFrom(dr["Phone"]);
            calls.TierID = Util.GetStringDataFrom(dr["TierID"]);
            calls.UrgencyID = Util.GetStringDataFrom(dr["UrgencyID"]);
            calls.CustomerAddressZip = Util.GetStringDataFrom(dr["Zip"]);
            //calls.ZipCode = Util.GetStringDataFrom(dr["ZipCode"]);

            return calls;
        }
    }
}
