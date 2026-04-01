using CRM.DataLayer.DBOpsHelper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.DataLayer
{
    public class CallInteractionsDL
    {
        DBHelper dbHelper = new DBHelper();
        DBParameterCollection paramCollection = new DBParameterCollection();

        public DataTable GetAnyByLead(int custLeadId, int limit, int start)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pCustLeadID", custLeadId, DbType.Int32);
            paramCollection.Add(param1);
            DBParameter param2 = new DBParameter("@pLimit", limit, DbType.Int32);
            paramCollection.Add(param2);
            DBParameter param3 = new DBParameter("@pStart", start, DbType.Int32);
            paramCollection.Add(param3);
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspFetchInteractionsForLead", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public int SaveCallInteraction(string interactionDetails, out DataTable dbResponseTable)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pCallInteraction", interactionDetails, DbType.Xml);
            paramCollection.Add(param1);
            dbResponseTable = dbHelper.ExecuteDataTable("dbo.uspSaveCallInteraction", paramCollection, CommandType.StoredProcedure);
            int rowCount = Convert.ToInt32(dbResponseTable.Rows[0]["RowCount"]);
            return rowCount;
        }

        public DataTable GetInteractionByInteractionId(int callInteractionId)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pCallInteractionID", callInteractionId, DbType.Int32);
            paramCollection.Add(param1);
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetInteractionByInteractionId", paramCollection, CommandType.StoredProcedure);
            return response;
        }
    }
}
