using CRM.DataLayer.DBOpsHelper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.DataLayer
{
    public class CustomerQuotationsDL
    {
        DBHelper dbHelper = new DBHelper();
        DBParameterCollection paramCollection = new DBParameterCollection();

        public int SaveCustomerQuotations(string xmlCustQuotation, out DataTable response)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pCustQuotation", xmlCustQuotation, DbType.Xml);
            paramCollection.Add(param1);
            response = dbHelper.ExecuteDataTable("dbo.uspSaveCustomerQuotation", paramCollection, CommandType.StoredProcedure);
            int rowCount = Convert.ToInt32(response.Rows[0]["RowCount"]);

            return rowCount;
        }
    }
}
