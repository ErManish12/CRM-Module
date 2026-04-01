using CRM.DataLayer.DBOpsHelper;
using System;
using System.Data;

namespace CRM.DataLayer
{
    public class ScheduledCallbacksDL
    {
        DBHelper dbHelper = new DBHelper();
        DBParameterCollection paramCollection = new DBParameterCollection();

        public int SaveCallbackPrerequisiteInfo(string[] prerequisites, out DataTable response)
        {
            bool isNewLead = false;
            int custDetailID=-1, planID=-1, agentID=-1;
            int? custLeadID=null;
            long? sourceTFN = null;
            if (prerequisites.Length > 0)
                custDetailID = Convert.ToInt32(prerequisites[0]);
            if (prerequisites.Length > 1)
                isNewLead = Convert.ToBoolean(prerequisites[1]);
            if (prerequisites.Length > 2 && prerequisites[2] != "")
                custLeadID = Convert.ToInt32(prerequisites[2]);
            if (prerequisites.Length > 3)
                sourceTFN = long.Parse(prerequisites[3]);
            if (prerequisites.Length > 4)
                planID = Convert.ToInt32(prerequisites[4]);
            if (prerequisites.Length > 5)
                agentID = Convert.ToInt32(prerequisites[5]);

            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pCustDetail_ID", custDetailID, DbType.Int32);
            paramCollection.Add(param1);
            DBParameter param2 = new DBParameter("@pIsNewLead", isNewLead, DbType.Boolean);
            paramCollection.Add(param2);
            DBParameter param3 = null;
            if (custLeadID != null)
                param3 = new DBParameter("@pCustLead_ID", custLeadID, DbType.Int32);
            else
                param3 = new DBParameter("@pCustLead_ID", DBNull.Value);
            paramCollection.Add(param3);
            DBParameter param4 = new DBParameter("@pSource_TFN", sourceTFN, DbType.Int64);
            paramCollection.Add(param4);
            DBParameter param5 = new DBParameter("@pPlanID", planID, DbType.Int32);
            paramCollection.Add(param5);
            DBParameter param6 = new DBParameter("@pAgentID", agentID, DbType.Int32);
            paramCollection.Add(param6);
            response = dbHelper.ExecuteDataTable("dbo.uspSavePrerequisitesForCallback", paramCollection, CommandType.StoredProcedure);
            int rowCount = Convert.ToInt32(response.Rows.Count);

            return rowCount;
        }

        public int SaveScheduledCallbacks(string xmlScheduledCallbacks, out DataTable response)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pScheduledCallbacksDetails", xmlScheduledCallbacks, DbType.Xml);
            paramCollection.Add(param1);
            response = dbHelper.ExecuteDataTable("dbo.uspSaveScheduledCallbacks", paramCollection, CommandType.StoredProcedure);
            int rowCount = Convert.ToInt32(response.Rows.Count);

            return rowCount;
        }

        public DataTable GetSearchData(string orderColumn, int limit, string sortDirection, int start, string xmlSearchParams, bool needPaging)
        {
            paramCollection.Parameters.Clear();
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
            DataTable retVal = dbHelper.ExecuteDataTable("dbo.uspGetCallbackData", paramCollection, CommandType.StoredProcedure);
            return retVal;
        }
    }
}
