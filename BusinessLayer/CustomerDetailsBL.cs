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
    public class CustomerDetailsBL
    {
        CommonDL objCommon = new CommonDL();
        CustomerDetailsDL objDL = new CustomerDetailsDL();

        public List<CustomerDetails> GetAll(List<SearchParams> searchParams)
        {
            string __group = Constants.GROUP_CODE2TABLE;
            string __code = Constants.CODE_CUSTDETAILS;
            string __orderColumn = string.Empty;
            int __limit = 10;
            string __sortDirection = string.Empty;
            int __start = 0;
            string __xmlSearchParams = Util.ObjectToXMLGeneric(searchParams);
            bool __needPaging = false;

            DataTable dt = objCommon.GetSearchData(__group, __code, __orderColumn, __limit, __sortDirection, __start, __xmlSearchParams, __needPaging);

            List<CustomerDetails> lst = new List<CustomerDetails>();
            if (dt.Rows.Count > 0)
            {
                for (int i=0; i<dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    CustomerDetails customer = convertTo(dr);
                    lst.Add(customer);
                }
            }

            return lst;
        }

        public CustomerDetails GetOne(int custDetailId)
        {
            //string __group = Constants.GROUP_CODE2TABLE;
            //string __code = Constants.CODE_CUSTDETAILS;
            //string __orderColumn = string.Empty;
            //int __limit = 10;
            //string __sortDirection = string.Empty;
            //int __start = 0;
            //List<SearchParams> searchParams = new List<SearchParams>();
            //searchParams.Add(new SearchParams { ParamGroup = Constants.GROUP_CUSTDETAIL_SEARCHPARAM3, ParamCode = Constants.CODE_CUSTDETAIL_SEARCHbyID, ParamVal = Convert.ToString(custDetailId) });
            //string __xmlSearchParams = Util.ObjectToXMLGeneric(searchParams);
            //bool __needPaging = false;
            //DataTable dt = objCommon.GetSearchData(__group, __code, __orderColumn, __limit, __sortDirection, __start, __xmlSearchParams, __needPaging);
            DataTable dt = objCommon.GetSearchData(custDetailId);
            CustomerDetails customer = dt.Rows.Count > 0 ? convertTo(dt.Rows[0]) : new CustomerDetails();
            return customer;
        }

        public CustomerLeadAndInteractionSummary GetLeadAndInteractionSummary(int custDetailId, int recordLimitPerPage, int start)
        {
            DataSet ds = objDL.GetLeadAndInteractionSummary(custDetailId, recordLimitPerPage, start);
            DataTable customerDetails = ds.Tables[0];
            DataRow drCustDetails = customerDetails.Rows[0];
            CustomerLeadAndInteractionSummary leadsForCustomer = new CustomerLeadAndInteractionSummary();
            leadsForCustomer.CustDetail_ID = custDetailId;
            leadsForCustomer.FirstName = Convert.ToString(drCustDetails["FirstName"]);
            leadsForCustomer.LastName = Convert.ToString(drCustDetails["LastName"]);
            leadsForCustomer.Zip = Convert.ToString(drCustDetails["Zip"]);
            DataTable dt = ds.Tables[1];
            leadsForCustomer.Leads = new List<CustomerLeadAndInteractionSummary.LeadSummary>();
            if (dt.Rows.Count > 0)
            {
                for(int i=0; i<dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    leadsForCustomer.Leads.Add(new CustomerLeadAndInteractionSummary.LeadSummary
                    {
                        CustLead_ID = Convert.ToInt32(dr["CustLead_ID"]),
                        CaseCreatedDate = Convert.ToDateTime(dr["CaseCreatedDate"]),
                        CaseLastUpdatedOn = Util.GetNullableDatetimeDataFrom(dr["CaseLastUpdated"]),
                        CaseStatusCode = Convert.ToString(dr["CaseStatusCode"]),
                        InteractionCount = Convert.ToInt32(dr["CallInteractionCount"]),
                        Selected = false
                    }); ;
                }
            }

            return leadsForCustomer;
        }

        public bool SaveCustomerDetails(CustomerDetails customer, out DbResponse response)
        {
            string __xmlCustDetails = Util.ObjectToXMLGeneric(customer);
            DataTable dbResponseTable = new DataTable();
            int rowsAffected = objDL.SaveCustomerDetails(__xmlCustDetails, out dbResponseTable);
            response = new DbResponse() { RowCount = rowsAffected, Status = Convert.ToString(dbResponseTable.Rows[0]["Status"]), Description = Convert.ToString(dbResponseTable.Rows[0]["Description"]) };

            return (rowsAffected > 0);
        }

        private CustomerDetails convertTo(DataRow dr)
        {
            CustomerDetails customer = new CustomerDetails();
            customer.CustDetail_ID = Convert.ToInt32(dr["CustDetail_ID"]);
            customer.BrandID = Util.GetNullableIntDataFrom(dr["BrandID"]);
            customer.RecordType_ID = Util.GetNullableIntDataFrom(dr["RecordType_ID"]);
            customer.MasterCustomer_ID = Util.GetNullableIntDataFrom(dr["MasterCustomer_ID"]);
            customer.Session_ID = Util.GetNullableIntDataFrom(dr["Session_ID"]);
            customer.FirstName = Util.GetStringDataFrom(dr["FirstName"]);
            customer.LastName = Util.GetStringDataFrom(dr["LastName"]);
            customer.Phone = Util.GetStringDataFrom(dr["Phone"]);
            customer.Email = Util.GetStringDataFrom(dr["Email"]);
            customer.Shared = Util.GetNullableIntDataFrom(dr["Shared"]);
            customer.Address1 = Util.GetStringDataFrom(dr["Address1"]);
            customer.Address2 = Util.GetStringDataFrom(dr["Address2"]);
            customer.Phone2 = Util.GetStringDataFrom(dr["Phone2"]);
            customer.City = Util.GetStringDataFrom(dr["City"]);
            customer.State = Util.GetStringDataFrom(dr["State"]);
            customer.Zip = Util.GetStringDataFrom(dr["Zip"]);
            customer.Gender = Util.GetStringDataFrom(dr["Gender"]);
            customer.DOB = Util.GetNullableDatetimeDataFrom(dr["DOB"]);
            customer.Salutation = Util.GetStringDataFrom(dr["Salutation"]);
            customer.MiddleName = Util.GetStringDataFrom(dr["MiddleName"]);
            customer.Suffix = Util.GetStringDataFrom(dr["Suffix"]);
            customer.ContactPreference = Util.GetStringDataFrom(dr["ContactPreference"]);
            customer.Country = Util.GetStringDataFrom(dr["Country"]);
            customer.RAPPORT_Family = Util.GetStringDataFrom(dr["RAPPORT_Family"]);
            customer.RAPPORT_Travel = Util.GetStringDataFrom(dr["RAPPORT_Travel"]);
            customer.RAPPORT_Hobbies = Util.GetStringDataFrom(dr["RAPPORT_Hobbies"]);
            customer.RAPPORT_Military = Util.GetStringDataFrom(dr["RAPPORT_Military"]);
            customer.RAPPORT_Pets = Util.GetStringDataFrom(dr["RAPPORT_Pets"]);
            customer.RAPPORT_Weather = Util.GetStringDataFrom(dr["RAPPORT_Weather"]);
            customer.RAPPORT_Political = Util.GetStringDataFrom(dr["RAPPORT_Political"]);
            customer.RAPPORT_Important_Date = Util.GetStringDataFrom(dr["RAPPORT_Important_Date"]);
            customer.RAPPORT_Health_Info = Util.GetStringDataFrom(dr["RAPPORT_Health_Info"]);
            customer.Smoker = Util.GetStringDataFrom(dr["Smoker"]);
            customer.Fips = Util.GetStringDataFrom(dr["Fips"]);
            customer.PartA_EffectiveDate = Util.GetNullableDatetimeDataFrom(dr["PartA_EffectiveDate"]);
            customer.PartB_EffectiveDate = Util.GetNullableDatetimeDataFrom(dr["PartB_EffectiveDate"]);
            customer.ContactPreference_Phone = Util.GetNullableIntDataFrom(dr["ContactPreference_Phone"]);
            customer.ContactPreference_Text = Util.GetNullableIntDataFrom(dr["ContactPreference_Text"]);
            customer.ContactPreference_Email = Util.GetNullableIntDataFrom(dr["ContactPreference_Email"]);
            customer.ContactPreference_No_OptIN = Util.GetNullableIntDataFrom(dr["ContactPreference_No_OptIN"]);
            customer.Medicare_Number = Util.GetStringDataFrom(dr["Medicare_Number"]);
            customer.Campaign_ID = Util.GetNullableIntDataFrom(dr["Campaign_ID"]);
            customer.Optout = Util.GetStringDataFrom(dr["Optout"]);
            customer.ReferralID = Util.GetNullableIntDataFrom(dr["ReferralID"]);
            customer.Text_OptIN = Util.GetNullableIntDataFrom(dr["Text_OPTin"]);
            customer.Email_OptIN = Util.GetNullableIntDataFrom(dr["Email_OPTin"]);
            customer.Phone_OptIN = Util.GetNullableIntDataFrom(dr["Phone_OPTin"]);
            customer.LastAgent_ID = Util.GetStringDataFrom(dr["LastAgent_ID"]);
            if (dr.Table.Columns.Contains("LastAgent_Name"))
            {
                customer.LastAgent = Util.GetStringDataFrom(dr["LastAgent_Name"]);
            }
            customer.Medicaid_Number = Util.GetStringDataFrom(dr["Medicaid_Number"]);
            customer.RepName = Util.GetStringDataFrom(dr["RepName"]);
            customer.Rep_Phone = Util.GetStringDataFrom(dr["Rep_Phone"]);
            customer.Rep_Relationship = Util.GetStringDataFrom(dr["Rep_Relationship"]);

            return customer;
        }
    }
}
