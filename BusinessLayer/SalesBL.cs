using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CRM.Models;
using CRM.DataLayer;
using System.Data;
using CRM.Common;

namespace CRM.BusinessLayer
{
    public class SalesBL
    {
        SalesDL saleDL = new SalesDL();

        public void FetchPlanDetailsByQuoteID(int quoteID, out Sales saleObj)
        {
            DataTable dt = saleDL.FetchPlanDetailsByQuoteID(quoteID);
            saleObj = convertTo(dt);
        }

        public bool SubmitForSale(Sales saleObj, out DbResponse res)
        {
            int retVal = -1;
            string __xmlDetailsForSale = Util.ObjectToXMLGeneric(saleObj);
            DataTable dt = new DataTable();
            retVal = saleDL.SubmitForSale(__xmlDetailsForSale, out dt);
            res = new DbResponse() { RowCount = retVal, Status = Convert.ToString(dt.Rows[0]["Status"]), Description = Convert.ToString(dt.Rows[0]["Description"]) };
            return retVal > 0;
        }

        private Sales convertTo(DataTable dt)
        {
            Sales saleObj = new Sales();
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                if (dt.Columns.Contains("Plan_ID"))
                    saleObj.Plan_ID = Convert.ToInt32(dr["Plan_ID"]);
                if (dt.Columns.Contains("Plan_Name"))
                    saleObj.PlanName = Convert.ToString(dr["Plan_Name"]);
                if (dt.Columns.Contains("Plan_Type"))
                    saleObj.PlanType = Convert.ToString(dr["Plan_Type"]);
                if (dt.Columns.Contains("Carrier"))
                    saleObj.Carrier = Convert.ToString(dr["Carrier"]);
                if (dt.Columns.Contains("ContractNumber"))
                    saleObj.ContractNumber = Convert.ToString(dr["ContractNumber"]);
                if (dt.Columns.Contains("PBPNumber"))
                    saleObj.PBPNumber = Convert.ToString(dr["PBPNumber"]);
            }

            return saleObj;
        }

        public bool SubmitAdhocSale(SalePrerequisite adhocSale, out DbResponse response)
        {
            string __xmlAdhocEnrollment = Util.ObjectToXMLGeneric(adhocSale);
            DataTable dbResponseTable = new DataTable();
            int rowsAffected = saleDL.SubmitAdhocSale(__xmlAdhocEnrollment, out dbResponseTable);
            response = new DbResponse() { RowCount = rowsAffected, Status = Convert.ToString(dbResponseTable.Rows[0]["Status"]), Description = Convert.ToString(dbResponseTable.Rows[0]["Description"]) };

            return (rowsAffected > 0);
        }
    }
}
