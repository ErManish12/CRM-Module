using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CRM.DataLayer.DBOpsHelper;
using System.Data.SqlClient;
using System.IO;

namespace CRM.DataLayer
{
    public class CommonDL
    {
        DBHelper dbHelper = new DBHelper();
        DBParameterCollection paramCollection = new DBParameterCollection();

        public DataTable GetLookupData(string _dataGroup, string _codeVal, string _txtVal, string _moduleName, string _fieldName, bool _active, bool _sort)
        {
            string spName = "dbo.uspGetLookupData";

            if (_dataGroup == "CAMPAIGNTBLNM" || _dataGroup == "CMPGNREC")
                spName = "dbo.uspGetLookupDataCustomerTable";

            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pDataGroup", _dataGroup ?? string.Empty, DbType.String);
            paramCollection.Add(param1);
            DBParameter param2 = new DBParameter("@pCodeVal", _codeVal ?? string.Empty, DbType.String);
            paramCollection.Add(param2);
            DBParameter param3 = new DBParameter("@pTxtVal", _txtVal ?? string.Empty, DbType.String);
            paramCollection.Add(param3);
            DBParameter param4 = new DBParameter("@pModuleName", _moduleName ?? string.Empty, DbType.String);
            paramCollection.Add(param4);
            DBParameter param5 = new DBParameter("@pFieldName", _fieldName ?? string.Empty, DbType.String);
            paramCollection.Add(param5);
            DBParameter param6 = new DBParameter("@pActive", _active, DbType.Boolean);
            paramCollection.Add(param6);
            DBParameter param7 = new DBParameter("@pSortData", _sort, DbType.Boolean);
            paramCollection.Add(param7);
            DataTable retVal = dbHelper.ExecuteDataTable(spName, paramCollection, CommandType.StoredProcedure);
            return retVal;
        }

        public DataSet GetStatsForAgent(int agentID)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pAgentID", agentID, DbType.String);
            paramCollection.Add(param1);
            DataSet retVal = dbHelper.ExecuteDataSet("dbo.uspGetLandingPageStatsForAgent", paramCollection, CommandType.StoredProcedure);
            return retVal;
        }

        public DataTable GetSearchData(string group, string code, string orderColumn, int limit, string sortDirection, int start, string xmlSearchParams, bool needPaging)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pGroup", group, DbType.String);
            paramCollection.Add(param1);
            DBParameter param2 = new DBParameter("@pCode", code, DbType.String);
            paramCollection.Add(param2);
            DBParameter param3 = new DBParameter("@pOrderColumn", orderColumn, DbType.String);
            paramCollection.Add(param3);
            DBParameter param4 = new DBParameter("@pLimit", limit, DbType.Int32);
            paramCollection.Add(param4);
            DBParameter param5 = new DBParameter("@pOrderDir", sortDirection, DbType.String);
            paramCollection.Add(param5);
            DBParameter param6 = new DBParameter("@pStart", start, DbType.Int32);
            paramCollection.Add(param6);
            DBParameter param7 = new DBParameter("@pSearchKey", xmlSearchParams, DbType.Xml);
            paramCollection.Add(param7);
            DBParameter param8 = new DBParameter("@pNeedPaging", needPaging, DbType.Int32);
            paramCollection.Add(param8);
            DataTable retVal = dbHelper.ExecuteDataTable("dbo.uspGetTableData", paramCollection, CommandType.StoredProcedure);
            return retVal;
        }

        public DataTable GetSearchData(int custDetailId)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pCustDetailID", custDetailId, DbType.Int32);
            paramCollection.Add(param1);
            DataTable retVal = dbHelper.ExecuteDataTable("dbo.uspFetchCustomerDetailsByCustDetailID", paramCollection, CommandType.StoredProcedure);
            return retVal;
        }

        public DataTable GetPlans(string columnNames, int planID, string planIDs, string planName, string product, string contractNumber, string pbpNumber)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pColumnNames", columnNames);
            paramCollection.Add(param1);
            DBParameter param2 = new DBParameter("@pPlanID", planID, DbType.Int32);
            paramCollection.Add(param2);
            DBParameter param3 = new DBParameter("@pPlanIDs", planIDs);
            paramCollection.Add(param3);
            DBParameter param4 = new DBParameter("@pPlanName", planName);
            paramCollection.Add(param4);
            DBParameter param5 = new DBParameter("@pProduct", product);
            paramCollection.Add(param5);
            DBParameter param6 = new DBParameter("@pContractNumber", contractNumber);
            paramCollection.Add(param6);
            DBParameter param7 = new DBParameter("@pPBPnumber", pbpNumber);
            paramCollection.Add(param7);
            DataTable retVal = dbHelper.ExecuteDataTable("dbo.uspFetchPlans", paramCollection, CommandType.StoredProcedure);
            return retVal;
        }

        public DataTable GetZipInfo(int zipCode, bool bringJustTopOne)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pZipCode", zipCode, DbType.Int32);
            paramCollection.Add(param1);
            DBParameter param2 = new DBParameter("@pTopOneResult", bringJustTopOne, DbType.Boolean);
            paramCollection.Add(param2);
            DataTable retVal = dbHelper.ExecuteDataTable("dbo.uspGetZipInfo", paramCollection, CommandType.StoredProcedure);
            return retVal;
        }

        public DataTable GetStateInfo()
        {
            DataTable retVal = dbHelper.ExecuteDataTable("dbo.uspGetStateInfo", "", CommandType.StoredProcedure);
            return retVal;
        }

        public string GetEmailTemplate(string campaignType)
        {
            paramCollection.Parameters.Clear();            
            paramCollection.Add(new DBParameter("@Campaign_Type", campaignType, DbType.String));
            object response = dbHelper.ExecuteScalar("dbo.uspFetchEmailTemplate", paramCollection, CommandType.StoredProcedure);
            return Convert.ToString(response);
        }


        public int SaveSampleUpload(StreamReader sr, long campaignId)
        {
            int rowCount = 0;
            try
            {
                DataTable csvUploadData = ConvertCSVtoDataTable(sr);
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
            return rowCount;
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

        public DataTable GetUserInfo(int? agentId, string whereClause)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pAgentID", Convert.ToString(agentId));
            if (agentId is null)
                param1.Value = DBNull.Value;
            paramCollection.Add(param1);
            DBParameter param2 = new DBParameter("@pWhere", whereClause);
            if (string.IsNullOrWhiteSpace(whereClause))
                param2.Value = DBNull.Value;
            paramCollection.Add(param2);
            DataTable retVal = dbHelper.ExecuteDataTable("dbo.uspGetAgentInfo", paramCollection, CommandType.StoredProcedure);
            return retVal;
        }

        public DataTable GetProviderList(int dataID)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@ProviderMasterTypeID", dataID, DbType.Int32);
            paramCollection.Add(param1);
            DataTable retVal = dbHelper.ExecuteDataTable("dbo.uspProvider_GetProviderMasterList", paramCollection, CommandType.StoredProcedure);
            return retVal;
        }
    }
}
