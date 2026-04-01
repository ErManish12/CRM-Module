using CRM.DataLayer.DBOpsHelper;
using CRM.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.DataLayer
{
    public class LoginDL
    {
        DBHelper dbHelper = new DBHelper();
        DBParameterCollection paramCollection = new DBParameterCollection();

        public DataTable CheckUserCred(string userId, string pwd)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@pUserId", userId);
            paramCollection.Add(param1);
            DBParameter param2 = new DBParameter("@pPwd", pwd);
            paramCollection.Add(param2);
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspCheckUserCred", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetUserRoles(string userId)
        {
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@UserId", userId);
            paramCollection.Add(param1);
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetUserRoles", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public bool CheckUserPassword(string userName, string password)
        {
            bool result = false;
            paramCollection.Parameters.Clear();
            DBParameter param1 = new DBParameter("@userName", userName);
            paramCollection.Add(param1);
            DBParameter param2 = new DBParameter("@password", password);
            paramCollection.Add(param2);
            DBParameter param3 = new DBParameter("@IsValid", DbType.Boolean, ParameterDirection.Output);
            paramCollection.Add(param3);
            dbHelper.ExecuteNonQuery("dbo.uspCheckUserPassword", paramCollection, CommandType.StoredProcedure);

            bool isValid = Convert.ToBoolean(param3.Value);
            if (isValid)
            {
                result = true;
            }

            return result;
        }

        public bool UpdateUserPassword(string userName, string updatedPassword)
        {
            bool result = false;
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@UserName", userName, DbType.String));
            paramCollection.Add(new DBParameter("@updatedPassword", updatedPassword, DbType.String));
            DBParameter param3 = new DBParameter("@Result", DbType.Boolean, ParameterDirection.Output);
            paramCollection.Add(param3);
            dbHelper.ExecuteNonQuery("dbo.uspUpdateUserPassword", paramCollection, CommandType.StoredProcedure);

            bool isValid = Convert.ToBoolean(param3.Value);
            if (isValid)
            {
                result = true;
            }
            return result;
        }
    }
}
