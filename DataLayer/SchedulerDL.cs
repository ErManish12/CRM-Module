using CRM.DataLayer.DBOpsHelper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.DataLayer
{
    public class SchedulerDL
    {
        DBHelper dbHelper = new DBHelper();
        DBParameterCollection paramCollection = new DBParameterCollection();

        public DataTable GetScheduledRecords(DateTime? appointmentDateFrom, DateTime? appointmentDateTo, DateTime? reminderDateFrom, DateTime? reminderDateTo, string recordType, string orderColumn, int limit, string sortDirection, int start, int needPaging)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pAppointmentDate_From", null, DbType.Date);
            param1.Value = DBNull.Value;
            paramCollection.Add(param1);
            DBParameter param2 = new DBParameter("@pAppointmentDate_To", null, DbType.Date);
            param2.Value = DBNull.Value;
            paramCollection.Add(param2);
            DBParameter param3 = new DBParameter("@pReminderDate_From", null, DbType.Date);
            param3.Value = DBNull.Value;
            paramCollection.Add(param3);
            DBParameter param4 = new DBParameter("@pReminderDate_To", null, DbType.Date);
            param4.Value = DBNull.Value;
            paramCollection.Add(param4);
            DBParameter paramRecordType = new DBParameter("@pRecordType", recordType, DbType.String);
            paramCollection.Add(paramRecordType);

            DBParameter param5 = new DBParameter("@pOrderColumn", orderColumn, DbType.String);
            if (string.IsNullOrEmpty(orderColumn))
                param5.Value = DBNull.Value;
            paramCollection.Add(param5);
            DBParameter param6 = new DBParameter("@pLimit", limit, DbType.Int32);
            paramCollection.Add(param6);
            DBParameter param7 = new DBParameter("@pOrderDir", sortDirection, DbType.String);
            if (string.IsNullOrEmpty(sortDirection))
                param7.Value = DBNull.Value;
            paramCollection.Add(param7);
            DBParameter param8 = new DBParameter("@pStart", start, DbType.Int32);
            paramCollection.Add(param8);
            DBParameter param9 = new DBParameter("@pNeedPaging", needPaging, DbType.Int32);
            paramCollection.Add(param9);
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetScheduledRecords", paramCollection, CommandType.StoredProcedure);
            return response;
        }
    }
}
