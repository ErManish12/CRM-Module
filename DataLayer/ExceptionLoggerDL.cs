using CRM.DataLayer.DBOpsHelper;
using CRM.Models;
using System.Data;

namespace CRM.DataLayer
{
    public class ExceptionLoggerDL
    {
        DBHelper dbHelper = new DBHelper();
        DBParameterCollection paramCollection = new DBParameterCollection();

        public int SaveErrorLogDetails(ExceptionLogger objWeb_ExceptionLogger)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pSessionGUID", objWeb_ExceptionLogger.SessionGuid, DbType.Guid);
            paramCollection.Add(param1);
            DBParameter param2 = new DBParameter("@pAppUrl", objWeb_ExceptionLogger.AppUrl, DbType.String);
            paramCollection.Add(param2);
            DBParameter param3 = new DBParameter("@pExceptionArea", objWeb_ExceptionLogger.ExceptionArea, DbType.String);
            paramCollection.Add(param3);
            DBParameter param4 = new DBParameter("@pExceptionMsg", objWeb_ExceptionLogger.ExceptionMessage, DbType.String);
            paramCollection.Add(param4);
            DBParameter param5 = new DBParameter("@pExceptionDetail", objWeb_ExceptionLogger.ExceptionDetail, DbType.String);
            paramCollection.Add(param5);
            DBParameter param6 = new DBParameter("@pAppName", objWeb_ExceptionLogger.ApplicationName, DbType.String);
            paramCollection.Add(param6);
            DBParameter param7 = new DBParameter("@pServerName", objWeb_ExceptionLogger.ServerName, DbType.String);
            paramCollection.Add(param7);
            DBParameter param8 = new DBParameter("@pCreatedBy", objWeb_ExceptionLogger.CreatedBy, DbType.String);
            paramCollection.Add(param8);
            int retVal = dbHelper.ExecuteNonQuery("dbo.uspLogAppError", paramCollection, CommandType.StoredProcedure);
            return retVal;
        }
    }
}
