using CRM.DataLayer.DBOpsHelper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.DataLayer
{
    public class CustomerLeadsDL
    {
        DBHelper dbHelper = new DBHelper();
        DBParameterCollection paramCollection = new DBParameterCollection();

        public DataTable GetAll(string[] custDetailIds, bool showOpenCasesOnly, string[] agentIDs)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pCustDetail_IDs", string.Join(",", custDetailIds));
            paramCollection.Add(param1);
            DBParameter param2 = new DBParameter("@pShowOpenCasesOnly", showOpenCasesOnly, DbType.Boolean);
            paramCollection.Add(param2);
            DBParameter param3 = new DBParameter("@pAgentIDs", string.Join(",", agentIDs));
            paramCollection.Add(param3);
            DataTable retVal = dbHelper.ExecuteDataTable("dbo.uspFetchLeadsByCustIds", paramCollection, CommandType.StoredProcedure);
            return retVal;
        }

        public DataTable GetLeadsByOtherParams(string caseStatusCode)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pCaseStatus", caseStatusCode);
            paramCollection.Add(param1);
            DataTable retVal = dbHelper.ExecuteDataTable("dbo.uspGetLeads", paramCollection, CommandType.StoredProcedure);
            return retVal;
        }

        public DataTable GetOne(int? custLeadId)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pCustLeadID", custLeadId);
            paramCollection.Add(param1);
            DataTable retVal = dbHelper.ExecuteDataTable("dbo.uspFetchLeadByLeadId", paramCollection, CommandType.StoredProcedure);
            return retVal;
        }

        public int SaveCustomerLead(string xmlCustDetails, out DataTable response)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pCustLead", xmlCustDetails, DbType.Xml);
            paramCollection.Add(param1);
            response = dbHelper.ExecuteDataTable("dbo.uspSaveCustomerLead", paramCollection, CommandType.StoredProcedure);
            int rowCount = Convert.ToInt32(response.Rows[0]["RowCount"]);

            return rowCount;
        }
    }
}
