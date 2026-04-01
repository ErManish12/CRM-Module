using CRM.DataLayer.DBOpsHelper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.DataLayer
{
    public class SalesDL
    {
        DBHelper dbHelper = new DBHelper();
        DBParameterCollection paramCollection = new DBParameterCollection();

        public DataTable FetchPlanDetailsByQuoteID(int quoteID)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pQuoteID", quoteID, DbType.Int32);
            paramCollection.Add(param1);
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspFetchPlanDetailsByQuoteID", paramCollection, CommandType.StoredProcedure);

            return response;
        }

        public int SubmitForSale(string __xmlDetailsForSale, out DataTable responseTable)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pDetailsForSale", __xmlDetailsForSale, DbType.Xml);
            paramCollection.Add(param1);
            responseTable = dbHelper.ExecuteDataTable("dbo.uspSubmitForSale", paramCollection, CommandType.StoredProcedure);
            int rowCount = Convert.ToInt32(responseTable.Rows[0]["RowCount"]);

            return rowCount;
        }

        public int SubmitAdhocSale(string __xmlDetailsForSale, out DataTable responseTable)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pAdhocSale", __xmlDetailsForSale, DbType.Xml);
            paramCollection.Add(param1);
            responseTable = dbHelper.ExecuteDataTable("dbo.uspSubmitAdhocSale", paramCollection, CommandType.StoredProcedure);
            int rowCount = Convert.ToInt32(responseTable.Rows[0]["RowCount"]);

            return rowCount;
        }
    }
}
