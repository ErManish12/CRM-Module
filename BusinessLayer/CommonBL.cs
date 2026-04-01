using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using CRM.Common;
using CRM.DataLayer;
using CRM.Models;

namespace CRM.BusinessLayer
{
    public class CommonBL
    {
        CommonDL objDL;

        public CommonBL()
        {
            objDL = new CommonDL();
        }

        public DashboardStats GetStatsForAgent(int agentID)
        {
            DataSet ds = objDL.GetStatsForAgent(agentID);
            DashboardStats retVal = convertTo(ds);
            return retVal;
        }

        public List<LookupData> GetLookupData(LookupData lookup)
        {
            DataTable dt = objDL.GetLookupData(lookup.DataGroup, lookup.CodeVal, lookup.TxtVal, lookup.ModuleName, lookup.FieldName, true, true);
            List<LookupData> lstData = new List<LookupData>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    int __id = Convert.ToInt32(dr["Id"]);
                    string __dataGroup = Convert.ToString(dr["DataGroup"]);
                    string __codeVal = Convert.ToString(dr["CodeVal"]);
                    string __txtVal = Convert.ToString(dr["TxtVal"]);
                    string __moduleName = Convert.ToString(dr["ModuleName"]);
                    string __fieldName = Convert.ToString(dr["FieldName"]);
                    int __sortOrder = Convert.ToInt32(dr["SortOrder"]);
                    bool __active = Convert.ToBoolean(dr["Active"]);
                    lstData.Add(new LookupData() { Id = __id, DataGroup = __dataGroup, CodeVal = __codeVal, TxtVal = __txtVal, ModuleName = __moduleName, FieldName = __fieldName, SortOrder = __sortOrder, Active = __active });
                }
            }

