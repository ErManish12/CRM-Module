using CRM.DataLayer.DBOpsHelper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.DataLayer
{
    public class CustomerDetailsDL
    {
        DBHelper dbHelper = new DBHelper();
        DBParameterCollection paramCollection = new DBParameterCollection();

        //public DataTable GetSearchData(string group, string code, string orderColumn, int limit, string sortDirection, int start, string xmlSearchParams, bool needPaging)
        //{
        //    paramCollection.Parameters.Clear();
        //    DBParameter param1 = new DBParameter("@pGroup", group, DbType.String);
        //    paramCollection.Add(param1);
        //    DBParameter param2 = new DBParameter("@pCode", code, DbType.String);
        //    paramCollection.Add(param2);
        //    DBParameter param3 = new DBParameter("@pOrderColumn", orderColumn, DbType.String);
        //    paramCollection.Add(param3);
        //    DBParameter param4 = new DBParameter("@pLimit", limit, DbType.Int32);
        //    paramCollection.Add(param4);
        //    DBParameter param5 = new DBParameter("@pOrderDir", sortDirection, DbType.String);
        //    paramCollection.Add(param5);
        //    DBParameter param6 = new DBParameter("@pStart", start, DbType.Int32);
        //    paramCollection.Add(param6);
        //    DBParameter param7 = new DBParameter("@pSearchKey", xmlSearchParams, DbType.Xml);
        //    paramCollection.Add(param7);
        //    DBParameter param8 = new DBParameter("@pNeedPaging", needPaging, DbType.Int32);
        //    paramCollection.Add(param8);
        //    DataTable retVal = dbHelper.ExecuteDataTable("dbo.uspGetTableData", paramCollection, CommandType.StoredProcedure);
        //    return retVal;
        //}

        public int SaveCustomerDetails(string xmlCustDetails, out DataTable response)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pCustDetails", xmlCustDetails, DbType.Xml);
            paramCollection.Add(param1);
            response = dbHelper.ExecuteDataTable("dbo.uspSaveCustomerDetails", paramCollection, CommandType.StoredProcedure);
            int rowCount = Convert.ToInt32(response.Rows[0]["RowCount"]);

            return rowCount;
        }

        public DataSet GetLeadAndInteractionSummary(int custDetailId, int limit, int start)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pCustDetailID", custDetailId, DbType.Int32);
            paramCollection.Add(param1);
            DBParameter param4 = new DBParameter("@pLimit", limit, DbType.Int32);
            paramCollection.Add(param4);
            DBParameter param6 = new DBParameter("@pStart", start, DbType.Int32);
            paramCollection.Add(param6);
            DataSet response = dbHelper.ExecuteDataSet("dbo.uspFetchLeadsAndInteractionsForCustomer", paramCollection, CommandType.StoredProcedure);
            return response;
        }
    }
}
