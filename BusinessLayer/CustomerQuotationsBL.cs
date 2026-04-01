using CRM.Common;
using CRM.DataLayer;
using CRM.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.BusinessLayer
{
    public class CustomerQuotationsBL
    {
        CommonDL objCommon = new CommonDL();
        CustomerQuotationsDL objDL = new CustomerQuotationsDL();

        public bool SaveCustomerQuotation(CustomerQuotation customer, out DbResponse response)
        {
            string __xmlCustDetails = Util.ObjectToXMLGeneric(customer);
            DataTable dbResponseTable = new DataTable();
            int rowsAffected = objDL.SaveCustomerQuotations(__xmlCustDetails, out dbResponseTable);
            response = new DbResponse() { RowCount = rowsAffected, Status = Convert.ToString(dbResponseTable.Rows[0]["Status"]), Description = Convert.ToString(dbResponseTable.Rows[0]["Description"]) };
            //TODO - transform into DbReponse for response object

            return (rowsAffected > 0);
        }
    }
}