            return lstData;
        }

        public List<KeyValuePair<int, string>> GetPlans(SearchParamsForPlan searchParamsForPlans)
        {
            DataTable dt = objDL.GetPlans(searchParamsForPlans.ColumnNames, searchParamsForPlans.PlanID, searchParamsForPlans.PlanIDs, searchParamsForPlans.PlanName,
                searchParamsForPlans.Product, searchParamsForPlans.ContractNumber, searchParamsForPlans.PBPNumber);

            List<KeyValuePair<int, string>> lstPlanNames = new List<KeyValuePair<int, string>>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    int id = Convert.ToInt32(dr["Id"]);
                    string value = Convert.ToString(dr["PlanName"]);
                    lstPlanNames.Add(new KeyValuePair<int, string>(id, value));
                }
            }

            return lstPlanNames;
        }

        public List<PlanMaster> GetPlansWithDetails(SearchParamsForPlan searchParamsForPlans)
        {
            DataTable dt = objDL.GetPlans(searchParamsForPlans.ColumnNames, searchParamsForPlans.PlanID, searchParamsForPlans.PlanIDs, searchParamsForPlans.PlanName,
                searchParamsForPlans.Product, searchParamsForPlans.ContractNumber, searchParamsForPlans.PBPNumber);

            List<PlanMaster> listOfPlans = new List<PlanMaster>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    PlanMaster planDetails = new PlanMaster();
                    if (dt.Columns.Contains("PlanId"))
                        planDetails.PlanID = Convert.ToInt32(dr["PlanId"]);
                    if (dt.Columns.Contains("PlanName"))
                        planDetails.PlanName = Convert.ToString(dr["PlanName"]);
                    if (dt.Columns.Contains("Product"))
                        planDetails.Product = Convert.ToString(dr["Product"]);
                    if (dt.Columns.Contains("ContractNumber"))
                        planDetails.ContractNumber = Convert.ToString(dr["ContractNumber"]);
                    if (dt.Columns.Contains("PBPNumber"))
                        planDetails.PBPNumber = Convert.ToString(dr["PBPNumber"]);
                    if (dt.Columns.Contains("PlanType"))
                        planDetails.PlanType = Convert.ToString(dr["PlanType"]);
                    if (dt.Columns.Contains("PolicyType"))
                        planDetails.PolicyType = Convert.ToString(dr["PolicyType"]);
                    if (dt.Columns.Contains("Carrier"))
                        planDetails.Carrier = Convert.ToString(dr["Carrier"]);
                    if (dt.Columns.Contains("Rate"))
                        planDetails.Rate = Convert.ToDecimal(dr["Rate"]);
                    if (dt.Columns.Contains("Coverage"))
                        planDetails.Coverage = Convert.ToDecimal(dr["Coverage"]);

                    listOfPlans.Add(planDetails);
                }
            }

            return listOfPlans;
        }

        public PlanMaster GetPlanDetails(SearchParamsForPlan searchParamsForPlans)
        {
            DataTable dt = objDL.GetPlans(searchParamsForPlans.ColumnNames, searchParamsForPlans.PlanID, searchParamsForPlans.PlanIDs, searchParamsForPlans.PlanName,
                searchParamsForPlans.Product, searchParamsForPlans.ContractNumber, searchParamsForPlans.PBPNumber);

            PlanMaster planDetails = new PlanMaster();
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                planDetails.PlanID = searchParamsForPlans.PlanID;
                if (dt.Columns.Contains("PlanName"))
                    planDetails.PlanName = Convert.ToString(dr["PlanName"]);
                if (dt.Columns.Contains("Product"))
                    planDetails.Product = Convert.ToString(dr["Product"]);
                if (dt.Columns.Contains("ContractNumber"))
                    planDetails.ContractNumber = Convert.ToString(dr["ContractNumber"]);
                if (dt.Columns.Contains("PBPNumber"))
                    planDetails.PBPNumber = Convert.ToString(dr["PBPNumber"]);
                if (dt.Columns.Contains("PlanType"))
                    planDetails.PlanType = Convert.ToString(dr["PlanType"]);
                if (dt.Columns.Contains("PolicyType"))
                    planDetails.PolicyType = Convert.ToString(dr["PolicyType"]);
                if (dt.Columns.Contains("Carrier"))
                    planDetails.Carrier = Convert.ToString(dr["Carrier"]);
                if (dt.Columns.Contains("Rate"))
                    planDetails.Rate = Convert.ToDecimal(dr["Rate"]);
                if (dt.Columns.Contains("Coverage"))
                    planDetails.Coverage = Convert.ToDecimal(dr["Coverage"]);
            }

            return planDetails;
        }

        public List<ZipInfo> GetZipInfo(int zipCode, bool bringJustTopOne)
        {
            List<ZipInfo> listOfZipInfo = new List<ZipInfo>();
            DataTable dt = objDL.GetZipInfo(zipCode, bringJustTopOne);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow dr = dt.Rows[i];
                listOfZipInfo.Add(new ZipInfo
                {
                    StateShort = Convert.ToString(dr["State_Short"]),
                    StateFull = Convert.ToString(dr["State_Full"]),
                    City = Convert.ToString(dr["CapitalCity"]),
                    ZipCode = zipCode,
                    ZipRange_From = Convert.ToInt32(dr["ZipRange_From"]),
                    ZipRange_To = Convert.ToInt32(dr["ZipRange_To"]),
                    Country = "US"
                });
            }

            return listOfZipInfo;
        }

        public List<ZipInfo> GetStateInfo()
        {
            List<ZipInfo> listOfZipInfo = new List<ZipInfo>();
            DataTable dt = objDL.GetStateInfo();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow dr = dt.Rows[i];
                listOfZipInfo.Add(new ZipInfo
                {
                    StateShort = Convert.ToString(dr["State_Short"]),
                    StateFull = Convert.ToString(dr["State_Full"]),
                });
            }

            return listOfZipInfo;
        }

        public List<CampaignDetails> GetAllCampaigns(List<SearchParams> searchParams)
        {
            string __group = Constants.GROUP_CODE2TABLE;
            string __code = Constants.CODE_CAMPAIGNDETAILS;
            string __orderColumn = string.Empty;
            int __limit = 10;
            string __sortDirection = string.Empty;
            int __start = 0;
            string __xmlSearchParams = Util.ObjectToXMLGeneric(searchParams);
            bool __needPaging = false;

            DataTable dt = objDL.GetSearchData(__group, __code, __orderColumn, __limit, __sortDirection, __start, __xmlSearchParams, __needPaging);

            List<CampaignDetails> lst = new List<CampaignDetails>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    CampaignDetails campaign = convertTo(dr);
                    lst.Add(campaign);
                }
            }

            return lst;
        }

        public List<UserProfile> GetUserInfo(int? agentId, string whereClause)
        {
            DataTable dt = objDL.GetUserInfo(agentId, whereClause);

            List<UserProfile> lst = new List<UserProfile>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    UserProfile user = convertToUserProfile(dr);
                    lst.Add(user);
                }
            }

            return lst;
        }

        private CampaignDetails convertTo(DataRow dr)
        {
            CampaignDetails retVal = new CampaignDetails()
            {
                ID = Convert.ToInt32(dr["ID"]),
                Campaign_ID = Convert.ToInt32(dr["Campaign_ID"]),
                Source_TFN = long.Parse(Convert.ToString(dr["Source_TFN"])),
                Source_Campaign = Convert.ToString(dr["Source_Campaign"]),
                Source_Affiliate = Convert.ToString(dr["Source_Affiliate"]),
                Source_MediaChannel = Convert.ToString(dr["Source_MediaChannel"]),
                Launch_Date = Convert.ToDateTime(dr["Launch_Date"]),
                End_Date = Convert.ToDateTime(dr["End_Date"])
            };
            return retVal;
        }

        private UserProfile convertToUserProfile(DataRow dr)
        {
            UserProfile retVal = new UserProfile()
            {
                UserId = Convert.ToString(dr["Agent_ID"]),
                FirstName = Convert.ToString(dr["FirstName"]),
                MiddleName = Convert.ToString(dr["MiddleName"]),
                LastName = Convert.ToString(dr["LastName"]),
                EmailId = Convert.ToString(dr["Email"]),
                UserType = Convert.ToString(dr["UserType"]),
                Active = Convert.ToBoolean(dr["Active"])
            };
            return retVal;
        }

        private DashboardStats convertTo(DataSet ds)
        {
            DataTable statsOverall = ds.Tables[0];
            DataTable statsYTD = ds.Tables[1];
            DataTable statsMTD = ds.Tables[2];
            DataTable statsLast7days = ds.Tables[3];
            DataTable statsLast3days = ds.Tables[4];
            DataTable statsToday = ds.Tables[5];
            DashboardStats retVal = new DashboardStats()
            {
                TotalCalls = Convert.ToInt32(statsOverall.Rows[0]["Total_Submissions"]),
                TotalSalesCalls = Convert.ToInt32(statsOverall.Rows[0]["Calls_Handled"]),
                ConversionRatio = float.Parse(Convert.ToString(statsOverall.Rows[0]["Conversion_Rate"])),

                TotalCalls_YTD = Convert.ToInt32(statsYTD.Rows[0]["Total_Submissions_YTD"]),
                TotalSalesCalls_YTD = Convert.ToInt32(statsYTD.Rows[0]["Calls_Handled_YTD"]),
                ConversionRatio_YTD = float.Parse(Convert.ToString(statsYTD.Rows[0]["Conversion_Rate_YTD"])),
                MA_YTD = Convert.ToInt32(statsYTD.Rows[0]["MA_YTD"]),
                MS_YTD = Convert.ToInt32(statsYTD.Rows[0]["MS_YTD"]),
                PDP_YTD = Convert.ToInt32(statsYTD.Rows[0]["PDP_YTD"]),
                ANC_YTD = Convert.ToInt32(statsYTD.Rows[0]["ANC_YTD"]),

                TotalCalls_MTD = Convert.ToInt32(statsMTD.Rows[0]["Total_Submissions_MTD"]),
                TotalSalesCalls_MTD = Convert.ToInt32(statsMTD.Rows[0]["Calls_Handled_MTD"]),
                ConversionRatio_MTD = float.Parse(Convert.ToString(statsMTD.Rows[0]["Conversion_Rate_MTD"])),
                MA_MTD = Convert.ToInt32(statsMTD.Rows[0]["MA_MTD"]),
                MS_MTD = Convert.ToInt32(statsMTD.Rows[0]["MS_MTD"]),
                PDP_MTD = Convert.ToInt32(statsMTD.Rows[0]["PDP_MTD"]),
                ANC_MTD = Convert.ToInt32(statsMTD.Rows[0]["ANC_MTD"]),

                TotalCalls_Last7days = Convert.ToInt32(statsLast7days.Rows[0]["Total_Submissions_Last7days"]),
                TotalSalesCalls_Last7days = Convert.ToInt32(statsLast7days.Rows[0]["Calls_Handled_Last7days"]),
                ConversionRatio_Last7days = float.Parse(Convert.ToString(statsLast7days.Rows[0]["Conversion_Rate_Last7days"])),
                MA_Last7days = Convert.ToInt32(statsLast7days.Rows[0]["MA_Last7days"]),
                MS_Last7days = Convert.ToInt32(statsLast7days.Rows[0]["MS_Last7days"]),
                PDP_Last7days = Convert.ToInt32(statsLast7days.Rows[0]["PDP_Last7days"]),
                ANC_Last7days = Convert.ToInt32(statsLast7days.Rows[0]["ANC_Last7days"]),

                TotalCalls_Last3days = Convert.ToInt32(statsLast3days.Rows[0]["Total_Submissions_Last3days"]),
                TotalSalesCalls_Last3days = Convert.ToInt32(statsLast3days.Rows[0]["Calls_Handled_Last3days"]),
                ConversionRatio_Last3days = float.Parse(Convert.ToString(statsLast3days.Rows[0]["Conversion_Rate_Last3days"])),
                MA_Last3days = Convert.ToInt32(statsLast3days.Rows[0]["MA_Last3days"]),
                MS_Last3days = Convert.ToInt32(statsLast3days.Rows[0]["MS_Last3days"]),
                PDP_Last3days = Convert.ToInt32(statsLast3days.Rows[0]["PDP_Last3days"]),
                ANC_Last3days = Convert.ToInt32(statsLast3days.Rows[0]["ANC_Last3days"]),

                TotalCalls_Today = Convert.ToInt32(statsToday.Rows[0]["Total_Submissions_Today"]),
                TotalSalesCalls_Today = Convert.ToInt32(statsToday.Rows[0]["Calls_Handled_Today"]),
                ConversionRatio_Today = float.Parse(Convert.ToString(statsToday.Rows[0]["Conversion_Rate_Today"])),
                MA_Today = Convert.ToInt32(statsToday.Rows[0]["MA_Today"]),
                MS_Today = Convert.ToInt32(statsToday.Rows[0]["MS_Today"]),
                PDP_Today = Convert.ToInt32(statsToday.Rows[0]["PDP_Today"]),
                ANC_Today = Convert.ToInt32(statsToday.Rows[0]["ANC_Today"])
            };

            return retVal;
        }
        public string GetEmailTemplate(string campaignType)
        {
            return objDL.GetEmailTemplate(campaignType);
        }

        public List<SelectListItem> GetProvider(int dropId)
        {
            List<ZipInfo> listOfZipInfo = new List<ZipInfo>();
            DataTable dt = objDL.GetProviderList(dropId);

            List<SelectListItem> lstData = new List<SelectListItem>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    string __id = Convert.ToString(dr["ID"]);
                    string __dataGroup = Convert.ToString(dr["Desc"]);
                    lstData.Add(new SelectListItem() { Value = __id, Text = __dataGroup});
                }
            }
            return lstData;
        }
    }
}
