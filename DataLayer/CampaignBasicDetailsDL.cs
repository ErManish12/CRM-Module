using CRM.DataLayer.DBOpsHelper;
using CRM.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.DataLayer
{
    public class CampaignBasicDetailsDL
    {
        DBHelper dbHelper = new DBHelper();
        DBParameterCollection paramCollection = new DBParameterCollection();

        public int SaveCampaignBasicDetails(string xmlCampaignBasicDetails, out DataTable response)
        {
            paramCollection.Parameters.Clear();
            DBParameter param = new DBParameter("@pCampaignBasicDetails", xmlCampaignBasicDetails, DbType.Xml);
            paramCollection.Add(param);
            response = dbHelper.ExecuteDataTable("dbo.uspSaveCampaignBasicDetails", paramCollection, CommandType.StoredProcedure);
            int rowCount = Convert.ToInt32(response.Rows[0]["RowCount"]);

            return rowCount;
        }

        public DataTable SearchCampaignBasicDetails(string campaignName, string campaignType, string start_Date)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@Campaign_Name", campaignName, DbType.String));
            paramCollection.Add(new DBParameter("@Campaign_Type", campaignType, DbType.String));
            paramCollection.Add(new DBParameter("@Start_Date", start_Date, DbType.String));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspSearchCampaignBasicDetails", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetCampaignBasicDetails(long campaignID)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@Campaign_ID", campaignID, DbType.Int64));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspFetchCampaignBasicDetails", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetCampaignFilterCriteriaAndCustomerList(long campaignID,string type)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@Campaign_ID", campaignID, DbType.Int64));
            paramCollection.Add(new DBParameter("@Type", type, DbType.String));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspFetchCampaignFilter", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetEmailForCampaign(string campaignType, long campaignID)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@pCampaignType", campaignType, DbType.String));
            paramCollection.Add(new DBParameter("@pCampaignId", campaignID, DbType.Int64));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetEmailForCampaignCustomer", paramCollection, CommandType.StoredProcedure);
            return response;
        }
        //public DataTable GetCampaignCustomerList(long campaignID)
        //{
        //    paramCollection.Parameters.Clear();
        //    paramCollection.Add(new DBParameter("@Campaign_ID", campaignID, DbType.Int64));
        //    DataTable response = dbHelper.ExecuteDataTable("dbo.uspFetchCampaignFilter", paramCollection, CommandType.StoredProcedure);
        //    return response;
        //}

        public bool SaveCampaignFilterCriteria(CampaignFilter filterCriteria, out DataTable response)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pCampaignId", filterCriteria.Campaign_ID, DbType.Int64);
            paramCollection.Add(param1);
            DBParameter param2 = new DBParameter("@pCampaignTable", filterCriteria.Customer_TableName, DbType.String);
            paramCollection.Add(param2);
            DBParameter param3 = new DBParameter("@pState", filterCriteria.Criteria_State, DbType.String);
            if (string.IsNullOrWhiteSpace(filterCriteria.Criteria_State))
                param3.Value = DBNull.Value;
            paramCollection.Add(param3);
            DBParameter param4 = new DBParameter("@pProduct", filterCriteria.Criteria_Product, DbType.String);
            if (string.IsNullOrWhiteSpace(filterCriteria.Criteria_Product))
                param4.Value = DBNull.Value;
            paramCollection.Add(param4);
            DBParameter param5 = new DBParameter("@pDecile", filterCriteria.Criteria_Decile, DbType.String);
            if (string.IsNullOrWhiteSpace(filterCriteria.Criteria_Decile))
                param5.Value = DBNull.Value;
            paramCollection.Add(param5);
            DBParameter param6 = new DBParameter("@pTenure", filterCriteria.Criteria_Tenure, DbType.String);
            if (string.IsNullOrWhiteSpace(filterCriteria.Criteria_Tenure))
                param6.Value = DBNull.Value;
            paramCollection.Add(param6);
            paramCollection.Add(new DBParameter("@pTargetVolume", filterCriteria.TargetVolume, DbType.Int32));
            response = dbHelper.ExecuteDataTable("dbo.uspSaveFilterCustomerCriteria", paramCollection, CommandType.StoredProcedure);

            int rowCount = Convert.ToInt32(response.Rows[0]["RowCount"]);
            return (rowCount > 0);
        }

        public int SaveSampleUpload(DataTable csvUploadData, long campaignId)
        {
            DataTable dtresponse = null;
            int rowCount = 0;
            //paramCollection.Parameters.Clear();
            //paramCollection.Add(new DBParameter("@CsvUploadedData", csvUploadData, SqlDbType.Structured));
            //paramCollection.Add(new DBParameter("@Campaign_ID", campaignId, SqlDbType.BigInt));
            try
            {
                //rowCount = dbHelper.ExecuteNonQuery("dbo.uspSaveCSVSampleUploaded", paramCollection, CommandType.StoredProcedure);

                SqlConnection con = new SqlConnection("Data Source=VC03-B09-DAHC01;Initial Catalog=CRM_DB;User Id=CRM_app_user;Password=Exl@1234$");
                con.Open();
                SqlCommand cmd = new SqlCommand("dbo.uspSaveCSVSampleUploaded", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter s1 = cmd.Parameters.AddWithValue("CsvUploadedData", csvUploadData);
                s1.SqlDbType = SqlDbType.Structured;

                SqlParameter s2 = cmd.Parameters.AddWithValue("Campaign_ID", campaignId);
                s2.SqlDbType = SqlDbType.BigInt;

                rowCount = cmd.ExecuteNonQuery();
                con.Close();

            }
            catch (Exception ex) { string e = ex.Message; }

            //            int rowCount = Convert.ToInt32(dtresponse.Rows[0]["RowCount"]);
            return rowCount;
        }

        public bool csvUpload(StreamReader sr, long campaignId, out DbResponse response)
        {
            DataTable dbResponseTable = new DataTable();
            DataTable dt = ConvertCSVtoDataTable(sr);
            int rowsAffected = SaveSampleUpload(dt, campaignId);
            response = new DbResponse()
            {
                RowCount = rowsAffected,
                //Status = Convert.ToString(dbResponseTable.Rows[0]["Status"])
            };

            return (rowsAffected > 0);
            //var uploadModelList = new List<object>();
            //int i = 0;
            //try {

            //    foreach (DataRow dr in dt.Rows)
            //    {
            //        CampaignCustomer customer = new CampaignCustomer();
            //        customer.Campaign_Id = dr["Campaign_Id"] != DBNull.Value ? Convert.ToInt64(dr["Campaign_Id"]) : (Int64?)null;
            //        customer.Customer_ID = dr["Customer_ID"] != DBNull.Value ? dr["Customer_ID"].ToString() : string.Empty;
            //        customer.Customer_Name = dr["Customer_Name"] != DBNull.Value ? dr["Customer_Name"].ToString() : string.Empty;
            //        customer.Customer_Address1 = dr["Customer_Address1"] != DBNull.Value ? dr["Customer_Address1"].ToString() : string.Empty;
            //        customer.Customer_City = dr["Customer_City"] != DBNull.Value ? dr["Customer_City"].ToString() : string.Empty;
            //        customer.Customer_State = dr["Customer_State"] != DBNull.Value ? dr["Customer_State"].ToString() : string.Empty;
            //        customer.Customer_Zipcode = dr["Customer_Zipcode"] != DBNull.Value ? Convert.ToInt32(dr["Customer_Zipcode"]) : (Int32?)null;
            //        customer.Customer_Phone = dr["Customer_Phone"] != DBNull.Value ? Convert.ToInt64(dr["Customer_Phone"]) : (Int64?)null;
            //        customer.Customer_Email = dr["Customer_Email"] != DBNull.Value ? dr["Customer_Email"].ToString() : string.Empty;
            //        customer.Customer_Type = dr["Customer_Type"] != DBNull.Value ? dr["Customer_Type"].ToString() : string.Empty;
            //        customer.OptIn = dr["OptIn"] != DBNull.Value ? dr["OptIn"].ToString() : string.Empty;
            //        customer.Product = dr["Product"] != DBNull.Value ? dr["Product"].ToString() : string.Empty;
            //        customer.Decile = dr["Decile"] != DBNull.Value ? Convert.ToInt64(dr["Decile"]) : (Int64?)null;
            //        customer.Tenure = dr["Tenure"] != DBNull.Value ? dr["Tenure"].ToString() : string.Empty;

            //        var err = validationCheck(customer);
            //        if (err.Error != "" || err.Error != null) { }
            //        else
            //        {
            //            var jsSerializer = new JavaScriptSerializer();
            //            var serialized = jsSerializer.Serialize(customer);
            //            uploadModelList.Add(serialized);
            //        }
            //    }

            //} catch (Exception ex) { }

            //return uploadModelList;
        }

        public CampaignCustomer validationCheck(CampaignCustomer cc)
        {
            try
            {

            }
            catch (Exception ex) { }

            return cc;
        }

        public static DataTable ConvertCSVtoDataTable(StreamReader sr)
        {
            DataTable dt = new DataTable();

            string[] headers = sr.ReadLine().Split(',');
            foreach (string header in headers)
            {
                dt.Columns.Add(header);
            }
            while (!sr.EndOfStream)
            {
                string[] rows = sr.ReadLine().Split(',');
                DataRow dr = dt.NewRow();
                for (int i = 0; i < headers.Length; i++)
                {
                    dr[i] = rows[i];
                }
                dt.Rows.Add(dr);
            }

            return dt;
        }

        public static DataTable ConvertCSVtoDataTable1(StreamReader reader)
        {
            DataTable dt = new DataTable();
            try
            {
                dt.Columns.Add("Customer_ID", typeof(String));
                dt.Columns.Add("Customer_Name", typeof(String));
                dt.Columns.Add("Customer_Address1", typeof(String));
                dt.Columns.Add("Customer_City", typeof(String));
                dt.Columns.Add("Customer_State", typeof(String));
                dt.Columns.Add("Customer_Zipcode", typeof(Int32));
                dt.Columns.Add("Customer_Phone", typeof(Int64));
                dt.Columns.Add("Customer_Email", typeof(String));
                dt.Columns.Add("Customer_Type", typeof(String));
                dt.Columns.Add("OptIn", typeof(String));
                dt.Columns.Add("Product", typeof(String));
                dt.Columns.Add("Decile", typeof(Int64));
                dt.Columns.Add("Tenure", typeof(String));

                string row = string.Empty;
                int index = 0;
                while (!reader.EndOfStream)
                {
                    if (index != 0)
                    {
                        row = reader.ReadLine();
                        string[] columnArray = row.Split(',');
                        dt.Rows.Add(columnArray);
                    }
                }
            }
            catch (Exception ex) { }
            return dt;
        }
        public int SaveCampaignFilterCriteria(long campaignId)
        {
            int rowCount = 0;
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@CampaignId", campaignId, DbType.Int64));
            rowCount = dbHelper.ExecuteNonQuery("dbo.uspSaveCampaignCustomerList", paramCollection, CommandType.StoredProcedure);

            return rowCount;
        }
    }
}
