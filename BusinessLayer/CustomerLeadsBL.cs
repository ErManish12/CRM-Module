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
    public class CustomerLeadsBL
    {
        CommonDL objCommon = new CommonDL();
        CustomerLeadsDL objDL = new CustomerLeadsDL();

        public List<CustomerLeads> GetLeadsByCustIds(string[] custDetailIDs, bool showOpenCasesOnly, string[] agentIDs)
        {
            DataTable dt = objDL.GetAll(custDetailIDs, showOpenCasesOnly, agentIDs);
            List<CustomerLeads> custLeads = new List<CustomerLeads>();
            for (int i = 0; i < dt.Rows.Count; i++)
                custLeads.Add(convertTo(dt.Rows[i]));

            return custLeads;
        }

        public List<CustomerLeads> GetAnyUsingCustDetailID(int custDetailId)
        {
            string __group = Constants.GROUP_CODE2TABLE;
            string __code = Constants.CODE_CUSTLEADS;
            string __orderColumn = string.Empty;
            int __limit = 10;
            string __sortDirection = string.Empty;
            int __start = 0;
            List<SearchParams> searchParams = new List<SearchParams>();
            searchParams.Add(new SearchParams { ParamGroup = Constants.GROUP_CUSTLEAD_SEARCHPARAM1, ParamCode = Constants.CODE_CUSTLEAD_SEARCHbyCUSTDETAILID, ParamVal = Convert.ToString(custDetailId) });
            string __xmlSearchParams = Util.ObjectToXMLGeneric(searchParams);
            bool __needPaging = false;

            DataTable dt = objCommon.GetSearchData(__group, __code, __orderColumn, __limit, __sortDirection, __start, __xmlSearchParams, __needPaging);

            List<CustomerLeads> custLeads = new List<CustomerLeads>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                custLeads.Add(convertTo(dt.Rows[i]));
            }
            return custLeads;
        }

        public List<CustomerLeads> GetLeadsByOtherParams(string caseStatusCode)
        {
            DataTable dt = objDL.GetLeadsByOtherParams(caseStatusCode);
            List<CustomerLeads> custLeads = new List<CustomerLeads>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    custLeads.Add(convertTo(dt.Rows[i]));
                }
            }
            return custLeads;
        }

        public List<CustomerLeads> GetAnyUsingCustomerDetails(List<SearchParams> searchParams, out bool isValidCustomer)
        {
            //todo: step 1 - call for data of Customer_Details basis the parameters and find out the CustDetail_ID for which record is to be searched for
            string __group = Constants.GROUP_CODE2TABLE;
            string __code = Constants.CODE_CUSTLEADS;
            string __orderColumn = string.Empty;
            int __limit = 10;
            string __sortDirection = string.Empty;
            int __start = 0;
            string __xmlSearchParams = Util.ObjectToXMLGeneric(searchParams);
            bool __needPaging = false;
            DataTable dt = objCommon.GetSearchData(__group, __code, __orderColumn, __limit, __sortDirection, __start, __xmlSearchParams, __needPaging);

            List<CustomerDetails> customers = new List<CustomerDetails>();
            List<string> custDetailIds = new List<string>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                custDetailIds.Add(Convert.ToString(dt.Rows[i]["CustDetail_ID"]));
            }

            isValidCustomer = custDetailIds.Count > 0;

            List<CustomerLeads> custLeads = new List<CustomerLeads>();
            if (custDetailIds.Count > 0)
            {
                //todo: step 2 - call for data of Customer_Leads
                __group = Constants.GROUP_CODE2TABLE;
                __code = Constants.CODE_CUSTLEADS;
                __orderColumn = string.Empty;
                __limit = 10;
                __sortDirection = string.Empty;
                __start = 0;
                searchParams.Clear();
                searchParams.Add(new SearchParams { ParamGroup = Constants.GROUP_CUSTLEAD_SEARCHPARAM1, ParamCode = Constants.CODE_CUSTLEAD_SEARCHbyCUSTDETAILID, ParamVal = string.Join(",", custDetailIds) });

                __xmlSearchParams = Util.ObjectToXMLGeneric(searchParams);
                __needPaging = false;

                dt = objCommon.GetSearchData(__group, __code, __orderColumn, __limit, __sortDirection, __start, __xmlSearchParams, __needPaging);

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        custLeads.Add(convertTo(dt.Rows[i]));
                    }
                }
                else
                {
                    custLeads.Add(new CustomerLeads { CustDetail_ID = Convert.ToInt32(custDetailIds[0]) });
                }
            }

            return custLeads;
        }

        public CustomerLeads GetOne(int? custLeadId)
        {
            //string __group = Constants.GROUP_CODE2TABLE;
            //string __code = Constants.CODE_CUSTLEADS;
            //string __orderColumn = string.Empty;
            //int __limit = 10;
            //string __sortDirection = string.Empty;
            //int __start = 0;
            //List<SearchParams> searchParams = new List<SearchParams>();
            //searchParams.Add(new SearchParams { ParamGroup = Constants.GROUP_CUSTLEAD_SEARCHPARAM1, ParamCode = Constants.CODE_CUSTLEAD_SEARCHbyCUSTLEADID, ParamVal = Convert.ToString(custLeadId) });
            //string __xmlSearchParams = Util.ObjectToXMLGeneric(searchParams);
            //bool __needPaging = false;

            DataTable dt = objDL.GetOne(custLeadId);

            CustomerLeads custLead = new CustomerLeads();
            if (dt.Rows.Count > 0)
            {
                custLead = convertTo(dt.Rows[0]);
            }
            return custLead;
        }

        public bool SaveCustomerLead(CustomerLeads customerLead, out DbResponse response)
        {
            string __xmlCustDetails = Util.ObjectToXMLGeneric(customerLead);
            DataTable dbResponseTable = new DataTable();
            int rowsAffected = objDL.SaveCustomerLead(__xmlCustDetails, out dbResponseTable);
            response = new DbResponse() { RowCount = rowsAffected, Status = Convert.ToString(dbResponseTable.Rows[0]["Status"]), Description = Convert.ToString(dbResponseTable.Rows[0]["Description"]) };

            return (rowsAffected > 0);
        }

        private CustomerLeads convertTo(DataRow dr)
        {
            CustomerLeads custLead = new CustomerLeads();
            custLead.CustLead_ID = Convert.ToInt32(dr["CustLead_ID"]);
            custLead.BrandID = Util.GetNullableIntDataFrom(dr["BrandID"]);
            custLead.CustDetail_ID = Convert.ToInt32(dr["CustDetail_ID"]);
            if (dr.Table.Columns.Contains("Source_TFN"))
            {
                custLead.Source_TFN = long.Parse(Convert.ToString(dr["Source_TFN"]));//Convert.ToInt32(dr["Source_TFN"]);
            }
            if (dr.Table.Columns.Contains("Source_TFN_Number"))
            {
                custLead.Source_TFN_Number = float.Parse(Convert.ToString(dr["Source_TFN_Number"]));
            }
            if (dr.Table.Columns.Contains("Source_Campaign"))
            {
                custLead.Source_Campaign = Util.GetStringDataFrom(dr["Source_Campaign"]);
            }
            if (dr.Table.Columns.Contains("CustomerLastName") && dr.Table.Columns.Contains("CustomerFirstName") && dr.Table.Columns.Contains("CustomerMiddleName"))
            {
                string customerName = Util.GetStringDataFrom(dr["CustomerLastName"]) + ", " + Util.GetStringDataFrom(dr["CustomerFirstName"]) + " " +
                    Util.GetStringDataFrom(dr["CustomerMiddleName"]);
                custLead.CustomerName = customerName;
            }
            if (dr.Table.Columns.Contains("CustomerAddressZip"))
            {
                custLead.CustomerAddressZip = Util.GetStringDataFrom(dr["CustomerAddressZip"]);
            }
            custLead.ContactID = Util.GetNullableIntDataFrom(dr["ContactID"]);
            custLead.AgentMaster_ID = Util.GetNullableIntDataFrom(dr["AgentMaster_ID"]);
            if (dr.Table.Columns.Contains("AgentName"))
            {
                custLead.AgentName = Util.GetStringDataFrom(dr["AgentName"]);
            }
            custLead.PreIssueType = Util.GetNullableIntDataFrom(dr["PreIssueType"]);
            custLead.IssueType = Util.GetNullableIntDataFrom(dr["IssueType"]);
            custLead.IssueID = Util.GetNullableIntDataFrom(dr["IssueID"]);
            custLead.PreIssueSubID = Util.GetNullableIntDataFrom(dr["PreIssueSubID"]);
            custLead.SubIssueID = Util.GetNullableIntDataFrom(dr["SubIssueID"]);
            custLead.PrevCaseStatusID = Util.GetNullableIntDataFrom(dr["PrevCaseStatusID"]);
            custLead.CaseStatusID = Util.GetNullableIntDataFrom(dr["CaseStatusID"]);
            custLead.CaseStatusCode = Util.GetStringDataFrom(dr["CaseStatusCode"]);
            if (dr.Table.Columns.Contains("CaseStatusText"))
            {
                custLead.CaseStatusText = Util.GetStringDataFrom(dr["CaseStatusText"]);
            }
            custLead.CreatedDate = Util.GetNullableDatetimeDataFrom(dr["CreatedDate"]);
            custLead.LastUpdate = Util.GetStringDataFrom(dr["LastUpdate"]);
            custLead.PrevTier = Util.GetNullableIntDataFrom(dr["PrevTier"]);
            custLead.Notes = Util.GetStringDataFrom(dr["Notes"]);
            custLead.Tier = Util.GetNullableIntDataFrom(dr["Tier"]);
            custLead.AssignedAgent_ID = Util.GetNullableIntDataFrom(dr["AssignedAgent_ID"]);
            custLead.PriorityID = Util.GetNullableIntDataFrom(dr["PriorityID"]);
            custLead.Classification = Util.GetNullableIntDataFrom(dr["ClassificationID"]);
            custLead.Urgency = Util.GetNullableIntDataFrom(dr["Urgency"]);
            custLead.ImpactID = Util.GetNullableIntDataFrom(dr["ImpactID"]);
            custLead.CaseType = Util.GetNullableIntDataFrom(dr["CaseType"]);
            custLead.RuleTicker = Util.GetStringDataFrom(dr["RuleTicker"]);
            custLead.Session_ID = Util.GetStringDataFrom(dr["Session_ID"]);
            custLead.EnrolledMedicareAB = Util.GetStringDataFrom(dr["EnrolledMedicareAB"]);
            custLead.MedicareCVG6mt = Util.GetStringDataFrom(dr["MedicareCVG6mt"]);
            custLead.MedicareCVG6MT_Date = Util.GetNullableDatetimeDataFrom(dr["MedicareCVG6MT_Date"]);

            return custLead;
        }
    }
}
