using CRM.Common;
using CRM.DataLayer;
using CRM.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CRM.BusinessLayer
{
    public class CampaignBasicDetailsBL
    {
        CommonDL objCommon = new CommonDL();
        CampaignBasicDetailsDL objDL = new CampaignBasicDetailsDL();
        public bool SaveCampaignBasicDetails(CampaignBasicDetails campaign, out DbResponse response)
        {
            string __xmlCampaignBasicDetails = Util.ObjectToXMLGeneric(campaign);
            DataTable dbResponseTable = new DataTable();
            int rowsAffected = objDL.SaveCampaignBasicDetails(__xmlCampaignBasicDetails, out dbResponseTable);
            response = new DbResponse() { RowCount = rowsAffected, Status = Convert.ToString(dbResponseTable.Rows[0]["Status"]), Description = Convert.ToString(dbResponseTable.Rows[0]["Description"]) };

            return (rowsAffected > 0);
        }
        public List<CampaignBasicDetails> SearchCampaignBasicDetails(string campaignName, string campaignType, string start_Date)
        {
            DataTable dbResponseTable = new DataTable();
            List<CampaignBasicDetails> lstCampaignBasicDetails = new List<CampaignBasicDetails>();
            dbResponseTable = objDL.SearchCampaignBasicDetails(campaignName, campaignType, start_Date);
            if (dbResponseTable != null && dbResponseTable.Rows.Count > 0)
            {
                for (int i = 0; i < dbResponseTable.Rows.Count; i++)
                {
                    DataRow dr = dbResponseTable.Rows[i];
                    lstCampaignBasicDetails.Add(new CampaignBasicDetails
                    {
                        Campaign_ID = Convert.ToInt64(dr["Campaign_ID"]),
                        Campaign_Name = Convert.ToString(dr["Campaign_Name"]),
                        Campaign_Type = Convert.ToString(dr["Campaign_Type"]),
                        Campaign_Type_Code = Convert.ToString(dr["Campaign_Type_Code"]),
                        Wave = Convert.ToString(dr["Wave"]),
                        Start_Date = Convert.ToDateTime(dr["Start_Date"]),
                        Project_Owner = Convert.ToString(dr["Project_Owner"]),
                        Stakeholder = Convert.ToString(dr["Stakeholder"]),
                        Sample_Selection = Convert.ToString(dr["Sample_Selection"]),
                    });
                }
            }

            return lstCampaignBasicDetails;
        }

        public CampaignBasicDetails GetCampaignBasicDetails(long campaignID)
        {
            DataTable dbResponseTable = new DataTable();
            CampaignBasicDetails campaignBasicDetails = null;
            dbResponseTable = objDL.GetCampaignBasicDetails(campaignID);
            if (dbResponseTable != null && dbResponseTable.Rows.Count > 0)
            {
                for (int i = 0; i < dbResponseTable.Rows.Count; i++)
                {
                    DataRow dr = dbResponseTable.Rows[i];
                    campaignBasicDetails = new CampaignBasicDetails
                    {
                        Campaign_ID = Convert.ToInt64(dr["Campaign_ID"]),
                        Campaign_Name = Convert.ToString(dr["Campaign_Name"]),
                        Campaign_Type = Convert.ToString(dr["Campaign_Type"]),
                        Campaign_Brand = Convert.ToString(dr["Campaign_Brand"]),
                        Wave = Convert.ToString(dr["Wave"]),
                        Start_Date = Convert.ToDateTime(dr["Start_Date"]),
                        Project_Owner = Convert.ToString(dr["Project_Owner"]),
                        Stakeholder = Convert.ToString(dr["Stakeholder"]),
                        Sample_Selection = Convert.ToString(dr["Sample_Selection"]),
                        Campaign_Recurrence_Type = Convert.ToString(dr["Campaign_Recurrence_Type"]),
                        Campaign_Recurrence_Pattern = Convert.ToString(dr["Campaign_Recurrence_Pattern"]),
                        ExpiryDate = Convert.ToDateTime(dr["ExpiryDate"])
                    };
                }
            }

            return campaignBasicDetails;
        }
        public CampaignFilter GetCampaignFilterCriteria(long campaignID, string type)
        {
            DataTable dbResponseDataTable = new DataTable();
            CampaignFilter campaignFilter = null;
            dbResponseDataTable = objDL.GetCampaignFilterCriteriaAndCustomerList(campaignID, type);
            if (dbResponseDataTable != null && dbResponseDataTable.Rows.Count > 0)
            {
                DataRow dr = dbResponseDataTable.Rows[0];
                campaignFilter = new CampaignFilter
                {
                    CampFilter_ID = Convert.ToInt64(dr["CampFilter_ID"]),
                    Campaign_ID = Convert.ToInt64(dr["Campaign_ID"]),
                    Sample_Selection = Convert.ToString(dr["Sample_Selection"]),
                    Criteria_State = Convert.ToString(dr["Criteria_State"]),
                    Criteria_Product = Convert.ToString(dr["Criteria_Product"]),
                    Criteria_Decile = Convert.ToString(dr["Criteria_Decile"]),
                    Criteria_Tenure = Convert.ToString(dr["Criteria_Tenure"]),
                    Customer_TableName = Convert.ToString(dr["Customer_TableName"]),
                    TargetVolume = Convert.ToString(dr["TargetVolume"])

                };
            }

            return campaignFilter;
        }
        public List<CampaignCustomer> GetCampaignCustomerList(long campaignID)
        {
            DataTable dbResponseDataTable = new DataTable();
            List<CampaignCustomer> CampaignCustomerList = null;
            dbResponseDataTable = objDL.GetCampaignFilterCriteriaAndCustomerList(campaignID, "customer_list");
            if (dbResponseDataTable != null && dbResponseDataTable.Rows.Count > 0)
            {
                CampaignCustomerList = new List<CampaignCustomer>();
                for (int i = 0; i < dbResponseDataTable.Rows.Count; i++)
                {
                    DataRow dr = dbResponseDataTable.Rows[i];
                    CampaignCustomerList.Add(new CampaignCustomer
                    {
                        //Campaign_Type = Convert.ToString(dr["Campaign_Type"]),
                        Campaign_ID = Convert.ToInt64(dr["Campaign_ID"]),
                        Customer_ID = Convert.ToString(dr["Customer_ID"]),
                        Customer_Name = Convert.ToString(dr["Customer_Name"]),
                        Customer_Address1 = Convert.ToString(dr["Customer_Address1"]),
                        Customer_City = Convert.ToString(dr["Customer_City"]),
                        Customer_State = Convert.ToString(dr["Customer_State"]),
                        Customer_Zipcode = Convert.ToInt32(dr["Customer_Zipcode"]),
                        Customer_Phone = Convert.ToInt64(dr["Customer_Phone"]),
                        Customer_Email = Convert.ToString(dr["Customer_Email"]),
                        Customer_Type = Convert.ToString(dr["Customer_Type"]),
                        OptIn = Convert.ToString(dr["OptIn"]),
                        Product = Convert.ToString(dr["Product"]),
                        Decile = Convert.ToInt64(dr["Decile"]),
                        Tenure = Convert.ToString(dr["Tenure"]),
                        CustomerTypeText = Convert.ToString(dr["CustomerTypeText"]),
                        // Uploaded_On = Convert.ToDateTime(dr["Uploaded_On"]),

                    }); ;
                }

            }
            return CampaignCustomerList;
        }

        public CampaignEmail GetEmailForCampaign(string campaignType, long campaignID)
        {
            DataTable dbResponseDataTable = new DataTable();
            dbResponseDataTable = objDL.GetEmailForCampaign(campaignType, campaignID);
            CampaignEmail campaignEmail = null;
            if (dbResponseDataTable.Rows.Count > 0)
            {
                campaignEmail = new CampaignEmail()
                {
                    Campaign_ID = campaignID,
                    MailBody = Convert.ToString(dbResponseDataTable.Rows[0]["MailBody"]),
                    Brand = Convert.ToString(dbResponseDataTable.Rows[0]["Brand"]),
                };
            }
            return campaignEmail;
        }

        public bool SaveCampaignFilterCriteria(CampaignFilter filterCriteria)
        {
            DataTable dbResponseTable = new DataTable();
            bool rowaffected = objDL.SaveCampaignFilterCriteria(filterCriteria, out dbResponseTable);
            return rowaffected;
        }

        public int UploadCsvData(StreamReader reader, long campaignId)
        {
            return objCommon.SaveSampleUpload(reader, campaignId);
        }
        public int SaveCampaignFilterCriteria(long campaignId)
        {
            return objDL.SaveCampaignFilterCriteria(campaignId);
        }
    }
}
